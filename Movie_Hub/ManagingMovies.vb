Imports System.Data.SqlClient
Imports System.IO
Imports System.Globalization

Public Class ManagingMovies
    Dim connectionString As String = "Server=Leo-10\SQLEXPRESS;Database=MovieHubDB;Trusted_Connection=True;Connect Timeout=60;"
    Dim selectedImagePath As String ' Global variable to store image path
    Private showtimeList As New List(Of Tuple(Of String, String, String)) ' (ShowTime, ShowDate, Hall)
    Private Sub ManagingMovies_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.Add("A")
        ComboBox1.Items.Add("B")
        ComboBox1.Items.Add("C")
        ComboBox1.Items.Add("D")
        TextBox5.Enabled = False
        TextBox6.Enabled = False
        ComboBox1.Enabled = False
        Button5.Enabled = False
        Button6.Enabled = False
        Label9.Visible = False
        Label10.Visible = False
    End Sub

    'Next Button
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        ' Disable Movie Details section
        TextBox1.Enabled = False
        TextBox2.Enabled = False
        TextBox3.Enabled = False
        TextBox4.Enabled = False
        Button1.Enabled = False
        Button3.Enabled = False


        ' Enable Showtime Details section
        TextBox5.Enabled = True
        TextBox6.Enabled = True
        ComboBox1.Enabled = True
        Button5.Enabled = True
        Button6.Enabled = True
        Label9.Visible = True
        Label10.Visible = True
    End Sub

    Private Sub ClearFields()
        TextBox1.Clear() ' Title
        TextBox2.Clear() ' Genre
        TextBox3.Clear() ' Duration
    End Sub

    'Close Button
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()
    End Sub

    'Browse Button
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim openFileDialog As New OpenFileDialog()
        openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"

        If openFileDialog.ShowDialog() = DialogResult.OK Then
            selectedImagePath = openFileDialog.FileName ' Store file path
            PictureBox1.Image = Image.FromFile(selectedImagePath) ' Display image
        End If
    End Sub

    'Back Button
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        TextBox5.Enabled = False
        TextBox6.Enabled = False
        ComboBox1.Enabled = False
        Button5.Enabled = False
        Button6.Enabled = False
        Label9.Visible = False
        Label10.Visible = False

        TextBox1.Enabled = True
        TextBox2.Enabled = True
        TextBox3.Enabled = True
        TextBox4.Enabled = True
        Button1.Enabled = True
        Button3.Enabled = True
    End Sub

    'Adds Showtime/date details
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim showTime As String = TextBox5.Text.Trim()
        Dim showDate As String = TextBox6.Text.Trim()
        Dim hall As String = ComboBox1.SelectedItem?.ToString()

        ' Validation for empty fields
        If showTime = "" Or showDate = "" Or hall = "" Then
            MessageBox.Show("Please enter a valid show time, date, and select a hall.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Validate Show Date format and ensure it is in the future
        Dim parsedShowDate As Date
        If Not Date.TryParseExact(showDate, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, parsedShowDate) Then
            MessageBox.Show("Invalid date format! Please enter the date in dd-MM-yyyy format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Check if the entered show date is in the past
        If parsedShowDate <= Date.Today Then
            MessageBox.Show("Show date must be a future date.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Check for duplicate showtime within the current list
        If showtimeList.Any(Function(s) s.Item1 = showTime AndAlso s.Item2 = showDate AndAlso s.Item3 = hall) Then
            MessageBox.Show("This showtime already exists for the selected date and hall!", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Add showtime to the list
        showtimeList.Add(Tuple.Create(showTime, showDate, hall))
        MessageBox.Show("Showtime added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Ask if the user wants to add another showtime
        Dim result As DialogResult = MessageBox.Show("Do you want to add another showtime?", "Add More?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            ' Clear inputs for new entry
            TextBox5.Clear()
            TextBox6.Clear()
            ComboBox1.SelectedIndex = -1
            TextBox5.Focus()
        Else
            ' Disable input fields if the user does not want to add more
            TextBox5.Enabled = False
            TextBox6.Enabled = False
            ComboBox1.Enabled = False
            Button6.Enabled = False
        End If
    End Sub

    ' Finish Button
    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Dim title As String = TextBox1.Text.Trim()
        Dim genre As String = TextBox2.Text.Trim()
        Dim duration As Integer
        Dim description As String = TextBox4.Text.Trim()
        Dim image As Byte() = If(PictureBox1.Image IsNot Nothing, ImageToByteArray(PictureBox1.Image), Nothing)

        ' Validate Duration
        If Not Integer.TryParse(TextBox3.Text.Trim(), duration) Then
            MessageBox.Show("Invalid duration! Enter a numeric value.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Validate required fields
        If title = "" Or genre = "" Or duration <= 0 Then
            MessageBox.Show("Please enter all required movie details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Using con As New SqlConnection(connectionString)
            con.Open()
            Dim movieID As Integer = -1

            ' Check if movie already exists
            Dim checkMovieQuery As String = "SELECT MovieID FROM Movie WHERE LOWER(RTRIM(LTRIM(Title))) = LOWER(RTRIM(LTRIM(@Title)))"
            Using checkCmd As New SqlCommand(checkMovieQuery, con)
                checkCmd.Parameters.AddWithValue("@Title", title)
                Dim result As Object = checkCmd.ExecuteScalar()

                ' If the movie exists, get its ID
                If result IsNot Nothing AndAlso Not DBNull.Value.Equals(result) Then
                    movieID = Convert.ToInt32(result)

                    Dim response As DialogResult = MessageBox.Show("A movie with the same title already exists. Do you want to add showtimes for this movie?", "Duplicate Movie Found", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                    If response = DialogResult.No Then
                        MessageBox.Show("Operation canceled. No movie or showtime was added.", "Canceled", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Exit Sub
                    End If
                End If
            End Using

            ' If movie doesn't exist, insert it
            If movieID = -1 Then
                Dim movieQuery As String = "INSERT INTO Movie (Title, Genre, Duration, Description, Image) OUTPUT INSERTED.MovieID VALUES (@Title, @Genre, @Duration, @Description, @Image)"
                Using cmd As New SqlCommand(movieQuery, con)
                    cmd.Parameters.AddWithValue("@Title", title)
                    cmd.Parameters.AddWithValue("@Genre", genre)
                    cmd.Parameters.AddWithValue("@Duration", duration)
                    cmd.Parameters.AddWithValue("@Description", description)
                    cmd.Parameters.Add("@Image", SqlDbType.VarBinary).Value = If(image IsNot Nothing, image, DBNull.Value)

                    movieID = Convert.ToInt32(cmd.ExecuteScalar())
                End Using
            End If

            ' Make sure at least one showtime is added
            If showtimeList.Count = 0 Then
                MessageBox.Show("No showtimes added! Please add at least one.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' Insert showtimes
            For Each showtime In showtimeList
                Dim showTimeStr As String = showtime.Item1 ' Expected: 09:00 AM
                Dim showDateStr As String = showtime.Item2 ' Expected: dd-MM-yyyy
                Dim hall As String = showtime.Item3

                ' Validate Show Date
                Dim showDate As Date
                If Not Date.TryParseExact(showDateStr, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, showDate) Then
                    MessageBox.Show("Invalid show date format: " & showDateStr & ". Expected format: dd-MM-yyyy", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Continue For
                End If


                ' Validate and Format Show Time
                Dim parsedShowTime As DateTime
                If Not DateTime.TryParseExact(showTimeStr, {"h:mm tt", "hh:mm tt"}, CultureInfo.InvariantCulture, DateTimeStyles.None, parsedShowTime) Then
                    MessageBox.Show("Invalid show time format: " & showTimeStr & ". Use HH:MM AM/PM.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Continue For
                End If
                Dim formattedShowTime As String = parsedShowTime.ToString("hh:mm tt")

                ' Check for overlapping showtimes
                Dim checkOverlapQuery As String = "SELECT COUNT(*) FROM Showtime WHERE Show_Date = @ShowDate AND Hall = @Hall AND Show_Time = @ShowTime AND MovieID = @MovieID"
                Using checkCmd As New SqlCommand(checkOverlapQuery, con)
                    checkCmd.Parameters.AddWithValue("@ShowDate", showDate)
                    checkCmd.Parameters.AddWithValue("@Hall", hall)
                    checkCmd.Parameters.AddWithValue("@ShowTime", formattedShowTime)
                    checkCmd.Parameters.AddWithValue("@MovieID", movieID)

                    Dim overlapCount As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

                    If overlapCount > 0 Then
                        MessageBox.Show("Showtime " & formattedShowTime & " on " & showDateStr & " in Hall " & hall & " is already scheduled for this movie!", "Overlap Detected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Continue For
                    End If
                End Using

                ' Insert Showtime
                Dim showtimeQuery As String = "INSERT INTO Showtime (MovieID, Show_Time, Show_Date, Hall) VALUES (@MovieID, @ShowTime, @ShowDate, @Hall)"
                Using cmd As New SqlCommand(showtimeQuery, con)
                    cmd.Parameters.AddWithValue("@MovieID", movieID)
                    cmd.Parameters.AddWithValue("@ShowTime", formattedShowTime)
                    cmd.Parameters.AddWithValue("@ShowDate", showDate)
                    cmd.Parameters.AddWithValue("@Hall", hall)
                    cmd.ExecuteNonQuery()
                End Using
            Next

            ' Refresh DataGridView in Form4
            If TypeOf Me.Owner Is Form4 Then
                Dim form As Form4 = DirectCast(Me.Owner, Form4)
                form.Invoke(Sub()
                                form.LoadMovies()
                                form.DataGridView1.Refresh()
                            End Sub)
            End If

            MessageBox.Show("Movie and showtimes added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close()
        End Using
    End Sub

    ' Function to Convert Image to Byte Array
    Public Function ImageToByteArray(img As Image) As Byte()
        If img Is Nothing Then Return Nothing
        Using ms As New MemoryStream()
            img.Save(ms, Imaging.ImageFormat.Png) ' Change format if needed
            Return ms.ToArray()
        End Using
    End Function

End Class