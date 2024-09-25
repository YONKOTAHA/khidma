<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Support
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Support))
        Me.CID_CLIENT = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.MESSAGE_SUPPORT = New Guna.UI2.WinForms.Guna2TextBox()
        Me.BTN_RESPOND = New Guna.UI2.WinForms.Guna2Button()
        Me.GSUPPORT = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.Guna2CircleButton1 = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.BTN_CLOSE_CLT = New Guna.UI2.WinForms.Guna2CircleButton()
        CType(Me.GSUPPORT, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CID_CLIENT
        '
        Me.CID_CLIENT.BackColor = System.Drawing.Color.Transparent
        Me.CID_CLIENT.BorderRadius = 10
        Me.CID_CLIENT.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.CID_CLIENT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CID_CLIENT.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.CID_CLIENT.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.CID_CLIENT.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CID_CLIENT.ForeColor = System.Drawing.Color.Black
        Me.CID_CLIENT.ItemHeight = 30
        Me.CID_CLIENT.Location = New System.Drawing.Point(34, 178)
        Me.CID_CLIENT.Name = "CID_CLIENT"
        Me.CID_CLIENT.Size = New System.Drawing.Size(145, 36)
        Me.CID_CLIENT.TabIndex = 8
        '
        'MESSAGE_SUPPORT
        '
        Me.MESSAGE_SUPPORT.BorderRadius = 10
        Me.MESSAGE_SUPPORT.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.MESSAGE_SUPPORT.DefaultText = ""
        Me.MESSAGE_SUPPORT.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.MESSAGE_SUPPORT.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.MESSAGE_SUPPORT.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.MESSAGE_SUPPORT.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.MESSAGE_SUPPORT.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.MESSAGE_SUPPORT.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MESSAGE_SUPPORT.ForeColor = System.Drawing.Color.Black
        Me.MESSAGE_SUPPORT.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.MESSAGE_SUPPORT.Location = New System.Drawing.Point(34, 244)
        Me.MESSAGE_SUPPORT.Name = "MESSAGE_SUPPORT"
        Me.MESSAGE_SUPPORT.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.MESSAGE_SUPPORT.PlaceholderText = ""
        Me.MESSAGE_SUPPORT.SelectedText = ""
        Me.MESSAGE_SUPPORT.Size = New System.Drawing.Size(145, 215)
        Me.MESSAGE_SUPPORT.TabIndex = 9
        '
        'BTN_RESPOND
        '
        Me.BTN_RESPOND.BackColor = System.Drawing.Color.Black
        Me.BTN_RESPOND.BorderRadius = 10
        Me.BTN_RESPOND.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.BTN_RESPOND.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.BTN_RESPOND.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.BTN_RESPOND.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.BTN_RESPOND.FillColor = System.Drawing.Color.White
        Me.BTN_RESPOND.Font = New System.Drawing.Font("Segoe UI Semilight", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BTN_RESPOND.ForeColor = System.Drawing.Color.Black
        Me.BTN_RESPOND.Image = Global.khidma.My.Resources.Resources.chat
        Me.BTN_RESPOND.ImageSize = New System.Drawing.Size(22, 22)
        Me.BTN_RESPOND.Location = New System.Drawing.Point(34, 475)
        Me.BTN_RESPOND.Name = "BTN_RESPOND"
        Me.BTN_RESPOND.Size = New System.Drawing.Size(145, 45)
        Me.BTN_RESPOND.TabIndex = 10
        Me.BTN_RESPOND.Text = "RESPOND"
        '
        'GSUPPORT
        '
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        Me.GSUPPORT.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.GrayText
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.GSUPPORT.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.GSUPPORT.ColumnHeadersHeight = 4
        Me.GSUPPORT.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.GSUPPORT.DefaultCellStyle = DataGridViewCellStyle3
        Me.GSUPPORT.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.GSUPPORT.Location = New System.Drawing.Point(242, 46)
        Me.GSUPPORT.Name = "GSUPPORT"
        Me.GSUPPORT.RowHeadersVisible = False
        Me.GSUPPORT.Size = New System.Drawing.Size(547, 434)
        Me.GSUPPORT.TabIndex = 11
        Me.GSUPPORT.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.GSUPPORT.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.GSUPPORT.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.GSUPPORT.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.GSUPPORT.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.GSUPPORT.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.GSUPPORT.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.GSUPPORT.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.GSUPPORT.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.GSUPPORT.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GSUPPORT.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White
        Me.GSUPPORT.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.GSUPPORT.ThemeStyle.HeaderStyle.Height = 4
        Me.GSUPPORT.ThemeStyle.ReadOnly = False
        Me.GSUPPORT.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.GSUPPORT.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.GSUPPORT.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GSUPPORT.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.GSUPPORT.ThemeStyle.RowsStyle.Height = 22
        Me.GSUPPORT.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.GSUPPORT.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        '
        'Guna2CircleButton1
        '
        Me.Guna2CircleButton1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2CircleButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Guna2CircleButton1.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2CircleButton1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2CircleButton1.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2CircleButton1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2CircleButton1.FillColor = System.Drawing.Color.Transparent
        Me.Guna2CircleButton1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Guna2CircleButton1.ForeColor = System.Drawing.Color.White
        Me.Guna2CircleButton1.Image = Global.khidma.My.Resources.Resources.home1
        Me.Guna2CircleButton1.ImageSize = New System.Drawing.Size(30, 30)
        Me.Guna2CircleButton1.Location = New System.Drawing.Point(748, 488)
        Me.Guna2CircleButton1.Name = "Guna2CircleButton1"
        Me.Guna2CircleButton1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.Guna2CircleButton1.Size = New System.Drawing.Size(40, 43)
        Me.Guna2CircleButton1.TabIndex = 14
        '
        'BTN_CLOSE_CLT
        '
        Me.BTN_CLOSE_CLT.BackColor = System.Drawing.Color.Transparent
        Me.BTN_CLOSE_CLT.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BTN_CLOSE_CLT.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.BTN_CLOSE_CLT.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.BTN_CLOSE_CLT.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.BTN_CLOSE_CLT.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.BTN_CLOSE_CLT.FillColor = System.Drawing.Color.Transparent
        Me.BTN_CLOSE_CLT.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BTN_CLOSE_CLT.ForeColor = System.Drawing.Color.White
        Me.BTN_CLOSE_CLT.Image = Global.khidma.My.Resources.Resources.CLOSE_BLACK
        Me.BTN_CLOSE_CLT.ImageSize = New System.Drawing.Size(25, 25)
        Me.BTN_CLOSE_CLT.Location = New System.Drawing.Point(764, 5)
        Me.BTN_CLOSE_CLT.Name = "BTN_CLOSE_CLT"
        Me.BTN_CLOSE_CLT.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.BTN_CLOSE_CLT.Size = New System.Drawing.Size(40, 31)
        Me.BTN_CLOSE_CLT.TabIndex = 17
        '
        'Support
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.BackgroundImage = Global.khidma.My.Resources.Resources.KHIDMA_SUPPORT_FORM
        Me.ClientSize = New System.Drawing.Size(816, 531)
        Me.Controls.Add(Me.BTN_CLOSE_CLT)
        Me.Controls.Add(Me.Guna2CircleButton1)
        Me.Controls.Add(Me.GSUPPORT)
        Me.Controls.Add(Me.BTN_RESPOND)
        Me.Controls.Add(Me.MESSAGE_SUPPORT)
        Me.Controls.Add(Me.CID_CLIENT)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Support"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Khidma - Support"
        CType(Me.GSUPPORT, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents CID_CLIENT As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents MESSAGE_SUPPORT As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents BTN_RESPOND As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents GSUPPORT As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents Guna2CircleButton1 As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents BTN_CLOSE_CLT As Guna.UI2.WinForms.Guna2CircleButton
End Class
