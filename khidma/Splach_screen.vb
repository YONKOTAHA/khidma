Public Class Splach_screen
    Private Sub Splach_screen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
End Class