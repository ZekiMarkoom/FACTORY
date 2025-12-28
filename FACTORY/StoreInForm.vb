Imports MySql.Data.MySqlClient
Public Class StoreInForm
    Dim mysqlconn As MySqlConnection
    Dim datatable As New DataTable
    Dim datatable2 As New DataTable
    Dim rowcount As Integer
    Dim rowcountRec As Integer
    Private Sub StoreInForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mysqlconn = New MySqlConnection
        mysqlconn.ConnectionString = "Server=localhost;User Id=root; Password=zakihussen"
        ComboBox4.SelectedIndex = 0
        RadioButton1.Checked = True
        FindSupplier()
        ComboBox3.SelectedIndex = 0
        System.Threading.Thread.Sleep(1000)
        FindUnit()
    End Sub
    Private Sub Button1_Click() Handles Button1.Click
        If RadioButton1.Checked And ComboBox4.SelectedIndex = 0 Then
            RecordLoadData()
        ElseIf RadioButton2.Checked And ComboBox4.SelectedIndex = 0 Then
            RecordSearchInDate()
        ElseIf RadioButton1.Checked And ComboBox4.SelectedIndex > 0 Then
            RecordSearchSupplier()
        ElseIf RadioButton2.Checked And ComboBox4.SelectedIndex > 0 Then
            RecordSearchInDateAndSupplier()
        End If
        ItemTotalPrice()

    End Sub
    Private Sub RecordLoadData()
        Dim dataadpater As New MySqlDataAdapter
        Dim bsource As New BindingSource
        Dim bsource2 As New BindingSource
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.storerecord ORDER BY Date desc"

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
    Private Sub RecordSearchInDate()

        Dim dataadpater As New MySqlDataAdapter
        Dim bsource As New BindingSource
        Dim bsource2 As New BindingSource
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.storerecord where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"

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
    Private Sub RecordSearchSupplier()

        Dim dataadpater As New MySqlDataAdapter
        Dim bsource As New BindingSource
        Dim bsource2 As New BindingSource
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.storerecord where Suppliers='" & ComboBox4.Text & "'"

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
    Private Sub RecordSearchInDateAndSupplier()

        Dim dataadpater As New MySqlDataAdapter
        Dim bsource As New BindingSource
        Dim bsource2 As New BindingSource
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.storerecord where Suppliers='" & ComboBox4.Text & "' and date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"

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
    Private Sub FindSupplier()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT * FROM markoom.storein group by Suppliers"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                Dim dataname = reader.GetString("Suppliers")
                ComboBox1.Items.Add(dataname)
                ComboBox4.Items.Add(dataname)
                ComboBox3.Items.Add(dataname)
                ComboBox6.Items.Add(dataname)
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        If TextBox1.Text.Contains("*") Or TextBox1.Text.Contains("+") Or TextBox1.Text.Contains("-") Or TextBox1.Text.Contains("/") Then
        Else
            Dim searchview As New DataView(datatable)
            searchview.RowFilter = String.Format("Item like '%{0}%'", TextBox1.Text)
            DataGridView1.DataSource = searchview
        End If
        ItemTotalPrice()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        TextBox3.Text = Format(Now, "dd-MM-yyyy, HH:mm:ss tt")
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        GroupBox2.Visible = True
    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick

        Dim i As Integer
        i = DataGridView1.CurrentRow.Index

        Label6.Text = DataGridView1.Item(0, i).Value
        DateTimePicker4.Text = DataGridView1.Item(1, i).Value
        TextBox9.Text = DataGridView1.Item(2, i).Value
        TextBox6.Text = DataGridView1.Item(3, i).Value
        ComboBox2.Text = DataGridView1.Item(4, i).Value
        TextBox8.Text = DataGridView1.Item(5, i).Value
        TextBox17.Text = DataGridView1.Item(6, i).Value
        TextBox7.Text = DataGridView1.Item(7, i).Value
        ComboBox1.Text = DataGridView1.Item(8, i).Value
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        GroupBox2.Visible = False
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        If MsgBox("ARE YOU SURE YOU WANT TO SAVE CHANGE?", MsgBoxStyle.OkCancel, "Confirm CHANGE!") = MsgBoxResult.Ok Then
            EditingRecordData()
            MessageBox.Show("CHANG SAVED")
        End If
        GroupBox2.Visible = False
        Call Sub() Button1_Click()

    End Sub
    Private Sub EditingRecordData()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        TextBox6.Text = Replace(TextBox6.Text, ",", ".")
        TextBox7.Text = Replace(TextBox7.Text, ",", ".")
        TextBox8.Text = Replace(TextBox8.Text, ",", ".")
        TextBox17.Text = Replace(TextBox17.Text, ",", ".")
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "UPDATE `markoom`.`storerecord` SET `Date` = '" & DateTimePicker4.Text & "', `Item` = '" & TextBox9.Text & "',`Quantity` = '" & TextBox6.Text & "',`Unit` = '" & ComboBox2.Text & "', `TotalPriceTL` = '" & TextBox8.Text & "',`KDV` = '" & TextBox17.Text & "', `TotalPriceUSD` = '" & TextBox7.Text & "', `Suppliers` = '" & ComboBox1.Text & "' WHERE (`No` = '" & Label6.Text & "');
"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub

    Private Sub ItemTotalPrice()
        If DataGridView1.RowCount > 0 Then
            Dim TotalPrice As Double = 0
            For index As Integer = 0 To DataGridView1.RowCount - 1
                TotalPrice += Convert.ToDouble(DataGridView1.Rows(index).Cells(5).Value)
            Next
            TextBox10.Text = TotalPrice
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If MsgBox("ARE YOU SURE YOU WANT TO DELETE THIS DATA??!!", MsgBoxStyle.OkCancel, "Confirm DELETE!") = MsgBoxResult.Ok Then
            Dim reader As MySqlDataReader
            Dim command As MySqlCommand
            Try
                mysqlconn.Open()
                Dim quary As String
                quary = "UPDATE `markoom`.`storerecord` SET `Item` = 0, `Quantity` =0,`Unit` =0,`TotalPriceTL` = 0,`KDV` =0, `TotalPriceUSD` = 0, `Suppliers` = 0 WHERE (`No` = '" & Label6.Text & "');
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
        Call Sub() Button1_Click()
    End Sub
    Private Sub FindUnit()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand

        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT * FROM markoom.storerecord group by Unit"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                Dim dataname = reader.GetString("Unit")
                ComboBox2.Items.Add(dataname)
                ComboBox5.Items.Add(dataname)
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub
    ''///*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/**/*/*/*/*/*/*/*/*/*/*/*/*
    Private Sub StoreMevcut()
        Dim dataadpater2 As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.storein"

        Try
            mysqlconn.Open()
            command = New MySqlCommand(query, mysqlconn)
            dataadpater2.SelectCommand = command
            datatable2.Clear()
            dataadpater2.Fill(datatable2)
            DataGridView2.DataSource = datatable2
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
        TextBox12.Text = DataGridView2.RowCount
    End Sub

    Private Sub ComboBox3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox3.SelectedIndexChanged
        If ComboBox3.SelectedIndex > 0 Then
            Dim dataadpater2 As New MySqlDataAdapter
            Dim command As MySqlCommand
            Dim query As String
            query = "SELECT * FROM markoom.storein  where Suppliers ='" & ComboBox3.Text & "'"

            Try
                mysqlconn.Open()
                command = New MySqlCommand(query, mysqlconn)
                dataadpater2.SelectCommand = command
                datatable2.Clear()
                dataadpater2.Fill(datatable2)
                DataGridView2.DataSource = datatable2
                mysqlconn.Close()

            Catch ex As Exception
                MessageBox.Show(ex.Message)
            Finally
                mysqlconn.Dispose()
            End Try
            TextBox12.Text = DataGridView2.RowCount
        Else
            StoreMevcut()
        End If
    End Sub
    Private Sub TextBox11_TextChanged(sender As Object, e As EventArgs) Handles TextBox11.TextChanged
        Dim searchview2 As New DataView(datatable2)
        searchview2.RowFilter = String.Format("Item like '%{0}%'", TextBox11.Text)
        DataGridView2.DataSource = searchview2

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        GroupBox3.Visible = True
        TextBox13.ReadOnly = False
        Button14.Visible = False
        Button15.Visible = False
        Button8.Visible = True
        TextBox18.ReadOnly = False
        TextBox14.Visible = False
        Label36.Visible = False
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = True
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        GroupBox3.Visible = False
        Button15.Visible = False
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = False
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        If IsNumeric(TextBox14.Text) And IsNumeric(TextBox15.Text) And IsNumeric(TextBox16.Text) And IsNumeric(TextBox18.Text) And IsNumeric(TextBox19.Text) And IsNumeric(TextBox20.Text) Then
            If TextBox15.Text > 0 And TextBox16.Text > 0 And TextBox18.Text > 0 And TextBox20.Text > 0 Then
                If MsgBox("ARE YOU SURE YOU WANT TO INSERTING THIS DATA?", MsgBoxStyle.OkCancel, "Confirm New Inserting...") = MsgBoxResult.Ok Then
                    findRowCount()
                    System.Threading.Thread.Sleep(1000)
                    insertNewItem()
                    MessageBox.Show("Saved")
                    GroupBox3.Visible = False
                    FindRowCountRecord()
                    InsertNewRecord()

                End If
            Else
                MessageBox.Show("check the inserting data")
            End If
        Else
            MessageBox.Show("please check the entry numbers!!! ")

        End If

    End Sub
    Private Sub insertNewItem()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        TextBox19.Text = Replace(TextBox19.Text, ",", ".")
        TextBox18.Text = Replace(TextBox18.Text, ",", ".")
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "insert into markoom.storein(No,Item,Quantity,Unit,UnitPrice,Suppliers) VALUE ('" & rowcount & "','" & TextBox13.Text & "','" & TextBox18.Text & "','" & ComboBox5.Text & "','" & TextBox19.Text & "','" & ComboBox6.Text & "')"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
        StoreMevcut()

    End Sub
    Private Sub findRowCount()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT count(*) from markoom.storein"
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
    Private Sub FindRowCountRecord()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT count(*) from markoom.storerecord"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                rowcountRec = reader.GetInt32("count(*)")
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub
    Private Sub InsertNewRecord()
        TextBox15.Text = Replace(TextBox15.Text, ",", ".")
        TextBox16.Text = Replace(TextBox16.Text, ",", ".")
        TextBox5.Text = Replace(TextBox5.Text, ",", ".")
        TextBox18.Text = Replace(TextBox18.Text, ",", ".")
        Dim QuantityRecord As Double
        If Button14.Visible = True Then
            QuantityRecord = TextBox14.Text
        Else
            QuantityRecord = TextBox18.Text
        End If
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "insert into markoom.storerecord(No,Date,Item,Quantity,Unit,TotalPriceTL,KDV,TotalPriceUSD,Suppliers) VALUE ('" & rowcountRec & "','" & DateTimePicker3.Text & "','" & TextBox13.Text & "','" & QuantityRecord & "','" & ComboBox5.Text & "','" & TextBox15.Text & "','" & TextBox5.Text & "','" & TextBox16.Text & "','" & ComboBox6.Text & "')"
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
        GroupBox3.Visible = True
        TextBox13.ReadOnly = True
        Button14.Visible = True
        Button15.Visible = False
        Button8.Visible = False
        TextBox18.ReadOnly = True
        TextBox14.Visible = True
        Label36.Visible = True
        Panel1.Visible = False
        Panel2.Visible = False
        Panel3.Visible = False
    End Sub
    Private Sub DataGridView2_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellClick

        Dim i As Integer
        i = DataGridView2.CurrentRow.Index

        Label24.Text = DataGridView2.Item(0, i).Value
        TextBox13.Text = DataGridView2.Item(1, i).Value
        TextBox18.Text = DataGridView2.Item(2, i).Value
        ComboBox5.Text = DataGridView2.Item(3, i).Value
        TextBox19.Text = DataGridView2.Item(4, i).Value
        ComboBox6.Text = DataGridView2.Item(5, i).Value
    End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        If IsNumeric(TextBox14.Text) And IsNumeric(TextBox15.Text) And IsNumeric(TextBox16.Text) And IsNumeric(TextBox18.Text) And IsNumeric(TextBox19.Text) And IsNumeric(TextBox20.Text) Then
            If MsgBox("ARE YOU SURE YOU WANT TO Adding To Quantity?", MsgBoxStyle.OkCancel, "Confirm New Inserting...") = MsgBoxResult.Ok Then
                AddToItem()
                MessageBox.Show("Saved")
                FindRowCountRecord()
                InsertNewRecord()
                System.Threading.Thread.Sleep(500)
                StoreMevcut()
                GroupBox3.Visible = False
            End If
        Else
            MessageBox.Show("please check the entry numbers!!! ")
        End If

    End Sub
    Private Sub AddToItem()
        TextBox19.Text = Replace(TextBox19.Text, ",", ".")
        TextBox18.Text = Replace(TextBox18.Text, ",", ".")
        Dim Quantity As Double
        Quantity = Convert.ToDouble(TextBox18.Text) + Convert.ToDouble(TextBox14.Text)

        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "UPDATE `markoom`.`storein` SET `Quantity` = '" & Quantity & "',`UnitPrice` = '" & TextBox19.Text & "',`Suppliers` = '" & ComboBox6.Text & "' WHERE (`No` = '" & Label24.Text & "');
"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try

    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Panel1.Visible = True
        Panel2.Visible = True
        Panel3.Visible = True
        Button14.Visible = False
        Button8.Visible = False
        Button15.Visible = True
        GroupBox3.Visible = True
        TextBox18.ReadOnly = False


    End Sub
    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        If MsgBox("ARE YOU SURE YOU WANT TO Apply Editing?", MsgBoxStyle.OkCancel, "Confirm New Editing...") = MsgBoxResult.Ok Then
            StoreInEdit()
            MessageBox.Show("Saved")
            Panel1.Visible = False
            Panel2.Visible = False
            Panel3.Visible = False
            GroupBox3.Visible = False
            Button15.Visible = False
            StoreMevcut()
        End If

    End Sub
    Private Sub StoreInEdit()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        TextBox19.Text = Replace(TextBox19.Text, ",", ".")
        TextBox18.Text = Replace(TextBox18.Text, ",", ".")
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "UPDATE `markoom`.`storein` SET `Item` = '" & TextBox13.Text & "', `Quantity` = '" & TextBox18.Text & "',`Unit` = '" & ComboBox5.Text & "',`UnitPrice` = '" & TextBox19.Text & "',`Suppliers` = '" & ComboBox6.Text & "' WHERE (`No` = '" & Label24.Text & "');
"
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
        If MsgBox("No='" & Label24.Text & "'  item='" & TextBox13.Text & "'
-----------------------
ARE YOU SURE YOU WANT TO Delete this from Store?!", MsgBoxStyle.OkCancel, "Confirm New Editing...") = MsgBoxResult.Ok Then

            Dim reader As MySqlDataReader
            Dim command As MySqlCommand
            Try
                mysqlconn.Open()
                Dim quary As String
                quary = "UPDATE `markoom`.`storein` SET `Item` = 0, `Quantity` = 0,`Unit` = 0,`UnitPrice` = 0,`Suppliers` = 0 WHERE (`No` = '" & Label24.Text & "');
"
                command = New MySqlCommand(quary, mysqlconn)
                reader = command.ExecuteReader
                mysqlconn.Close()

            Catch ex As Exception
                MessageBox.Show(ex.Message)
            Finally
                mysqlconn.Dispose()
            End Try


            MessageBox.Show("deleted")
            StoreMevcut()

        End If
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

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        Dim appxl As Object
        Dim row, col As Integer
        appxl = CreateObject("Excel.Application")
        appxl.workbooks.add()
        appxl.visible = True
        Try
            For col = 0 To DataGridView2.ColumnCount - 1
                appxl.ActiveSheet.cells(1, col + 1).value = DataGridView2.Columns(col).HeaderText

            Next
            For row = 0 To DataGridView2.RowCount - 1
                For col = 0 To DataGridView2.ColumnCount - 1
                    If IsNumeric(DataGridView2.Item(col, row).Value) Then
                        appxl.ActiveSheet.cells(row + 2, col + 1).value = CDbl(DataGridView2.Item(col, row).Value)
                    Else
                        appxl.ActiveSheet.cells(row + 2, col + 1).value = DataGridView2.Item(col, row).Value

                    End If
                Next
            Next
        Catch ex As Exception

        End Try
    End Sub
    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked = True Then
            RadioButton1.BackColor = Color.Chartreuse
            RadioButton2.BackColor = Color.Transparent
        Else
            RadioButton1.BackColor = Color.Transparent
            RadioButton2.BackColor = Color.Chartreuse
        End If
    End Sub

    Private Sub TextBox18_TextChanged(sender As Object, e As EventArgs) Handles TextBox18.TextChanged
        If Button8.Visible = True Then

            If IsNumeric(TextBox18.Text) And IsNumeric(TextBox20.Text) Then
                Dim A = TextBox20.Text
                A = Replace(A, ",", ".")
                Dim B = TextBox18.Text
                B = Replace(B, ",", ".")
                TextBox5.Text = (A * B) * TextBox21.Text / 100
                Dim C As Decimal = TextBox5.Text
                Dim D As Double = C + (A * B)
                TextBox15.Text = D
            End If
        End If

    End Sub

    Private Sub TextBox14_TextChanged(sender As Object, e As EventArgs) Handles TextBox14.TextChanged
        If IsNumeric(TextBox14.Text) And IsNumeric(TextBox20.Text) Then
            Dim A = TextBox20.Text
            A = Replace(A, ",", ".")
            Dim B = TextBox14.Text
            B = Replace(B, ",", ".")
            TextBox5.Text = (A * B) * TextBox21.Text / 100
            Dim C As Decimal = TextBox5.Text
            Dim D As Double = C + (A * B)
            TextBox15.Text = D
        End If
    End Sub

    Private Sub TextBox20_TextChanged(sender As Object, e As EventArgs) Handles TextBox20.TextChanged
        If Button8.Visible = True Then
            If IsNumeric(TextBox18.Text) And IsNumeric(TextBox20.Text) Then
                Dim A = TextBox20.Text
                A = Replace(A, ",", ".")
                Dim B = TextBox18.Text
                B = Replace(B, ",", ".")
                TextBox5.Text = (A * B) * TextBox21.Text / 100
                Dim C As Double = TextBox5.Text
                Dim D As Double = C + (A * B)
                TextBox15.Text = D

                Dim F As Double = A * TextBox21.Text / 100
                TextBox19.Text = A + F
            End If

        ElseIf Button14.Visible = True Then
            If IsNumeric(TextBox14.Text) And IsNumeric(TextBox20.Text) Then
                Dim A = TextBox20.Text
                A = Replace(A, ",", ".")
                Dim B = TextBox14.Text
                B = Replace(B, ",", ".")
                TextBox5.Text = (A * B) * TextBox21.Text / 100
                Dim C As Decimal = TextBox5.Text
                Dim D As Decimal = C + (A * B)
                TextBox15.Text = D
                Dim F As Decimal = A * TextBox21.Text / 100
                TextBox19.Text = A + F
            End If
        End If
    End Sub

    Private Sub StoreInForm_Shown(sender As Object, e As EventArgs) Handles MyBase.Activated
        For i = 0 To 2000
            If i = 2000 Then
                StoreMevcut()

            End If
        Next
    End Sub
End Class