Imports MySql.Data.MySqlClient
Public Class HRFrom
    Dim mysqlconn As MySqlConnection
    Dim datatable As New DataTable
    Dim rowcount As Integer
    Dim Bakyie As Decimal
    Private Sub StoreInForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mysqlconn = New MySqlConnection
        mysqlconn.ConnectionString = "Server=localhost;User Id=root; Password=zakihussen"
        ComboBox4.SelectedIndex = 0
        RadioButton1.Checked = True
        AutoCompleteText()
        FindSupplier()
        System.Threading.Thread.Sleep(1000)
        FindOdemeSekli()

    End Sub
    Private Sub Button1_Click() Handles Button1.Click
        FaturaNo()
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

    Private Sub FindSupplier()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT * FROM markoom.suppliers group by SupplierName"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                Dim dataname = reader.GetString("SupplierName")

                ComboBox4.Items.Add(dataname)
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub

    Private Sub FindOdemeSekli()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT OdemeSekli FROM markoom.fatura group by OdemeSekli"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                Dim dataname = reader.GetString("OdemeSekli")

                ComboBox3.Items.Add(dataname)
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

    ''/////////////////////////////////////////////////
    ''//////////////////////////////***************
    ''*******************///////////////''''''''******
    '**********************************************/////

    Private Sub Button9_Click_1(sender As Object, e As EventArgs) Handles Button9.Click
        GroupBox2.Visible = True
        GroupBox3.Visible = False
    End Sub
    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        GroupBox2.Visible = False
    End Sub


    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        If MsgBox("BU FATURA KAYDETMEK İSTEDİĞİNİZDEN EMİN MİSİNİZ???!!
                      `--Tedekrici Firma:` = '" & ComboBox4.Text & "'                                   
                 `Fatura Tutarı` = '" & TextBox8.Text & "'", MsgBoxStyle.OkCancel, "Confirm NEW ADD!") = MsgBoxResult.Ok Then
            FindRowCount()
            InsertNewFatura()
            FindBakiye()
            RecorMevcut()
            MessageBox.Show("YENİ FATURA EKLENDİ")
        End If
        GroupBox2.Visible = False
    End Sub
    Private Sub FindRowCount()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT max(No) FROM markoom.fatura;"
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

    Private Sub InsertNewFatura()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "insert into markoom.fatura(No,Tedarikci,Tarih,FaturaNo,FaturaTutari,Odeme,OdemeSekli,Bakiye,Note) VALUE ('" & rowcount & "','" & ComboBox4.Text & "','" & DateTimePicker3.Text & "','" & TextBox4.Text & "','" & TextBox8.Text & "','0','---','0','" & RichTextBox1.Text & "')"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try

    End Sub
    Private Sub FindBakiye()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT sum(FaturaTutari) - sum(Odeme) as Bak FROM markoom.fatura where Tedarikci='" & ComboBox4.Text & "';"
        Try
            mysqlconn.Open()
            command = New MySqlCommand(query, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                Bakyie = reader.GetDecimal("Bak")
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "UPDATE markoom.fatura set Bakiye='" & Bakyie & "' where No='" & rowcount & "';"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub

    Private Sub RecorMevcut()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.fatura where Tedarikci='" & ComboBox4.Text & "'ORDER BY Tarih ASC  ;"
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

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        GroupBox3.Visible = True
        GroupBox2.Visible = False
    End Sub
    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        GroupBox3.Visible = False
    End Sub
    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        If MsgBox("BU Ödeme KAYDETMEK İSTEDİĞİNİZDEN EMİN MİSİNİZ???!!
                      `--Tedekrici Firma:` = '" & ComboBox4.Text & "'                                   
                 `Ödeme Tutarı` = '" & TextBox6.Text & "'", MsgBoxStyle.OkCancel, "Confirm NEW ADD!") = MsgBoxResult.Ok Then
            FindRowCount()
            InsertNewOdeme()
            FindBakiye()
            RecorMevcut()
            MessageBox.Show("YENİ Ödeme EKLENDİ")
        End If
        GroupBox3.Visible = False
    End Sub


    Private Sub InsertNewOdeme()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "insert into markoom.fatura(No,Tedarikci,Tarih,FaturaNo,FaturaTutari,Odeme,OdemeSekli,Bakiye,Note) VALUE ('" & rowcount & "','" & ComboBox4.Text & "','" & DateTimePicker4.Text & "','---','0','" & TextBox6.Text & "','" & ComboBox3.Text & "','0','" & RichTextBox2.Text & "')"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try

    End Sub
    Private Sub Faturalar()

        Dim dataadpater As New MySqlDataAdapter
        Dim bsource As New BindingSource
        Dim command As MySqlCommand
        Dim query1 As String
        Dim query2 As String
        Dim query3 As String
        Dim query4 As String
        Dim query As String
        query1 = "SELECT No,Tedarikci,Tarih,FaturaNo,FaturaTutari,Note FROM markoom.fatura;"
        query2 = "SELECT No,Tedarikci,Tarih,FaturaNo,FaturaTutari,Note FROM markoom.fatura where Tedarikci='" & ComboBox4.Text & "';"
        query3 = "SELECT No,Tedarikci,Tarih,FaturaNo,FaturaTutari,Note FROM markoom.fatura where Tedarikci='" & ComboBox4.Text & "' and date(Tarih) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "';"
        query4 = "SELECT No,Tedarikci,Tarih,FaturaNo,FaturaTutari,Note FROM markoom.fatura where date(Tarih) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "';"

        If RadioButton1.Checked And ComboBox4.SelectedIndex = 0 Then
            query = query1
        ElseIf RadioButton2.Checked And ComboBox4.SelectedIndex = 0 Then
            query = query4
        ElseIf RadioButton1.Checked And ComboBox4.SelectedIndex > 0 Then
            query = query2
        ElseIf RadioButton2.Checked And ComboBox4.SelectedIndex > 0 Then
            query = query3
        End If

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

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        Faturalar()

    End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        Odemeler()

    End Sub
    Private Sub Odemeler()

        Dim dataadpater As New MySqlDataAdapter
        Dim bsource As New BindingSource
        Dim command As MySqlCommand
        Dim query1 As String
        Dim query2 As String
        Dim query3 As String
        Dim query4 As String
        Dim query As String
        query1 = "SELECT No,Tedarikci,Tarih,Odeme,OdemeSekli,Note FROM markoom.fatura;"
        query2 = "SELECT No,Tedarikci,Tarih,Odeme,OdemeSekli,Note FROM markoom.fatura where Tedarikci='" & ComboBox4.Text & "';"
        query3 = "SELECT No,Tedarikci,Tarih,Odeme,OdemeSekli,Note FROM markoom.fatura where Tedarikci='" & ComboBox4.Text & "' and date(Tarih) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "';"
        query4 = "SELECT No,Tedarikci,Tarih,Odeme,OdemeSekli,Note FROM markoom.fatura where date(Tarih) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "';"

        If RadioButton1.Checked And ComboBox4.SelectedIndex = 0 Then
            query = query1
        ElseIf RadioButton2.Checked And ComboBox4.SelectedIndex = 0 Then
            query = query4
        ElseIf RadioButton1.Checked And ComboBox4.SelectedIndex > 0 Then
            query = query2
        ElseIf RadioButton2.Checked And ComboBox4.SelectedIndex > 0 Then
            query = query3
        End If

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

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        CariHesab()

    End Sub
    Private Sub CariHesab()

        Dim dataadpater As New MySqlDataAdapter
        Dim bsource As New BindingSource
        Dim command As MySqlCommand
        Dim query1 As String
        Dim query2 As String
        Dim query3 As String
        Dim query4 As String
        Dim query As String
        query1 = "SELECT * FROM markoom.fatura;"
        query2 = "SELECT * FROM markoom.fatura where Tedarikci='" & ComboBox4.Text & "';"
        query3 = "SELECT * FROM markoom.fatura where Tedarikci='" & ComboBox4.Text & "' and date(Tarih) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "';"
        query4 = "SELECT * FROM markoom.fatura where date(Tarih) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "';"

        If RadioButton1.Checked And ComboBox4.SelectedIndex = 0 Then
            query = query1
        ElseIf RadioButton2.Checked And ComboBox4.SelectedIndex = 0 Then
            query = query4
        ElseIf RadioButton1.Checked And ComboBox4.SelectedIndex > 0 Then
            query = query2
        ElseIf RadioButton2.Checked And ComboBox4.SelectedIndex > 0 Then
            query = query3
        End If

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

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked = True Then
            RadioButton1.BackColor = Color.Chartreuse
            RadioButton2.BackColor = Color.Transparent
        Else
            RadioButton1.BackColor = Color.Transparent
            RadioButton2.BackColor = Color.Chartreuse
        End If
    End Sub
    Private Sub FaturaNo()

        Dim dataadpater As New MySqlDataAdapter
        Dim bsource As New BindingSource
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.fatura where FaturaNo='" & TextBox1.Text & "';"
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

        Dim i As Integer
        i = DataGridView1.CurrentRow.Index

        Label11.Text = DataGridView1.Item(0, i).Value
        TextBox7.Text = DataGridView1.Item(1, i).Value
        DateTimePicker5.Text = DataGridView1.Item(2, i).Value
        TextBox9.Text = DataGridView1.Item(3, i).Value
        TextBox10.Text = DataGridView1.Item(4, i).Value
        TextBox5.Text = DataGridView1.Item(5, i).Value
        ComboBox1.Text = DataGridView1.Item(6, i).Value
        TextBox11.Text = DataGridView1.Item(7, i).Value
        RichTextBox3.Text = DataGridView1.Item(8, i).Value
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        GroupBox4.Visible = True

    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        GroupBox4.Visible = False

    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        If MsgBox("BUNU KAYDETMEK İSTEDİĞİNİZDEN EMİN MİSİNİZ???!!", MsgBoxStyle.OkCancel, "Confirm New Editing...") = MsgBoxResult.Ok Then
            FaturaEdit()
            MessageBox.Show("Saved")
            GroupBox4.Visible = False
            CariHesab()
        End If

    End Sub
    Private Sub FaturaEdit()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "UPDATE `markoom`.`fatura` SET `Tedarikci` = '" & TextBox7.Text & "', `Tarih` = '" & DateTimePicker5.Text & "',`FaturaNo` = '" & TextBox9.Text & "',`FaturaTutari` = '" & TextBox10.Text & "',`Odeme` = '" & TextBox5.Text & "',`OdemeSekli` = '" & ComboBox1.Text & "' ,`Bakiye` = '" & TextBox11.Text & "',`Note` = '" & RichTextBox3.Text & "' WHERE (`No` = '" & Label11.Text & "');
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

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If MsgBox("BUNU SİLMEK İSTEDİĞİNİZDEN EMİN MİSİNİZ???!!", MsgBoxStyle.OkCancel, "Confirm New Editing...") = MsgBoxResult.Ok Then
            FaturaDelete()
            MessageBox.Show("Deleted")
            GroupBox4.Visible = False
            CariHesab()
        End If

    End Sub
    Private Sub FaturaDelete()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "UPDATE `markoom`.`fatura` SET `Tedarikci` = '--',`FaturaNo` = '0',`FaturaTutari` = '0',`Odeme` = '0',`OdemeSekli` = '--' ,`Bakiye` = '0',`Note` = '--' WHERE (`No` = '" & Label11.Text & "');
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

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        ComboBox4.Items.Clear()
        ComboBox4.Items.Add("ALL")
        FindSupplier()
    End Sub
    Private Sub AutoCompleteText()
        ComboBox4.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        ComboBox4.AutoCompleteSource = AutoCompleteSource.CustomSource
        Dim Coll As New AutoCompleteStringCollection

        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT * FROM markoom.suppliers group by SupplierName"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                Dim dataname = reader.GetString("SupplierName")
                Coll.Add(dataname)

            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            mysqlconn.Dispose()
        End Try

        ComboBox4.AutoCompleteCustomSource = Coll


    End Sub
End Class