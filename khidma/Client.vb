Imports MySql.Data.MySqlClient

Public Class Client

    Private con As New MySqlConnection("server=localhost;port=3306;database=khidma;uid=root;password=")
    Private dt_a As New MySqlDataAdapter("SELECT * From users", con)
    Private dt_s As New DataSet
    Dim x As DialogResult


    Private Sub Guna2CircleButton1_Click(sender As Object, e As EventArgs) Handles Guna2CircleButton1.Click
        Dashboard.Show()
        Me.Close()
    End Sub

    Private Sub Client_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        rounderCorners(Me)
        con.Open()
        dt_a.Fill(dt_s, "users")
        GCLIENT.DataSource = dt_s.Tables("users")
        con.Close()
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