<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Splach_screen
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
        Me.LABSP = New System.Windows.Forms.Label()
        Me.PGSP = New System.Windows.Forms.ProgressBar()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'LABSP
        '
        Me.LABSP.AutoSize = True
        Me.LABSP.BackColor = System.Drawing.Color.Transparent
        Me.LABSP.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LABSP.ForeColor = System.Drawing.Color.White
        Me.LABSP.Location = New System.Drawing.Point(326, 265)
        Me.LABSP.Name = "LABSP"
        Me.LABSP.Size = New System.Drawing.Size(28, 15)
        Me.LABSP.TabIndex = 0
        Me.LABSP.Text = "000"
        '
        'PGSP
        '
        Me.PGSP.Location = New System.Drawing.Point(38, 376)
        Me.PGSP.Name = "PGSP"
        Me.PGSP.Size = New System.Drawing.Size(605, 23)
        Me.PGSP.TabIndex = 1
        '
        'Timer1
        '
        '
        'Splach_screen
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.khidma.My.Resources.Resources.splash_screen_khidma
        Me.ClientSize = New System.Drawing.Size(684, 361)
        Me.Controls.Add(Me.PGSP)
        Me.Controls.Add(Me.LABSP)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Splach_screen"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Splach_screen"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LABSP As Label
    Friend WithEvents PGSP As ProgressBar
    Friend WithEvents Timer1 As Timer
End Class
