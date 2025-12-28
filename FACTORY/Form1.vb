Imports System.Data.Common
Imports System.IO
Imports System.Net
Imports MySql.Data.MySqlClient

Public Class Form1
    Dim mysqlconn As MySqlConnection
    Dim datatable As New DataTable
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub ExitToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem2.Click
        Me.Close()
    End Sub

    Private Sub MACHToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MACHToolStripMenuItem.Click
        CompanyMachines.MdiParent = Me
        CompanyMachines.WindowState = FormWindowState.Minimized
        CompanyMachines.Show()
        CompanyMachines.TopMost = True
        CompanyMachines.WindowState = FormWindowState.Maximized

    End Sub

    Private Sub TOOLSToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TOOLSToolStripMenuItem.Click
        ToolsForm.MdiParent = Me
        ToolsForm.WindowState = FormWindowState.Minimized
        ToolsForm.Show()
        ToolsForm.TopMost = True
        ToolsForm.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub STOKEINToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles STOKEINToolStripMenuItem.Click
        StoreInForm.MdiParent = Me
        StoreInForm.WindowState = FormWindowState.Minimized
        StoreInForm.Show()
        StoreInForm.TopMost = True
        StoreInForm.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click
        HRFrom.MdiParent = Me
        HRFrom.WindowState = FormWindowState.Minimized
        HRFrom.Show()
        HRFrom.TopMost = True
        HRFrom.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub STOKEOUTToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles STOKEOUTToolStripMenuItem.Click
        StoreOut.MdiParent = Me
        StoreOut.WindowState = FormWindowState.Minimized
        StoreOut.Show()
        StoreOut.TopMost = True
        StoreOut.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        WorkOrderFormvb.MdiParent = Me
        WorkOrderFormvb.WindowState = FormWindowState.Minimized
        WorkOrderFormvb.Show()
        WorkOrderFormvb.TopMost = True
        WorkOrderFormvb.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub ManufacturingExpensesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ManufacturingExpensesToolStripMenuItem.Click

        ManufacturingCosts.MdiParent = Me
        ManufacturingCosts.WindowState = FormWindowState.Minimized
        ManufacturingCosts.Show()
        ManufacturingCosts.TopMost = True
        ManufacturingCosts.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub RegularExpensesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RegularExpensesToolStripMenuItem.Click
        RegularExpenses.MdiParent = Me
        RegularExpenses.WindowState = FormWindowState.Minimized
        RegularExpenses.Show()
        RegularExpenses.TopMost = True
        RegularExpenses.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub SalariesAndChargesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalariesAndChargesToolStripMenuItem.Click
        SalariesForm.MdiParent = Me
        SalariesForm.WindowState = FormWindowState.Minimized
        SalariesForm.Show()
        SalariesForm.TopMost = True
        SalariesForm.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub TaxesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TaxesToolStripMenuItem.Click
        Taxes.MdiParent = Me
        Taxes.WindowState = FormWindowState.Minimized
        Taxes.Show()
        Taxes.TopMost = True
        Taxes.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub BillesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BillesToolStripMenuItem.Click
        BillsForm.MdiParent = Me
        BillsForm.WindowState = FormWindowState.Minimized
        BillsForm.Show()
        BillsForm.TopMost = True
        BillsForm.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub ProjectCostsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ProjectCostsToolStripMenuItem.Click
        ProjectCostForm.MdiParent = Me
        ProjectCostForm.WindowState = FormWindowState.Minimized
        ProjectCostForm.Show()
        ProjectCostForm.TopMost = True
        ProjectCostForm.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub ALLCostsInTimeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ALLCostsInTimeToolStripMenuItem.Click
        AllCosts.MdiParent = Me
        AllCosts.WindowState = FormWindowState.Minimized
        AllCosts.Show()
        AllCosts.TopMost = True
        AllCosts.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub SUPPLERSToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles SUPPLERSToolStripMenuItem1.Click
        SupplierForm.MdiParent = Me
        SupplierForm.WindowState = FormWindowState.Minimized
        SupplierForm.Show()
        SupplierForm.TopMost = True
        SupplierForm.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub ElectricalStoreINToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ElectricalStoreINToolStripMenuItem.Click
        ElectricStore.MdiParent = Me
        ElectricStore.WindowState = FormWindowState.Minimized
        ElectricStore.Show()
        ElectricStore.TopMost = True
        ElectricStore.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub ElectricalStoreOUTToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ElectricalStoreOUTToolStripMenuItem.Click
        ElectricStoreOut.MdiParent = Me
        ElectricStoreOut.WindowState = FormWindowState.Minimized
        ElectricStoreOut.Show()
        ElectricStoreOut.TopMost = True
        ElectricStoreOut.WindowState = FormWindowState.Maximized
    End Sub
    Private Sub ExcToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExcToolStripMenuItem.Click
        MoneyIncome.MdiParent = Me
        MoneyIncome.WindowState = FormWindowState.Minimized
        MoneyIncome.Show()
        MoneyIncome.TopMost = True
        MoneyIncome.WindowState = FormWindowState.Maximized
    End Sub


    Private Sub ExitToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem1.Click
        MainForm.MdiParent = Me
        MainForm.WindowState = FormWindowState.Minimized
        MainForm.Show()
        MainForm.TopMost = True
        MainForm.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Use the IP of the SERVER PC here
        mysqlconn = New MySqlConnection
        mysqlconn.ConnectionString = "Server=100.74.44.108;Database=markoom;Uid=reportuser;Pwd=zakihussen;SslMode=None;"

        Dim dataadpater As New MySqlDataAdapter
        Dim command As MySqlCommand
        Dim query As String
        query = "SELECT * FROM markoom.bills;"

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
