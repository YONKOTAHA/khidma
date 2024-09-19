<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dashboard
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Dashboard))
        Me.BTN_CLIENT = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.BTN_PRO = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.BTN_SUPPORT = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.BTN_LOGOUT = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.SuspendLayout()
        '
        'BTN_CLIENT
        '
        Me.BTN_CLIENT.BackColor = System.Drawing.Color.Transparent
        Me.BTN_CLIENT.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BTN_CLIENT.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.BTN_CLIENT.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.BTN_CLIENT.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.BTN_CLIENT.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.BTN_CLIENT.FillColor = System.Drawing.Color.Transparent
        Me.BTN_CLIENT.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.BTN_CLIENT.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BTN_CLIENT.ForeColor = System.Drawing.Color.White
        Me.BTN_CLIENT.HoverState.FillColor = System.Drawing.Color.Transparent
        Me.BTN_CLIENT.Image = Global.khidma.My.Resources.Resources.CLIENTT
        Me.BTN_CLIENT.ImageSize = New System.Drawing.Size(210, 210)
        Me.BTN_CLIENT.Location = New System.Drawing.Point(228, 232)
        Me.BTN_CLIENT.Name = "BTN_CLIENT"
        Me.BTN_CLIENT.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.BTN_CLIENT.Size = New System.Drawing.Size(148, 148)
        Me.BTN_CLIENT.TabIndex = 0
        '
        'BTN_PRO
        '
        Me.BTN_PRO.BackColor = System.Drawing.Color.Transparent
        Me.BTN_PRO.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BTN_PRO.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.BTN_PRO.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.BTN_PRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.BTN_PRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.BTN_PRO.FillColor = System.Drawing.Color.Transparent
        Me.BTN_PRO.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.BTN_PRO.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BTN_PRO.ForeColor = System.Drawing.Color.White
        Me.BTN_PRO.Image = Global.khidma.My.Resources.Resources.empoyeee
        Me.BTN_PRO.ImageSize = New System.Drawing.Size(180, 180)
        Me.BTN_PRO.Location = New System.Drawing.Point(407, 232)
        Me.BTN_PRO.Name = "BTN_PRO"
        Me.BTN_PRO.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.BTN_PRO.Size = New System.Drawing.Size(148, 148)
        Me.BTN_PRO.TabIndex = 0
        '
        'BTN_SUPPORT
        '
        Me.BTN_SUPPORT.BackColor = System.Drawing.Color.Transparent
        Me.BTN_SUPPORT.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BTN_SUPPORT.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.BTN_SUPPORT.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.BTN_SUPPORT.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.BTN_SUPPORT.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.BTN_SUPPORT.FillColor = System.Drawing.Color.Transparent
        Me.BTN_SUPPORT.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.BTN_SUPPORT.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BTN_SUPPORT.ForeColor = System.Drawing.Color.White
        Me.BTN_SUPPORT.Image = Global.khidma.My.Resources.Resources.supp
        Me.BTN_SUPPORT.ImageSize = New System.Drawing.Size(170, 170)
        Me.BTN_SUPPORT.Location = New System.Drawing.Point(590, 232)
        Me.BTN_SUPPORT.Name = "BTN_SUPPORT"
        Me.BTN_SUPPORT.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.BTN_SUPPORT.Size = New System.Drawing.Size(148, 148)
        Me.BTN_SUPPORT.TabIndex = 0
        '
        'BTN_LOGOUT
        '
        Me.BTN_LOGOUT.BackColor = System.Drawing.Color.Transparent
        Me.BTN_LOGOUT.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BTN_LOGOUT.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.BTN_LOGOUT.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.BTN_LOGOUT.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.BTN_LOGOUT.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.BTN_LOGOUT.FillColor = System.Drawing.Color.Transparent
        Me.BTN_LOGOUT.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BTN_LOGOUT.ForeColor = System.Drawing.Color.White
        Me.BTN_LOGOUT.Image = Global.khidma.My.Resources.Resources.logout
        Me.BTN_LOGOUT.Location = New System.Drawing.Point(739, 392)
        Me.BTN_LOGOUT.Name = "BTN_LOGOUT"
        Me.BTN_LOGOUT.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.BTN_LOGOUT.Size = New System.Drawing.Size(49, 46)
        Me.BTN_LOGOUT.TabIndex = 0
        '
        'Dashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.khidma.My.Resources.Resources.DASHBOARD
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.BTN_SUPPORT)
        Me.Controls.Add(Me.BTN_PRO)
        Me.Controls.Add(Me.BTN_LOGOUT)
        Me.Controls.Add(Me.BTN_CLIENT)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimizeBox = False
        Me.Name = "Dashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Khidma - Dashboard"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents BTN_CLIENT As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents BTN_PRO As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents BTN_SUPPORT As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents BTN_LOGOUT As Guna.UI2.WinForms.Guna2CircleButton
End Class
