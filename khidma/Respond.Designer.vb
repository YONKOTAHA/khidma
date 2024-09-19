<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Respond
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.RESPOND_M = New Guna.UI2.WinForms.Guna2TextBox()
        Me.BTN_EMAIL = New Guna.UI2.WinForms.Guna2Button()
        Me.BTN_CLOSE_RESPO = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.SuspendLayout()
        '
        'RESPOND_M
        '
        Me.RESPOND_M.BackColor = System.Drawing.Color.Transparent
        Me.RESPOND_M.BorderRadius = 10
        Me.RESPOND_M.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.RESPOND_M.DefaultText = ""
        Me.RESPOND_M.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.RESPOND_M.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.RESPOND_M.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.RESPOND_M.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.RESPOND_M.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.RESPOND_M.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.RESPOND_M.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.RESPOND_M.Location = New System.Drawing.Point(20, 238)
        Me.RESPOND_M.Name = "RESPOND_M"
        Me.RESPOND_M.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.RESPOND_M.PlaceholderText = "Enter your response"
        Me.RESPOND_M.SelectedText = ""
        Me.RESPOND_M.Size = New System.Drawing.Size(278, 168)
        Me.RESPOND_M.TabIndex = 10
        '
        'BTN_EMAIL
        '
        Me.BTN_EMAIL.BackColor = System.Drawing.Color.Black
        Me.BTN_EMAIL.BorderRadius = 10
        Me.BTN_EMAIL.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.BTN_EMAIL.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.BTN_EMAIL.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.BTN_EMAIL.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.BTN_EMAIL.FillColor = System.Drawing.Color.White
        Me.BTN_EMAIL.Font = New System.Drawing.Font("Segoe UI Semilight", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BTN_EMAIL.ForeColor = System.Drawing.Color.Black
        Me.BTN_EMAIL.Image = Global.khidma.My.Resources.Resources.chat
        Me.BTN_EMAIL.ImageSize = New System.Drawing.Size(22, 22)
        Me.BTN_EMAIL.Location = New System.Drawing.Point(20, 412)
        Me.BTN_EMAIL.Name = "BTN_EMAIL"
        Me.BTN_EMAIL.Size = New System.Drawing.Size(278, 45)
        Me.BTN_EMAIL.TabIndex = 11
        Me.BTN_EMAIL.Text = "SEND EMAIL"
        '
        'BTN_CLOSE_RESPO
        '
        Me.BTN_CLOSE_RESPO.BackColor = System.Drawing.Color.Transparent
        Me.BTN_CLOSE_RESPO.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BTN_CLOSE_RESPO.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.BTN_CLOSE_RESPO.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.BTN_CLOSE_RESPO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.BTN_CLOSE_RESPO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.BTN_CLOSE_RESPO.FillColor = System.Drawing.Color.Transparent
        Me.BTN_CLOSE_RESPO.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BTN_CLOSE_RESPO.ForeColor = System.Drawing.Color.White
        Me.BTN_CLOSE_RESPO.Image = Global.khidma.My.Resources.Resources.CLOSE
        Me.BTN_CLOSE_RESPO.ImageSize = New System.Drawing.Size(40, 40)
        Me.BTN_CLOSE_RESPO.Location = New System.Drawing.Point(270, 5)
        Me.BTN_CLOSE_RESPO.Name = "BTN_CLOSE_RESPO"
        Me.BTN_CLOSE_RESPO.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.BTN_CLOSE_RESPO.Size = New System.Drawing.Size(40, 43)
        Me.BTN_CLOSE_RESPO.TabIndex = 14
        '
        'Respond
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.khidma.My.Resources.Resources.RESPOO
        Me.ClientSize = New System.Drawing.Size(317, 475)
        Me.Controls.Add(Me.BTN_CLOSE_RESPO)
        Me.Controls.Add(Me.BTN_EMAIL)
        Me.Controls.Add(Me.RESPOND_M)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Respond"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Respond"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents RESPOND_M As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents BTN_EMAIL As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents BTN_CLOSE_RESPO As Guna.UI2.WinForms.Guna2CircleButton
End Class
