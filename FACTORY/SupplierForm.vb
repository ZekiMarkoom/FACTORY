Imports MySql.Data.MySqlClient
Public Class SupplierForm
    Dim mysqlconn As MySqlConnection
    Dim datatable As New DataTable
    Dim rowcount As Integer
    Private Sub SupplierForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mysqlconn = New MySqlConnection
        mysqlconn.ConnectionString = "Server=localhost;User Id=root; Password=zakihussen"
        LoadData()
        FindSupplyingMaterials()
        ComboBox2.SelectedIndex = 0
    End Sub
    Private Sub LoadData()
        Dim dataadpater As New MySqlDataAdapter
        Dim bsource As New BindingSource
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.suppliers"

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
    Private Sub FindSupplyingMaterials()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        ComboBox1.Items.Clear()

        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT * FROM markoom.Suppliers group by SupplyingMaterials"
            command = New MySqlCommand(quary, mysqlconn)
            reader = command.ExecuteReader
            While reader.Read
                Dim dataname = reader.GetString("SupplyingMaterials")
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

    Private Sub TextBox5_TextChanged(sender As Object, e As EventArgs) Handles TextBox5.TextChanged

        Dim searchview As New DataView(datatable)
        searchview.RowFilter = String.Format("SupplierName like '%{0}%'", TextBox5.Text)
        DataGridView1.DataSource = searchview
    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick

        Dim i As Integer
        i = DataGridView1.CurrentRow.Index

        Label5.Text = DataGridView1.Item(0, i).Value
        TextBox1.Text = DataGridView1.Item(1, i).Value
        ComboBox1.Text = DataGridView1.Item(2, i).Value
        TextBox3.Text = DataGridView1.Item(3, i).Value
        TextBox4.Text = DataGridView1.Item(4, i).Value
        RichTextBox1.Text = DataGridView1.Item(5, i).Value
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Button12.Visible = True
        Button4.Visible = True
        Button15.Visible = False
        Panel2.Visible = True
        Panel2.BackColor = Color.Green
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Button12.Visible = True
        Button4.Visible = False
        Button15.Visible = True
        Panel2.Visible = True
        Panel2.BackColor = Color.Gold
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        Button12.Visible = False
        Button4.Visible = False
        Button15.Visible = False
        Panel2.Visible = False
    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        If MsgBox("ARE YOU SURE YOU WANT editing??!!
                                        `Supplier Name` = '" & TextBox1.Text & "'
                                           `SupplyingMaterials` = '" & ComboBox1.Text & "'", MsgBoxStyle.OkCancel, "Confirm editing!") = MsgBoxResult.Ok Then

            EditingData()
            MessageBox.Show("Saved")
            Button12.Visible = False
            Button4.Visible = False
            Button15.Visible = False
            Panel2.Visible = False
            LoadData()
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If MsgBox("ARE YOU SURE YOU WANT TO SAVE THIS DATA??!!
                                        `Supplier Name` = '" & TextBox1.Text & "'
                                           `Supplier Works` = '" & ComboBox1.Text & "'", MsgBoxStyle.OkCancel, "Confirm NEW ADD!") = MsgBoxResult.Ok Then

            FindRowNumber()
            NewInsert()
            MessageBox.Show("Saved")
            Button4.Visible = False
            Button12.Visible = False
            Button15.Visible = False
            Panel2.Visible = False
            LoadData()
        End If
    End Sub
    Private Sub FindRowNumber()
        Dim reader As MySqlDataReader
        Dim command As MySqlCommand
        Try
            mysqlconn.Open()
            Dim quary As String
            quary = "SELECT max(No) FROM markoom.suppliers;"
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
            quary = "insert into markoom.suppliers(No,SupplierName,SupplyingMaterials,SupplierAddress,SupplierPhone,Notes) VALUE ('" & rowcount & "','" & TextBox1.Text & "','" & ComboBox1.Text & "','" & TextBox3.Text & "','" & TextBox4.Text & "','" & RichTextBox1.Text & "')"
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
            quary = "UPDATE `markoom`.`suppliers` SET `SupplierName` = '" & TextBox1.Text & "', `SupplyingMaterials` = '" & ComboBox1.Text & "' , `SupplierAddress` = '" & TextBox3.Text & "',`SupplierPhone` = '" & TextBox4.Text & "',`Notes` = '" & RichTextBox1.Text & "' WHERE (`No` = '" & Label5.Text & "');"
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
                                        `Supplier Name` = '" & TextBox1.Text & "'
                                           `NO` = '" & Label5.Text & "'", MsgBoxStyle.OkCancel, "Confirm DELETE!") = MsgBoxResult.Ok Then
            Dim reader As MySqlDataReader
            Dim command As MySqlCommand
            Try
                mysqlconn.Open()
                Dim quary As String

                quary = "DELETE FROM `markoom`.`suppliers` WHERE (`No` = '" & Label5.Text & "');"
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

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        If ComboBox2.SelectedIndex > 0 Then


            Dim dataadpater As New MySqlDataAdapter
            Dim command As MySqlCommand
            Dim query As String
            query = "SELECT * FROM markoom.suppliers where SupplyingMaterials='" & ComboBox2.Text & "'"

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
        Else
            LoadData()

        End If
    End Sub
End Class