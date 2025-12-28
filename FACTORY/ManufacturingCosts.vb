Imports MySql.Data.MySqlClient
Public Class ManufacturingCosts
    Dim mysqlconn As MySqlConnection
    Dim datatable As New DataTable
    Dim rowcount As Integer
    Private Sub ManufacturingCosts_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mysqlconn = New MySqlConnection
        mysqlconn.ConnectionString = "Server=localhost;User Id=root; Password=zakihussen"
        RadioButton1.Checked = True
        ComboBox2.SelectedIndex = 0
        ImportWorkOrder()
        ImportManufacturer()
        ComboBox3.SelectedIndex = 0
        RadioButton3.Checked = True
        FindSupplier()

    End Sub
    Private Sub ImportWorkOrder()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        ComboBox1.Items.Clear()

        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT * FROM markoom.workorder group by WorkOrderCode"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                Dim dataname = reader.GetString("WorkOrderCode")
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
    Private Sub ImportManufacturer()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand

        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT * FROM markoom.manufacturingcosts group by Manufacturer"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                Dim dataname = reader.GetString("Manufacturer")
                ComboBox3.Items.Add(dataname)
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub
    Private Sub Button1_Click() Handles Button1.Click
        If RadioButton1.Checked And ((ComboBox2.SelectedIndex = 0 And RadioButton3.Checked) Or (RadioButton4.Checked And ComboBox3.SelectedIndex = 0)) Then
            RecorMevcut()
        ElseIf RadioButton2.Checked And ((ComboBox2.SelectedIndex = 0 And RadioButton3.Checked) Or (RadioButton4.Checked And ComboBox3.SelectedIndex = 0)) Then
            RecordSearchInDate()
        ElseIf RadioButton1.Checked And ComboBox2.SelectedIndex > 0 And RadioButton3.Checked Then
            RecordSearchInWorkOrder()
        ElseIf RadioButton2.Checked And ComboBox2.SelectedIndex > 0 And RadioButton3.Checked Then
            RecordSearchInDateAndWorkOrder()


        ElseIf RadioButton1.Checked And ComboBox3.SelectedIndex > 0 And RadioButton4.Checked Then
            RecordSearchInManufacturer()
        ElseIf RadioButton2.Checked And ComboBox3.SelectedIndex > 0 And RadioButton4.Checked Then
            RecordSearchInDateAndManufacturer()
        End If
        ItemTotalPrice()
    End Sub
    Private Sub RecorMevcut()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.manufacturingcosts ORDER BY Date desc;"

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
        TextBox2.Text = DataGridView1.RowCount
    End Sub
    Private Sub FindSupplier()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT * FROM markoom.manufacturingcosts group by Manufacturer"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                Dim dataname = reader.GetString("Manufacturer")
                ComboBox4.Items.Add(dataname)
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub
    Private Sub RecordSearchInDate()

        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.manufacturingcosts where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"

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
        TextBox2.Text = DataGridView1.RowCount
    End Sub
    Private Sub RecordSearchInWorkOrder()

        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.manufacturingcosts where WorkOrder='" & ComboBox2.Text & "'"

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
        TextBox2.Text = DataGridView1.RowCount
    End Sub
    Private Sub RecordSearchInDateAndWorkOrder()

        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.manufacturingcosts where WorkOrder='" & ComboBox2.Text & "' and date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"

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
        TextBox2.Text = DataGridView1.RowCount
    End Sub
    Private Sub RecordSearchInManufacturer()

        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.manufacturingcosts where Manufacturer='" & ComboBox3.Text & "'"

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
        TextBox2.Text = DataGridView1.RowCount
    End Sub
    Private Sub RecordSearchInDateAndManufacturer()

        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.manufacturingcosts where Manufacturer='" & ComboBox3.Text & "' and date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"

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
        TextBox2.Text = DataGridView1.RowCount
    End Sub
    Private Sub ItemTotalPrice()
        If DataGridView1.RowCount > 0 Then
            Dim TotalPrice As Integer = 0
            For index As Integer = 0 To DataGridView1.RowCount - 1
                TotalPrice += Convert.ToInt32(DataGridView1.Rows(index).Cells(4).Value)
            Next
            TextBox10.Text = TotalPrice
        End If
    End Sub
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        Dim searchview As New DataView(datatable)
        searchview.RowFilter = String.Format("ManufacturedItem like '%{0}%'", TextBox1.Text)
        DataGridView1.DataSource = searchview
    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick

        Dim i As Integer
        i = DataGridView1.CurrentRow.Index
        Label13.Text = DataGridView1.Item(0, i).Value
        DateTimePicker3.Text = DataGridView1.Item(1, i).Value
        TextBox3.Text = DataGridView1.Item(2, i).Value
        TextBox4.Text = DataGridView1.Item(3, i).Value
        TextBox5.Text = DataGridView1.Item(4, i).Value
        ComboBox4.Text = DataGridView1.Item(5, i).Value
        ComboBox1.Text = DataGridView1.Item(6, i).Value
        ComboBox5.Text = DataGridView1.Item(7, i).Value
    End Sub
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        If MsgBox("ARE YOU SURE YOU WANT TO SAVE THIS DATA??!!
                      `-manufactured Items:` = '" & TextBox3.Text & "'                                   
                 `WorkOrderCode` = '" & ComboBox1.Text & "'", MsgBoxStyle.OkCancel, "Confirm NEW ADD!") = MsgBoxResult.Ok Then
            FindRowCountRec()
            InsertRecord()
            RecorMevcut()
            MessageBox.Show("NEW manufactured SAVED")
        End If
        Panel1.Visible = False
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Panel1.Visible = True
        Panel2.Visible = False
    End Sub
    Private Sub FindRowCountRec()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT max(No) FROM markoom.manufacturingcosts;"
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
    Private Sub InsertRecord()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "insert into markoom.manufacturingcosts(No,Date,ManufacturedItem,Quantity,ManufactureCosts,Manufacturer,WorkOrder,Machine) VALUE ('" & rowcount & "','" & DateTimePicker3.Text & "','" & TextBox3.Text & "','" & TextBox4.Text & "','" & TextBox5.Text & "','" & ComboBox4.Text & "','" & ComboBox1.Text & "','" & ComboBox5.Text & "')"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try

    End Sub
    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        If MsgBox("ARE YOU SURE YOU WANT TO SAVE EDITING??!!
                      `-manufactured Items:` = '" & TextBox3.Text & "'                                   
                 `WorkOrderCode` = '" & ComboBox1.Text & "'", MsgBoxStyle.OkCancel, "Confirm NEW EDIT!") = MsgBoxResult.Ok Then
            EditRecord()
            RecorMevcut()
            MessageBox.Show("NEW manufactured EDITED")
        End If
        Panel2.Visible = False
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Panel1.Visible = False
        Panel2.Visible = True
    End Sub
    Private Sub EditRecord()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "UPDATE `markoom`.`manufacturingcosts` SET `Date` = '" & DateTimePicker3.Text & "', ManufacturedItem= '" & TextBox3.Text & "', Quantity= '" & TextBox4.Text & "',ManufactureCosts= '" & TextBox5.Text & "',Manufacturer= '" & ComboBox4.Text & "',WorkOrder= '" & ComboBox1.Text & "',Machine= '" & ComboBox5.Text & "' WHERE (`No` = '" & Label13.Text & "');"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Panel1.Visible = False
        Panel2.Visible = False
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Panel1.Visible = False
        Panel2.Visible = False
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If MsgBox("ARE YOU SURE YOU WANT TO DELETE??!!
                      `-manufactured Items:` = '" & TextBox3.Text & "'                                   
                 `WorkOrderCode` = '" & ComboBox1.Text & "'", MsgBoxStyle.OkCancel, "Confirm DELETE!") = MsgBoxResult.Ok Then
            Dim reader As MySqlDataReader
            Dim command As MySqlCommand
            Try
                mysqlconn.Open()
                Dim quary As String
                quary = "DELETE FROM `markoom`.`manufacturingcosts` WHERE (`No` = '" & Label13.Text & "');"
                command = New MySqlCommand(quary, mysqlconn)
                reader = command.ExecuteReader
                mysqlconn.Close()

            Catch ex As Exception
                MessageBox.Show(ex.Message)
            Finally
                mysqlconn.Dispose()
            End Try
        End If
        RecorMevcut()

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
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

    Private Sub RadioButton3_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton3.CheckedChanged
        If RadioButton3.Checked Then
            RadioButton3.BackColor = Color.GreenYellow
            RadioButton4.BackColor = Color.LightGray
        Else
            RadioButton3.BackColor = Color.LightGray
            RadioButton4.BackColor = Color.GreenYellow
        End If
    End Sub


    Private Sub ImportMachineName()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand

        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT Machine FROM markoom.manufacturingcosts where WorkOrder='" & ComboBox1.Text & "' group by Machine"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                Dim dataname = reader.GetString("Machine")
                ComboBox5.Items.Add(dataname)
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        ComboBox5.Items.Clear()

        ImportMachineName()
    End Sub
End Class