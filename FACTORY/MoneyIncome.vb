Imports MySql.Data.MySqlClient
Public Class MoneyIncome
    Dim mysqlconn As MySqlConnection
    Dim datatable As New DataTable
    Dim rowcount As Integer
    Private Sub MoneyIncome_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mysqlconn = New MySqlConnection
        mysqlconn.ConnectionString = "Server=localhost;User Id=root; Password=zakihussen"
        FindRowCount()

    End Sub
    Private Sub FindRowCount()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT max(No) FROM markoom.moneyincome;"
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
    Private Sub LoadData()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        Dim reader As MySqlDataReader
        query = "SELECT * FROM markoom.moneyincome where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"

        Try
            mysqlconn.Open()
            command = New MySqlCommand(query, mysqlconn)
            dataadpater.SelectCommand = command
            datatable.Clear()
            dataadpater.Fill(datatable)
            DataGridView1.DataSource = datatable
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
        TextBox8.Text = DataGridView1.RowCount
        Dim query2 As String
        query2 = "SELECT sum(TotalTL) FROM markoom.moneyincome  where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"

        Try
            mysqlconn.Open()
            command = New MySqlCommand(query2, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                TextBox5.Text = reader.GetDecimal("sum(TotalTL)")
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try

        Dim query3 As String
        query3 = "SELECT sum(Dollar) FROM markoom.moneyincome  where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"
        Try
            mysqlconn.Open()
            command = New MySqlCommand(query3, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                TextBox6.Text = reader.GetDecimal("sum(Dollar)")
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try

        Dim query4 As String

        query4 = "SELECT sum(Euro) FROM markoom.moneyincome  where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"
        Try
            mysqlconn.Open()
            command = New MySqlCommand(query4, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                TextBox7.Text = reader.GetDecimal("sum(Euro)")
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Button4.Visible = True
        Button12.Visible = True
        Button6.Visible = False
        Panel1.BackColor = Color.MediumSpringGreen
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        Button4.Visible = False
        Button12.Visible = False
        Button6.Visible = False
        Panel1.BackColor = Color.Azure
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Button4.Visible = False
        Button12.Visible = True
        Button6.Visible = True
        Panel1.BackColor = Color.MistyRose
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        TextBox1.Text = Replace(TextBox1.Text, ",", ".")
        TextBox2.Text = Replace(TextBox2.Text, ",", ".")
        TextBox3.Text = Replace(TextBox3.Text, ",", ".")
        If MsgBox("ARE YOU SURE YOU WANT editing??!!
                                       ", MsgBoxStyle.OkCancel, "Confirm editing!") = MsgBoxResult.Ok Then

            EditingData()
            MessageBox.Show("Saved")
            Button4.Visible = False
            Button12.Visible = False
            Button6.Visible = False
            Panel1.BackColor = Color.Azure
            LoadData()
        End If
    End Sub
    Private Sub EditingData()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "UPDATE `markoom`.`moneyincome` SET `Date` = '" & DateTimePicker3.Text & "', `Euro` = '" & TextBox2.Text & "' , `Dollar` = '" & TextBox1.Text & "',`Exchange` = '" & TextBox3.Text & "',`TotalTL` = '" & TextBox4.Text & "',`Note` = '" & RichTextBox1.Text & "' WHERE (`No` = '" & Label2.Text & "');"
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
        TextBox1.Text = Replace(TextBox1.Text, ",", ".")
        TextBox2.Text = Replace(TextBox2.Text, ",", ".")
        TextBox3.Text = Replace(TextBox3.Text, ",", ".")
        If MsgBox("ARE YOU SURE YOU WANT TO SAVE THIS DATA??!!
                                        ", MsgBoxStyle.OkCancel, "Confirm NEW ADD!") = MsgBoxResult.Ok Then

            FindRowCount()
            NewInsert()
            MessageBox.Show("Saved")
            Button4.Visible = False
            Button12.Visible = False
            Button6.Visible = False
            Panel1.BackColor = Color.Azure
            LoadData()
        End If
    End Sub
    Private Sub NewInsert()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "insert into markoom.moneyincome(No,Date,Euro,Dollar,Exchange,TotalTL,Note) VALUE ('" & rowcount & "','" & DateTimePicker3.Text & "','" & TextBox2.Text & "','" & TextBox1.Text & "','" & TextBox3.Text & "','" & TextBox4.Text & "','" & RichTextBox1.Text & "')"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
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

        Label2.Text = DataGridView1.Item(0, i).Value
        DateTimePicker3.Text = DataGridView1.Item(1, i).Value
        TextBox2.Text = DataGridView1.Item(2, i).Value
        TextBox1.Text = DataGridView1.Item(3, i).Value
        TextBox3.Text = DataGridView1.Item(4, i).Value
        TextBox4.Text = DataGridView1.Item(5, i).Value
        RichTextBox1.Text = DataGridView1.Item(6, i).Value
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If MsgBox("ARE YOU SURE YOU WANT TO DELETE THIS DATA??!!
                                       ", MsgBoxStyle.OkCancel, "Confirm DELETE!") = MsgBoxResult.Ok Then
            Dim reader As MySqlDataReader
            Dim command As MySqlCommand
            Try
                mysqlconn.Open()
                Dim quary As String

                quary = "DELETE FROM `markoom`.`moneyincome` WHERE (`No` = '" & Label2.Text & "');"
                command = New MySqlCommand(quary, mysqlconn)
                reader = command.ExecuteReader
                mysqlconn.Close()

            Catch ex As Exception
                MessageBox.Show(ex.Message)
            Finally
                mysqlconn.Dispose()
            End Try
            MessageBox.Show("Data Deleted")
        End If
        LoadData()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadData()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Dim appxl As Object
        Dim row, col As Integer
        appxl = CreateObject("Excel.Application")
        appxl.workbooks.add()
        appxl.visible = True
        Try
            For col = 0 To DataGridView1.ColumnCount - 1
                appxl.ActiveSheet.cells(1, col + 1).value = DataGridView1.Columns(col).HeaderText

            Next
            For row = 0 To DataGridView1.RowCount - 1
                For col = 0 To DataGridView1.ColumnCount - 1
                    If IsNumeric(DataGridView1.Item(col, row).Value) Then
                        appxl.ActiveSheet.cells(row + 2, col + 1).value = CDbl(DataGridView1.Item(col, row).Value)
                    Else
                        appxl.ActiveSheet.cells(row + 2, col + 1).value = DataGridView1.Item(col, row).Value

                    End If
                Next
            Next
        Catch ex As Exception

        End Try
    End Sub
End Class