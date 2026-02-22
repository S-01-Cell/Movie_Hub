Imports System.Data.SqlClient
Imports System.IO
Imports System.Drawing

Public Class Form4
    Dim connectionString As String = "Server=Leo-10\SQLEXPRESS;Database=MovieHubDB;Trusted_Connection=True;Connect Timeout=60;"
    Public Shared AdminName As String
    Dim deletedMovieIDs As New List(Of String)()

    ' manage button (to add or delete movies)
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim result As DialogResult
        result = MessageBox.Show("Press YES to ADD a new movie or NO to DELETE an existing one.", "Choose Action", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            ' Open the Add Movie form
            ManagingMovies.Show()

        ElseIf result = DialogResult.No Then
            ' Confirm deletion before proceeding
            Dim deleteConfirm As DialogResult
            deleteConfirm = MessageBox.Show("Are you sure you want to DELETE a movie? This action cannot be undone.", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

            If deleteConfirm = DialogResult.Yes Then
                ' Open the Delete Movie form
                Deletion.Show()
            Else
                MessageBox.Show("Movie deletion canceled.", "Canceled", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Else
            ' User selected Cancel, do nothing
            MessageBox.Show("No action taken.", "Canceled", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadMovies()
    End Sub

    Public Sub LoadMovies()
        Try
            Using con As New SqlConnection(connectionString)
                con.Open()

                If con.State <> ConnectionState.Open Then
                    MessageBox.Show("Database connection failed!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If

                Dim query As String = "
            WITH GroupedShowtimes AS (
                SELECT 
                    S.MovieID, 
                    S.Show_Date, 
                    S.Hall, 
                    STRING_AGG(S.Show_Time, ', ') AS ShowTimes
                FROM Showtime S
                GROUP BY S.MovieID, S.Show_Date, S.Hall
            )
            SELECT 
                M.MovieID, 
                M.Title, 
                M.Genre, 
                CAST(M.Duration AS VARCHAR) AS Duration,  
                M.Description, 
                M.Image, 
                COALESCE(STRING_AGG(
                    CONVERT(VARCHAR, G.Show_Date, 23) + ' (' + G.ShowTimes + ') - Hall ' + G.Hall, CHAR(10)), 'No Showtimes') AS Showtimes
            FROM Movie M 
            LEFT JOIN GroupedShowtimes G ON M.MovieID = G.MovieID
            GROUP BY M.MovieID, M.Title, M.Genre, M.Duration, M.Description, M.Image"

                Using cmd As New SqlCommand(query, con)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)

                        If dt.Rows.Count = 0 Then
                            MessageBox.Show("No movies found in the database!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If

                        ' ✅ Clear DataGridView before adding new data
                        DataGridView1.Rows.Clear()

                        ' ✅ Ensure DataGridView columns are set only once
                        If DataGridView1.Columns.Count = 0 Then
                            DataGridView1.Columns.AddRange({
                            New DataGridViewTextBoxColumn() With {.Name = "MovieID", .HeaderText = "Movie ID"},
                            New DataGridViewTextBoxColumn() With {.Name = "Title", .HeaderText = "Title"},
                            New DataGridViewTextBoxColumn() With {.Name = "Genre", .HeaderText = "Genre"},
                            New DataGridViewTextBoxColumn() With {.Name = "Duration (in mins)", .HeaderText = "Duration (in mins)"},
                            New DataGridViewTextBoxColumn() With {.Name = "Description", .HeaderText = "Description"}
                        })

                            ' ✅ Image Column (Larger Image Size)
                            Dim imgColumn As New DataGridViewImageColumn() With {
                            .Name = "Poster",
                            .HeaderText = "Poster",
                            .ImageLayout = DataGridViewImageCellLayout.Zoom ' Ensures proper scaling
                        }
                            DataGridView1.Columns.Add(imgColumn)

                            ' ✅ Showtimes Column
                            DataGridView1.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "Showtimes", .HeaderText = "Showtimes"})
                        End If

                        ' ✅ Adjust Row Height for Larger Images
                        DataGridView1.RowTemplate.Height = 200 ' Increase row height for bigger images

                        ' ✅ AutoSize for Specific Columns (Genre, Description, Showtimes)
                        DataGridView1.Columns("Genre").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                        DataGridView1.Columns("Description").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                        DataGridView1.Columns("Showtimes").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill

                        ' ✅ Enable Text Wrapping for Large Text
                        DataGridView1.Columns("Genre").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                        DataGridView1.Columns("Description").DefaultCellStyle.WrapMode = DataGridViewTriState.True
                        DataGridView1.Columns("Showtimes").DefaultCellStyle.WrapMode = DataGridViewTriState.True

                        ' ✅ Populate DataGridView
                        For Each row As DataRow In dt.Rows
                            Dim img As Image = Nothing

                            If Not IsDBNull(row("Image")) AndAlso row("Image") IsNot Nothing Then
                                Try
                                    Dim imgBytes As Byte() = DirectCast(row("Image"), Byte())
                                    Using ms As New MemoryStream(imgBytes)
                                        img = Image.FromStream(ms)
                                    End Using
                                Catch ex As Exception
                                    img = Nothing
                                End Try
                            End If

                            ' Handle NULL showtimes properly
                            Dim showtimes As String = If(IsDBNull(row("Showtimes")) OrElse row("Showtimes").ToString().Trim() = "", "No Showtimes", row("Showtimes").ToString())

                            ' ✅ Add data to DataGridView
                            DataGridView1.Rows.Add(row("MovieID"), row("Title"), row("Genre"), row("Duration"), row("Description"), img, showtimes)
                        Next

                        ' ✅ Refresh DataGridView
                        DataGridView1.Refresh()
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading movies: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Form1.Show()
        Me.Close()
    End Sub

    'Save Button
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Using con As New SqlConnection(connectionString)
                con.Open()

                Using transaction As SqlTransaction = con.BeginTransaction()
                    Try
                        ' STEP 1: DELETE MOVIES THAT WERE REMOVED
                        If deletedMovieIDs.Count > 0 Then
                            For Each movieID In deletedMovieIDs
                                ' Get all ShowtimeIDs related to this movie
                                Dim getShowtimesQuery As String = "SELECT ShowtimeID FROM Showtime WHERE MovieID = @MovieID"
                                Dim showtimeIDs As New List(Of Integer)

                                Using getCmd As New SqlCommand(getShowtimesQuery, con, transaction)
                                    getCmd.Parameters.AddWithValue("@MovieID", movieID)
                                    Using reader As SqlDataReader = getCmd.ExecuteReader()
                                        While reader.Read()
                                            showtimeIDs.Add(reader.GetInt32(0))
                                        End While
                                    End Using
                                End Using

                                ' Delete dependent data for each ShowtimeID
                                For Each showtimeID In showtimeIDs
                                    ' 1. Delete Payment (via BookingID)
                                    Dim deletePaymentQuery As String = "DELETE FROM Payment WHERE BookingID IN (SELECT BookingID FROM Booking WHERE ShowtimeID = @ShowtimeID)"
                                    Using deleteCmd As New SqlCommand(deletePaymentQuery, con, transaction)
                                        deleteCmd.Parameters.AddWithValue("@ShowtimeID", showtimeID)
                                        deleteCmd.ExecuteNonQuery()
                                    End Using

                                    ' 2. Delete BookedSeats
                                    Dim deleteBookedSeatsQuery As String = "DELETE FROM BookedSeats WHERE BookingID IN (SELECT BookingID FROM Booking WHERE ShowtimeID = @ShowtimeID)"
                                    Using deleteCmd As New SqlCommand(deleteBookedSeatsQuery, con, transaction)
                                        deleteCmd.Parameters.AddWithValue("@ShowtimeID", showtimeID)
                                        deleteCmd.ExecuteNonQuery()
                                    End Using

                                    ' 3. Delete Booking
                                    Dim deleteBookingQuery As String = "DELETE FROM Booking WHERE ShowtimeID = @ShowtimeID"
                                    Using deleteCmd As New SqlCommand(deleteBookingQuery, con, transaction)
                                        deleteCmd.Parameters.AddWithValue("@ShowtimeID", showtimeID)
                                        deleteCmd.ExecuteNonQuery()
                                    End Using

                                    ' 4. Delete Showtime
                                    Dim deleteShowtimeQuery As String = "DELETE FROM Showtime WHERE ShowtimeID = @ShowtimeID"
                                    Using deleteCmd As New SqlCommand(deleteShowtimeQuery, con, transaction)
                                        deleteCmd.Parameters.AddWithValue("@ShowtimeID", showtimeID)
                                        deleteCmd.ExecuteNonQuery()
                                    End Using
                                Next

                                ' Finally, delete the Movie
                                Dim deleteMovieQuery As String = "DELETE FROM Movie WHERE MovieID = @MovieID"
                                Using deleteMovieCmd As New SqlCommand(deleteMovieQuery, con, transaction)
                                    deleteMovieCmd.Parameters.AddWithValue("@MovieID", movieID)
                                    deleteMovieCmd.ExecuteNonQuery()
                                End Using
                            Next
                            deletedMovieIDs.Clear()
                        End If

                        ' STEP 2: Update & Insert Movies
                        For Each row As DataGridViewRow In DataGridView1.Rows
                            If row.IsNewRow Then Continue For

                            Dim movieID As String = row.Cells("MovieID").Value.ToString()
                            Dim title As String = row.Cells("Title").Value.ToString()
                            Dim genre As String = row.Cells("Genre").Value.ToString()
                            Dim duration As String = row.Cells("Duration (in mins)").Value.ToString()
                            Dim description As String = If(row.Cells("Description").Value IsNot Nothing, row.Cells("Description").Value.ToString(), DBNull.Value.ToString())

                            ' Convert poster image
                            Dim imgBytes As Byte() = Nothing
                            If TypeOf row.Cells("Poster").Value Is Image Then
                                Dim img As Image = DirectCast(row.Cells("Poster").Value, Image)
                                Using ms As New MemoryStream()
                                    img.Save(ms, Imaging.ImageFormat.Png)
                                    imgBytes = ms.ToArray()
                                End Using
                            End If

                            ' Update Movie
                            Dim updateMovieQuery As String = "UPDATE Movie SET Title = @Title, Genre = @Genre, Duration = @Duration, Description = @Description, Image = @Image WHERE MovieID = @MovieID"
                            Using cmd As New SqlCommand(updateMovieQuery, con, transaction)
                                cmd.Parameters.AddWithValue("@MovieID", movieID)
                                cmd.Parameters.AddWithValue("@Title", title)
                                cmd.Parameters.AddWithValue("@Genre", genre)
                                cmd.Parameters.AddWithValue("@Duration", duration)
                                cmd.Parameters.AddWithValue("@Description", If(description = DBNull.Value.ToString(), DBNull.Value, description))
                                cmd.Parameters.Add("@Image", SqlDbType.VarBinary).Value = If(imgBytes IsNot Nothing, imgBytes, DBNull.Value)
                                cmd.ExecuteNonQuery()
                            End Using

                            ' STEP 3: Handle Showtimes for the movie

                            ' First: Delete existing showtimes safely
                            Dim existingShowtimeIDs As New List(Of Integer)
                            Dim getShowtimesQuery As String = "SELECT ShowtimeID FROM Showtime WHERE MovieID = @MovieID"
                            Using getCmd As New SqlCommand(getShowtimesQuery, con, transaction)
                                getCmd.Parameters.AddWithValue("@MovieID", movieID)
                                Using reader As SqlDataReader = getCmd.ExecuteReader()
                                    While reader.Read()
                                        existingShowtimeIDs.Add(reader.GetInt32(0))
                                    End While
                                End Using
                            End Using

                            For Each showtimeID In existingShowtimeIDs
                                ' Delete Payment
                                Dim deletePaymentQuery As String = "DELETE FROM Payment WHERE BookingID IN (SELECT BookingID FROM Booking WHERE ShowtimeID = @ShowtimeID)"
                                Using deleteCmd As New SqlCommand(deletePaymentQuery, con, transaction)
                                    deleteCmd.Parameters.AddWithValue("@ShowtimeID", showtimeID)
                                    deleteCmd.ExecuteNonQuery()
                                End Using

                                ' Delete BookedSeats
                                Dim deleteBookedSeatsQuery As String = "DELETE FROM BookedSeats WHERE BookingID IN (SELECT BookingID FROM Booking WHERE ShowtimeID = @ShowtimeID)"
                                Using deleteCmd As New SqlCommand(deleteBookedSeatsQuery, con, transaction)
                                    deleteCmd.Parameters.AddWithValue("@ShowtimeID", showtimeID)
                                    deleteCmd.ExecuteNonQuery()
                                End Using

                                ' Delete Booking
                                Dim deleteBookingQuery As String = "DELETE FROM Booking WHERE ShowtimeID = @ShowtimeID"
                                Using deleteCmd As New SqlCommand(deleteBookingQuery, con, transaction)
                                    deleteCmd.Parameters.AddWithValue("@ShowtimeID", showtimeID)
                                    deleteCmd.ExecuteNonQuery()
                                End Using

                                ' Delete Showtime
                                Dim deleteShowtimeQuery As String = "DELETE FROM Showtime WHERE ShowtimeID = @ShowtimeID"
                                Using deleteCmd As New SqlCommand(deleteShowtimeQuery, con, transaction)
                                    deleteCmd.Parameters.AddWithValue("@ShowtimeID", showtimeID)
                                    deleteCmd.ExecuteNonQuery()
                                End Using
                            Next

                            ' Then: Insert updated/new showtimes
                            Dim showtimesData As String = If(IsDBNull(row.Cells("Showtimes").Value), "", row.Cells("Showtimes").Value.ToString())
                            If Not String.IsNullOrEmpty(showtimesData) AndAlso showtimesData <> "No Showtimes" Then
                                Dim showtimeLines As String() = showtimesData.Split(vbLf)
                                For Each line In showtimeLines
                                    Dim parts As String() = line.Split({" - Hall "}, StringSplitOptions.None)
                                    If parts.Length = 2 Then
                                        Dim dateAndTimes As String = parts(0).Trim()
                                        Dim hallNumber As String = parts(1).Trim()

                                        Dim dateParts As String() = dateAndTimes.Split({" ("}, StringSplitOptions.None)
                                        If dateParts.Length = 2 Then
                                            Dim showDate As String = dateParts(0).Trim()
                                            Dim showTimes As String = dateParts(1).Replace(")", "").Trim()

                                            ' Check for duplicates
                                            Dim checkDuplicateQuery As String = "SELECT COUNT(*) FROM Showtime WHERE Show_Date = @ShowDate AND Show_Time = @ShowTime AND Hall = @Hall"
                                            Using checkCmd As New SqlCommand(checkDuplicateQuery, con, transaction)
                                                checkCmd.Parameters.AddWithValue("@ShowDate", showDate)
                                                checkCmd.Parameters.AddWithValue("@ShowTime", showTimes)
                                                checkCmd.Parameters.AddWithValue("@Hall", hallNumber)

                                                Dim existingCount As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                                                If existingCount > 0 Then
                                                    MessageBox.Show("Showtime already exists for " & showDate & " at " & showTimes & " in Hall " & hallNumber, "Duplicate Showtime", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                                    Continue For
                                                End If
                                            End Using

                                            ' Insert showtime
                                            Dim insertShowtimeQuery As String = "INSERT INTO Showtime (MovieID, Show_Date, Show_Time, Hall) VALUES (@MovieID, @ShowDate, @ShowTime, @Hall)"
                                            Using insertCmd As New SqlCommand(insertShowtimeQuery, con, transaction)
                                                insertCmd.Parameters.AddWithValue("@MovieID", movieID)
                                                insertCmd.Parameters.AddWithValue("@ShowDate", showDate)
                                                insertCmd.Parameters.AddWithValue("@ShowTime", showTimes)
                                                insertCmd.Parameters.AddWithValue("@Hall", hallNumber)
                                                insertCmd.ExecuteNonQuery()
                                            End Using
                                            ' Get ShowtimeID of the inserted showtime
                                            Dim getShowtimeIDQuery As String = "
    SELECT TOP 1 ShowtimeID FROM Showtime 
    WHERE MovieID = @MovieID AND Show_Date = @ShowDate AND Show_Time = @ShowTime AND Hall = @Hall 
    ORDER BY ShowtimeID DESC"
                                            Dim showtimeID As Integer = 0
                                            Using getCmd As New SqlCommand(getShowtimeIDQuery, con, transaction)
                                                getCmd.Parameters.AddWithValue("@MovieID", movieID)
                                                getCmd.Parameters.AddWithValue("@ShowDate", showDate)
                                                getCmd.Parameters.AddWithValue("@ShowTime", showTimes)
                                                getCmd.Parameters.AddWithValue("@Hall", hallNumber)
                                                showtimeID = Convert.ToInt32(getCmd.ExecuteScalar())
                                            End Using

                                            ' Auto-generate 70 seats with hall-based naming (e.g., A1 to A70, B1 to B70)
                                            For i As Integer = 1 To 70
                                                Dim seatNumber As String = hallNumber & i.ToString()
                                                Dim price As Decimal

                                                If i <= 20 Then
                                                    price = 150D
                                                ElseIf i <= 50 Then
                                                    price = 250D
                                                Else
                                                    price = 200D
                                                End If

                                                Dim insertSeatQuery As String = "
        INSERT INTO Seats (SeatNumber, ShowtimeID, Status, Price) 
        VALUES (@SeatNumber, @ShowtimeID, 'Available', @Price)"
                                                Using seatCmd As New SqlCommand(insertSeatQuery, con, transaction)
                                                    seatCmd.Parameters.AddWithValue("@SeatNumber", seatNumber)
                                                    seatCmd.Parameters.AddWithValue("@ShowtimeID", showtimeID)
                                                    seatCmd.Parameters.AddWithValue("@Price", price)
                                                    seatCmd.ExecuteNonQuery()
                                                End Using
                                            Next

                                        End If
                                    End If
                                Next
                            End If
                        Next

                        transaction.Commit()
                        MessageBox.Show("Changes saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        LoadMovies()

                    Catch ex As Exception
                        transaction.Rollback()
                        MessageBox.Show("Error saving changes: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Database connection error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    'refesh button
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        LoadMovies()
    End Sub



    Private Sub DataGridView1_UserDeletingRow(sender As Object, e As DataGridViewRowCancelEventArgs) Handles DataGridView1.UserDeletingRow
        ' If the row being deleted has a MovieID, store it for deletion
        If e.Row.Cells("MovieID").Value IsNot Nothing Then
            deletedMovieIDs.Add(e.Row.Cells("MovieID").Value.ToString())
        End If
    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        DataGridView1.ReadOnly = False
    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        DataGridView1.ReadOnly = True
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Employee.Show()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Report.Show()
    End Sub


End Class
