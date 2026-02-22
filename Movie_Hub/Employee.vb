Imports System.Data.SqlClient

Public Class Employee

    Dim connectionString As String = "Server=Leo-10\SQLEXPRESS;Database=MovieHubDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=60;"



    ' Load employees from the database
    Private Sub LoadEmployees()
        Dim query As String = "SELECT UserID, UserName, Phone, Role FROM Users WHERE Role = 'Employee'"

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                Dim adapter As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                DataGridView1.DataSource = dt
            End Using
        End Using
    End Sub

    ' Form Load Event
    Private Sub EmployeeList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadEmployees()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select an employee to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
        Dim userID As Integer = Convert.ToInt32(selectedRow.Cells("UserID").Value)

        Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to delete this employee?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If confirm <> DialogResult.Yes Then Exit Sub

        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Using cmd As New SqlCommand("DELETE FROM Users WHERE UserID = @UserID", conn)
                cmd.Parameters.AddWithValue("@UserID", userID)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        MessageBox.Show("Employee deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        LoadEmployees() ' Refresh grid after deletion

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class

