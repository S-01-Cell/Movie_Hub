<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ManagingMovies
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ManagingMovies))
        Button1 = New Button()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        PictureBox1 = New PictureBox()
        Button3 = New Button()
        TextBox2 = New TextBox()
        TextBox3 = New TextBox()
        TextBox4 = New TextBox()
        Label5 = New Label()
        Button4 = New Button()
        TextBox1 = New TextBox()
        GroupBox1 = New GroupBox()
        Label11 = New Label()
        GroupBox2 = New GroupBox()
        Label10 = New Label()
        Label9 = New Label()
        Button6 = New Button()
        Button5 = New Button()
        ComboBox1 = New ComboBox()
        TextBox6 = New TextBox()
        TextBox5 = New TextBox()
        Label8 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Button7 = New Button()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.Wheat
        Button1.FlatStyle = FlatStyle.Popup
        Button1.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.ForeColor = SystemColors.ActiveCaptionText
        Button1.Location = New Point(296, 362)
        Button1.Name = "Button1"
        Button1.Size = New Size(132, 51)
        Button1.TabIndex = 0
        Button1.Text = "Next"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(41, 52)
        Label1.Name = "Label1"
        Label1.Size = New Size(42, 23)
        Label1.TabIndex = 2
        Label1.Text = "Title"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(27, 102)
        Label2.Name = "Label2"
        Label2.Size = New Size(56, 23)
        Label2.TabIndex = 3
        Label2.Text = "Genre"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(19, 152)
        Label3.Name = "Label3"
        Label3.Size = New Size(77, 23)
        Label3.TabIndex = 4
        Label3.Text = "Duration"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(6, 205)
        Label4.Name = "Label4"
        Label4.Size = New Size(90, 23)
        Label4.TabIndex = 5
        Label4.Text = "Desciption"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = SystemColors.ButtonHighlight
        PictureBox1.BorderStyle = BorderStyle.Fixed3D
        PictureBox1.Location = New Point(419, 141)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(245, 262)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 6
        PictureBox1.TabStop = False
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.Wheat
        Button3.FlatStyle = FlatStyle.Popup
        Button3.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button3.ForeColor = SystemColors.ActiveCaptionText
        Button3.Location = New Point(463, 316)
        Button3.Name = "Button3"
        Button3.Size = New Size(101, 37)
        Button3.TabIndex = 7
        Button3.Text = "Browse"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(146, 191)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(247, 27)
        TextBox2.TabIndex = 9
        ' 
        ' TextBox3
        ' 
        TextBox3.Location = New Point(146, 241)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(247, 27)
        TextBox3.TabIndex = 10
        ' 
        ' TextBox4
        ' 
        TextBox4.Location = New Point(146, 297)
        TextBox4.Multiline = True
        TextBox4.Name = "TextBox4"
        TextBox4.Size = New Size(247, 126)
        TextBox4.TabIndex = 11
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Rockwell", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = SystemColors.ButtonHighlight
        Label5.Location = New Point(443, 32)
        Label5.Name = "Label5"
        Label5.Size = New Size(505, 33)
        Label5.TabIndex = 12
        Label5.Text = "Movie and ShowTime Management"
        ' 
        ' Button4
        ' 
        Button4.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Button4.Location = New Point(52, 578)
        Button4.Name = "Button4"
        Button4.Size = New Size(94, 29)
        Button4.TabIndex = 13
        Button4.Text = "Close"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(146, 141)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(247, 27)
        TextBox1.TabIndex = 8
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.Transparent
        GroupBox1.BackgroundImageLayout = ImageLayout.None
        GroupBox1.Controls.Add(Label11)
        GroupBox1.Controls.Add(Button1)
        GroupBox1.Controls.Add(Button3)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.ForeColor = SystemColors.ButtonHighlight
        GroupBox1.Location = New Point(30, 93)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(655, 437)
        GroupBox1.TabIndex = 14
        GroupBox1.TabStop = False
        GroupBox1.Text = "Movie Details"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 9F)
        Label11.Location = New Point(116, 174)
        Label11.Name = "Label11"
        Label11.Size = New Size(66, 20)
        Label11.TabIndex = 8
        Label11.Text = "(in mins)"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.Transparent
        GroupBox2.Controls.Add(Label10)
        GroupBox2.Controls.Add(Label9)
        GroupBox2.Controls.Add(Button6)
        GroupBox2.Controls.Add(Button5)
        GroupBox2.Controls.Add(ComboBox1)
        GroupBox2.Controls.Add(TextBox6)
        GroupBox2.Controls.Add(TextBox5)
        GroupBox2.Controls.Add(Label8)
        GroupBox2.Controls.Add(Label7)
        GroupBox2.Controls.Add(Label6)
        GroupBox2.ForeColor = SystemColors.ButtonHighlight
        GroupBox2.Location = New Point(703, 93)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(655, 447)
        GroupBox2.TabIndex = 15
        GroupBox2.TabStop = False
        GroupBox2.Text = "ShowTime Details"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 9F)
        Label10.ForeColor = SystemColors.ButtonHighlight
        Label10.Location = New Point(240, 128)
        Label10.Name = "Label10"
        Label10.Size = New Size(307, 20)
        Label10.TabIndex = 9
        Label10.Text = "Enter the time in the format ""hh:mm AM/PM"""
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 9F)
        Label9.ForeColor = SystemColors.ButtonHighlight
        Label9.Location = New Point(240, 201)
        Label9.Name = "Label9"
        Label9.Size = New Size(292, 20)
        Label9.TabIndex = 8
        Label9.Text = "Enter the date in the format ""dd-mm-yyyy"""
        ' 
        ' Button6
        ' 
        Button6.BackColor = Color.Wheat
        Button6.FlatStyle = FlatStyle.Popup
        Button6.ForeColor = SystemColors.ActiveCaptionText
        Button6.Location = New Point(488, 362)
        Button6.Name = "Button6"
        Button6.Size = New Size(132, 51)
        Button6.TabIndex = 7
        Button6.Text = "Add ShowTime/Date "
        Button6.UseVisualStyleBackColor = False
        ' 
        ' Button5
        ' 
        Button5.BackColor = Color.Wheat
        Button5.FlatStyle = FlatStyle.Popup
        Button5.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button5.ForeColor = SystemColors.ActiveCaptionText
        Button5.Location = New Point(38, 362)
        Button5.Name = "Button5"
        Button5.Size = New Size(132, 51)
        Button5.TabIndex = 6
        Button5.Text = "Back"
        Button5.UseVisualStyleBackColor = False
        ' 
        ' ComboBox1
        ' 
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(240, 261)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(231, 28)
        ComboBox1.TabIndex = 5
        ' 
        ' TextBox6
        ' 
        TextBox6.Location = New Point(240, 171)
        TextBox6.Name = "TextBox6"
        TextBox6.Size = New Size(231, 27)
        TextBox6.TabIndex = 4
        ' 
        ' TextBox5
        ' 
        TextBox5.Location = New Point(240, 98)
        TextBox5.Name = "TextBox5"
        TextBox5.Size = New Size(231, 27)
        TextBox5.TabIndex = 3
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.Transparent
        Label8.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Label8.ForeColor = SystemColors.ButtonHighlight
        Label8.Location = New Point(150, 269)
        Label8.Name = "Label8"
        Label8.Size = New Size(40, 23)
        Label8.TabIndex = 2
        Label8.Text = "Hall"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Label7.ForeColor = SystemColors.ButtonHighlight
        Label7.Location = New Point(89, 190)
        Label7.Name = "Label7"
        Label7.Size = New Size(112, 23)
        Label7.TabIndex = 1
        Label7.Text = "Show Date(s)"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Label6.ForeColor = SystemColors.ButtonHighlight
        Label6.Location = New Point(89, 113)
        Label6.Name = "Label6"
        Label6.Size = New Size(113, 23)
        Label6.TabIndex = 0
        Label6.Text = "Show Time(s)"
        ' 
        ' Button7
        ' 
        Button7.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Button7.Location = New Point(1200, 578)
        Button7.Name = "Button7"
        Button7.Size = New Size(94, 29)
        Button7.TabIndex = 16
        Button7.Text = "Finish"
        Button7.UseVisualStyleBackColor = True
        ' 
        ' ManagingMovies
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1383, 624)
        Controls.Add(Button7)
        Controls.Add(GroupBox2)
        Controls.Add(Button4)
        Controls.Add(Label5)
        Controls.Add(TextBox4)
        Controls.Add(TextBox3)
        Controls.Add(TextBox2)
        Controls.Add(TextBox1)
        Controls.Add(PictureBox1)
        Controls.Add(GroupBox1)
        Name = "ManagingMovies"
        Text = "Add Movies"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Button3 As Button
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Button4 As Button
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents TextBox6 As TextBox
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Button6 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Button7 As Button
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
End Class
