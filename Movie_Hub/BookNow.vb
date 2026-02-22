Imports System.Data.SqlClient

Public Class BookNow
    Private connectionString As String = "Server=Leo-10\SQLEXPRESS;Database=MovieHubDB;Trusted_Connection=True;Connect Timeout=60;Integrated Security=True;TrustServerCertificate=True;"
    Private movieID As Integer
    Private movieTitle As String
    Private showtimeID As Integer
    Private seatPrices As New Dictionary(Of String, Decimal)
    Private selectedSeats As New List(Of String)
    Private totalPrice As Decimal = 0
    Private showtimeHalls As New Dictionary(Of String, List(Of Tuple(Of Integer, String)))()

    ' Constructor - Gets MovieID and Title from previous form
    Public Sub New(selectedMovieID As Integer, selectedMovieTitle As String)
        InitializeComponent()
        movieID = selectedMovieID
        movieTitle = selectedMovieTitle
    End Sub

    ' Load Form
    Private Sub BookNow_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Text = movieTitle
        LoadShowtimesAndHalls()
    End Sub
    ' Load Showtimes and Halls from Showtime Table
    Private Sub LoadShowtimesAndHalls()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "
                    SELECT DISTINCT CONVERT(VARCHAR, Show_Date, 23) AS Show_Date, Show_Time, ShowtimeID, Hall 
                    FROM Showtime 
                    WHERE MovieID = @MovieID 
                    ORDER BY Show_Date, Show_Time"

                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@MovieID", movieID)

                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        ComboBox1.Items.Clear()
                        ComboBox2.Items.Clear()
                        showtimeHalls.Clear()

                        While reader.Read()
                            Dim showDate As String = reader("Show_Date").ToString()
                            Dim showTime As String = reader("Show_Time").ToString()
                            Dim hall As String = reader("Hall").ToString()
                            Dim sID As Integer = Convert.ToInt32(reader("ShowtimeID"))
                            Dim displayTime As String = $"{showDate} | {showTime}"

                            If Not showtimeHalls.ContainsKey(displayTime) Then
                                showtimeHalls(displayTime) = New List(Of Tuple(Of Integer, String))()
                            End If
                            showtimeHalls(displayTime).Add(New Tuple(Of Integer, String)(sID, hall))
                        End While

                        ' Add to ComboBox1
                        For Each time In showtimeHalls.Keys
                            ComboBox1.Items.Add(time)
                        Next

                        If ComboBox1.Items.Count > 0 Then
                            ComboBox1.SelectedIndex = 0
                            UpdateHallsForSelectedShowtime()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading showtimes and halls: " & ex.Message)
        End Try
    End Sub

    ' Update Hall ComboBox based on selected showtime
    Private Sub UpdateHallsForSelectedShowtime()
        If ComboBox1.SelectedIndex = -1 Then Return

        Dim selectedShowtime As String = ComboBox1.SelectedItem.ToString()
        ComboBox2.Items.Clear()

        If showtimeHalls.ContainsKey(selectedShowtime) Then
            Dim firstShowtimeID As Integer = showtimeHalls(selectedShowtime)(0).Item1
            showtimeID = firstShowtimeID

            For Each hallInfo In showtimeHalls(selectedShowtime)
                ComboBox2.Items.Add(hallInfo.Item2)
            Next

            If ComboBox2.Items.Count > 0 Then
                ComboBox2.SelectedIndex = 0
            End If
        End If
    End Sub

    ' Handle ShowTime Change
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        UpdateHallsForSelectedShowtime()
    End Sub

    ' Handle Hall Change → Load Seats
    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        LoadSeats()
    End Sub

    ' Load Seats based on Hall + ShowtimeID
    Private Sub LoadSeats()
        If ComboBox1.SelectedIndex = -1 Or ComboBox2.SelectedIndex = -1 Then Exit Sub

        FlowLayoutPanel1.Controls.Clear()
        selectedSeats.Clear()
        totalPrice = 0
        Label5.Text = "Total Price: ₹0"

        Dim selectedShowtime As String = ComboBox1.SelectedItem.ToString()
        Dim selectedHall As String = ComboBox2.SelectedItem.ToString()

        If Not showtimeHalls.ContainsKey(selectedShowtime) Then
            MessageBox.Show("Invalid selection.")
            Exit Sub
        End If

        Dim hallShowtimes = showtimeHalls(selectedShowtime)
        Dim hallInfo As Tuple(Of Integer, String) = hallShowtimes.FirstOrDefault(Function(h) h.Item2 = selectedHall)

        If hallInfo Is Nothing Then
            MessageBox.Show("Invalid Hall selection.")
            Exit Sub
        End If

        showtimeID = hallInfo.Item1

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' Check if seats exist for this ShowtimeID
                Dim checkQuery As String = "SELECT COUNT(*) FROM Seats WHERE ShowtimeID = @ShowtimeID"
                Using checkCmd As New SqlCommand(checkQuery, conn)
                    checkCmd.Parameters.AddWithValue("@ShowtimeID", showtimeID)
                    Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

                    If count = 0 Then
                        ' Generate 70 seats if not present
                        For i As Integer = 1 To 70
                            Dim seatNumber As String = selectedHall & i.ToString()
                            Dim price As Decimal

                            ' Set price based on row
                            If i <= 20 Then
                                price = 150D ' First 2 rows
                            ElseIf i <= 50 Then
                                price = 250D ' 3rd, 4th, 5th rows
                            Else
                                price = 200D ' Last 2 rows
                            End If

                            Dim insertQuery As String = "INSERT INTO Seats (SeatNumber, ShowtimeID, Status, Price) VALUES (@SeatNumber, @ShowtimeID, 'Available', @Price)"
                            Using insertCmd As New SqlCommand(insertQuery, conn)
                                insertCmd.Parameters.AddWithValue("@SeatNumber", seatNumber)
                                insertCmd.Parameters.AddWithValue("@ShowtimeID", showtimeID)
                                insertCmd.Parameters.AddWithValue("@Price", price)
                                insertCmd.ExecuteNonQuery()
                            End Using
                        Next
                    End If
                End Using

                ' Load Seats from DB
                Dim loadQuery As String = "SELECT SeatNumber, Price, Status FROM Seats WHERE ShowtimeID = @ShowtimeID"
                Using cmd As New SqlCommand(loadQuery, conn)
                    cmd.Parameters.AddWithValue("@ShowtimeID", showtimeID)

                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim seatNumber As String = reader("SeatNumber").ToString()
                            Dim price As Decimal = Convert.ToDecimal(reader("Price"))
                            Dim status As String = reader("Status").ToString()

                            Dim btn As New Button()
                            btn.Text = seatNumber
                            btn.Tag = seatNumber
                            btn.Width = 50
                            btn.Height = 40
                            btn.ForeColor = Color.White


                            Select Case status
                                Case "Available"
                                    btn.BackColor = Color.Green
                                Case "Booked"
                                    btn.BackColor = Color.Red
                                    btn.Enabled = False
                                Case Else
                                    btn.BackColor = Color.Gray
                            End Select

                            seatPrices(seatNumber) = price
                            AddHandler btn.Click, AddressOf SeatButton_Click
                            FlowLayoutPanel1.Controls.Add(btn)
                        End While
                    End Using
                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show("❌ Error loading seats: " & ex.Message)
        End Try
    End Sub

    ' Seat Selection Logic
    Private Sub SeatButton_Click(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim seatNum As String = btn.Tag.ToString()

        If selectedSeats.Contains(seatNum) Then
            selectedSeats.Remove(seatNum)
            totalPrice -= seatPrices(seatNum)
            btn.BackColor = Color.Green
        Else
            selectedSeats.Add(seatNum)
            totalPrice += seatPrices(seatNum)
            btn.BackColor = Color.Gray
        End If

        Label5.Text = "Total Price: ₹" & totalPrice
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If ComboBox1.SelectedIndex = -1 Or ComboBox2.SelectedIndex = -1 Then
            MessageBox.Show("Please select a showtime and hall before proceeding.")
            Return
        End If

        If selectedSeats.Count = 0 Then
            MessageBox.Show("Please select at least one seat.")
            Return
        End If

        Dim selectedShowInfo As String = ComboBox1.SelectedItem.ToString()
        Dim parts As String() = selectedShowInfo.Split("|"c)
        Dim showDate As String = parts(0).Trim()
        Dim showTime As String = parts(1).Trim()
        Dim selectedHall As String = ComboBox2.SelectedItem.ToString()
        Dim bookingDate As Date = Date.Now

        ' Open Payment_Form with required info
        Dim paymentForm As New Payment_Form(
        movieTitle,
        showtimeID,
        selectedSeats,
        selectedSeats.Count,
        bookingDate,
        totalPrice,
        showDate,
        showTime,
        selectedHall
    )
        paymentForm.Show()
        Me.Close()
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
End Class



















































