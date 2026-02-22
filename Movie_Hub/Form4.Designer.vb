<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form4))
        Panel1 = New Panel()
        Label2 = New Label()
        Label1 = New Label()
        Panel2 = New Panel()
        Button4 = New Button()
        Button1 = New Button()
        Button3 = New Button()
        Button5 = New Button()
        Label3 = New Label()
        DataGridView1 = New DataGridView()
        Button2 = New Button()
        Button6 = New Button()
        RadioButton1 = New RadioButton()
        RadioButton2 = New RadioButton()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.DarkGoldenrod
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Label1)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1453, 108)
        Panel1.TabIndex = 0
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Rockwell", 10.2F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(1135, 73)
        Label2.Name = "Label2"
        Label2.Size = New Size(310, 22)
        Label2.TabIndex = 3
        Label2.Text = """Your Screen, Your Seats, Your Way."""
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Rockwell", 28.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(995, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(458, 57)
        Label1.TabIndex = 2
        Label1.Text = "MovieHub Theatre"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(164), CByte(0), CByte(4))
        Panel2.Controls.Add(Button4)
        Panel2.Controls.Add(Button1)
        Panel2.Controls.Add(Button3)
        Panel2.Controls.Add(Button5)
        Panel2.Dock = DockStyle.Left
        Panel2.Location = New Point(0, 108)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(124, 708)
        Panel2.TabIndex = 1
        ' 
        ' Button4
        ' 
        Button4.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Button4.Location = New Point(12, 636)
        Button4.Name = "Button4"
        Button4.Size = New Size(100, 33)
        Button4.TabIndex = 4
        Button4.Text = "Log Out"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Button1.Location = New Point(12, 125)
        Button1.Name = "Button1"
        Button1.Size = New Size(100, 33)
        Button1.TabIndex = 0
        Button1.Text = "Manage"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Button3.Location = New Point(12, 291)
        Button3.Name = "Button3"
        Button3.Size = New Size(100, 33)
        Button3.TabIndex = 3
        Button3.Text = "Report"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button5
        ' 
        Button5.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Button5.Location = New Point(12, 205)
        Button5.Name = "Button5"
        Button5.Size = New Size(100, 33)
        Button5.TabIndex = 5
        Button5.Text = "Employee"
        Button5.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Copperplate Gothic Bold", 24F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(163, 126)
        Label3.Name = "Label3"
        Label3.Size = New Size(390, 44)
        Label3.TabIndex = 5
        Label3.Text = "Welcome Admin!"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.GridColor = SystemColors.ActiveCaptionText
        DataGridView1.Location = New Point(143, 190)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(1298, 570)
        DataGridView1.TabIndex = 6
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.Coral
        Button2.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button2.Location = New Point(1341, 773)
        Button2.Name = "Button2"
        Button2.Size = New Size(100, 31)
        Button2.TabIndex = 7
        Button2.Text = "Save"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Button6
        ' 
        Button6.BackColor = Color.Coral
        Button6.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button6.Location = New Point(1326, 139)
        Button6.Name = "Button6"
        Button6.Size = New Size(100, 31)
        Button6.TabIndex = 9
        Button6.Text = "Refresh"
        Button6.UseVisualStyleBackColor = False
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.BackColor = Color.Transparent
        RadioButton1.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        RadioButton1.ForeColor = SystemColors.ButtonHighlight
        RadioButton1.Location = New Point(143, 777)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(94, 27)
        RadioButton1.TabIndex = 10
        RadioButton1.Text = "Enable /"
        RadioButton1.UseVisualStyleBackColor = False
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.BackColor = Color.Transparent
        RadioButton2.Checked = True
        RadioButton2.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        RadioButton2.ForeColor = SystemColors.ButtonHighlight
        RadioButton2.Location = New Point(234, 777)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(144, 27)
        RadioButton2.TabIndex = 11
        RadioButton2.TabStop = True
        RadioButton2.Text = "Disable Editing"
        RadioButton2.UseVisualStyleBackColor = False
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1453, 816)
        Controls.Add(RadioButton2)
        Controls.Add(RadioButton1)
        Controls.Add(Button6)
        Controls.Add(Button2)
        Controls.Add(DataGridView1)
        Controls.Add(Label3)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Name = "Form4"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Admin Dashboard"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Button4 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Button2 As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents Button5 As Button
    Friend WithEvents RadioButton2 As RadioButton
End Class
