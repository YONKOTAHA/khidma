Imports MySql.Data.MySqlClient

Public Class Client

    Private con As New MySqlConnection("server=localhost;port=3306;database=khidma;uid=root;password=root")
    Private dt_a As New MySqlDataAdapter("SELECT * From users", con)
    Private dt_s As New DataSet
    Dim x As DialogResult


    Private Sub Guna2CircleButton1_Click(sender As Object, e As EventArgs) Handles Guna2CircleButton1.Click
        Dashboard.Show()
        Me.Close()
    End Sub

    Private Sub Client_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        con.Open()
        dt_a.Fill(dt_s, "users")
        GCLIENT.DataSource = dt_s.Tables("users")
        con.Close()
    End Sub
End Class