Imports System.Data.SqlClient
Imports System.Globalization

Public Class Deletion
    Dim connectionString As String = "Server=Leo-10\SQLEXPRESS;Database=MovieHubDB;Trusted_Connection=True;Connect Timeout=60;"

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim title As String = TextBox1.Text.Trim()
        Dim showTimeStr As String = TextBox2.Text.Trim()
        Dim showDateStr As String = TextBox3.Text.Trim()

        If title = "" OrElse showDateStr = "" OrElse showTimeStr = "" Then
            MessageBox.Show("Please enter a valid movie title, show date, and show time to delete!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim parsedShowDate As DateTime
        If Not DateTime.TryParseExact(showDateStr, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, parsedShowDate) Then
            MessageBox.Show("Invalid Show Date format! Use DD-MM-YYYY.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim parsedShowTime As DateTime
        If Not DateTime.TryParseExact(showTimeStr, "hh:mm tt", CultureInfo.InvariantCulture, DateTimeStyles.None, parsedShowTime) Then
            MessageBox.Show("Invalid Show Time format! Use HH:MM AM/PM.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim formattedShowDate As String = parsedShowDate.ToString("yyyy-MM-dd")
        Dim formattedShowTime As String = parsedShowTime.ToString("hh:mm tt")

        Dim deleteChoice As DialogResult = MessageBox.Show("Do you want to delete ONLY this showtime or ALL showtimes for this movie?" & vbCrLf & vbCrLf &
                                             "Yes = Delete only this showtime" & vbCrLf &
                                             "No = Delete all showtimes for this movie" & vbCrLf &
                                             "Cancel = Do nothing",
                                             "Delete Showtime", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)

        If deleteChoice = DialogResult.Cancel Then Exit Sub

        Try
            Using con As New SqlConnection(connectionString)
                con.Open()

                ' Get MovieID
                Dim getMovieIDQuery As String = "SELECT MovieID FROM Movie WHERE Title = @Title"
                Dim movieID As String = ""

                Using cmdGetID As New SqlCommand(getMovieIDQuery, con)
                    cmdGetID.Parameters.AddWithValue("@Title", title)
                    Dim result As Object = cmdGetID.ExecuteScalar()
                    If result IsNot Nothing Then
                        movieID = result.ToString()
                    End If
                End Using

                If movieID = "" Then
                    MessageBox.Show("Movie not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If

                If deleteChoice = DialogResult.Yes Then
                    DeleteSingleShowtime(con, movieID, formattedShowDate, formattedShowTime)
                ElseIf deleteChoice = DialogResult.No Then
                    DeleteAllShowtimes(con, movieID)
                End If

                ' Check if movie has any showtimes left
                Dim remainingQuery As String = "SELECT COUNT(*) FROM Showtime WHERE MovieID = @MovieID"
                Dim remaining As Integer
                Using cmdRemaining As New SqlCommand(remainingQuery, con)
                    cmdRemaining.Parameters.AddWithValue("@MovieID", movieID)
                    remaining = Convert.ToInt32(cmdRemaining.ExecuteScalar())
                End Using

                If remaining = 0 Then
                    Using cmdDeleteMovie As New SqlCommand("DELETE FROM Movie WHERE MovieID = @MovieID", con)
                        cmdDeleteMovie.Parameters.AddWithValue("@MovieID", movieID)
                        cmdDeleteMovie.ExecuteNonQuery()
                    End Using
                    MessageBox.Show("Movie deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

                ' Refresh Form4
                Dim existingForm4 As Form4 = Application.OpenForms.OfType(Of Form4)().FirstOrDefault()
                If existingForm4 IsNot Nothing Then
                    existingForm4.LoadMovies()
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DeleteSingleShowtime(con As SqlConnection, movieID As String, showDate As String, showTime As String)
        ' Get ShowtimeID
        Dim getShowtimeIDQuery As String = "SELECT ShowtimeID FROM Showtime WHERE MovieID = @MovieID AND Show_Date = @ShowDate AND Show_Time = @ShowTime"
        Dim showtimeID As Integer = -1

        Using cmd As New SqlCommand(getShowtimeIDQuery, con)
            cmd.Parameters.AddWithValue("@MovieID", movieID)
            cmd.Parameters.AddWithValue("@ShowDate", showDate)
            cmd.Parameters.AddWithValue("@ShowTime", showTime)
            Dim result As Object = cmd.ExecuteScalar()
            If result IsNot Nothing Then
                showtimeID = Convert.ToInt32(result)
            Else
                MessageBox.Show("No matching showtime found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
        End Using

        DeleteCascadeByShowtimeID(con, showtimeID)
        MessageBox.Show("Selected showtime deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub DeleteAllShowtimes(con As SqlConnection, movieID As String)
        Dim getShowtimeIDsQuery As String = "SELECT ShowtimeID FROM Showtime WHERE MovieID = @MovieID"
        Dim showtimeIDs As New List(Of Integer)

        Using cmd As New SqlCommand(getShowtimeIDsQuery, con)
            cmd.Parameters.AddWithValue("@MovieID", movieID)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    showtimeIDs.Add(reader.GetInt32(0))
                End While
            End Using
        End Using

        For Each showtimeID In showtimeIDs
            DeleteCascadeByShowtimeID(con, showtimeID)
        Next

        MessageBox.Show("All showtimes and related records for this movie have been deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub DeleteCascadeByShowtimeID(con As SqlConnection, showtimeID As Integer)
        Dim bookingIDs As New List(Of Integer)
        Using cmd As New SqlCommand("SELECT BookingID FROM Booking WHERE ShowtimeID = @ShowtimeID", con)
            cmd.Parameters.AddWithValue("@ShowtimeID", showtimeID)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    bookingIDs.Add(reader.GetInt32(0))
                End While
            End Using
        End Using

        For Each bookingID In bookingIDs
            Using cmd1 As New SqlCommand("DELETE FROM BookedSeats WHERE BookingID = @BookingID", con)
                cmd1.Parameters.AddWithValue("@BookingID", bookingID)
                cmd1.ExecuteNonQuery()
            End Using
            Using cmd2 As New SqlCommand("DELETE FROM Payment WHERE BookingID = @BookingID", con)
                cmd2.Parameters.AddWithValue("@BookingID", bookingID)
                cmd2.ExecuteNonQuery()
            End Using
            Using cmd3 As New SqlCommand("DELETE FROM Booking WHERE BookingID = @BookingID", con)
                cmd3.Parameters.AddWithValue("@BookingID", bookingID)
                cmd3.ExecuteNonQuery()
            End Using
        Next

        Using cmdSeats As New SqlCommand("DELETE FROM Seats WHERE ShowtimeID = @ShowtimeID", con)
            cmdSeats.Parameters.AddWithValue("@ShowtimeID", showtimeID)
            cmdSeats.ExecuteNonQuery()
        End Using

        Using cmdDeleteShow As New SqlCommand("DELETE FROM Showtime WHERE ShowtimeID = @ShowtimeID", con)
            cmdDeleteShow.Parameters.AddWithValue("@ShowtimeID", showtimeID)
            cmdDeleteShow.ExecuteNonQuery()
        End Using
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
End Class

