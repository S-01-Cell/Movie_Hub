<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Payment_Form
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
        Button1 = New Button()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        RadioButton1 = New RadioButton()
        RadioButton2 = New RadioButton()
        ComboBox1 = New ComboBox()
        TextBox3 = New TextBox()
        Label11 = New Label()
        TextBox2 = New TextBox()
        Label12 = New Label()
        TextBox1 = New TextBox()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.Wheat
        Button1.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Button1.Location = New Point(784, 655)
        Button1.Name = "Button1"
        Button1.Size = New Size(111, 63)
        Button1.TabIndex = 1
        Button1.Text = "Confirm Payment"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(21, 261)
        Label1.Name = "Label1"
        Label1.Size = New Size(49, 25)
        Label1.TabIndex = 20
        Label1.Text = "Title"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(21, 319)
        Label2.Name = "Label2"
        Label2.Size = New Size(56, 25)
        Label2.TabIndex = 21
        Label2.Text = "Seats"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(21, 377)
        Label3.Name = "Label3"
        Label3.Size = New Size(165, 25)
        Label3.TabIndex = 22
        Label3.Text = "Tital Seats Booked"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(21, 435)
        Label4.Name = "Label4"
        Label4.Size = New Size(125, 25)
        Label4.TabIndex = 23
        Label4.Text = "Booking Date"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Label5.ForeColor = SystemColors.ButtonHighlight
        Label5.Location = New Point(21, 493)
        Label5.Name = "Label5"
        Label5.Size = New Size(219, 25)
        Label5.TabIndex = 24
        Label5.Text = "Showtime (date and hall)"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = SystemColors.ButtonHighlight
        Label6.Location = New Point(340, 578)
        Label6.Name = "Label6"
        Label6.Size = New Size(126, 31)
        Label6.TabIndex = 25
        Label6.Text = "Total Price"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Label7.ForeColor = SystemColors.ButtonHighlight
        Label7.Location = New Point(563, 262)
        Label7.Name = "Label7"
        Label7.Size = New Size(147, 25)
        Label7.TabIndex = 26
        Label7.Text = "Customer Name"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.Transparent
        Label8.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Label8.ForeColor = SystemColors.ButtonHighlight
        Label8.Location = New Point(571, 317)
        Label8.Name = "Label8"
        Label8.Size = New Size(139, 25)
        Label8.TabIndex = 27
        Label8.Text = "Phone Number"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.Transparent
        Label9.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Label9.ForeColor = SystemColors.ButtonHighlight
        Label9.Location = New Point(547, 372)
        Label9.Name = "Label9"
        Label9.Size = New Size(163, 25)
        Label9.TabIndex = 28
        Label9.Text = "Mode Of Payment"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.Transparent
        Label10.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Label10.ForeColor = SystemColors.ButtonHighlight
        Label10.Location = New Point(541, 481)
        Label10.Name = "Label10"
        Label10.Size = New Size(169, 25)
        Label10.TabIndex = 29
        Label10.Text = "Early Bird Discount"
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.BackColor = Color.Transparent
        RadioButton1.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        RadioButton1.ForeColor = SystemColors.ButtonFace
        RadioButton1.Location = New Point(737, 480)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(55, 27)
        RadioButton1.TabIndex = 30
        RadioButton1.TabStop = True
        RadioButton1.Text = "Yes"
        RadioButton1.UseVisualStyleBackColor = False
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.BackColor = Color.Transparent
        RadioButton2.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        RadioButton2.ForeColor = SystemColors.ButtonFace
        RadioButton2.Location = New Point(811, 480)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(54, 27)
        RadioButton2.TabIndex = 31
        RadioButton2.TabStop = True
        RadioButton2.Text = "No"
        RadioButton2.UseVisualStyleBackColor = False
        ' 
        ' ComboBox1
        ' 
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(737, 370)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(177, 28)
        ComboBox1.TabIndex = 34
        ' 
        ' TextBox3
        ' 
        TextBox3.Location = New Point(737, 316)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(177, 27)
        TextBox3.TabIndex = 35
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.BackColor = Color.Transparent
        Label11.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold)
        Label11.ForeColor = SystemColors.ButtonHighlight
        Label11.Location = New Point(586, 427)
        Label11.Name = "Label11"
        Label11.Size = New Size(124, 25)
        Label11.TabIndex = 36
        Label11.Text = "Card Number"
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(737, 431)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(124, 27)
        TextBox2.TabIndex = 37
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.BackColor = Color.Transparent
        Label12.Font = New Font("Rockwell", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label12.ForeColor = SystemColors.ButtonHighlight
        Label12.Location = New Point(416, 117)
        Label12.Name = "Label12"
        Label12.Size = New Size(157, 38)
        Label12.TabIndex = 38
        Label12.Text = "Payment "
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(737, 262)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(177, 27)
        TextBox1.TabIndex = 39
        ' 
        ' Payment_Form
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.Gemini_Generated_Image_mq36yzmq36yzmq36
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(973, 761)
        Controls.Add(TextBox1)
        Controls.Add(Label12)
        Controls.Add(TextBox2)
        Controls.Add(Label11)
        Controls.Add(TextBox3)
        Controls.Add(ComboBox1)
        Controls.Add(RadioButton2)
        Controls.Add(RadioButton1)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(Button1)
        DoubleBuffered = True
        Name = "Payment_Form"
        Text = "Payment"
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Button1 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents TextBox1 As TextBox
End Class
