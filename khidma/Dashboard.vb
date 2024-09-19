Partial Public Class Dashboard

    Private Sub Guna2CircleButton2_Click(sender As Object, e As EventArgs) Handles BTN_SUPPORT.Click
        Support.Show()
        Me.Close()
    End Sub

    Private Sub BTN_CLIENT_Click(sender As Object, e As EventArgs) Handles BTN_CLIENT.Click
        Client.Show()
        Me.Close()
    End Sub

    Private Sub BTN_PRO_Click(sender As Object, e As EventArgs) Handles BTN_PRO.Click
        Professional.Show()
        Me.Close()
    End Sub

    Private Sub BTN_LOGOUT_Click(sender As Object, e As EventArgs) Handles BTN_LOGOUT.Click
        Dim response As Integer

        response = MessageBox.Show("Are you sure you want to lose the Application?", "khidma",
                   MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If response = vbYes Then

            Application.ExitThread()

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

    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        rounderCorners(Me)
    End Sub
End Class