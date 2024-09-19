<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Login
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Login))
        Me.TPASS = New Guna.UI2.WinForms.Guna2TextBox()
        Me.CLG = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.TimerLOG = New System.Windows.Forms.Timer(Me.components)
        Me.PGLOG = New System.Windows.Forms.ProgressBar()
        Me.BTN_CLOSE_LOG = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.SuspendLayout()
        '
        'TPASS
        '
        Me.TPASS.BackColor = System.Drawing.Color.Transparent
        Me.TPASS.BorderColor = System.Drawing.Color.Black
        Me.TPASS.BorderRadius = 10
        Me.TPASS.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.TPASS.DefaultText = ""
        Me.TPASS.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.TPASS.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.TPASS.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.TPASS.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.TPASS.FillColor = System.Drawing.Color.Gainsboro
        Me.TPASS.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.TPASS.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TPASS.ForeColor = System.Drawing.Color.Black
        Me.TPASS.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.TPASS.Location = New System.Drawing.Point(95, 439)
        Me.TPASS.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.TPASS.Name = "TPASS"
        Me.TPASS.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.TPASS.PlaceholderText = ""
        Me.TPASS.SelectedText = ""
        Me.TPASS.Size = New System.Drawing.Size(141, 36)
        Me.TPASS.TabIndex = 0
        '
        'CLG
        '
        Me.CLG.BackColor = System.Drawing.Color.Transparent
        Me.CLG.BorderColor = System.Drawing.Color.Black
        Me.CLG.BorderRadius = 10
        Me.CLG.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.CLG.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CLG.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.CLG.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.CLG.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.CLG.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CLG.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.CLG.ItemHeight = 30
        Me.CLG.Items.AddRange(New Object() {"A770"})
        Me.CLG.Location = New System.Drawing.Point(95, 377)
        Me.CLG.Name = "CLG"
        Me.CLG.Size = New System.Drawing.Size(141, 36)
        Me.CLG.TabIndex = 1
        '
        'TimerLOG
        '
        '
        'PGLOG
        '
        Me.PGLOG.Location = New System.Drawing.Point(332, 424)
        Me.PGLOG.Name = "PGLOG"
        Me.PGLOG.Size = New System.Drawing.Size(100, 23)
        Me.PGLOG.TabIndex = 2
        '
        'BTN_CLOSE_LOG
        '
        Me.BTN_CLOSE_LOG.BackColor = System.Drawing.Color.Transparent
        Me.BTN_CLOSE_LOG.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BTN_CLOSE_LOG.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.BTN_CLOSE_LOG.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.BTN_CLOSE_LOG.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.BTN_CLOSE_LOG.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.BTN_CLOSE_LOG.FillColor = System.Drawing.Color.Transparent
        Me.BTN_CLOSE_LOG.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BTN_CLOSE_LOG.ForeColor = System.Drawing.Color.White
        Me.BTN_CLOSE_LOG.Image = Global.khidma.My.Resources.Resources.CLOSE
        Me.BTN_CLOSE_LOG.ImageSize = New System.Drawing.Size(40, 40)
        Me.BTN_CLOSE_LOG.Location = New System.Drawing.Point(265, 12)
        Me.BTN_CLOSE_LOG.Name = "BTN_CLOSE_LOG"
        Me.BTN_CLOSE_LOG.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.BTN_CLOSE_LOG.Size = New System.Drawing.Size(40, 43)
        Me.BTN_CLOSE_LOG.TabIndex = 14
        '
        'Login
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.khidma.My.Resources.Resources.LOGINnnnn
        Me.ClientSize = New System.Drawing.Size(317, 488)
        Me.Controls.Add(Me.BTN_CLOSE_LOG)
        Me.Controls.Add(Me.PGLOG)
        Me.Controls.Add(Me.CLG)
        Me.Controls.Add(Me.TPASS)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Login"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Khidma - Login"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TPASS As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents CLG As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents TimerLOG As Timer
    Friend WithEvents PGLOG As ProgressBar
    Friend WithEvents BTN_CLOSE_LOG As Guna.UI2.WinForms.Guna2CircleButton
End Class
