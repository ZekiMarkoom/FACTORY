Imports MySql.Data.MySqlClient
Imports System.IO
Public Class ProjectCostForm
    Dim mysqlconn As MySqlConnection
    Dim datatable As New DataTable
    Dim datatable2 As New DataTable
    Dim datatable3 As New DataTable
    Dim rowcount As Integer
    Private Sub ProjectCostForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mysqlconn = New MySqlConnection
        mysqlconn.ConnectionString = "Server=localhost;User Id=root; Password=zakihussen"
        RadioButton1.Checked = True
        ImportWorkOrder()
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
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked = True Then
            RadioButton1.BackColor = Color.Aqua
            RadioButton2.BackColor = Color.Transparent
        Else
            RadioButton1.BackColor = Color.Transparent
            RadioButton2.BackColor = Color.Aqua
        End If
    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        If RadioButton2.Checked = True Then
            TextBox4.Visible = True
            TextBox5.Visible = True
            TextBox6.Visible = True
            TextBox9.Visible = True
            Label6.Visible = True
            Label8.Visible = True
            Label9.Visible = True
            Label12.Visible = True
            TextBox1.Visible = False
            TextBox2.Visible = False
            TextBox3.Visible = False
            TextBox10.Visible = False
            Label1.Visible = False
            Label2.Visible = False
            Label3.Visible = False
        Else
            TextBox4.Visible = False
            TextBox5.Visible = False
            TextBox6.Visible = False
            TextBox9.Visible = False
            Label6.Visible = False
            Label8.Visible = False
            Label9.Visible = False
            Label12.Visible = False
            TextBox1.Visible = True
            TextBox2.Visible = True
            TextBox3.Visible = True
            TextBox10.Visible = True
            Label1.Visible = True
            Label2.Visible = True
            Label3.Visible = True
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If RadioButton1.Checked Then
            FindManufactureCost()
            ManufactureTotalPrice()
            FindStoreOut()
            StoreOutTotalPrice()
            FindElectricStoreOut()
            StoreElectricOutTotalPrice()
            GenelTotal()
        Else
            FindManufactureCost_Date()
            ManufactureTotalPrice_Date()
            FindStoreOut_Date()
            StoreOutTotalPrice_Date()
            FindElectricStoreOut_Date()
            ElectricStoreOutTotalPrice_Date()
            GenelTotal_Date()
        End If


    End Sub
    Private Sub FindManufactureCost()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT Date , ManufacturedItem , Quantity, ManufactureCosts,WorkOrder,Machine FROM markoom.manufacturingcosts where WorkOrder= '" & ComboBox1.Text & "'"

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
        TextBox7.Text = DataGridView2.RowCount
    End Sub
    Private Sub ManufactureTotalPrice()
        If DataGridView2.RowCount > 0 Then
            Dim TotalPrice As Integer = 0
            For index As Integer = 0 To DataGridView2.RowCount - 1
                TotalPrice += Convert.ToInt32(DataGridView2.Rows(index).Cells(3).Value)
            Next
            TextBox1.Text = TotalPrice
        Else
            TextBox1.Text = 0
        End If
    End Sub
    Private Sub FindStoreOut()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT Date,Item,OutQuantity,Unit,TotalPriceTL,workorder,Machine FROM markoom.storeoutrecord where WorkOrder= '" & ComboBox1.Text & "'"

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
    End Sub
    Private Sub StoreOutTotalPrice()
        If DataGridView1.RowCount > 0 Then
            Dim TotalPrice As Integer = 0
            For index As Integer = 0 To DataGridView1.RowCount - 1
                TotalPrice += Convert.ToInt32(DataGridView1.Rows(index).Cells(4).Value)
            Next
            TextBox2.Text = TotalPrice
        Else
            TextBox2.Text = 0
        End If
    End Sub
    Private Sub FindElectricStoreOut()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT Date,Item,OutQuantity,Unit,TotalPriceTL,workorder FROM markoom.electricstoreoutrecord where WorkOrder= '" & ComboBox1.Text & "'"

        Try
            mysqlconn.Open()
            command = New MySqlCommand(query, mysqlconn)
            dataadpater.SelectCommand = command
            datatable3.Clear()
            dataadpater.Fill(datatable3)
            DataGridView3.DataSource = datatable3
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
        TextBox11.Text = DataGridView3.RowCount
    End Sub
    Private Sub StoreElectricOutTotalPrice()
        If DataGridView3.RowCount > 0 Then
            Dim TotalPrice As Integer = 0
            For index As Integer = 0 To DataGridView3.RowCount - 1
                TotalPrice += Convert.ToInt32(DataGridView3.Rows(index).Cells(4).Value)
            Next
            TextBox10.Text = TotalPrice
        Else
            TextBox10.Text = 0
        End If
    End Sub
    Private Sub GenelTotal()
        Dim A As Int64 = TextBox1.Text
        Dim B As Int64 = TextBox2.Text
        Dim C As Int64 = TextBox10.Text
        Dim D As Int64 = A + B + C
        TextBox3.Text = D

    End Sub
    ''/*/*/*/*/*/*/*/-------*/*/*/*/--------/*/**/*/------/*/*/*/-----*/*/*/*/-------*/*/*/*/-----------*/*/*/-
    Private Sub FindManufactureCost_Date()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT Date , ManufacturedItem , Quantity, ManufactureCosts,WorkOrder,Machine FROM markoom.manufacturingcosts where WorkOrder= '" & ComboBox1.Text & "' and date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"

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
        TextBox7.Text = DataGridView2.RowCount
    End Sub
    Private Sub ManufactureTotalPrice_Date()
        If DataGridView2.RowCount > 0 Then
            Dim TotalPrice As Integer = 0
            For index As Integer = 0 To DataGridView2.RowCount - 1
                TotalPrice += Convert.ToInt32(DataGridView2.Rows(index).Cells(3).Value)
            Next
            TextBox5.Text = TotalPrice
        Else
            TextBox5.Text = 0
        End If
    End Sub
    Private Sub FindStoreOut_Date()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT Date,Item,OutQuantity,Unit,TotalPriceTL,workorder,Machine FROM markoom.storeoutrecord where WorkOrder= '" & ComboBox1.Text & "' and date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"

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
    End Sub
    Private Sub StoreOutTotalPrice_Date()
        If DataGridView1.RowCount > 0 Then
            Dim TotalPrice As Integer = 0
            For index As Integer = 0 To DataGridView1.RowCount - 1
                TotalPrice += Convert.ToInt32(DataGridView1.Rows(index).Cells(4).Value)
            Next
            TextBox4.Text = TotalPrice
        Else
            TextBox4.Text = 0
        End If
    End Sub

    Private Sub FindElectricStoreOut_Date()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT Date,Item,OutQuantity,Unit,TotalPriceTL,workorder FROM markoom.electricstoreoutrecord where WorkOrder= '" & ComboBox1.Text & "' and date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"

        Try
            mysqlconn.Open()
            command = New MySqlCommand(query, mysqlconn)
            dataadpater.SelectCommand = command
            datatable3.Clear()
            dataadpater.Fill(datatable3)
            DataGridView3.DataSource = datatable3
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
        TextBox11.Text = DataGridView3.RowCount
    End Sub
    Private Sub ElectricStoreOutTotalPrice_Date()
        If DataGridView3.RowCount > 0 Then
            Dim TotalPrice As Integer = 0
            For index As Integer = 0 To DataGridView3.RowCount - 1
                TotalPrice += Convert.ToInt32(DataGridView3.Rows(index).Cells(4).Value)
            Next
            TextBox9.Text = TotalPrice
        Else
            TextBox9.Text = 0
        End If
    End Sub
    Private Sub GenelTotal_Date()
        Dim A As Int64 = TextBox4.Text
        Dim B As Int64 = TextBox5.Text
        Dim C As Int64 = TextBox9.Text
        Dim D As Int64 = A + B + C
        TextBox6.Text = D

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
                appxl.ActiveSheet.Cells(1, col + 1).Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Yellow)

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
            ''////--------////////-------------/////---------------/////////-----------/////////--------/////-
            For col2 = 0 To DataGridView2.ColumnCount - 1
                appxl.ActiveSheet.cells(DataGridView1.RowCount + 3, col2 + 1).value = DataGridView2.Columns(col2).HeaderText
                appxl.ActiveSheet.Cells(DataGridView1.RowCount + 3, col2 + 1).Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightSteelBlue)
            Next
            For row = 0 To DataGridView2.RowCount - 1
                For col2 = 0 To DataGridView2.ColumnCount - 1
                    If IsNumeric(DataGridView2.Item(col2, row).Value) Then
                        appxl.ActiveSheet.cells(row + 4 + DataGridView1.RowCount, col2 + 1).value = CDbl(DataGridView2.Item(col2, row).Value)
                    Else
                        appxl.ActiveSheet.cells(row + 4 + DataGridView1.RowCount, col2 + 1).value = DataGridView2.Item(col2, row).Value

                    End If
                Next
            Next

            ''////--------////////-------------/////---------------/////////-----------/////////--------/////-
            For col3 = 0 To DataGridView3.ColumnCount - 1
                appxl.ActiveSheet.cells(DataGridView2.RowCount + 6 + DataGridView1.RowCount, col3 + 1).value = DataGridView3.Columns(col3).HeaderText
                appxl.ActiveSheet.Cells(DataGridView2.RowCount + 6 + DataGridView1.RowCount, col3 + 1).Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightPink)
            Next
            For row = 0 To DataGridView3.RowCount - 1
                For col2 = 0 To DataGridView3.ColumnCount - 1
                    If IsNumeric(DataGridView3.Item(col2, row).Value) Then
                        appxl.ActiveSheet.cells(row + 8 + DataGridView2.RowCount + DataGridView1.RowCount, col2 + 1).value = CDbl(DataGridView3.Item(col2, row).Value)
                    Else
                        appxl.ActiveSheet.cells(row + 8 + DataGridView2.RowCount + DataGridView1.RowCount, col2 + 1).value = DataGridView3.Item(col2, row).Value

                    End If
                Next
            Next
            ''///////////////////////////
            appxl.ActiveSheet.cells(DataGridView3.RowCount + 10 + DataGridView2.RowCount + DataGridView1.RowCount, 3).Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LimeGreen)
            If RadioButton2.Checked = True Then
                appxl.ActiveSheet.cells(DataGridView3.RowCount + 10 + DataGridView2.RowCount + DataGridView1.RowCount, 3).value = "Total Cost =" & TextBox6.Text & ""
            Else
                appxl.ActiveSheet.cells(DataGridView3.RowCount + 10 + DataGridView2.RowCount + DataGridView1.RowCount, 3).value = "Total Cost =" & TextBox3.Text & ""

            End If
        Catch ex As Exception
            appxl.ActiveSheet.cells.color = Color.Beige

        End Try
    End Sub
End Class
