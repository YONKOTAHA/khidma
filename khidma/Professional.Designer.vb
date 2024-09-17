<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Professional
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Professional))
        Me.CID_PRO = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.PICTURE_PRO = New Guna.UI2.WinForms.Guna2CirclePictureBox()
        Me.TNAME_P = New Guna.UI2.WinForms.Guna2TextBox()
        Me.BTN_BLOCK = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.BTN_DELETE = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.TYPE_P = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.BTN_MODIFY = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.BTN_SEARCH = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.GPOFESSIONAL = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.Guna2CircleButton1 = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.id = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.name_ = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.email = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.password_ = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.user_type = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.adresse = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.competences = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.disponibilites = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.date_creation = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.photo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.profession = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.description = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.PICTURE_PRO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GPOFESSIONAL, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CID_PRO
        '
        Me.CID_PRO.BackColor = System.Drawing.Color.Transparent
        Me.CID_PRO.BorderRadius = 10
        Me.CID_PRO.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.CID_PRO.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CID_PRO.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.CID_PRO.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.CID_PRO.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.CID_PRO.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.CID_PRO.ItemHeight = 30
        Me.CID_PRO.Location = New System.Drawing.Point(33, 258)
        Me.CID_PRO.Name = "CID_PRO"
        Me.CID_PRO.Size = New System.Drawing.Size(145, 36)
        Me.CID_PRO.TabIndex = 1
        '
        'PICTURE_PRO
        '
        Me.PICTURE_PRO.BackColor = System.Drawing.Color.Transparent
        Me.PICTURE_PRO.ImageRotate = 0!
        Me.PICTURE_PRO.Location = New System.Drawing.Point(46, 102)
        Me.PICTURE_PRO.Name = "PICTURE_PRO"
        Me.PICTURE_PRO.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.PICTURE_PRO.Size = New System.Drawing.Size(120, 120)
        Me.PICTURE_PRO.TabIndex = 2
        Me.PICTURE_PRO.TabStop = False
        '
        'TNAME_P
        '
        Me.TNAME_P.BackColor = System.Drawing.Color.Transparent
        Me.TNAME_P.BorderRadius = 10
        Me.TNAME_P.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.TNAME_P.DefaultText = ""
        Me.TNAME_P.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.TNAME_P.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.TNAME_P.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.TNAME_P.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.TNAME_P.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.TNAME_P.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.TNAME_P.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.TNAME_P.Location = New System.Drawing.Point(33, 322)
        Me.TNAME_P.Name = "TNAME_P"
        Me.TNAME_P.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.TNAME_P.PlaceholderText = ""
        Me.TNAME_P.SelectedText = ""
        Me.TNAME_P.Size = New System.Drawing.Size(145, 36)
        Me.TNAME_P.TabIndex = 3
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
        Me.BTN_BLOCK.Location = New System.Drawing.Point(146, 437)
        Me.BTN_BLOCK.Name = "BTN_BLOCK"
        Me.BTN_BLOCK.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.BTN_BLOCK.Size = New System.Drawing.Size(40, 43)
        Me.BTN_BLOCK.TabIndex = 4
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
        Me.BTN_DELETE.Location = New System.Drawing.Point(31, 437)
        Me.BTN_DELETE.Name = "BTN_DELETE"
        Me.BTN_DELETE.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.BTN_DELETE.Size = New System.Drawing.Size(34, 43)
        Me.BTN_DELETE.TabIndex = 4
        '
        'TYPE_P
        '
        Me.TYPE_P.BackColor = System.Drawing.Color.Transparent
        Me.TYPE_P.BorderRadius = 10
        Me.TYPE_P.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.TYPE_P.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TYPE_P.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.TYPE_P.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.TYPE_P.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TYPE_P.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.TYPE_P.ItemHeight = 30
        Me.TYPE_P.Location = New System.Drawing.Point(33, 386)
        Me.TYPE_P.Name = "TYPE_P"
        Me.TYPE_P.Size = New System.Drawing.Size(145, 36)
        Me.TYPE_P.TabIndex = 1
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
        Me.BTN_MODIFY.Location = New System.Drawing.Point(69, 437)
        Me.BTN_MODIFY.Name = "BTN_MODIFY"
        Me.BTN_MODIFY.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.BTN_MODIFY.Size = New System.Drawing.Size(31, 43)
        Me.BTN_MODIFY.TabIndex = 4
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
        Me.BTN_SEARCH.Location = New System.Drawing.Point(108, 438)
        Me.BTN_SEARCH.Name = "BTN_SEARCH"
        Me.BTN_SEARCH.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.BTN_SEARCH.Size = New System.Drawing.Size(34, 43)
        Me.BTN_SEARCH.TabIndex = 4
        '
        'GPOFESSIONAL
        '
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        Me.GPOFESSIONAL.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.GPOFESSIONAL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.GPOFESSIONAL.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.GPOFESSIONAL.ColumnHeadersHeight = 4
        Me.GPOFESSIONAL.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.GPOFESSIONAL.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.id, Me.name_, Me.email, Me.password_, Me.user_type, Me.adresse, Me.competences, Me.disponibilites, Me.date_creation, Me.photo, Me.profession, Me.description})
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.GPOFESSIONAL.DefaultCellStyle = DataGridViewCellStyle3
        Me.GPOFESSIONAL.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.GPOFESSIONAL.Location = New System.Drawing.Point(242, 6)
        Me.GPOFESSIONAL.Name = "GPOFESSIONAL"
        Me.GPOFESSIONAL.RowHeadersVisible = False
        Me.GPOFESSIONAL.Size = New System.Drawing.Size(546, 438)
        Me.GPOFESSIONAL.TabIndex = 5
        Me.GPOFESSIONAL.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.GPOFESSIONAL.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.GPOFESSIONAL.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.GPOFESSIONAL.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.GPOFESSIONAL.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.GPOFESSIONAL.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.GPOFESSIONAL.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.GPOFESSIONAL.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.GPOFESSIONAL.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.GPOFESSIONAL.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GPOFESSIONAL.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White
        Me.GPOFESSIONAL.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.GPOFESSIONAL.ThemeStyle.HeaderStyle.Height = 4
        Me.GPOFESSIONAL.ThemeStyle.ReadOnly = False
        Me.GPOFESSIONAL.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.GPOFESSIONAL.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.GPOFESSIONAL.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GPOFESSIONAL.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.GPOFESSIONAL.ThemeStyle.RowsStyle.Height = 22
        Me.GPOFESSIONAL.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.GPOFESSIONAL.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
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
        Me.Guna2CircleButton1.Location = New System.Drawing.Point(748, 448)
        Me.Guna2CircleButton1.Name = "Guna2CircleButton1"
        Me.Guna2CircleButton1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.Guna2CircleButton1.Size = New System.Drawing.Size(40, 43)
        Me.Guna2CircleButton1.TabIndex = 14
        '
        'id
        '
        Me.id.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells
        Me.id.HeaderText = "ID"
        Me.id.Name = "id"
        Me.id.Width = 22
        '
        'name_
        '
        Me.name_.HeaderText = "NAME"
        Me.name_.Name = "name_"
        '
        'email
        '
        Me.email.HeaderText = "EMAIL"
        Me.email.Name = "email"
        '
        'password_
        '
        Me.password_.HeaderText = "PASSWORD"
        Me.password_.Name = "password_"
        '
        'user_type
        '
        Me.user_type.HeaderText = "USER_TYPE"
        Me.user_type.Name = "user_type"
        '
        'adresse
        '
        Me.adresse.HeaderText = "ADRESSE"
        Me.adresse.Name = "adresse"
        '
        'competences
        '
        Me.competences.HeaderText = "Ability"
        Me.competences.Name = "competences"
        '
        'disponibilites
        '
        Me.disponibilites.HeaderText = "AVAILABILITY"
        Me.disponibilites.Name = "disponibilites"
        '
        'date_creation
        '
        Me.date_creation.HeaderText = "DATE_CREATION"
        Me.date_creation.Name = "date_creation"
        '
        'photo
        '
        Me.photo.HeaderText = "PHOTO"
        Me.photo.Name = "photo"
        '
        'profession
        '
        Me.profession.HeaderText = "PROFESSION"
        Me.profession.Name = "profession"
        '
        'description
        '
        Me.description.HeaderText = "DESCRIPTION"
        Me.description.Name = "description"
        '
        'Professional
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.khidma.My.Resources.Resources.PROOOFFFF
        Me.ClientSize = New System.Drawing.Size(800, 492)
        Me.Controls.Add(Me.Guna2CircleButton1)
        Me.Controls.Add(Me.GPOFESSIONAL)
        Me.Controls.Add(Me.BTN_MODIFY)
        Me.Controls.Add(Me.BTN_DELETE)
        Me.Controls.Add(Me.BTN_SEARCH)
        Me.Controls.Add(Me.BTN_BLOCK)
        Me.Controls.Add(Me.TNAME_P)
        Me.Controls.Add(Me.PICTURE_PRO)
        Me.Controls.Add(Me.TYPE_P)
        Me.Controls.Add(Me.CID_PRO)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimizeBox = False
        Me.Name = "Professional"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Khidma - Professional"
        CType(Me.PICTURE_PRO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GPOFESSIONAL, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CID_PRO As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents PICTURE_PRO As Guna.UI2.WinForms.Guna2CirclePictureBox
    Friend WithEvents TNAME_P As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents BTN_BLOCK As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents BTN_DELETE As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents TYPE_P As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents BTN_MODIFY As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents BTN_SEARCH As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents GPOFESSIONAL As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents Guna2CircleButton1 As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents id As DataGridViewTextBoxColumn
    Friend WithEvents name_ As DataGridViewTextBoxColumn
    Friend WithEvents email As DataGridViewTextBoxColumn
    Friend WithEvents password_ As DataGridViewTextBoxColumn
    Friend WithEvents user_type As DataGridViewTextBoxColumn
    Friend WithEvents adresse As DataGridViewTextBoxColumn
    Friend WithEvents competences As DataGridViewTextBoxColumn
    Friend WithEvents disponibilites As DataGridViewTextBoxColumn
    Friend WithEvents date_creation As DataGridViewTextBoxColumn
    Friend WithEvents photo As DataGridViewTextBoxColumn
    Friend WithEvents profession As DataGridViewTextBoxColumn
    Friend WithEvents description As DataGridViewTextBoxColumn
End Class
