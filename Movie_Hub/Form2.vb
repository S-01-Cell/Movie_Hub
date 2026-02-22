Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class Form2
    Dim connectionString As String = "Server=Leo-10\SQLEXPRESS;Database=MovieHubDB;Trusted_Connection=True;Connect Timeout=60;"

    Private Sub EnsureUsersTableExists()
        Using con As New SqlConnection(connectionString)
            con.Open()
            Dim createTableQuery As String = "
                IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Users')
                BEGIN
                    CREATE TABLE Users (
                        UserID INT IDENTITY(1,1) PRIMARY KEY, 
                        UserName VARCHAR(20) NOT NULL UNIQUE, 
                        Role VARCHAR(10) NOT NULL, 
                        Password VARCHAR(64) NOT NULL, 
                        Phone VARCHAR(15) NOT NULL
                    )
                END"
            Using cmd As New SqlCommand(createTableQuery, con)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        EnsureUsersTableExists()
        ComboBox1.Items.Add("Admin")
        ComboBox1.Items.Add("Employee")
        ResetForm()
        AddHandler TextBox2.KeyPress, AddressOf TextBox2_KeyPress
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim userName As String = TextBox1.Text.Trim()
        Dim role As String = If(ComboBox1.SelectedItem IsNot Nothing, ComboBox1.SelectedItem.ToString(), "")
        Dim password As String = TextBox3.Text.Trim()
        Dim phone As String = TextBox2.Text.Trim()

        If userName = "" Or password = "" Or phone = "" Or role = "" Then
            MessageBox.Show("Please enter all details!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Using con As New SqlConnection(connectionString)
            con.Open()
            Dim query As String = "SELECT Password, Phone, Role FROM Users WHERE UserName=@UserName"
            Using cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@UserName", userName)
                Dim reader As SqlDataReader = cmd.ExecuteReader()

                If reader.Read() Then
                    Dim storedPassword As String = reader("Password").ToString()
                    Dim storedPhone As String = reader("Phone").ToString()
                    Dim userRole As String = reader("Role").ToString()
                    reader.Close()

                    If VerifyPassword(password, storedPassword) AndAlso storedPhone = phone Then
                        MessageBox.Show("Login Successful! Role: " & userRole, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        If userRole = "Admin" Then
                            Me.Hide()
                            Form4.Show()
                        ElseIf userRole = "Employee" Then
                            Me.Hide()
                            Form3.Show()
                        Else
                            MessageBox.Show("Invalid role selected!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    Else
                        MessageBox.Show("Invalid password or phone number!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                Else
                    MessageBox.Show("Username not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using
        End Using
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim userName As String = TextBox1.Text.Trim()
        Dim role As String = If(ComboBox1.SelectedItem IsNot Nothing, ComboBox1.SelectedItem.ToString(), "")
        Dim phone As String = TextBox2.Text.Trim()
        Dim password As String = TextBox3.Text.Trim()

        If userName = "" Or password = "" Or phone = "" Or role = "" Then
            MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not System.Text.RegularExpressions.Regex.IsMatch(phone, "^\d+$") Then
            MessageBox.Show("Phone number must contain digits only.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' <-- Added check here for exact 10 digits -->
        If phone.Length <> 10 Then
            MessageBox.Show("Phone number must be exactly 10 digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        ' <-- End of added check -->

        ' 🔒 Admin Authorization With Password Masked Form
        If role = "Admin" Or role = "Employee" Then
            Dim passkeyForm As New AdminPassKey()
            If passkeyForm.ShowDialog() <> DialogResult.OK Then
                MessageBox.Show("Registration cancelled. Admin passkey is required.", "Authorization Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
            Dim adminPasskey As String = passkeyForm.TextBox1.Text

            Dim adminValid As Boolean = False
            Using con2 As New SqlConnection(connectionString)
                con2.Open()
                Dim authQuery As String = "SELECT Password FROM Users WHERE Role='Admin'"
                Using cmd2 As New SqlCommand(authQuery, con2)
                    Dim reader As SqlDataReader = cmd2.ExecuteReader()
                    While reader.Read()
                        If VerifyPassword(adminPasskey, reader("Password").ToString()) Then
                            adminValid = True
                            Exit While
                        End If
                    End While
                End Using
            End Using

            If Not adminValid Then
                MessageBox.Show("Invalid Admin passkey. Registration not authorized.", "Authorization Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
        End If

        Dim hashedPassword As String = HashPassword(password)

        Using con As New SqlConnection(connectionString)
            con.Open()
            Dim checkQuery As String = "SELECT COUNT(*) FROM Users WHERE UserName=@UserName"
            Using checkCmd As New SqlCommand(checkQuery, con)
                checkCmd.Parameters.AddWithValue("@UserName", userName)
                Dim userCount As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

                If userCount > 0 Then
                    MessageBox.Show("Username already exists! Please choose a different one.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End Using

            Dim insertQuery As String = "INSERT INTO Users (UserName, Role, Password, Phone) VALUES (@UserName, @Role, @Password, @Phone)"
            Using cmd As New SqlCommand(insertQuery, con)
                cmd.Parameters.AddWithValue("@UserName", userName)
                cmd.Parameters.AddWithValue("@Role", role)
                cmd.Parameters.AddWithValue("@Password", hashedPassword)
                cmd.Parameters.AddWithValue("@Phone", phone)

                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                If rowsAffected > 0 Then
                    MessageBox.Show("Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ClearFields()
                Else
                    MessageBox.Show("Registration failed. Try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

    Private Function VerifyPassword(inputPassword As String, storedHashedPassword As String) As Boolean
        Dim hashedInput As String = HashPassword(inputPassword)
        Return hashedInput = storedHashedPassword
    End Function

    Private Sub ClearFields()
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        ComboBox1.SelectedIndex = -1
    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click
        Dim userName As String = TextBox1.Text.Trim()
        Dim phone As String = TextBox2.Text.Trim()

        If userName = "" Or phone = "" Then
            MessageBox.Show("Please enter your username and phone number before resetting your password.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim forgotPasswordForm As New ForgotPasswordForm(userName, phone)
        forgotPasswordForm.ShowDialog()
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ResetForm()
    End Sub

    Private Sub ResetForm()
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        ComboBox1.SelectedIndex = -1
    End Sub

    Private Sub TextBox2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox2.KeyPress
        ' Allow only digits and control characters like backspace
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
            Return
        End If

        ' Limit to 10 digits
        If Char.IsDigit(e.KeyChar) AndAlso TextBox2.TextLength >= 10 Then
            e.Handled = True
        End If
    End Sub
End Class
