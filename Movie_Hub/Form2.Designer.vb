<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form2))
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        TextBox1 = New TextBox()
        TextBox3 = New TextBox()
        Button1 = New Button()
        ComboBox1 = New ComboBox()
        Button2 = New Button()
        Label5 = New Label()
        Button3 = New Button()
        Label6 = New Label()
        TextBox2 = New TextBox()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.FromArgb(CByte(25), CByte(25), CByte(25))
        Label1.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(198, 225)
        Label1.Name = "Label1"
        Label1.Size = New Size(107, 28)
        Label1.TabIndex = 0
        Label1.Text = "UserName"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.FromArgb(CByte(25), CByte(25), CByte(25))
        Label2.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(198, 288)
        Label2.Name = "Label2"
        Label2.Size = New Size(51, 28)
        Label2.TabIndex = 1
        Label2.Text = "Role"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.FromArgb(CByte(25), CByte(25), CByte(25))
        Label3.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(198, 351)
        Label3.Name = "Label3"
        Label3.Size = New Size(97, 28)
        Label3.TabIndex = 2
        Label3.Text = "Password"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.FromArgb(CByte(25), CByte(25), CByte(25))
        Label4.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(198, 426)
        Label4.Name = "Label4"
        Label4.Size = New Size(103, 28)
        Label4.TabIndex = 3
        Label4.Text = "PhoneNo."
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(354, 229)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(218, 27)
        TextBox1.TabIndex = 4
        ' 
        ' TextBox3
        ' 
        TextBox3.Location = New Point(354, 356)
        TextBox3.Name = "TextBox3"
        TextBox3.PasswordChar = "#"c
        TextBox3.Size = New Size(218, 27)
        TextBox3.TabIndex = 6
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.FromArgb(CByte(17), CByte(17), CByte(19))
        Button1.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        Button1.ForeColor = Color.White
        Button1.Location = New Point(127, 625)
        Button1.Name = "Button1"
        Button1.Size = New Size(108, 46)
        Button1.TabIndex = 8
        Button1.Text = "Login"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' ComboBox1
        ' 
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(354, 292)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(218, 28)
        ComboBox1.TabIndex = 9
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.FromArgb(CByte(17), CByte(17), CByte(19))
        Button2.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        Button2.ForeColor = Color.White
        Button2.Location = New Point(558, 625)
        Button2.Name = "Button2"
        Button2.Size = New Size(108, 46)
        Button2.TabIndex = 10
        Button2.Text = "Reset"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Rockwell", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = SystemColors.ButtonHighlight
        Label5.Location = New Point(291, 82)
        Label5.Name = "Label5"
        Label5.Size = New Size(226, 33)
        Label5.TabIndex = 11
        Label5.Text = "Login/Register"
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.FromArgb(CByte(17), CByte(17), CByte(19))
        Button3.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        Button3.ForeColor = Color.White
        Button3.Location = New Point(343, 625)
        Button3.Name = "Button3"
        Button3.Size = New Size(108, 46)
        Button3.TabIndex = 12
        Button3.Text = "Register"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.FromArgb(CByte(24), CByte(24), CByte(24))
        Label6.Font = New Font("Berlin Sans FB", 10.8F, FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.White
        Label6.Location = New Point(354, 386)
        Label6.Name = "Label6"
        Label6.Size = New Size(139, 20)
        Label6.TabIndex = 13
        Label6.Text = "Forgot Password?"
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(354, 431)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(218, 27)
        TextBox2.TabIndex = 14
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(800, 773)
        Controls.Add(TextBox2)
        Controls.Add(Label6)
        Controls.Add(Button3)
        Controls.Add(Label5)
        Controls.Add(Button2)
        Controls.Add(ComboBox1)
        Controls.Add(Button1)
        Controls.Add(TextBox3)
        Controls.Add(TextBox1)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        DoubleBuffered = True
        Name = "Form2"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Login/Register"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Button2 As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents Button3 As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents TextBox2 As TextBox
End Class
