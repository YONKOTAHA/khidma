Imports MySql.Data.MySqlClient
Imports Microsoft.VisualBasic.ApplicationServices
Imports Microsoft.Win32
Imports System.Drawing.Image
Imports System.IO

Public Class Login

    Dim sqlcon As New MySqlConnection
    Dim sqlcmd As New MySqlCommand
    Dim sqlrd As MySqlDataReader


    Dim server As String = "localhost"
    Dim username As String = "root"
    Dim password As String = ""
    Dim database As String = "khidma"

    Private bitmap As Bitmap

    Private Sub TPASS_TextChanged(sender As Object, e As EventArgs) Handles TPASS.TextChanged
        If Len(TPASS.Text) = 4 And IsNumeric(TPASS.Text) Then
            Dim sw As Integer = 0
            If CLG.Text = "A770" Then
                If TPASS.Text = "0909" Then
                    TimerLOG.Enabled = True
                    TimerLOG.Start()
                End If
                sw = 1
            End If

            If (sw = 0) Then
                MsgBox("WRONG PASSWORD!")
                CLG.Text = Nothing
            End If
        End If
    End Sub

    Private Sub TimerLOG_Tick(sender As Object, e As EventArgs) Handles TimerLOG.Tick
        PGLOG.Value += 10
        If PGLOG.Value = 100 Then
            TimerLOG.Stop()
            TimerLOG.Enabled = False
            Dashboard.Show()
            Me.Close()
        End If
    End Sub
End Class