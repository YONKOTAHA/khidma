Public Class Splach_screen
    Private Sub Splach_screen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        rounderCorners(Me)
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        PGSP.Value += 1

        LABSP.Text = PGSP.Value & "%"

        If PGSP.Value = 100 Then
            Timer1.Stop()
            Login.Show()
            Me.Hide()
        End If
    End Sub
    Private Sub rounderCorners(obj As Form)
        Dim DGP As New Drawing2D.GraphicsPath
        DGP.StartFigure()

        'Top Left corner
        DGP.AddArc(New Rectangle(0, 0, 40, 40), 180, 90)
        DGP.AddLine(40, 0, obj.Width - 40, 0)

        'Top Right corner
        DGP.AddArc(New Rectangle(obj.Width - 40, 0, 40, 40), -90, 90)
        DGP.AddLine(obj.Width, 40, obj.Width, obj.Height - 40)

        'Bottom Right corner
        DGP.AddArc(New Rectangle(obj.Width - 40, obj.Height - 40, 40, 40), 0, 90)
        DGP.AddLine(obj.Width - 40, obj.Height, 40, obj.Height)

        'Bottom Left corner
        DGP.AddArc(New Rectangle(0, obj.Height - 40, 40, 40), 90, 90)
        DGP.CloseFigure()

        obj.Region = New Region(DGP)
    End Sub
End Class