Imports System.Data.SqlClient
Imports System.IO

Public Class Movie
    Dim connectionString As String = "Server=Leo-10\SQLEXPRESS;Database=MovieHubDB;Trusted_Connection=True;Connect Timeout=60;"
    Private movieID As String
    Private selectedMovieTitle As String ' Added to store the movie title

    ' Constructor to receive MovieID
    Public Sub New(selectedMovieID As String)
        InitializeComponent() ' This is required to load the form properly
        movieID = selectedMovieID
    End Sub

    ' When the form loads, fetch and display movie details
    Private Sub Movie_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadMovieDetails(movieID)
    End Sub

    Private Sub LoadMovieDetails(movieID As String)
        Using con As New SqlConnection(connectionString)
            ' Update the query to use correct column names
            Dim query As String = "SELECT Title, Genre, Duration, Description, Image FROM Movie WHERE MovieID = @MovieID"
            Dim cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@MovieID", movieID)

            Try
                con.Open()
                Dim reader As SqlDataReader = cmd.ExecuteReader()

                If reader.Read() Then
                    ' Store the movie title for later use in booking
                    selectedMovieTitle = reader("Title").ToString()

                    ' Title Formatting
                    Label1.Text = selectedMovieTitle
                    Label1.Font = New Font(Label1.Font, FontStyle.Bold)

                    ' Genre Formatting
                    Label2.Text = "Genre: " & reader("Genre").ToString()
                    Label2.AutoSize = True
                    Label2.MaximumSize = New Size(400, 0)
                    Label2.TextAlign = ContentAlignment.TopLeft
                    Label2.Font = New Font("Arial", 10, FontStyle.Regular)
                    Label2.Padding = New Padding(5, 5, 5, 5)

                    ' Duration Formatting (Same style as Genre & Description)
                    Label3.Text = "Duration: " & reader("Duration").ToString() & " mins"
                    Label3.AutoSize = True
                    Label3.MaximumSize = New Size(400, 0)
                    Label3.TextAlign = ContentAlignment.TopLeft
                    Label3.Font = New Font("Arial", 10, FontStyle.Regular)
                    Label3.Padding = New Padding(5, 5, 5, 5)

                    ' Adjust Duration position dynamically below Genre
                    Label3.Location = New Point(Label2.Left, Label2.Bottom + 5)

                    ' Description Formatting (Now follows "Description: ..." format)
                    Label4.Text = "Description: " & reader("Description").ToString()
                    Label4.AutoSize = True
                    Label4.MaximumSize = New Size(400, 0)
                    Label4.TextAlign = ContentAlignment.TopLeft
                    Label4.Font = New Font("Arial", 10, FontStyle.Regular)
                    Label4.Padding = New Padding(5, 5, 5, 5)

                    ' Adjust Description position dynamically below Duration
                    Label4.Location = New Point(Label3.Left, Label3.Bottom + 5)

                    ' Adjust form height dynamically if necessary
                    Dim totalHeight As Integer = Label4.Bottom + 50
                    If totalHeight > Me.Height Then
                        Me.Height = totalHeight
                    End If

                    ' Load and stretch the image inside PictureBox
                    If Not IsDBNull(reader("Image")) Then
                        Dim imgData As Byte() = DirectCast(reader("Image"), Byte())
                        Using ms As New MemoryStream(imgData)
                            Dim img As Image = Image.FromStream(ms)
                            PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage ' Stretching the image properly
                            PictureBox1.Image = img
                        End Using
                    End If
                End If
                reader.Close()
            Catch ex As Exception
                MessageBox.Show("Error loading movie details: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If con.State = ConnectionState.Open Then con.Close()
            End Try
        End Using
    End Sub


    ' "Back" button functionality
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    ' "Book Now" button opens the Book_Now form
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim bookNowForm As New BookNow(movieID, selectedMovieTitle) ' Pass movieID and movieTitle
        bookNowForm.Show()
    End Sub


End Class
