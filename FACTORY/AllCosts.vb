Imports MySql.Data.MySqlClient
Imports System.ComponentModel
Public Class AllCosts
    Dim mysqlconn As MySqlConnection
    Dim datatable As New DataTable
    Dim datatable2 As New DataTable
    Dim rowcount As Integer
    Public Event SearchStart()
    Private Sub AllCosts_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mysqlconn = New MySqlConnection
        mysqlconn.ConnectionString = "Server=localhost;User Id=root; Password=zakihussen"
        Control.CheckForIllegalCrossThreadCalls = False
        RadioButton2.Checked = True
        CheckBox1.Checked = True
        CheckBox2.Checked = True
        CheckBox3.Checked = True
        CheckBox4.Checked = True
        CheckBox5.Checked = True
        CheckBox6.Checked = True
        CheckBox7.Checked = True
        CheckBox8.Checked = True
        CheckBox9.Checked = True

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        RaiseEvent SearchStart()


    End Sub
    Private Sub step2Trigger() Handles Me.SearchStart
        ProgressBar1.Visible = True
        Label14.Visible = True
        For i = 0 To 60
            Label14.Text = i & "%"
            System.Threading.Thread.Sleep(10)
            ProgressBar1.Value = i
            Label14.Refresh()
            ''/*//*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*
            If i = 1 Then
                If CheckBox2.Checked Then
                    CompanyMachines()
                Else
                    TextBox2.Text = 0
                End If

            End If
            If i = 15 Then
                If CheckBox3.Checked Then
                    CompanyTools()
                Else
                    TextBox3.Text = 0
                End If

            End If
            If i = 20 Then
                If CheckBox4.Checked Then
                    Storepurchasing()
                Else
                    TextBox4.Text = 0
                End If
            End If

            If i = 25 Then
                If CheckBox5.Checked Then
                    ManufacturingCost()
                Else
                    TextBox5.Text = 0
                End If

            End If
            If i = 30 Then
                If CheckBox6.Checked Then
                    Bill()
                Else
                    TextBox9.Text = 0
                End If

            End If
            If i = 35 Then
                If CheckBox7.Checked Then
                    Taxes()
                Else
                    TextBox8.Text = 0
                End If

            End If
            If i = 40 Then
                If CheckBox8.Checked Then
                    SalariesCharges()
                Else
                    TextBox7.Text = 0
                End If

            End If
            If i = 50 Then
                If CheckBox9.Checked Then
                    Regularcosts()
                Else
                    TextBox6.Text = 0
                End If

            End If
            If i = 59 Then
                If CheckBox1.Checked Then
                    ElectricStorepurchasing()
                Else
                    TextBox1.Text = 0
                End If

            End If

        Next
        ProgressBar1.Visible = False
        Label14.Visible = False
        TotalCosts()
    End Sub
    Private Sub CompanyMachines()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand

        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT sum(PriceTL) as 'Price' from markoom.companymachines where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            Dim Number As Int64 = 0
            While reader.Read
                Dim dataname = reader.GetString("price")
                TextBox2.Text = dataname
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            TextBox2.Text = 0
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub
    Private Sub CompanyTools()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand

        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT sum(PriceTL) as 'Price' from markoom.companytools where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            Dim Number As Int64 = 0
            While reader.Read
                Dim dataname = reader.GetString("price")
                TextBox3.Text = dataname
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            TextBox3.Text = 0
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub
    Private Sub Storepurchasing()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand

        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT sum(TotalPriceTL) as 'Price' from markoom.storerecord where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            Dim Number As Int64 = 0
            While reader.Read
                Dim dataname = reader.GetString("price")
                TextBox4.Text = dataname
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            TextBox4.Text = 0
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub
    Private Sub ManufacturingCost()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand

        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT sum(ManufactureCosts) as 'Price' from markoom.manufacturingcosts where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            Dim Number As Int64 = 0
            While reader.Read
                Dim dataname = reader.GetString("price")
                TextBox5.Text = dataname
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            TextBox5.Text = 0
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub
    Private Sub Bill()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand

        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT sum(BillCost) as 'Price' from markoom.bills where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            Dim Number As Int64 = 0
            While reader.Read
                Dim dataname = reader.GetString("price")
                TextBox9.Text = dataname
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            TextBox9.Text = 0
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub
    Private Sub Taxes()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand

        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT sum(TaxCost) as 'Price' from markoom.taxes where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            Dim Number As Int64 = 0
            While reader.Read
                Dim dataname = reader.GetString("price")
                TextBox8.Text = dataname
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            TextBox8.Text = 0
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub
    Private Sub SalariesCharges()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand

        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT sum(PaymentAmount) as 'Price' from markoom.salaries where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            Dim Number As Int64 = 0
            While reader.Read
                Dim dataname = reader.GetString("price")
                TextBox7.Text = dataname
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            TextBox7.Text = 0
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub
    Private Sub Regularcosts()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand

        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT sum(SpendCost) as 'Price' from markoom.regularcosts where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            Dim Number As Int64 = 0
            While reader.Read
                Dim dataname = reader.GetString("price")
                TextBox6.Text = dataname
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            TextBox6.Text = 0
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub
    Private Sub ElectricStorepurchasing()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand

        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT sum(TotalPriceTL) as 'Price' from markoom.electricstorerecord where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "'"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            Dim Number As Int64 = 0
            While reader.Read
                Dim dataname = reader.GetString("price")
                TextBox1.Text = dataname
            End While
            mysqlconn.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            TextBox1.Text = 0
        Finally
            mysqlconn.Dispose()
        End Try
    End Sub
    Private Sub TotalCosts()
        Dim a As Double = TextBox2.Text
        Dim b As Double = TextBox3.Text
        Dim c As Double = TextBox4.Text
        Dim d As Double = TextBox5.Text
        Dim e As Double = TextBox6.Text
        Dim f As Double = TextBox7.Text
        Dim g As Double = TextBox8.Text
        Dim h As Double = TextBox9.Text
        Dim i As Double = TextBox1.Text
        TextBox10.Text = a + b + c + d + e + f + g + h + i
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        CompanyMachines_Details()
        chartrefersh()
        Label1.Text = "Company machines"
    End Sub
    Private Sub CompanyMachines_Details()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        If RadioButton2.Checked = True Then
            query = "SELECT date_format(Date,'%Y / %m') as 'Date',sum(PriceTL) as 'Price' from markoom.companymachines where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "' group by date_format(Date,'%y %m') order by date "
        Else
            query = "SELECT date_format(Date,'%Y  / %m / %d') as 'Date',sum(PriceTL) as 'Price' from markoom.companymachines where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "' group by date_format(Date,'%y %m %d') order by date "
        End If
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
    End Sub
    Private Sub chartrefersh()
        Chart1.Series(0).Points.Clear()
        For Count As Integer = 0 To DataGridView1.Rows.Count - 1
            Chart1.Series(0).Points.AddXY(DataGridView1.Item(0, Count).Value, DataGridView1.Item(1, Count).Value)
        Next

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        CompanyTools_Details()
        chartrefersh()
        Label1.Text = "Company Tools"
    End Sub
    Private Sub CompanyTools_Details()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        If RadioButton2.Checked = True Then
            query = "SELECT date_format(Date,'%Y / %m') as 'Date',sum(PriceTL) as 'Price' from markoom.companytools where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "' group by date_format(Date,'%y %m')order by date "
        Else
            query = "SELECT date_format(Date,'%Y  / %m / %d') as 'Date',sum(PriceTL) as 'Price' from markoom.companytools where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "' group by date_format(Date,'%y %m %d')order by date "
        End If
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
    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        DataGridView1.DataSource = 0
        If RadioButton1.Checked = True Then
            RadioButton1.BackColor = Color.Black
            RadioButton2.BackColor = Color.Transparent
        Else
            RadioButton1.BackColor = Color.Transparent
            RadioButton2.BackColor = Color.Black
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Store_Details()
        chartrefersh()
        Label1.Text = "Store purchasing"
    End Sub
    Private Sub Store_Details()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        If RadioButton2.Checked = True Then
            query = "SELECT date_format(Date,'%Y / %m') as 'Date',sum(TotalPriceTL) as 'Price' from markoom.storerecord where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "' group by date_format(Date,'%y %m')order by date "
        Else
            query = "SELECT date_format(Date,'%Y  / %m / %d') as 'Date',sum(TotalPriceTL) as 'Price' from markoom.storerecord where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "' group by date_format(Date,'%y %m %d')order by date "
        End If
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
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Manufacturing_Details()
        chartrefersh()
        Label1.Text = "Manufacturing Costs"
    End Sub
    Private Sub Manufacturing_Details()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        If RadioButton2.Checked = True Then
            query = "SELECT date_format(Date,'%Y / %m') as 'Date',sum(ManufactureCosts) as 'Price' from markoom.manufacturingcosts where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "' group by date_format(Date,'%y %m')order by date "
        Else
            query = "SELECT date_format(Date,'%Y  / %m / %d') as 'Date',sum(ManufactureCosts) as 'Price' from markoom.manufacturingcosts where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "' group by date_format(Date,'%y %m %d')order by date "
        End If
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
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Bill_Details()
        chartrefersh()
        Label1.Text = "Bills"
    End Sub
    Private Sub Bill_Details()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        If RadioButton2.Checked = True Then
            query = "SELECT date_format(Date,'%Y / %m') as 'Date',sum(BillCost) as 'Price' from markoom.bills where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "' group by date_format(Date,'%y %m') order by date  "
        Else
            query = "SELECT date_format(Date,'%Y  / %m / %d') as 'Date',sum(BillCost) as 'Price' from markoom.bills where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "' group by date_format(Date,'%y %m %d') order by date  "
        End If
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
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Taxes_Details()
        chartrefersh()
        Label1.Text = "Taxes"
    End Sub
    Private Sub Taxes_Details()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        If RadioButton2.Checked = True Then
            query = "SELECT date_format(Date,'%Y / %m') as 'Date',sum(TaxCost) as 'Price' from markoom.taxes where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "' group by date_format(Date,'%y %m')order by date "
        Else
            query = "SELECT date_format(Date,'%Y  / %m / %d') as 'Date',sum(TaxCost) as 'Price' from markoom.taxes where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "' group by date_format(Date,'%y %m %d')order by date "
        End If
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
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Salaries_Details()
        chartrefersh()
        Label1.Text = "Salaries and Charges"
    End Sub
    Private Sub Salaries_Details()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        If RadioButton2.Checked = True Then
            query = "SELECT date_format(Date,'%Y / %m') as 'Date',sum(PaymentAmount) as 'Price' from markoom.salaries where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "' group by date_format(Date,'%y %m')order by date "
        Else
            query = "SELECT date_format(Date,'%Y  / %m / %d') as 'Date',sum(PaymentAmount) as 'Price' from markoom.salaries where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "' group by date_format(Date,'%y %m %d')order by date "
        End If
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
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Regular_Details()
        chartrefersh()
        Label1.Text = "Regular expenses"
    End Sub
    Private Sub Regular_Details()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        If RadioButton2.Checked = True Then
            query = "SELECT date_format(Date,'%Y / %m') as 'Date',sum(SpendCost) as 'Price' from markoom.regularcosts where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "' group by date_format(Date,'%y %m')order by date "
        Else
            query = "SELECT date_format(Date,'%Y  / %m / %d') as 'Date',sum(SpendCost) as 'Price' from markoom.regularcosts where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "' group by date_format(Date,'%y %m %d')order by date "
        End If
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
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        ElectricStoreOut_Details()
        chartrefersh()
        Label1.Text = "Electrical Costs"
    End Sub
    Private Sub ElectricStoreOut_Details()
        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        If RadioButton2.Checked = True Then
            query = "SELECT date_format(Date,'%Y / %m') as 'Date',sum(TotalPriceTL) as 'Price' from markoom.electricstorerecord where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "' group by date_format(Date,'%y %m')order by date "
        Else
            query = "SELECT date_format(Date,'%Y  / %m / %d') as 'Date',sum(TotalPriceTL) as 'Price' from markoom.electricstorerecord where date(Date) between '" & DateTimePicker1.Text & "' and '" & DateTimePicker2.Text & "' group by date_format(Date,'%y %m %d')order by date "
        End If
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
    End Sub
End Class