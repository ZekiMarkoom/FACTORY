Imports MySql.Data.MySqlClient
Public Class WorkOrderFormvb
    Dim mysqlconn As MySqlConnection
    Dim datatable As New DataTable
    Dim rowcount As Integer
    Private Sub WorkOrderFormvb_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mysqlconn = New MySqlConnection
        mysqlconn.ConnectionString = "Server=localhost;User Id=root; Password=zakihussen"
        LoadData()

    End Sub

    Private Sub LoadData()
        Dim dataadpater As New MySqlDataAdapter
        Dim bsource As New BindingSource
        Dim bsource2 As New BindingSource
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT WorkOrderCode FROM markoom.workorder;"

        Try
            mysqlconn.Open()
            command = New MySqlCommand(query, mysqlconn)
            dataadpater.SelectCommand = command
            datatable.Clear()
            dataadpater.Fill(datatable)
            'bsource.DataSource = datatable
            DataGridView1.DataSource = datatable 'or bsource'
            'dataadpater.Update(datatable)
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick

        Dim i As Integer
        i = DataGridView1.CurrentRow.Index

        TextBox1.Text = DataGridView1.Item(0, i).Value

        System.Threading.Thread.Sleep(500)

        WriteDATA()
    End Sub
    Private Sub WriteDATA()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT No,WorkOrderDate,Details FROM markoom.workorder WHERE (`WorkOrderCode` = '" & TextBox1.Text & "'); "
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                Dim Number = reader.GetString("No")
                Dim OrderDate = reader.GetString("WorkOrderDate")
                Dim OrderDetails = reader.GetString("Details")
                Label5.Text = Number
                DateTimePicker1.Text = OrderDate
                RichTextBox1.Text = OrderDetails
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        GroupBox1.BackColor = Color.DarkKhaki
        Button12.Visible = True
        Button15.Visible = True
        Button4.Visible = False

    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        GroupBox1.BackColor = Color.Snow
        Button12.Visible = False
        Button15.Visible = False
        Button4.Visible = False
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        GroupBox1.BackColor = Color.PaleGreen
        Button12.Visible = True
        Button15.Visible = False
        Button4.Visible = True
    End Sub
    Private Sub foundRowCount()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT max(No) FROM markoom.workorder;"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                rowcount = reader.GetInt32("max(No)") + 1
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub
    Private Sub EditingData()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "UPDATE `markoom`.`workorder` SET `WorkOrderDate` = '" & DateTimePicker1.Text & "', `Details` = '" & RichTextBox1.Text & "' WHERE (`WorkOrderCode` = '" & TextBox1.Text & "');"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
        LoadData()

    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If MsgBox("ARE YOU SURE YOU WANT TO DELETE THIS DATA??!!
                                        `WorkOrderCode` = '" & TextBox1.Text & "'", MsgBoxStyle.OkCancel, "Confirm DELETE!") = MsgBoxResult.Ok Then
            Dim reader As MySqlDataReader
            Dim command As MySqlCommand
            Try
                mysqlconn.Open()
                Dim quary As String

                quary = "DELETE FROM `markoom`.`workorder` WHERE (`WorkOrderCode` = '" & TextBox1.Text & "');"
                command = New MySqlCommand(quary, mysqlconn)
                reader = command.ExecuteReader
                mysqlconn.Close()

            Catch ex As Exception
                MessageBox.Show(ex.Message)
            Finally
                mysqlconn.Dispose()
            End Try
            MessageBox.Show("Project Deleted")
        End If
        LoadData()
    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        If MsgBox("ARE YOU SURE YOU WANT TO editing THIS DATA??!!
                                        `WorkOrderCode` = '" & TextBox1.Text & "'", MsgBoxStyle.OkCancel, "Confirm Edit!") = MsgBoxResult.Ok Then

            EditingData()
            MessageBox.Show("Project Editing")
        End If
        GroupBox1.BackColor = Color.Snow
        Button12.Visible = False
        Button15.Visible = False
        Button4.Visible = False
        LoadData()
    End Sub
    Private Sub insertNewProject()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "insert into markoom.workorder(No,WorkOrderCode,WorkOrderDate,Details) VALUE ('" & rowcount & "','" & TextBox1.Text & "','" & DateTimePicker1.Text & "','" & RichTextBox1.Text & "')"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
        LoadData()

    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If MsgBox("ARE YOU SURE YOU WANT TO SAVE THIS DATA??!!
                                        `WorkOrderCode` = '" & TextBox1.Text & "'", MsgBoxStyle.OkCancel, "Confirm NEW ADD!") = MsgBoxResult.Ok Then
            foundRowCount()
            insertNewProject()
            MessageBox.Show("NEW Project SAVED")
        End If
        GroupBox1.BackColor = Color.Snow
        Button12.Visible = False
        Button15.Visible = False
        Button4.Visible = False

    End Sub
End Class