Imports System.Data.SqlClient
Imports System.IO

Public Class Form3
    Dim connectionString As String = "Server=Leo-10\SQLEXPRESS;Database=MovieHubDB;Trusted_Connection=True;Connect Timeout=60;"

    'logout button
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form1.Show()
        Me.Close()
    End Sub

    'refreshes page
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadMovie()
    End Sub

    Private Sub LoadMovie()
        FlowLayoutPanel1.Controls.Clear() ' Clear previous movies

        Dim con As New SqlConnection(connectionString)
        Dim query As String = "
            SELECT m.MovieID, m.Title, m.Image,
                   MIN(CAST(s.Show_Date AS DATE)) AS ShowDate
            FROM Movie m
            JOIN Showtime s ON m.MovieID = s.MovieID
            WHERE DATEADD(MINUTE, DATEDIFF(MINUTE, 0, s.Show_Time), CAST(s.Show_Date AS DATETIME)) > GETDATE()
            GROUP BY m.MovieID, m.Title, m.Image
            ORDER BY ShowDate ASC
        "

        Try
            con.Open()
            Dim cmd As New SqlCommand(query, con)
            Dim reader As SqlDataReader = cmd.ExecuteReader()

            While reader.Read()
                Dim showDate As Date = Convert.ToDateTime(reader("ShowDate"))
                Dim movieID As String = reader("MovieID").ToString()
                Dim movieTitle As String = reader("Title").ToString()

                ' Create a panel for each movie
                Dim moviePanel As New Panel With {
                    .Size = New Size(220, 330),
                    .BackColor = Color.Black,
                    .Margin = New Padding(20)
                }

                ' Show Date Label (date only, no time)
                Dim lblShowDate As New Label With {
                    .Text = showDate.ToString("dd-MM-yyyy"),
                    .Size = New Size(220, 30),
                    .TextAlign = ContentAlignment.MiddleCenter,
                    .Font = New Font("Arial", 12, FontStyle.Bold),
                    .ForeColor = Color.White,
                    .BackColor = Color.Transparent
                }

                ' Movie Poster
                Dim picMovie As New PictureBox With {
                    .Size = New Size(220, 235),
                    .SizeMode = PictureBoxSizeMode.StretchImage,
                    .BorderStyle = BorderStyle.Fixed3D,
                    .BackColor = Color.Black
                }

                If Not IsDBNull(reader("Image")) Then
                    Dim imgData As Byte() = DirectCast(reader("Image"), Byte())
                    If imgData IsNot Nothing AndAlso imgData.Length > 0 Then
                        Using ms As New MemoryStream(imgData)
                            picMovie.Image = Image.FromStream(ms)
                        End Using
                    End If
                End If

                ' Movie Title Button
                Dim btnMovie As New Button With {
                    .Text = movieTitle,
                    .Size = New Size(220, 40),
                    .Tag = movieID,
                    .Font = New Font("Arial", 12, FontStyle.Bold),
                    .BackColor = Color.White,
                    .ForeColor = Color.Black
                }
                AddHandler btnMovie.Click, AddressOf MovieButton_Click

                ' Add controls to panel
                moviePanel.Controls.Add(lblShowDate)
                moviePanel.Controls.Add(picMovie)
                moviePanel.Controls.Add(btnMovie)

                lblShowDate.Location = New Point(0, 5)
                picMovie.Location = New Point(0, lblShowDate.Bottom + 5)
                btnMovie.Location = New Point(0, picMovie.Bottom + 5)

                FlowLayoutPanel1.Controls.Add(moviePanel)
            End While

            reader.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Error loading movies: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' Handle movie button click event
    Private Sub MovieButton_Click(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim selectedMovieID As String = btn.Tag.ToString()

        Using con As New SqlConnection(connectionString)
            con.Open()

            ' Check if the movie has any upcoming showtime (today but time not passed OR future date)
            Dim futureShowtimeQuery As String = "
                SELECT COUNT(*) 
                FROM Showtime 
                WHERE MovieID = @MovieID 
                  AND DATEADD(MINUTE, DATEDIFF(MINUTE, 0, Show_Time), CAST(Show_Date AS DATETIME)) > GETDATE()
            "
            Dim futureShowtimeCmd As New SqlCommand(futureShowtimeQuery, con)
            futureShowtimeCmd.Parameters.AddWithValue("@MovieID", selectedMovieID)

            Dim futureShowtimes As Integer = Convert.ToInt32(futureShowtimeCmd.ExecuteScalar())

            If futureShowtimes <= 0 Then
                MessageBox.Show("All showtimes for this movie are over!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ' Check available seats for those showtimes
            Dim availabilityQuery As String = "
                SELECT COUNT(*) 
                FROM Seats s
                JOIN Showtime sh ON s.ShowtimeID = sh.ShowtimeID
                WHERE sh.MovieID = @MovieID 
                  AND DATEADD(MINUTE, DATEDIFF(MINUTE, 0, sh.Show_Time), CAST(sh.Show_Date AS DATETIME)) > GETDATE()
                  AND s.Status = 'Available'
            "
            Dim availabilityCmd As New SqlCommand(availabilityQuery, con)
            availabilityCmd.Parameters.AddWithValue("@MovieID", selectedMovieID)

            Dim availableSeats As Integer = Convert.ToInt32(availabilityCmd.ExecuteScalar())

            If availableSeats <= 0 Then
                MessageBox.Show("Sold Out!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ' Check if the earliest showtime is on a future date (not today)
            Dim earliestDateQuery As String = "
                SELECT MIN(Show_Date)
                FROM Showtime
                WHERE MovieID = @MovieID 
                  AND DATEADD(MINUTE, DATEDIFF(MINUTE, 0, Show_Time), CAST(Show_Date AS DATETIME)) > GETDATE()
            "
            Dim earliestDateCmd As New SqlCommand(earliestDateQuery, con)
            earliestDateCmd.Parameters.AddWithValue("@MovieID", selectedMovieID)
            Dim result = earliestDateCmd.ExecuteScalar()
            If result IsNot DBNull.Value Then
                Dim earliestDate As Date = Convert.ToDateTime(result)
                If earliestDate.Date > Date.Today Then
                    Dim userChoice = MessageBox.Show(
                        "The earliest showtime is on " & earliestDate.ToString("dd-MM-yyyy") & ". Do you want to book in advance?",
                        "Advance Booking",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    )
                    If userChoice = DialogResult.No Then
                        Return
                    End If
                End If
            End If

            ' Proceed to open movie form
            Dim movieForm As New Movie(selectedMovieID)
            movieForm.Show()
        End Using
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Booked.Show()
    End Sub
End Class




