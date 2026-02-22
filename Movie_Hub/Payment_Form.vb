Imports System.Data.SqlClient
Imports System.Drawing.Printing

Public Class Payment_Form
    Private connectionString As String = "Server=Leo-10\SQLEXPRESS;Database=MovieHubDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=60;"

    Private bookingID As Integer
    Private movieTitle As String
    Private showtimeID As Integer
    Private selectedSeats As List(Of String)
    Private numSeats As Integer
    Private bookingDate As Date
    Private totalPrice As Decimal
    Private originalPrice As Decimal
    Private showDate As Date
    Private showTime As String
    Private hall As String

    Private printDocument As New PrintDocument()
    Private printFont As New Font("Arial", 12)
    Private headerFont As New Font("Arial", 16, FontStyle.Bold)
    Private centerAlign As New StringFormat With {.Alignment = StringAlignment.Center}
    Private paymentDetails As New Dictionary(Of String, String)
    Private subHeaderFont As New Font("Arial", 12, FontStyle.Bold)


    Public Sub New(movieTitle As String, showtimeID As Integer, selectedSeats As List(Of String), numSeats As Integer,
                   bookingDate As Date, totalPrice As Decimal, showDate As Date, showTime As String, hall As String)

        InitializeComponent()

        Me.movieTitle = movieTitle
        Me.showtimeID = showtimeID
        Me.selectedSeats = selectedSeats
        Me.numSeats = numSeats
        Me.bookingDate = bookingDate
        Me.totalPrice = totalPrice
        Me.originalPrice = totalPrice
        Me.showDate = showDate
        Me.showTime = showTime
        Me.hall = hall

        Label1.Text = "Movie Title: " & movieTitle
        Label2.Text = "Seats: " & String.Join(", ", selectedSeats)
        Label3.Text = "Total Seats Booked: " & numSeats.ToString()
        Label4.Text = "Booking Date: " & bookingDate.ToString("dd-MM-yyyy")
        Label5.Text = "Showtime: " & showDate.ToString("dd-MM-yyyy") & " at " & showTime & " (Hall " & hall & ")"
        Label6.Text = "Total Price: ₹" & totalPrice.ToString("F2")

        Label11.Visible = False
        TextBox2.Visible = False
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim isCard As Boolean = (ComboBox1.SelectedItem?.ToString() = "Card")
        Label11.Visible = isCard
        TextBox2.Visible = isCard
    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        totalPrice = If(RadioButton1.Checked, originalPrice * 0.9D, originalPrice)
        Label6.Text = "Total Price: ₹" & totalPrice.ToString("F2")
    End Sub

    ' Confirm button click event
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim custName As String = TextBox1.Text.Trim()
        Dim custPhone As String = TextBox3.Text.Trim()

        If String.IsNullOrWhiteSpace(custName) Then
            MessageBox.Show("Please enter the customer's name.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If String.IsNullOrWhiteSpace(custPhone) Then
            MessageBox.Show("Please enter the customer's phone number.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim paymentMethod As String = If(ComboBox1.SelectedItem IsNot Nothing, ComboBox1.SelectedItem.ToString(), "")
        Dim cardNumber As String = TextBox2.Text.Trim()
        Dim discountApplied As String = If(RadioButton1.Checked, "Yes", "No")

        If paymentMethod = "" Then
            MessageBox.Show("Please select a payment method.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If custPhone.Length <> 10 OrElse Not IsNumeric(custPhone) Then
            MessageBox.Show("Please enter a valid 10-digit phone number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If


        If paymentMethod = "Card" AndAlso (cardNumber.Length <> 4 OrElse Not IsNumeric(cardNumber)) Then
            MessageBox.Show("Please enter a valid 4-digit card number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim transaction As SqlTransaction = conn.BeginTransaction()

                Try
                    ' Get MovieID from Showtime
                    Dim movieID As Integer
                    Using cmd As New SqlCommand("SELECT MovieID FROM Showtime WHERE ShowtimeID = @ShowtimeID", conn, transaction)
                        cmd.Parameters.AddWithValue("@ShowtimeID", showtimeID)
                        Dim result = cmd.ExecuteScalar()
                        If result IsNot Nothing Then
                            movieID = Convert.ToInt32(result)
                        Else
                            Throw New Exception("MovieID not found for this Showtime.")
                        End If
                    End Using

                    ' Insert Booking with Status = 'Confirmed'
                    Using cmd As New SqlCommand("INSERT INTO Booking (ShowtimeID, MovieID, BookingDate, CustName, PhNo, NumberOfSeats, Status) " &
                            "OUTPUT INSERTED.BookingID " &
                            "VALUES (@ShowtimeID, @MovieID, @BookingDate, @CustName, @PhNo, @NumberOfSeats, 'Confirmed')", conn, transaction)
                        cmd.Parameters.AddWithValue("@ShowtimeID", showtimeID)
                        cmd.Parameters.AddWithValue("@MovieID", movieID)
                        cmd.Parameters.AddWithValue("@BookingDate", bookingDate)
                        cmd.Parameters.AddWithValue("@CustName", custName)
                        cmd.Parameters.AddWithValue("@PhNo", custPhone)
                        cmd.Parameters.AddWithValue("@NumberOfSeats", numSeats)
                        bookingID = CInt(cmd.ExecuteScalar())
                    End Using

                    ' Insert BookedSeats and update Seats status
                    For Each seatNum As String In selectedSeats
                        Dim seatID As Integer
                        Using cmd As New SqlCommand("SELECT SeatID FROM Seats WHERE SeatNumber = @SeatNumber AND ShowtimeID = @ShowtimeID", conn, transaction)
                            cmd.Parameters.AddWithValue("@SeatNumber", seatNum)
                            cmd.Parameters.AddWithValue("@ShowtimeID", showtimeID)
                            Dim result = cmd.ExecuteScalar()
                            If result IsNot Nothing Then
                                seatID = Convert.ToInt32(result)
                            Else
                                Throw New Exception("SeatID not found for SeatNumber: " & seatNum)
                            End If
                        End Using

                        Using cmd As New SqlCommand("INSERT INTO BookedSeats (BookingID, SeatID) VALUES (@BookingID, @SeatID)", conn, transaction)
                            cmd.Parameters.AddWithValue("@BookingID", bookingID)
                            cmd.Parameters.AddWithValue("@SeatID", seatID)
                            cmd.ExecuteNonQuery()
                        End Using

                        Using cmd As New SqlCommand("UPDATE Seats SET Status = 'Booked' WHERE SeatNumber = @SeatNumber AND ShowtimeID = @ShowtimeID", conn, transaction)
                            cmd.Parameters.AddWithValue("@SeatNumber", seatNum)
                            cmd.Parameters.AddWithValue("@ShowtimeID", showtimeID)
                            cmd.ExecuteNonQuery()
                        End Using
                    Next

                    ' Insert Payment record
                    Dim payID As Integer
                    Using cmd As New SqlCommand("INSERT INTO Payment (BookingID, TotalPrice, Discount, Status, PaymentMethod, CardDetails) OUTPUT INSERTED.PayID VALUES (@BookingID, @TotalPrice, @Discount, 'Paid', @PaymentMethod, @CardDetails)", conn, transaction)
                        cmd.Parameters.AddWithValue("@BookingID", bookingID)
                        cmd.Parameters.AddWithValue("@TotalPrice", totalPrice)
                        cmd.Parameters.AddWithValue("@Discount", discountApplied)
                        cmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod)
                        cmd.Parameters.AddWithValue("@CardDetails", If(paymentMethod = "Card", cardNumber, DBNull.Value))
                        payID = CInt(cmd.ExecuteScalar())
                    End Using

                    ' Prepare payment details for printing
                    With paymentDetails
                        .Clear()
                        .Add("BookingDate", bookingDate.ToString("dd-MM-yyyy"))
                        .Add("CustomerName", custName)
                        .Add("PhoneNumber", custPhone)
                        .Add("PayID", payID.ToString())
                        .Add("MovieTitle", movieTitle)
                        .Add("Showtime", $"{showDate:dd-MM-yyyy} {showTime} (Hall {hall})")
                        .Add("Seats", String.Join(", ", selectedSeats))
                        .Add("NumSeats", numSeats.ToString())
                        .Add("TotalPrice", totalPrice.ToString("F2"))
                        .Add("Discount", discountApplied)
                        .Add("PaymentMethod", paymentMethod)
                        .Add("Status", "Confirmed")
                    End With

                    transaction.Commit()
                    MessageBox.Show("✅ Payment Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    printDocument.Print()
                    Me.Close()

                Catch ex As Exception
                    transaction.Rollback()
                    MessageBox.Show("Transaction failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Payment_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.AddRange({"Cash", "Card", "UPI"})
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        AddHandler printDocument.PrintPage, AddressOf PrintDocument_PrintPage
    End Sub

    Private Sub PrintDocument_PrintPage(sender As Object, e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        Dim pageWidth As Integer = e.PageBounds.Width
        Dim margin As Integer = 50
        Dim boxWidth As Integer = pageWidth - 2 * margin
        Dim y As Integer = 50
        Dim padding As Integer = 20
        Dim textX As Integer = margin + 20
        Dim valueX As Integer = textX + 180
        Dim dottedPen As New Pen(Color.Black, 1) With {.DashStyle = Drawing2D.DashStyle.Dot}
        Dim borderPen As New Pen(Color.Black, 2)

        ' Draw outer border
        Dim boxHeight As Integer = 500 ' Adjust based on content if needed
        g.DrawRectangle(borderPen, margin, y, boxWidth, boxHeight)

        ' Title
        y += padding
        g.DrawString("MovieHub Theatre", headerFont, Brushes.Black, pageWidth \ 2, y, centerAlign)
        y += 40
        g.DrawString("Contact: 7795558463", printFont, Brushes.Black, pageWidth \ 2, y, centerAlign)
        y += 40

        ' Subheading
        g.DrawLine(Pens.Gray, margin + 10, y, pageWidth - margin - 10, y)
        y += 10
        g.DrawString("Ticket", subHeaderFont, Brushes.Black, pageWidth \ 2, y, centerAlign)
        y += 30
        g.DrawLine(Pens.Gray, margin + 10, y, pageWidth - margin - 10, y)
        y += 15

        ' Booking Date and Payment ID
        g.DrawString("Booking Date:", printFont, Brushes.Black, textX, y)
        g.DrawString(paymentDetails("BookingDate"), printFont, Brushes.Black, valueX, y)
        y += padding
        g.DrawString("Payment ID:", printFont, Brushes.Black, textX, y)
        g.DrawString(paymentDetails("PayID"), printFont, Brushes.Black, valueX, y)
        y += padding

        ' Dotted line
        y += 10
        g.DrawLine(dottedPen, margin + 10, y, pageWidth - margin - 10, y)
        y += padding

        ' Details
        g.DrawString("Customer Name:", printFont, Brushes.Black, textX, y)
        g.DrawString(paymentDetails("CustomerName"), printFont, Brushes.Black, valueX, y)
        y += padding

        g.DrawString("Movie Title:", printFont, Brushes.Black, textX, y)
        g.DrawString(paymentDetails("MovieTitle"), printFont, Brushes.Black, valueX, y)
        y += padding

        g.DrawString("Showtime:", printFont, Brushes.Black, textX, y)
        g.DrawString(paymentDetails("Showtime"), printFont, Brushes.Black, valueX, y)
        y += padding

        g.DrawString("Seat Numbers:", printFont, Brushes.Black, textX, y)
        g.DrawString(paymentDetails("Seats"), printFont, Brushes.Black, valueX, y)
        y += padding

        g.DrawString("Number of Seats:", printFont, Brushes.Black, textX, y)
        g.DrawString(paymentDetails("NumSeats"), printFont, Brushes.Black, valueX, y)
        y += padding

        ' Dotted line
        y += 10
        g.DrawLine(dottedPen, margin + 10, y, pageWidth - margin - 10, y)
        y += padding

        g.DrawString("Total Price:", printFont, Brushes.Black, textX, y)
        g.DrawString("₹" & paymentDetails("TotalPrice"), printFont, Brushes.Black, valueX, y)
        y += padding

        g.DrawString("Discount Applied:", printFont, Brushes.Black, textX, y)
        g.DrawString(paymentDetails("Discount"), printFont, Brushes.Black, valueX, y)
        y += padding

        g.DrawString("Payment Method:", printFont, Brushes.Black, textX, y)
        g.DrawString(paymentDetails("PaymentMethod"), printFont, Brushes.Black, valueX, y)
        y += padding

        g.DrawString("Booking Status:", printFont, Brushes.Black, textX, y)
        g.DrawString(paymentDetails("Status"), printFont, Brushes.Black, valueX, y)
        y += padding

        ' Dotted line
        y += 10
        g.DrawLine(dottedPen, margin + 10, y, pageWidth - margin - 10, y)
        y += padding

        ' Footer
        g.DrawString("Thank you for choosing MovieHub!", printFont, Brushes.Black, pageWidth \ 2, y, centerAlign)
    End Sub

End Class















