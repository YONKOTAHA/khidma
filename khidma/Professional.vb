Imports MySql.Data.MySqlClient
Imports Microsoft.VisualBasic.ApplicationServices
Imports Microsoft.Win32
Imports System.Drawing.Image
Imports System.IO

Public Class Professional

    Dim con As New MySqlConnection
    Dim sqlcmd As New MySqlCommand
    Dim sql_r As MySqlDataReader
    Dim sql_a As New MySqlDataAdapter
    Dim sql_table As New DataTable

    Dim server As String = "localhost"
    Dim username As String = "root"
    Dim password As String = "root"
    Dim database As String = "khidma"

    Private bitmap As Bitmap
    Private Sub ConnectTo()
        con.ConnectionString = "server =" + server + ";" + "user id =" + username + ";" _
            + "password =" + password + ";" + "database =" + database
        con.Open()
        sqlcmd.Connection = con
        sqlcmd.CommandText = "SELECT * From khidma.users"
        sql_r = sqlcmd.ExecuteReader
        sql_table.Load(sql_r)
        GPOFESSIONAL.DataSource = sql_table
        sql_r.Close()
        con.Close()
    End Sub
    Private Sub Professional_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConnectTo()
    End Sub
    Private Sub Guna2CircleButton1_Click(sender As Object, e As EventArgs) Handles Guna2CircleButton1.Click
        Dashboard.Show()
        Me.Close()
    End Sub
End Class