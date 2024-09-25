Imports MySql.Data.MySqlClient
Imports Microsoft.VisualBasic.ApplicationServices
Imports Microsoft.Win32
Imports System.Drawing.Image
Imports System.IO
Imports Mysqlx.XDevAPI

Public Class Professional

    Dim con As New MySqlConnection
    Dim sqlcmd As New MySqlCommand
    Dim sql_r As MySqlDataReader
    Dim sql_a As New MySqlDataAdapter
    Dim sql_table As New DataTable

    Dim server As String = "localhost"
    Dim username As String = "root"
    Dim password As String = ""
    Dim database As String = "khidma"

    Private bitmap As Bitmap
    Private Sub ConnectTo()
        con.ConnectionString = "server =" + server + ";" + "user id =" + username + ";" _
            + "password =" + password + ";" + "database =" + database
        con.Open()
        sqlcmd.Connection = con
        sqlcmd.CommandText = "SELECT * From khidma.users WHERE user_type = 'professionnel'"
        sql_r = sqlcmd.ExecuteReader
        sql_table.Load(sql_r)
        GPOFESSIONAL.DataSource = sql_table
        sql_r.Close()
        con.Close()
    End Sub
    Private Sub Professional_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConnectTo()
        rounderCorners(Me)
    End Sub
    Private Sub Guna2CircleButton1_Click(sender As Object, e As EventArgs) Handles Guna2CircleButton1.Click
        Dashboard.Show()
        Me.Close()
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

    Private Sub GPOFESSIONAL_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles GPOFESSIONAL.CellContentClick
        Dim ligneencours As Integer
        ligneencours = GPOFESSIONAL.CurrentRow.Index
        CID_PRO.Text = GPOFESSIONAL.Item(0, ligneencours).Value
        TNAME_P.Text = GPOFESSIONAL.Item(1, ligneencours).Value
        TYPE_P.Text = GPOFESSIONAL.Item(4, ligneencours).Value
    End Sub
End Class