<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class REPLY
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
        Me.MESSAGE_REPLY = New Guna.UI2.WinForms.Guna2TextBox()
        Me.BTN_SEND_EMAIL = New Guna.UI2.WinForms.Guna2Button()
        Me.BTN_CLOSE_REPLY = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.SuspendLayout()
        '
        'MESSAGE_REPLY
        '
        Me.MESSAGE_REPLY.BackColor = System.Drawing.Color.Black
        Me.MESSAGE_REPLY.BorderColor = System.Drawing.Color.Transparent
        Me.MESSAGE_REPLY.BorderRadius = 10
        Me.MESSAGE_REPLY.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.MESSAGE_REPLY.DefaultText = ""
        Me.MESSAGE_REPLY.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.MESSAGE_REPLY.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.MESSAGE_REPLY.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.MESSAGE_REPLY.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.MESSAGE_REPLY.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.MESSAGE_REPLY.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MESSAGE_REPLY.ForeColor = System.Drawing.Color.Black
        Me.MESSAGE_REPLY.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.MESSAGE_REPLY.Location = New System.Drawing.Point(55, 265)
        Me.MESSAGE_REPLY.Name = "MESSAGE_REPLY"
        Me.MESSAGE_REPLY.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.MESSAGE_REPLY.PlaceholderText = ""
        Me.MESSAGE_REPLY.SelectedText = ""
        Me.MESSAGE_REPLY.Size = New System.Drawing.Size(205, 135)
        Me.MESSAGE_REPLY.TabIndex = 10
        '
        'BTN_SEND_EMAIL
        '
        Me.BTN_SEND_EMAIL.BackColor = System.Drawing.Color.Black
        Me.BTN_SEND_EMAIL.BorderRadius = 10
        Me.BTN_SEND_EMAIL.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.BTN_SEND_EMAIL.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.BTN_SEND_EMAIL.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.BTN_SEND_EMAIL.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.BTN_SEND_EMAIL.FillColor = System.Drawing.Color.White
        Me.BTN_SEND_EMAIL.Font = New System.Drawing.Font("Segoe UI Semilight", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BTN_SEND_EMAIL.ForeColor = System.Drawing.Color.Black
        Me.BTN_SEND_EMAIL.Image = Global.khidma.My.Resources.Resources.chat
        Me.BTN_SEND_EMAIL.ImageSize = New System.Drawing.Size(22, 22)
        Me.BTN_SEND_EMAIL.Location = New System.Drawing.Point(55, 406)
        Me.BTN_SEND_EMAIL.Name = "BTN_SEND_EMAIL"
        Me.BTN_SEND_EMAIL.Size = New System.Drawing.Size(205, 45)
        Me.BTN_SEND_EMAIL.TabIndex = 11
        Me.BTN_SEND_EMAIL.Text = "SEND EMAIL"
        '
        'BTN_CLOSE_REPLY
        '
        Me.BTN_CLOSE_REPLY.BackColor = System.Drawing.Color.Transparent
        Me.BTN_CLOSE_REPLY.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BTN_CLOSE_REPLY.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.BTN_CLOSE_REPLY.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.BTN_CLOSE_REPLY.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.BTN_CLOSE_REPLY.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.BTN_CLOSE_REPLY.FillColor = System.Drawing.Color.Transparent
        Me.BTN_CLOSE_REPLY.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BTN_CLOSE_REPLY.ForeColor = System.Drawing.Color.White
        Me.BTN_CLOSE_REPLY.Image = Global.khidma.My.Resources.Resources.CLOSE_White
        Me.BTN_CLOSE_REPLY.ImageSize = New System.Drawing.Size(40, 40)
        Me.BTN_CLOSE_REPLY.Location = New System.Drawing.Point(267, 3)
        Me.BTN_CLOSE_REPLY.Name = "BTN_CLOSE_REPLY"
        Me.BTN_CLOSE_REPLY.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.BTN_CLOSE_REPLY.Size = New System.Drawing.Size(40, 43)
        Me.BTN_CLOSE_REPLY.TabIndex = 12
        '
        'REPLY
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.khidma.My.Resources.Resources.KHIDMA_REPSOND_FORM
        Me.ClientSize = New System.Drawing.Size(316, 474)
        Me.Controls.Add(Me.BTN_CLOSE_REPLY)
        Me.Controls.Add(Me.BTN_SEND_EMAIL)
        Me.Controls.Add(Me.MESSAGE_REPLY)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "REPLY"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "REPLY"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents MESSAGE_REPLY As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents BTN_SEND_EMAIL As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents BTN_CLOSE_REPLY As Guna.UI2.WinForms.Guna2CircleButton
End Class
