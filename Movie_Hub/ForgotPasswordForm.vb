Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class ForgotPasswordForm
    Private ReadOnly currentUserName As String
    Private ReadOnly currentPhone As String

    Dim connectionString As String = "Server=Leo-10\SQLEXPRESS;Database=MovieHubDB;Trusted_Connection=True;Connect Timeout=60;"

    ' Constructor accepting user credentials from Form2
    Public Sub New(userName As String, phone As String)
        InitializeComponent()
        currentUserName = userName
        currentPhone = phone
    End Sub

    ' Reset Password Button
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim enteredUserName As String = TextBox1.Text.Trim()
        Dim enteredPhone As String = TextBox4.Text.Trim()
        Dim newPassword As String = TextBox2.Text.Trim()
        Dim confirmPassword As String = TextBox3.Text.Trim()

        If enteredUserName = "" Or enteredPhone = "" Or newPassword = "" Or confirmPassword = "" Then
            MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If newPassword <> confirmPassword Then
            MessageBox.Show("Passwords do not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Ensure only the user who is logged in can reset their password
        If enteredUserName <> currentUserName Or enteredPhone <> currentPhone Then
            MessageBox.Show("You can only reset your own password!", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Using con As New SqlConnection(connectionString)
            con.Open()
            Dim hashedPassword As String = HashPassword(newPassword)
            Dim updateQuery As String = "UPDATE Users SET Password=@Password WHERE UserName=@UserName"
            Using updateCmd As New SqlCommand(updateQuery, con)
                updateCmd.Parameters.AddWithValue("@UserName", enteredUserName)
                updateCmd.Parameters.AddWithValue("@Password", hashedPassword)

                Dim rowsAffected As Integer = updateCmd.ExecuteNonQuery()
                If rowsAffected > 0 Then
                    MessageBox.Show("Password reset successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Me.Close()
                Else
                    MessageBox.Show("Password reset failed. Try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using
        End Using
    End Sub

    Private Function HashPassword(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = sha256.ComputeHash(Encoding.UTF8.GetBytes(password))
            Return BitConverter.ToString(bytes).Replace("-", "").ToLower()
        End Using
    End Function

    ' Toggle visibility of password
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        TextBox2.PasswordChar = If(TextBox2.PasswordChar = "#"c, ControlChars.NullChar, "#"c)
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        TextBox3.PasswordChar = If(TextBox3.PasswordChar = "#"c, ControlChars.NullChar, "#"c)
    End Sub
End Class
