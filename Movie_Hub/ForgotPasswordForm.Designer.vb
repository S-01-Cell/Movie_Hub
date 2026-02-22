<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ForgotPasswordForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ForgotPasswordForm))
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        TextBox1 = New TextBox()
        TextBox2 = New TextBox()
        TextBox3 = New TextBox()
        Button1 = New Button()
        Label5 = New Label()
        TextBox4 = New TextBox()
        Button2 = New Button()
        Button3 = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Black
        Label1.Font = New Font("Segoe UI", 10.8F, FontStyle.Bold)
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(92, 431)
        Label1.Name = "Label1"
        Label1.Size = New Size(100, 25)
        Label1.TabIndex = 0
        Label1.Text = "UserName"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Black
        Label2.Font = New Font("Segoe UI", 10.8F, FontStyle.Bold)
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(57, 532)
        Label2.Name = "Label2"
        Label2.Size = New Size(135, 25)
        Label2.TabIndex = 1
        Label2.Text = "New Password"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Black
        Label3.Font = New Font("Segoe UI", 10.8F, FontStyle.Bold)
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(27, 587)
        Label3.Name = "Label3"
        Label3.Size = New Size(165, 25)
        Label3.TabIndex = 2
        Label3.Text = "Confirm Password"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(232, 429)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(207, 27)
        TextBox1.TabIndex = 3
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(232, 526)
        TextBox2.Name = "TextBox2"
        TextBox2.PasswordChar = "#"c
        TextBox2.Size = New Size(207, 27)
        TextBox2.TabIndex = 4
        ' 
        ' TextBox3
        ' 
        TextBox3.Location = New Point(232, 581)
        TextBox3.Name = "TextBox3"
        TextBox3.PasswordChar = "#"c
        TextBox3.Size = New Size(207, 27)
        TextBox3.TabIndex = 5
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.Goldenrod
        Button1.ForeColor = SystemColors.ButtonHighlight
        Button1.Location = New Point(281, 631)
        Button1.Name = "Button1"
        Button1.Size = New Size(94, 29)
        Button1.TabIndex = 6
        Button1.Text = "Reset"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Black
        Label5.Font = New Font("Segoe UI", 10.8F, FontStyle.Bold)
        Label5.ForeColor = SystemColors.ButtonHighlight
        Label5.Location = New Point(101, 483)
        Label5.Name = "Label5"
        Label5.Size = New Size(91, 25)
        Label5.TabIndex = 8
        Label5.Text = "PhoneNo"
        ' 
        ' TextBox4
        ' 
        TextBox4.Location = New Point(232, 477)
        TextBox4.Name = "TextBox4"
        TextBox4.Size = New Size(207, 27)
        TextBox4.TabIndex = 9
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.Goldenrod
        Button2.ForeColor = SystemColors.ButtonHighlight
        Button2.Location = New Point(462, 529)
        Button2.Name = "Button2"
        Button2.Size = New Size(122, 40)
        Button2.TabIndex = 10
        Button2.Text = "Show Password"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.Goldenrod
        Button3.ForeColor = SystemColors.ButtonHighlight
        Button3.Location = New Point(462, 584)
        Button3.Name = "Button3"
        Button3.Size = New Size(122, 40)
        Button3.TabIndex = 11
        Button3.Text = "Show Password"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' ForgotPasswordForm
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(641, 672)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(TextBox4)
        Controls.Add(Label5)
        Controls.Add(Button1)
        Controls.Add(TextBox3)
        Controls.Add(TextBox2)
        Controls.Add(TextBox1)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "ForgotPasswordForm"
        Text = "Forgot Password"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
End Class
