Imports MySql.Data.MySqlClient
Public Class ToolsForm
    Dim mysqlconn As MySqlConnection
    Dim datatable As New DataTable
    Dim rowcount As Integer
    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        TextBox4.Visible = True
        DateTimePicker4.Visible = False
        Button6.Visible = False
        Button7.Visible = False
        Button8.Visible = False
        TextBox5.Visible = True
        ComboBox1.Visible = False
        GroupBox2.BackColor = Color.LemonChiffon
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        TextBox4.Visible = False
        DateTimePicker4.Visible = True
        Button8.Visible = True
        Button7.Visible = True
        Button6.Visible = False
        TextBox5.Visible = False
        ComboBox1.Visible = True
        FindSupplier()
        GroupBox2.BackColor = Color.Aquamarine
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        TextBox4.Visible = False
        DateTimePicker4.Visible = True
        Button6.Visible = True
        Button7.Visible = True
        Button8.Visible = False
        TextBox5.Visible = True
        ComboBox1.Visible = False
        GroupBox2.BackColor = Color.LightGreen
    End Sub
    Private Sub LoadData()
        Dim dataadpater As New MySqlDataAdapter
        Dim bsource As New BindingSource
        Dim bsource2 As New BindingSource
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.companytools"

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
        TextBox2.Text = DataGridView1.RowCount
    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        TextBox8.Text = ""
        Dim i As Integer
        i = DataGridView1.CurrentRow.Index

        Label6.Text = DataGridView1.Item(0, i).Value
        TextBox4.Text = DataGridView1.Item(1, i).Value
        TextBox9.Text = DataGridView1.Item(2, i).Value
        TextBox6.Text = DataGridView1.Item(3, i).Value
        ComboBox2.Text = DataGridView1.Item(4, i).Value
        TextBox12.Text = DataGridView1.Item(5, i).Value
        TextBox10.Text = DataGridView1.Item(6, i).Value
        TextBox7.Text = DataGridView1.Item(7, i).Value
        TextBox5.Text = DataGridView1.Item(8, i).Value
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        If MsgBox("ARE YOU SURE YOU WANT TO INSERTING THIS DATA?", MsgBoxStyle.OkCancel, "Confirm Inserting...") = MsgBoxResult.Ok Then
            foundRowCount()
            InsertingData()
            TextBox4.Visible = True
            DateTimePicker4.Visible = False
            Button6.Visible = False
            Button7.Visible = False
            Button8.Visible = False
            TextBox5.Visible = True
            ComboBox1.Visible = False
            GroupBox2.BackColor = Color.LemonChiffon
            MessageBox.Show("Saved")
        End If
    End Sub


    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        If MsgBox("ARE YOU SURE YOU WANT TO SAVE CHANGE?", MsgBoxStyle.OkCancel, "Confirm CHANGE!") = MsgBoxResult.Ok Then
            EditingData()
            TextBox4.Visible = True
            DateTimePicker4.Visible = False
            Button6.Visible = False
            Button7.Visible = False
            Button8.Visible = False
            GroupBox2.BackColor = Color.LemonChiffon
            MessageBox.Show("CHANG SAVED")
        End If
    End Sub
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If MsgBox("ARE YOU SURE YOU WANT TO DELETE THIS DATA??!!", MsgBoxStyle.OkCancel, "Confirm DELETE!") = MsgBoxResult.Ok Then
            Dim reader As MySqlDataReader
            Dim command As MySqlCommand
            Try
                mysqlconn.Open()
                Dim quary As String
                quary = "UPDATE `markoom`.`companytools` SET `Tools` = 0, `Quantity` =0,`Unit` =0,`PriceTL` = 0, `PriceUSD` = 0, `Suppliers` = 0 WHERE (`No` = '" & Label6.Text & "');
"
                command = New MySqlCommand(quary, mysqlconn)
                reader = command.ExecuteReader
                mysqlconn.Close()

            Catch ex As Exception
                MessageBox.Show(ex.Message)
            Finally
                mysqlconn.Dispose()
            End Try
        End If
        LoadData()

    End Sub
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        Dim searchview As New DataView(datatable)
        searchview.RowFilter = String.Format("Tools like '%{0}%'", TextBox1.Text)
        DataGridView1.DataSource = searchview

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If RadioButton2.Checked = True Then
            SearchInDate()
        Else
            LoadData()

        End If
    End Sub
    Private Sub FindSupplier()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        ComboBox1.Items.Clear()

        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT * FROM markoom.suppliers group by SupplierName"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                Dim dataname = reader.GetString("SupplierName")
                ComboBox1.Items.Add(dataname)
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub
    Private Sub InsertingData()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        TextBox7.Text = Replace(TextBox7.Text, ",", ".")
        TextBox8.Text = Replace(TextBox8.Text, ",", ".")
        TextBox10.Text = Replace(TextBox10.Text, ",", ".")
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "insert into markoom.companytools(No,Date,Tools,Quantity,Unit,PriceTL,PriceUSD,KDV,Suppliers) VALUE ('" & rowcount & "','" & DateTimePicker4.Text & "','" & TextBox9.Text & "','" & TextBox6.Text & "','" & ComboBox2.Text & "','" & TextBox12.Text & "','" & TextBox7.Text & "','" & TextBox10.Text & "','" & ComboBox1.Text & "')"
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
    Private Sub foundRowCount()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT count(*) from markoom.companytools"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                rowcount = reader.GetInt32("count(*)")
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
        TextBox7.Text = Replace(TextBox7.Text, ",", ".")
        TextBox8.Text = Replace(TextBox8.Text, ",", ".")
        TextBox10.Text = Replace(TextBox10.Text, ",", ".")
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "UPDATE `markoom`.`companytools` SET `Date` = '" & DateTimePicker4.Text & "', `Tools` = '" & TextBox9.Text & "',`Quantity` = '" & TextBox6.Text & "',`Unit` = '" & ComboBox2.Text & "', `PriceTL` = '" & TextBox12.Text & "', `PriceUSD` = '" & TextBox7.Text & "',`KDV` = '" & TextBox10.Text & "', `Suppliers` = '" & TextBox5.Text & "' WHERE (`No` = '" & Label6.Text & "');
"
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


    Private Sub SearchInDate()

        Dim dataadpater As New MySqlDataAdapter
        Dim bsource As New BindingSource
        Dim bsource2 As New BindingSource
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.companytools where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"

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
        TextBox2.Text = DataGridView1.RowCount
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
    Private Sub FindUnit()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        ComboBox1.Items.Clear()

        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT * FROM markoom.companytools group by Unit"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                Dim dataname = reader.GetString("Unit")
                ComboBox2.Items.Add(dataname)
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub

    Private Sub ToolsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mysqlconn = New MySqlConnection
        mysqlconn.ConnectionString = "Server=localhost;User Id=root; Password=zakihussen"
        LoadData()
        RadioButton1.Checked = True
        FindUnit()

    End Sub

    Private Sub TextBox8_TextChanged(sender As Object, e As EventArgs) Handles TextBox8.TextChanged

        If IsNumeric(TextBox8.Text) And IsNumeric(TextBox6.Text) Then
            Dim A = TextBox8.Text
            A = Replace(A, ",", ".")
            Dim kdv As Decimal = A * TextBox3.Text / 100
            Dim C As Double = A + kdv
            TextBox11.Text = C
            TextBox10.Text = kdv * TextBox6.Text
        End If

        If IsNumeric(TextBox11.Text) And IsNumeric(TextBox6.Text) Then
            Dim F As Double = TextBox11.Text
            Dim G As Decimal = TextBox6.Text
            Dim J As Double = F * G
            TextBox12.Text = J

        End If

    End Sub

    Private Sub TextBox6_TextChanged(sender As Object, e As EventArgs) Handles TextBox6.TextChanged
        If IsNumeric(TextBox8.Text) And IsNumeric(TextBox6.Text) Then
            Dim A = TextBox8.Text
            A = Replace(A, ",", ".")
            Dim kdv As Decimal = A * TextBox3.Text / 100
            Dim C As Double = A + kdv
            TextBox11.Text = C
            TextBox10.Text = kdv * TextBox6.Text
        End If

        If IsNumeric(TextBox11.Text) And IsNumeric(TextBox6.Text) Then
            Dim F As Double = TextBox11.Text
            Dim G As Decimal = TextBox6.Text
            Dim J As Double = F * G
            TextBox12.Text = J

        End If

    End Sub
End Class