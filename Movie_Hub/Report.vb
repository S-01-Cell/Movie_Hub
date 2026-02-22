Imports System.Data.SqlClient
Imports System.Drawing.Printing

Public Class Report
    Dim connectionString As String = "Server=Leo-10\SQLEXPRESS;Database=MovieHubDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=60;"

    Private printDocument As New PrintDocument()
    Private printFont As New Font("Arial", 10)
    Private headerFont As New Font("Arial", 14, FontStyle.Bold)
    Private centerAlign As New StringFormat With {.Alignment = StringAlignment.Center}
    Private leftAlign As New StringFormat With {.Alignment = StringAlignment.Near}
    Private rightAlign As New StringFormat With {.Alignment = StringAlignment.Far}


    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadReportData()
    End Sub

    Private Sub LoadReportData()
        ' Main report query to get movie title, total seats sold, confirmed count, cancelled count, and total price
        Dim query As String = "
            SELECT 
                M.Title AS MovieTitle,
                SUM(CASE WHEN B.Status = 'Confirmed' OR B.Status = 'Expired' THEN B.NumberOfSeats ELSE 0 END) AS TotalSeatsSold,
                COUNT(CASE WHEN B.Status = 'Confirmed' OR B.Status = 'Expired' THEN 1 END) AS ConfirmedCount,
                COUNT(CASE WHEN B.Status = 'Cancelled' THEN 1 END) AS CancelledCount,
                SUM(CASE WHEN B.Status = 'Confirmed' OR B.Status = 'Expired' THEN P.TotalPrice ELSE 0 END) AS TotalPrice
            FROM 
                Booking B
            JOIN Showtime S ON B.ShowtimeID = S.ShowtimeID
            JOIN Movie M ON S.MovieID = M.MovieID
            LEFT JOIN Payment P ON B.BookingID = P.BookingID
            GROUP BY 
                M.Title
            ORDER BY 
                M.Title
        "

        ' Query to calculate total profit from confirmed or expired bookings
        Dim profitQuery As String = "
            SELECT SUM(P.TotalPrice) 
            FROM Booking B
            JOIN Payment P ON B.BookingID = P.BookingID
            WHERE B.Status = 'Confirmed' OR B.Status = 'Expired'
        "

        ' Query to get the movie title with the highest number of seats sold
        Dim mostSoldMovieQuery As String = "
            SELECT TOP 1 M.Title AS MovieTitle
            FROM Booking B
            JOIN Showtime S ON B.ShowtimeID = S.ShowtimeID
            JOIN Movie M ON S.MovieID = M.MovieID
            WHERE B.Status = 'Confirmed' OR B.Status = 'Expired'
            GROUP BY M.Title
            ORDER BY SUM(B.NumberOfSeats) DESC
        "

        Using conn As New SqlConnection(connectionString)
            conn.Open()

            ' Load the main report table into DataGridView1
            Using cmd As New SqlCommand(query, conn)
                Dim adapter As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                DataGridView1.DataSource = dt
            End Using

            ' Load total profit into Label1
            Using profitCmd As New SqlCommand(profitQuery, conn)
                Dim totalProfit = profitCmd.ExecuteScalar()
                Label1.Text = "Total Profit: ₹" & If(IsDBNull(totalProfit), 0, totalProfit)
            End Using

            ' Load the title of the most sold movie into Label3
            Using mostSoldMovieCmd As New SqlCommand(mostSoldMovieQuery, conn)
                Dim mostSoldMovie = mostSoldMovieCmd.ExecuteScalar()
                Label3.Text = "Most Sold Movie: " & If(mostSoldMovie IsNot Nothing, mostSoldMovie.ToString(), "N/A")
            End Using
        End Using
    End Sub

    ' Close button
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            printDocument.Print()
        Catch ex As Exception
            MessageBox.Show("Print failed: " & ex.Message)
        End Try
    End Sub

    Private Sub Report_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadReportData()
        AddHandler printDocument.PrintPage, AddressOf PrintDocument_PrintPage
    End Sub

    Private Sub PrintDocument_PrintPage(sender As Object, e As Printing.PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        Dim pageWidth As Integer = e.PageBounds.Width
        Dim margin As Integer = 50
        Dim y As Integer = 50
        Dim lineHeight As Integer = 20
        Dim font As New Font("Arial", 12)
        Dim headerFont As New Font("Arial", 16, FontStyle.Bold)
        Dim centerAlign As New StringFormat() With {.Alignment = StringAlignment.Center}

        ' Draw title
        g.DrawString("MovieHub Theatre Report", headerFont, Brushes.Black, pageWidth \ 2, y, centerAlign)
        y += 30

        ' Draw current date
        Dim currentDate As String = "Date: " & DateTime.Now.ToString("dd-MM-yyyy")
        g.DrawString(currentDate, font, Brushes.Black, pageWidth \ 2, y, centerAlign)
        y += 30

        ' Calculate column widths dynamically
        Dim colWidths() As Integer = New Integer(DataGridView1.Columns.Count - 1) {}
        Dim colCount As Integer = DataGridView1.Columns.Count

        ' First column wider (MovieTitle), others balanced
        colWidths(0) = 250
        Dim remainingWidth As Integer = pageWidth - margin * 2 - colWidths(0)
        Dim otherColWidth As Integer = remainingWidth \ (colCount - 1)

        For i As Integer = 1 To colCount - 1
            colWidths(i) = otherColWidth
        Next

        ' Print headers
        Dim x As Integer = margin
        For i As Integer = 0 To colCount - 1
            g.DrawString(DataGridView1.Columns(i).HeaderText, font, Brushes.Black, x, y)
            x += colWidths(i)
        Next
        y += lineHeight

        ' Print rows
        For Each row As DataGridViewRow In DataGridView1.Rows
            x = margin
            For i As Integer = 0 To colCount - 1
                Dim cellValue = If(row.Cells(i).Value IsNot Nothing, row.Cells(i).Value.ToString(), "")
                g.DrawString(cellValue, font, Brushes.Black, x, y)
                x += colWidths(i)
            Next
            y += lineHeight
        Next

        ' Print summary
        y += 30
        g.DrawString(Label1.Text, font, Brushes.Black, margin, y)
        y += lineHeight
        g.DrawString(Label3.Text, font, Brushes.Black, margin, y)
    End Sub




End Class

