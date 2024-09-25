Imports System.IO
Imports System.Security.Cryptography
Imports MySql.Data.MySqlClient
Imports System.Drawing.Image


Public Class Client

    Private con As New MySqlConnection("server=localhost;port=3306;database=khidma;uid=root;password=")
    Private dt_a As New MySqlDataAdapter("SELECT * From users WHERE user_type = 'client'", con)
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
        GCLIENTT.DataSource = dt_s.Tables("users")
        con.Close()

        For s = 0 To Me.GCLIENTT.RowCount - 2
            CID_CLIENT.Items.Add(Me.GCLIENTT.Item(0, s).Value)
        Next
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

    Private Sub PICTURE_CLIENT_Click(sender As Object, e As EventArgs) Handles PICTURE_CLIENT.Click
        Me.OpenFileDialog1.FileName = Nothing
        Me.OpenFileDialog1.ShowDialog()
        If Not Me.OpenFileDialog1.FileName = Nothing Then
            Me.PICTURE_CLIENT.ImageLocation = Me.OpenFileDialog1.FileName
        End If
    End Sub

    'Convert to image function
    Public Function convertToimage(ByVal data() As Byte) As Image
        Dim stream As New MemoryStream(data)
        Return Image.FromStream(stream)
    End Function

    Private Sub GCLIENT_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles GCLIENTT.CellContentClick
        Dim ligneencours As Integer
        ligneencours = GCLIENTT.CurrentRow.Index
        CID_CLIENT.Text = GCLIENTT.Item(0, ligneencours).Value
        TNAME_C.Text = GCLIENTT.Item(1, ligneencours).Value
        TYPE_CLIENT.Text = GCLIENTT.Item(4, ligneencours).Value
    End Sub

    Private Sub BTN_SEARCH_Click(sender As Object, e As EventArgs) Handles BTN_SEARCH.Click

        Dim sw As Integer = 0
        For s = 0 To Me.GCLIENTT.RowCount - 2
            If CID_CLIENT.Text = Me.GCLIENTT.Item(0, s).Value Then
                sw = 1
                TNAME_C.Text = Me.GCLIENTT.Item(1, s).Value
                TYPE_CLIENT.Text = Me.GCLIENTT.Item(4, s).Value
            End If
        Next

        If sw = 0 Then
            MsgBox("ID Introuvable", MsgBoxStyle.Critical)
        End If
    End Sub
End Class