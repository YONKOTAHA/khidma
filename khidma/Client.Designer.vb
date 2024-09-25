<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Client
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Client))
        Me.GCLIENTT = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.BTN_MODIFY = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.BTN_DELETE = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.BTN_SEARCH = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.BTN_BLOCK = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.TNAME_C = New Guna.UI2.WinForms.Guna2TextBox()
        Me.TYPE_CLIENT = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.CID_CLIENT = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.Guna2CircleButton1 = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.BTN_CLOSE_CLT = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.PICTURE_CLIENT = New Guna.UI2.WinForms.Guna2CirclePictureBox()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        CType(Me.GCLIENTT, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PICTURE_CLIENT, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GCLIENTT
        '
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        Me.GCLIENTT.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.GrayText
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.GCLIENTT.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.GCLIENTT.ColumnHeadersHeight = 4
        Me.GCLIENTT.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.GCLIENTT.Cursor = System.Windows.Forms.Cursors.Hand
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.GCLIENTT.DefaultCellStyle = DataGridViewCellStyle3
        Me.GCLIENTT.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.GCLIENTT.Location = New System.Drawing.Point(245, 46)
        Me.GCLIENTT.Name = "GCLIENTT"
        Me.GCLIENTT.RowHeadersVisible = False
        Me.GCLIENTT.Size = New System.Drawing.Size(544, 438)
        Me.GCLIENTT.TabIndex = 14
        Me.GCLIENTT.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.GCLIENTT.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.GCLIENTT.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.GCLIENTT.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.GCLIENTT.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.GCLIENTT.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.GCLIENTT.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.GCLIENTT.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.GCLIENTT.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.GCLIENTT.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GCLIENTT.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White
        Me.GCLIENTT.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.GCLIENTT.ThemeStyle.HeaderStyle.Height = 4
        Me.GCLIENTT.ThemeStyle.ReadOnly = False
        Me.GCLIENTT.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.GCLIENTT.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.GCLIENTT.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GCLIENTT.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.GCLIENTT.ThemeStyle.RowsStyle.Height = 22
        Me.GCLIENTT.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.GCLIENTT.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        '
        'BTN_MODIFY
        '
        Me.BTN_MODIFY.BackColor = System.Drawing.Color.Transparent
        Me.BTN_MODIFY.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BTN_MODIFY.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.BTN_MODIFY.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.BTN_MODIFY.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.BTN_MODIFY.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.BTN_MODIFY.FillColor = System.Drawing.Color.Transparent
        Me.BTN_MODIFY.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BTN_MODIFY.ForeColor = System.Drawing.Color.White
        Me.BTN_MODIFY.Image = Global.khidma.My.Resources.Resources.ediiit
        Me.BTN_MODIFY.ImageSize = New System.Drawing.Size(32, 32)
        Me.BTN_MODIFY.Location = New System.Drawing.Point(69, 477)
        Me.BTN_MODIFY.Name = "BTN_MODIFY"
        Me.BTN_MODIFY.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.BTN_MODIFY.Size = New System.Drawing.Size(31, 43)
        Me.BTN_MODIFY.TabIndex = 10
        '
        'BTN_DELETE
        '
        Me.BTN_DELETE.BackColor = System.Drawing.Color.Transparent
        Me.BTN_DELETE.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BTN_DELETE.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.BTN_DELETE.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.BTN_DELETE.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.BTN_DELETE.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.BTN_DELETE.FillColor = System.Drawing.Color.Transparent
        Me.BTN_DELETE.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BTN_DELETE.ForeColor = System.Drawing.Color.White
        Me.BTN_DELETE.Image = Global.khidma.My.Resources.Resources.Untitled_1sgregzr
        Me.BTN_DELETE.ImageSize = New System.Drawing.Size(27, 27)
        Me.BTN_DELETE.Location = New System.Drawing.Point(31, 477)
        Me.BTN_DELETE.Name = "BTN_DELETE"
        Me.BTN_DELETE.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.BTN_DELETE.Size = New System.Drawing.Size(34, 43)
        Me.BTN_DELETE.TabIndex = 11
        '
        'BTN_SEARCH
        '
        Me.BTN_SEARCH.BackColor = System.Drawing.Color.Transparent
        Me.BTN_SEARCH.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BTN_SEARCH.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.BTN_SEARCH.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.BTN_SEARCH.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.BTN_SEARCH.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.BTN_SEARCH.FillColor = System.Drawing.Color.Transparent
        Me.BTN_SEARCH.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BTN_SEARCH.ForeColor = System.Drawing.Color.White
        Me.BTN_SEARCH.Image = Global.khidma.My.Resources.Resources.serchh
        Me.BTN_SEARCH.ImageSize = New System.Drawing.Size(38, 38)
        Me.BTN_SEARCH.Location = New System.Drawing.Point(108, 478)
        Me.BTN_SEARCH.Name = "BTN_SEARCH"
        Me.BTN_SEARCH.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.BTN_SEARCH.Size = New System.Drawing.Size(34, 43)
        Me.BTN_SEARCH.TabIndex = 12
        '
        'BTN_BLOCK
        '
        Me.BTN_BLOCK.BackColor = System.Drawing.Color.Transparent
        Me.BTN_BLOCK.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BTN_BLOCK.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.BTN_BLOCK.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.BTN_BLOCK.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.BTN_BLOCK.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.BTN_BLOCK.FillColor = System.Drawing.Color.Transparent
        Me.BTN_BLOCK.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BTN_BLOCK.ForeColor = System.Drawing.Color.White
        Me.BTN_BLOCK.Image = Global.khidma.My.Resources.Resources.Untitled_1yg
        Me.BTN_BLOCK.ImageSize = New System.Drawing.Size(40, 40)
        Me.BTN_BLOCK.Location = New System.Drawing.Point(146, 477)
        Me.BTN_BLOCK.Name = "BTN_BLOCK"
        Me.BTN_BLOCK.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.BTN_BLOCK.Size = New System.Drawing.Size(40, 43)
        Me.BTN_BLOCK.TabIndex = 13
        '
        'TNAME_C
        '
        Me.TNAME_C.BackColor = System.Drawing.Color.Transparent
        Me.TNAME_C.BorderRadius = 10
        Me.TNAME_C.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.TNAME_C.DefaultText = ""
        Me.TNAME_C.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.TNAME_C.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.TNAME_C.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.TNAME_C.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.TNAME_C.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.TNAME_C.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TNAME_C.ForeColor = System.Drawing.Color.Black
        Me.TNAME_C.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.TNAME_C.Location = New System.Drawing.Point(33, 362)
        Me.TNAME_C.Name = "TNAME_C"
        Me.TNAME_C.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.TNAME_C.PlaceholderText = ""
        Me.TNAME_C.SelectedText = ""
        Me.TNAME_C.Size = New System.Drawing.Size(145, 36)
        Me.TNAME_C.TabIndex = 9
        '
        'TYPE_CLIENT
        '
        Me.TYPE_CLIENT.BackColor = System.Drawing.Color.Transparent
        Me.TYPE_CLIENT.BorderRadius = 10
        Me.TYPE_CLIENT.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.TYPE_CLIENT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TYPE_CLIENT.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.TYPE_CLIENT.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.TYPE_CLIENT.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TYPE_CLIENT.ForeColor = System.Drawing.Color.Black
        Me.TYPE_CLIENT.ItemHeight = 30
        Me.TYPE_CLIENT.Location = New System.Drawing.Point(33, 426)
        Me.TYPE_CLIENT.Name = "TYPE_CLIENT"
        Me.TYPE_CLIENT.Size = New System.Drawing.Size(145, 36)
        Me.TYPE_CLIENT.TabIndex = 6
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
        Me.CID_CLIENT.Location = New System.Drawing.Point(33, 298)
        Me.CID_CLIENT.Name = "CID_CLIENT"
        Me.CID_CLIENT.Size = New System.Drawing.Size(145, 36)
        Me.CID_CLIENT.TabIndex = 7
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
        Me.Guna2CircleButton1.TabIndex = 13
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
        Me.BTN_CLOSE_CLT.TabIndex = 16
        '
        'PICTURE_CLIENT
        '
        Me.PICTURE_CLIENT.BackColor = System.Drawing.Color.Transparent
        Me.PICTURE_CLIENT.BackgroundImage = Global.khidma.My.Resources.Resources.user__2_
        Me.PICTURE_CLIENT.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PICTURE_CLIENT.FillColor = System.Drawing.Color.Transparent
        Me.PICTURE_CLIENT.ImageRotate = 0!
        Me.PICTURE_CLIENT.Location = New System.Drawing.Point(47, 143)
        Me.PICTURE_CLIENT.Name = "PICTURE_CLIENT"
        Me.PICTURE_CLIENT.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.PICTURE_CLIENT.Size = New System.Drawing.Size(120, 120)
        Me.PICTURE_CLIENT.TabIndex = 17
        Me.PICTURE_CLIENT.TabStop = False
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'Client
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.khidma.My.Resources.Resources.KHIDMA_CLIENT_FORM
        Me.ClientSize = New System.Drawing.Size(816, 531)
        Me.Controls.Add(Me.PICTURE_CLIENT)
        Me.Controls.Add(Me.BTN_CLOSE_CLT)
        Me.Controls.Add(Me.GCLIENTT)
        Me.Controls.Add(Me.BTN_MODIFY)
        Me.Controls.Add(Me.BTN_DELETE)
        Me.Controls.Add(Me.BTN_SEARCH)
        Me.Controls.Add(Me.Guna2CircleButton1)
        Me.Controls.Add(Me.BTN_BLOCK)
        Me.Controls.Add(Me.TNAME_C)
        Me.Controls.Add(Me.TYPE_CLIENT)
        Me.Controls.Add(Me.CID_CLIENT)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Client"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Khidma - Client"
        CType(Me.GCLIENTT, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PICTURE_CLIENT, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GCLIENTT As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents BTN_MODIFY As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents BTN_DELETE As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents BTN_SEARCH As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents BTN_BLOCK As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents TNAME_C As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents TYPE_CLIENT As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents CID_CLIENT As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents Guna2CircleButton1 As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents BTN_CLOSE_CLT As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents PICTURE_CLIENT As Guna.UI2.WinForms.Guna2CirclePictureBox
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
End Class
