Imports System.Data.SqlClient


Public Class Booked

    Dim connectionString As String = "Server=Leo-10\SQLEXPRESS;Database=MovieHubDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=60;"

    ' Load bookings (optionally only today's)
    Private Sub LoadBookingSummary(Optional onlyToday As Boolean = False)
        Dim query As String = "
        SELECT 
            B.BookingID,
            M.Title AS MovieTitle,
            B.CustName,
            CONVERT(varchar, S.Show_Date, 103) + ' ' + S.Show_Time AS Showtime,
            B.NumberOfSeats,
            B.BookingDate,
            P.PayID,
            P.TotalPrice,
            B.Status
        FROM 
            Booking B
        JOIN Showtime S ON B.ShowtimeID = S.ShowtimeID
        JOIN Movie M ON S.MovieID = M.MovieID
        JOIN Payment P ON B.BookingID = P.BookingID
    "

        If onlyToday Then
            query &= " WHERE CONVERT(date, B.BookingDate) = CONVERT(date, GETDATE())"
        End If

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                Dim adapter As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                DataGridView1.DataSource = dt
            End Using
        End Using
    End Sub


    ' ✅ Release expired confirmed bookings based on Show_Date
    Private Sub ReleaseExpiredSeats()
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Dim transaction = conn.BeginTransaction()

            Try
                ' Step 1: Get expired confirmed bookings based on Show_Date
                Dim expiredBookings As New List(Of Integer)
                Dim query As String =
                    "SELECT B.BookingID " &
                    "FROM Booking B " &
                    "JOIN Showtime S ON B.ShowtimeID = S.ShowtimeID " &
                    "WHERE S.Show_Date < CONVERT(date, GETDATE()) AND B.Status = 'Confirmed'"

                Using cmd As New SqlCommand(query, conn, transaction)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            expiredBookings.Add(reader.GetInt32(0))
                        End While
                    End Using
                End Using

                ' Step 2: Release seats and update status
                For Each bookingID In expiredBookings
                    Dim seatIDs As New List(Of Integer)

                    Using cmd = New SqlCommand("SELECT SeatID FROM BookedSeats WHERE BookingID = @BookingID", conn, transaction)
                        cmd.Parameters.AddWithValue("@BookingID", bookingID)
                        Using reader = cmd.ExecuteReader()
                            While reader.Read()
                                seatIDs.Add(reader.GetInt32(0))
                            End While
                        End Using
                    End Using

                    For Each seatID In seatIDs
                        Using cmd = New SqlCommand("UPDATE Seats SET Status = 'Available' WHERE SeatID = @SeatID", conn, transaction)
                            cmd.Parameters.AddWithValue("@SeatID", seatID)
                            cmd.ExecuteNonQuery()
                        End Using
                    Next

                    Using cmd = New SqlCommand("DELETE FROM BookedSeats WHERE BookingID = @BookingID", conn, transaction)
                        cmd.Parameters.AddWithValue("@BookingID", bookingID)
                        cmd.ExecuteNonQuery()
                    End Using

                    Using cmd = New SqlCommand("UPDATE Booking SET Status = 'Expired' WHERE BookingID = @BookingID", conn, transaction)
                        cmd.Parameters.AddWithValue("@BookingID", bookingID)
                        cmd.ExecuteNonQuery()
                    End Using
                Next

                transaction.Commit()

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("Error while releasing expired seats: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub Booked_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RadioButton1.Checked = True ' Load all by default
        ReleaseExpiredSeats()       ' ✅ Auto-release expired bookings on load
        LoadBookingSummary(False)
    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked Then
            LoadBookingSummary(False)
        End If
    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        If RadioButton2.Checked Then
            LoadBookingSummary(True)
        End If
    End Sub

    ' Cancel Booking
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a booking to cancel.")
            Return
        End If

        Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
        Dim bookingID As Integer = Convert.ToInt32(selectedRow.Cells("BookingID").Value)

        Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to cancel this booking?", "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If confirm <> DialogResult.Yes Then Exit Sub

        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Dim transaction = conn.BeginTransaction()

            Try
                ' 1. Update Booking Status
                Using cmd1 As New SqlCommand("UPDATE Booking SET Status = 'Cancelled' WHERE BookingID = @BookingID", conn, transaction)
                    cmd1.Parameters.AddWithValue("@BookingID", bookingID)
                    cmd1.ExecuteNonQuery()
                End Using

                ' 2. Update Payment Status to 'Refund'
                Using cmd2 As New SqlCommand("UPDATE Payment SET Status = 'Refund' WHERE BookingID = @BookingID", conn, transaction)
                    cmd2.Parameters.AddWithValue("@BookingID", bookingID)
                    cmd2.ExecuteNonQuery()
                End Using

                ' 3. Get SeatIDs from BookedSeats
                Dim seatIDs As New List(Of Integer)
                Using cmd3 As New SqlCommand("SELECT SeatID FROM BookedSeats WHERE BookingID = @BookingID", conn, transaction)
                    cmd3.Parameters.AddWithValue("@BookingID", bookingID)
                    Using reader = cmd3.ExecuteReader()
                        While reader.Read()
                            seatIDs.Add(reader.GetInt32(0))
                        End While
                    End Using
                End Using

                ' 4. Update Seats to Available
                For Each seatID In seatIDs
                    Using cmd4 As New SqlCommand("UPDATE Seats SET Status = 'Available' WHERE SeatID = @SeatID", conn, transaction)
                        cmd4.Parameters.AddWithValue("@SeatID", seatID)
                        cmd4.ExecuteNonQuery()
                    End Using
                Next

                ' 5. Delete from BookedSeats
                Using cmd5 As New SqlCommand("DELETE FROM BookedSeats WHERE BookingID = @BookingID", conn, transaction)
                    cmd5.Parameters.AddWithValue("@BookingID", bookingID)
                    cmd5.ExecuteNonQuery()
                End Using

                transaction.Commit()
                MessageBox.Show("Booking cancelled and payment marked as refunded.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Refresh view
                If RadioButton2.Checked Then
                    LoadBookingSummary(True)
                Else
                    LoadBookingSummary(False)
                End If

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("Error while cancelling booking: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    ' 🔁 Refresh button (Button2)
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ReleaseExpiredSeats()
        If RadioButton2.Checked Then
            LoadBookingSummary(True)
        Else
            LoadBookingSummary(False)
        End If
    End Sub

    'close button
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub
End Class



