<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        Label1 = New Label()
        Panel1 = New Panel()
        Panel2 = New Panel()
        Label3 = New Label()
        Panel3 = New Panel()
        Button2 = New Button()
        Button1 = New Button()
        FlowLayoutPanel1 = New FlowLayoutPanel()
        Panel1.SuspendLayout()
        Panel3.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Right
        Label1.AutoSize = True
        Label1.Font = New Font("Rockwell", 28.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.ImageAlign = ContentAlignment.TopRight
        Label1.Location = New Point(789, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(458, 57)
        Label1.TabIndex = 1
        Label1.Text = "MovieHub Theatre"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Brown
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(Panel2)
        Panel1.Controls.Add(Label3)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1250, 114)
        Panel1.TabIndex = 2
        ' 
        ' Panel2
        ' 
        Panel2.Location = New Point(0, 107)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(161, 667)
        Panel2.TabIndex = 3
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Rockwell", 10.2F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(813, 76)
        Label3.Name = "Label3"
        Label3.Size = New Size(425, 22)
        Label3.TabIndex = 4
        Label3.Text = """Find Your Movie, Pick Your Seat, Enjoy the Show!"""
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(32), CByte(32), CByte(32))
        Panel3.Controls.Add(Button2)
        Panel3.Controls.Add(Button1)
        Panel3.Dock = DockStyle.Left
        Panel3.Location = New Point(0, 114)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(119, 593)
        Panel3.TabIndex = 3
        ' 
        ' Button2
        ' 
        Button2.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Button2.Location = New Point(12, 134)
        Button2.Name = "Button2"
        Button2.Size = New Size(92, 33)
        Button2.TabIndex = 1
        Button2.Text = "Booked"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold)
        Button1.Location = New Point(12, 516)
        Button1.Name = "Button1"
        Button1.Size = New Size(92, 33)
        Button1.TabIndex = 0
        Button1.Text = "Log Out"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' FlowLayoutPanel1
        ' 
        FlowLayoutPanel1.AutoScroll = True
        FlowLayoutPanel1.BackColor = Color.Transparent
        FlowLayoutPanel1.Location = New Point(125, 114)
        FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        FlowLayoutPanel1.Size = New Size(1201, 581)
        FlowLayoutPanel1.TabIndex = 4
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        BackgroundImage = My.Resources.Resources._44477ceaa909db1ddec15e91c17a30b9
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1250, 707)
        Controls.Add(FlowLayoutPanel1)
        Controls.Add(Panel3)
        Controls.Add(Panel1)
        DoubleBuffered = True
        Name = "Form3"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Employee Dashboard"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel3.ResumeLayout(False)
        ResumeLayout(False)
    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Button1 As Button
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents Button2 As Button
End Class
