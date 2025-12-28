Imports MySql.Data.MySqlClient
Public Class StoreOut
    Dim mysqlconn As MySqlConnection
    Dim datatable As New DataTable
    Dim datatable2 As New DataTable
    Dim rowcount As Integer
    Dim rowcountRec As Integer

    Private Sub StoreOut_Load(sender As Object, e As EventArgs) Handles MyBase.Load, MyBase.Activated
        mysqlconn = New MySqlConnection
        mysqlconn.ConnectionString = "Server=localhost;User Id=root; Password=zakihussen"
        StoreMevcut()
        ImportWorkOrder()
        ComboBox4.SelectedIndex = 0
        RadioButton1.Checked = True

    End Sub
    Private Sub StoreMevcut()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.storein"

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
        DataGridView1.Columns(0).DefaultCellStyle.BackColor = Color.DarkTurquoise
        DataGridView1.Columns(2).DefaultCellStyle.BackColor = Color.DarkTurquoise
        DataGridView1.Columns(4).DefaultCellStyle.BackColor = Color.DarkTurquoise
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
                ComboBox4.Items.Add(dataname)
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        TextBox3.Text = Format(Now, "dd-MM-yyyy, HH:mm:ss tt")
    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        GroupBox2.Visible = True
        Panel1.Visible = False
        Button6.Visible = True
        Button11.Visible = False

    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick

        Dim i As Integer
        i = DataGridView1.CurrentRow.Index

        Label14.Text = DataGridView1.Item(0, i).Value
        Label13.Text = DataGridView1.Item(1, i).Value
        Label16.Text = DataGridView1.Item(2, i).Value
        Label9.Text = DataGridView1.Item(3, i).Value
        Label18.Text = DataGridView1.Item(4, i).Value
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        GroupBox2.Visible = False
        Panel1.Visible = False
    End Sub
    Private Sub InsertOutRecord()
        Label18.Text = Replace(Label18.Text, ",", ".")
        TextBox6.Text = Replace(TextBox6.Text, ",", ".")
        Dim TotalPrice As Decimal
        Dim a As Decimal = Label18.Text
        Dim b As Decimal = TextBox6.Text
        TotalPrice = a * b
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "insert into markoom.storeoutrecord(No,Date,Item,OutQuantity,Unit,TotalPriceTL,WorkOrder,Machine) VALUE ('" & rowcountRec & "','" & DateTimePicker1.Text & "','" & Label13.Text & "','" & TextBox6.Text & "','" & Label9.Text & "','" & TotalPrice & "','" & ComboBox1.Text & "','" & ComboBox3.Text & "')"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try

    End Sub
    Private Sub FindRowCountRec()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT max(No) FROM markoom.storeoutrecord;"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                rowcountRec = reader.GetInt32("max(No)") + 1
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub
    Private Sub OutFromStore()
        Label18.Text = Replace(Label18.Text, ",", ".")
        TextBox6.Text = Replace(TextBox6.Text, ",", ".")
        Dim a As Decimal = Label16.Text
        Dim b As Decimal = TextBox6.Text
        Dim NewQuantity As Decimal
        NewQuantity = a - b
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "UPDATE `markoom`.`storein` SET `Quantity` = '" & NewQuantity & "' WHERE (`No` = '" & Label14.Text & "');"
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

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Label18.Text = Replace(Label18.Text, ",", ".")
        TextBox6.Text = Replace(TextBox6.Text, ",", ".")
        Dim a As Double = Label16.Text
        Dim b As Double = TextBox6.Text
        If b > 0 And a >= b Then

            If MsgBox("ARE YOU SURE YOU WANT TO SAVE THIS DATA??!!
                                        `WorkOrderCode` = '" & ComboBox1.Text & "'", MsgBoxStyle.OkCancel, "Confirm NEW ADD!") = MsgBoxResult.Ok Then
                FindRowCountRec()
                InsertOutRecord()
                System.Threading.Thread.Sleep(500)
                OutFromStore()

                MessageBox.Show("NEW Out From Store SAVED")
            End If
        Else
            MessageBox.Show("Please control the target quantity or availabel quantity!!!!")
        End If
        GroupBox2.Visible = False
        StoreRecorMevcut()

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        GroupBox2.Visible = True
        Panel1.Visible = True
        Button6.Visible = False
        Button11.Visible = True

    End Sub
    Private Sub StoreEdit()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        TextBox7.Text = Replace(TextBox7.Text, ",", ".")
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "UPDATE `markoom`.`storein` SET `Quantity` = '" & TextBox7.Text & "' WHERE (`No` = '" & Label14.Text & "');"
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
        If MsgBox("ARE YOU SURE YOU WANT TO edit THIS DATA??!!
                                        `Item` = '" & Label13.Text & "' 
                                          New Quantity='" & TextBox7.Text & "' ", MsgBoxStyle.OkCancel, "Confirm NEW ADD!") = MsgBoxResult.Ok Then
            StoreEdit()
            StoreMevcut()

            MessageBox.Show("the store quantity Edited..")
        End If

        GroupBox2.Visible = False
        Panel1.Visible = False
    End Sub
    ''--------------------------------------------------------------------------------------
    ''-**-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*
    Private Sub StoreRecorMevcut()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.storeoutrecord order by Date desc;"

        Try
            mysqlconn.Open()
            command = New MySqlCommand(query, mysqlconn)
            dataadpater.SelectCommand = command
            datatable2.Clear()
            dataadpater.Fill(datatable2)
            DataGridView2.DataSource = datatable2
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
        TextBox12.Text = DataGridView2.RowCount

    End Sub

    Private Sub Button2_Click() Handles Button2.Click
        If RadioButton1.Checked And ComboBox4.SelectedIndex = 0 Then
            StoreRecorMevcut()
        ElseIf RadioButton2.Checked And ComboBox4.SelectedIndex = 0 Then
            RecordSearchInDate()
        ElseIf RadioButton1.Checked And ComboBox4.SelectedIndex > 0 Then
            RecordSearchInWorkOrder()
        ElseIf RadioButton2.Checked And ComboBox4.SelectedIndex > 0 Then
            RecordSearchInDateAndWorkOrder()
        End If
        ItemTotalPrice()
    End Sub
    Private Sub RecordSearchInDate()

        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.storeoutrecord where date(Date) between '" & DateTimePicker2.Text & "' and '" & DateTimePicker4.Text & "'"

        Try
            mysqlconn.Open()
            command = New MySqlCommand(query, mysqlconn)
            dataadpater.SelectCommand = command
            datatable2.Clear()
            dataadpater.Fill(datatable2)
            DataGridView2.DataSource = datatable2
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
        TextBox12.Text = DataGridView2.RowCount
    End Sub
    Private Sub RecordSearchInWorkOrder()

        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.storeoutrecord where WorkOrder='" & ComboBox4.Text & "'"

        Try
            mysqlconn.Open()
            command = New MySqlCommand(query, mysqlconn)
            dataadpater.SelectCommand = command
            datatable2.Clear()
            dataadpater.Fill(datatable2)
            DataGridView2.DataSource = datatable2
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
        TextBox12.Text = DataGridView2.RowCount
    End Sub
    Private Sub RecordSearchInDateAndWorkOrder()

        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.storeoutrecord where WorkOrder='" & ComboBox4.Text & "' and date(Date) between '" & DateTimePicker2.Text & "' and '" & DateTimePicker4.Text & "'"

        Try
            mysqlconn.Open()
            command = New MySqlCommand(query, mysqlconn)
            dataadpater.SelectCommand = command
            datatable2.Clear()
            dataadpater.Fill(datatable2)
            DataGridView2.DataSource = datatable2
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
        TextBox12.Text = DataGridView2.RowCount
    End Sub
    Private Sub ItemTotalPrice()
        If DataGridView2.RowCount > 0 Then
            Dim TotalPrice As Integer = 0
            For index As Integer = 0 To DataGridView2.RowCount - 1
                TotalPrice += Convert.ToInt32(DataGridView2.Rows(index).Cells(5).Value)
            Next
            TextBox10.Text = TotalPrice
        End If
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        Dim searchview As New DataView(datatable)
        searchview.RowFilter = String.Format("Item like '%{0}%'", TextBox1.Text)
        DataGridView1.DataSource = searchview
    End Sub

    Private Sub TextBox4_TextChanged(sender As Object, e As EventArgs) Handles TextBox4.TextChanged
        Dim searchview2 As New DataView(datatable2)
        searchview2.RowFilter = String.Format("Item like '%{0}%'", TextBox4.Text)
        DataGridView2.DataSource = searchview2
    End Sub
    Private Sub DataGridView2_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellClick

        Dim i As Integer
        i = DataGridView2.CurrentRow.Index

        Label29.Text = DataGridView2.Item(0, i).Value
        DateTimePicker3.Text = DataGridView2.Item(1, i).Value
        TextBox8.Text = DataGridView2.Item(2, i).Value
        TextBox5.Text = DataGridView2.Item(3, i).Value
        TextBox9.Text = DataGridView2.Item(5, i).Value
        ComboBox2.Text = DataGridView2.Item(6, i).Value
        ComboBox5.Text = DataGridView2.Item(7, i).Value
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        GroupBox3.Visible = True
        Button12.Visible = False
        Button5.Visible = True
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        GroupBox3.Visible = False
        Button12.Visible = False
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If MsgBox("ARE YOU SURE YOU WANT TO edit THIS DATA??!!
                                        `Item` = '" & TextBox8.Text & "' 
                                          WorkOrder='" & ComboBox2.Text & "'  ", MsgBoxStyle.OkCancel, "Confirm NEW ADD!") = MsgBoxResult.Ok Then
            StoreRecEdit()


            MessageBox.Show("the Record store quantity Edited..")
        End If
        GroupBox3.Visible = False
        Button2_Click()
    End Sub
    Private Sub StoreRecEdit()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        TextBox9.Text = Replace(TextBox9.Text, ",", ".")
        TextBox5.Text = Replace(TextBox5.Text, ",", ".")
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "UPDATE `markoom`.`storeoutrecord` SET `Date` = '" & DateTimePicker3.Text & "',`Item` = '" & TextBox8.Text & "',`OutQuantity` = '" & TextBox5.Text & "',`TotalPriceTL` = '" & TextBox9.Text & "',`WorkOrder` = '" & ComboBox2.Text & "',`Machine` = '" & ComboBox5.Text & "' WHERE (`No` = '" & Label29.Text & "');"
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
        Button12.Visible = True
        Button5.Visible = False
    End Sub
    Private Sub UndoOutStore()
        Dim Q As Decimal
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        ComboBox1.Items.Clear()

        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT Quantity FROM markoom.storein WHERE (`Item` = '" & TextBox8.Text & "') "
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                Dim dataname = reader.GetString("Quantity")
                Q = dataname
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
        Dim NewQuantity As Decimal
        Dim a As Decimal = TextBox5.Text
        NewQuantity = Q + a
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "UPDATE `markoom`.`storein` SET `Quantity` = '" & NewQuantity & "' WHERE (`Item` = '" & TextBox8.Text & "');"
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

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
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
            RadioButton1.BackColor = Color.Fuchsia
            RadioButton2.BackColor = Color.Transparent
        Else
            RadioButton1.BackColor = Color.Transparent
            RadioButton2.BackColor = Color.Fuchsia
        End If
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click

        If MsgBox("ARE YOU SURE YOU WANT TO Resend THIS DATA To the Store??!!
                                   `Item` = '" & TextBox8.Text & "' 
                                   WorkOrder='" & ComboBox2.Text & "' ", MsgBoxStyle.OkCancel, "Confirm DELETE!") = MsgBoxResult.Ok Then
            Dim reader As MySqlDataReader
            Dim command As MySqlCommand
            Try
                mysqlconn.Open()
                Dim quary As String
                quary = "DELETE FROM `markoom`.`storeoutrecord` WHERE (`No` = '" & Label29.Text & "');"
                command = New MySqlCommand(quary, mysqlconn)
                reader = command.ExecuteReader
                mysqlconn.Close()

            Catch ex As Exception
                MessageBox.Show(ex.Message)
            Finally
                mysqlconn.Dispose()
            End Try

            UndoOutStore()

        End If
        Button2_Click()

    End Sub

    Private Sub ImportMachineName()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand

        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT Machine FROM markoom.storeoutrecord where WorkOrder='" & ComboBox2.Text & "' group by Machine"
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

    Private Sub ComboBox2_SelectedIndexChanged_1(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        ComboBox5.Items.Clear()

        ImportMachineName()
    End Sub
    Private Sub ImportMachineName2()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand

        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT Machine FROM markoom.storeoutrecord where WorkOrder='" & ComboBox1.Text & "' group by Machine"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                Dim dataname = reader.GetString("Machine")
                ComboBox3.Items.Add(dataname)
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged_1(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        ComboBox3.Items.Clear()

        ImportMachineName2()
    End Sub
End Class