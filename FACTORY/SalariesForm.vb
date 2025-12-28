Imports MySql.Data.MySqlClient
Public Class SalariesForm
    Dim mysqlconn As MySqlConnection
    Dim datatable As New DataTable
    Dim rowcount As Integer
    Private Sub SalariesForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mysqlconn = New MySqlConnection
        mysqlconn.ConnectionString = "Server=localhost;User Id=root; Password=zakihussen"
        RadioButton1.Checked = True
        ComboBox2.SelectedIndex = 0
        FindPaymentFor()
        FindPersonalName()
        LoadData()
    End Sub
    Private Sub LoadData()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.salaries ORDER BY Date desc;"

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
        TextBox3.Text = DataGridView1.RowCount
    End Sub
    Private Sub FindPaymentFor()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT * FROM markoom.salaries group by PaymentFor"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                Dim dataname = reader.GetString("PaymentFor")
                ComboBox1.Items.Add(dataname)
                ComboBox2.Items.Add(dataname)
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub
    Private Sub FindPersonalName()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT * FROM markoom.salaries group by PersonalName"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                Dim dataname = reader.GetString("PersonalName")
                ComboBox3.Items.Add(dataname)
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
        GroupBox1.BackColor = Color.LightCyan
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Button4.Visible = False
        Button12.Visible = True
        Button6.Visible = True
        GroupBox1.BackColor = Color.Bisque
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        Button4.Visible = False
        Button12.Visible = False
        Button6.Visible = False
        GroupBox1.BackColor = Color.Lavender
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If MsgBox("ARE YOU SURE YOU WANT TO SAVE THIS DATA??!!
                                        `Personal Name` = '" & ComboBox3.Text & "'
                                           `Sent Amount` = '" & TextBox2.Text & "'", MsgBoxStyle.OkCancel, "Confirm NEW ADD!") = MsgBoxResult.Ok Then

            FindRowNumber()
            NewInsert()
            MessageBox.Show("Saved")
            Button4.Visible = False
            Button12.Visible = False
            Button6.Visible = False
            GroupBox1.BackColor = Color.Lavender
            LoadData()
        End If
    End Sub
    Private Sub FindRowNumber()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT max(No) FROM markoom.salaries;"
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
    Private Sub NewInsert()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "insert into markoom.salaries(No,Date,PersonalName,PaymentFor,PaymentAmount,Note) VALUE ('" & rowcount & "','" & DateTimePicker3.Text & "','" & ComboBox3.Text & "','" & ComboBox1.Text & "','" & TextBox2.Text & "','" & RichTextBox1.Text & "')"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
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
            quary = "UPDATE `markoom`.`salaries` SET `Date` = '" & DateTimePicker3.Text & "', `PersonalName` = '" & ComboBox3.Text & "' , `PaymentFor` = '" & ComboBox1.Text & "',`PaymentAmount` = '" & TextBox2.Text & "',`Note` = '" & RichTextBox1.Text & "' WHERE (`No` = '" & Label3.Text & "');"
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
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick

        Dim i As Integer
        i = DataGridView1.CurrentRow.Index

        Label3.Text = DataGridView1.Item(0, i).Value
        DateTimePicker3.Text = DataGridView1.Item(1, i).Value
        ComboBox3.Text = DataGridView1.Item(2, i).Value
        ComboBox1.Text = DataGridView1.Item(3, i).Value
        TextBox2.Text = DataGridView1.Item(4, i).Value
        RichTextBox1.Text = DataGridView1.Item(5, i).Value
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        If MsgBox("ARE YOU SURE YOU WANT editing??!!
                                        `Personal Name` = '" & ComboBox3.Text & "'
                                           `Sent Amount` = '" & TextBox2.Text & "'", MsgBoxStyle.OkCancel, "Confirm editing!") = MsgBoxResult.Ok Then

            EditingData()
            MessageBox.Show("Saved")
            Button4.Visible = False
            Button12.Visible = False
            Button6.Visible = False
            GroupBox1.BackColor = Color.Lavender
            LoadData()
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If MsgBox("ARE YOU SURE YOU WANT TO DELETE THIS DATA??!!
                                        `Personal Name` = '" & ComboBox3.Text & "'
                                           `Sent Amount` = '" & TextBox2.Text & "'", MsgBoxStyle.OkCancel, "Confirm DELETE!") = MsgBoxResult.Ok Then
            Dim reader As MySqlDataReader
            Dim command As MySqlCommand
            Try
                mysqlconn.Open()
                Dim quary As String

                quary = "DELETE FROM `markoom`.`salaries` WHERE (`No` = '" & Label3.Text & "');"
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
        If RadioButton1.Checked And ComboBox2.SelectedIndex = 0 Then
            LoadData()
        ElseIf RadioButton2.Checked And ComboBox2.SelectedIndex = 0 Then
            SearchInDate()
        ElseIf RadioButton1.Checked And ComboBox2.SelectedIndex > 0 Then
            SearchInType()
        ElseIf RadioButton2.Checked And ComboBox2.SelectedIndex > 0 Then
            SearchInDateAndType()
        End If
    End Sub
    Private Sub SearchInDate()

        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.salaries where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"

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
        TextBox3.Text = DataGridView1.RowCount
    End Sub
    Private Sub SearchInType()

        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.salaries where PaymentFor='" & ComboBox2.Text & "'"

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
        TextBox3.Text = DataGridView1.RowCount
    End Sub
    Private Sub SearchInDateAndType()

        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.salaries where PaymentFor='" & ComboBox2.Text & "' and date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"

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
        TextBox3.Text = DataGridView1.RowCount
    End Sub
    Private Sub TextBox4_TextChanged(sender As Object, e As EventArgs) Handles TextBox4.TextChanged
        Dim searchview As New DataView(datatable)
        searchview.RowFilter = String.Format("PersonalName like '%{0}%'", TextBox4.Text)
        DataGridView1.DataSource = searchview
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

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked = True Then
            RadioButton1.BackColor = Color.Cyan
            RadioButton2.BackColor = Color.Transparent
        Else
            RadioButton1.BackColor = Color.Transparent
            RadioButton2.BackColor = Color.Cyan
        End If
    End Sub
End Class