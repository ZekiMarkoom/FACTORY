<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.PropertyOfCompanyToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MACHToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TOOLSToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.STOREToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.STOKEINToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.STOKEOUTToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ElectricalStoreINToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ElectricalStoreOUTToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SUPPLERSToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.CostsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ManufacturingExpensesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RegularExpensesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PaymentsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SalariesAndChargesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TaxesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BillesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CalculationOfCostsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ProjectCostsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ALLCostsInTimeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExcToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.MenuStrip1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        resources.ApplyResources(Me.MenuStrip1, "MenuStrip1")
        Me.MenuStrip1.BackColor = System.Drawing.Color.White
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(18, 18)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem, Me.ToolStripMenuItem1, Me.PropertyOfCompanyToolStripMenuItem, Me.STOREToolStripMenuItem, Me.CostsToolStripMenuItem, Me.PaymentsToolStripMenuItem, Me.CalculationOfCostsToolStripMenuItem})
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
        '
        'FileToolStripMenuItem
        '
        resources.ApplyResources(Me.FileToolStripMenuItem, "FileToolStripMenuItem")
        Me.FileToolStripMenuItem.Checked = True
        Me.FileToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExitToolStripMenuItem, Me.ExitToolStripMenuItem1, Me.ExitToolStripMenuItem2})
        Me.FileToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.file
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        resources.ApplyResources(Me.ExitToolStripMenuItem, "ExitToolStripMenuItem")
        '
        'ExitToolStripMenuItem1
        '
        Me.ExitToolStripMenuItem1.Name = "ExitToolStripMenuItem1"
        resources.ApplyResources(Me.ExitToolStripMenuItem1, "ExitToolStripMenuItem1")
        '
        'ExitToolStripMenuItem2
        '
        Me.ExitToolStripMenuItem2.BackColor = System.Drawing.Color.Red
        Me.ExitToolStripMenuItem2.Name = "ExitToolStripMenuItem2"
        resources.ApplyResources(Me.ExitToolStripMenuItem2, "ExitToolStripMenuItem2")
        '
        'ToolStripMenuItem1
        '
        resources.ApplyResources(Me.ToolStripMenuItem1, "ToolStripMenuItem1")
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        '
        'PropertyOfCompanyToolStripMenuItem
        '
        Me.PropertyOfCompanyToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.MACHToolStripMenuItem, Me.TOOLSToolStripMenuItem})
        resources.ApplyResources(Me.PropertyOfCompanyToolStripMenuItem, "PropertyOfCompanyToolStripMenuItem")
        Me.PropertyOfCompanyToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.lathe_machine
        Me.PropertyOfCompanyToolStripMenuItem.Name = "PropertyOfCompanyToolStripMenuItem"
        '
        'MACHToolStripMenuItem
        '
        Me.MACHToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.bending
        resources.ApplyResources(Me.MACHToolStripMenuItem, "MACHToolStripMenuItem")
        Me.MACHToolStripMenuItem.Name = "MACHToolStripMenuItem"
        '
        'TOOLSToolStripMenuItem
        '
        Me.TOOLSToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.tools
        resources.ApplyResources(Me.TOOLSToolStripMenuItem, "TOOLSToolStripMenuItem")
        Me.TOOLSToolStripMenuItem.Name = "TOOLSToolStripMenuItem"
        '
        'STOREToolStripMenuItem
        '
        Me.STOREToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.STOKEINToolStripMenuItem, Me.STOKEOUTToolStripMenuItem, Me.ElectricalStoreINToolStripMenuItem, Me.ElectricalStoreOUTToolStripMenuItem, Me.SUPPLERSToolStripMenuItem1})
        resources.ApplyResources(Me.STOREToolStripMenuItem, "STOREToolStripMenuItem")
        Me.STOREToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.stor
        Me.STOREToolStripMenuItem.Name = "STOREToolStripMenuItem"
        '
        'STOKEINToolStripMenuItem
        '
        Me.STOKEINToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.shopping_basket
        resources.ApplyResources(Me.STOKEINToolStripMenuItem, "STOKEINToolStripMenuItem")
        Me.STOKEINToolStripMenuItem.Name = "STOKEINToolStripMenuItem"
        '
        'STOKEOUTToolStripMenuItem
        '
        Me.STOKEOUTToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.shopping_cart
        resources.ApplyResources(Me.STOKEOUTToolStripMenuItem, "STOKEOUTToolStripMenuItem")
        Me.STOKEOUTToolStripMenuItem.Name = "STOKEOUTToolStripMenuItem"
        '
        'ElectricalStoreINToolStripMenuItem
        '
        resources.ApplyResources(Me.ElectricalStoreINToolStripMenuItem, "ElectricalStoreINToolStripMenuItem")
        Me.ElectricalStoreINToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.electricity
        Me.ElectricalStoreINToolStripMenuItem.Name = "ElectricalStoreINToolStripMenuItem"
        '
        'ElectricalStoreOUTToolStripMenuItem
        '
        Me.ElectricalStoreOUTToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.icon_electrical1
        Me.ElectricalStoreOUTToolStripMenuItem.Name = "ElectricalStoreOUTToolStripMenuItem"
        resources.ApplyResources(Me.ElectricalStoreOUTToolStripMenuItem, "ElectricalStoreOUTToolStripMenuItem")
        '
        'SUPPLERSToolStripMenuItem1
        '
        Me.SUPPLERSToolStripMenuItem1.Image = Global.FACTORY.My.Resources.Resources.delivery
        resources.ApplyResources(Me.SUPPLERSToolStripMenuItem1, "SUPPLERSToolStripMenuItem1")
        Me.SUPPLERSToolStripMenuItem1.Name = "SUPPLERSToolStripMenuItem1"
        '
        'CostsToolStripMenuItem
        '
        Me.CostsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ManufacturingExpensesToolStripMenuItem, Me.RegularExpensesToolStripMenuItem})
        resources.ApplyResources(Me.CostsToolStripMenuItem, "CostsToolStripMenuItem")
        Me.CostsToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.economy
        Me.CostsToolStripMenuItem.Name = "CostsToolStripMenuItem"
        '
        'ManufacturingExpensesToolStripMenuItem
        '
        Me.ManufacturingExpensesToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.robotic_arm
        resources.ApplyResources(Me.ManufacturingExpensesToolStripMenuItem, "ManufacturingExpensesToolStripMenuItem")
        Me.ManufacturingExpensesToolStripMenuItem.Name = "ManufacturingExpensesToolStripMenuItem"
        '
        'RegularExpensesToolStripMenuItem
        '
        Me.RegularExpensesToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.mony
        resources.ApplyResources(Me.RegularExpensesToolStripMenuItem, "RegularExpensesToolStripMenuItem")
        Me.RegularExpensesToolStripMenuItem.Name = "RegularExpensesToolStripMenuItem"
        '
        'PaymentsToolStripMenuItem
        '
        Me.PaymentsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SalariesAndChargesToolStripMenuItem, Me.TaxesToolStripMenuItem, Me.BillesToolStripMenuItem})
        resources.ApplyResources(Me.PaymentsToolStripMenuItem, "PaymentsToolStripMenuItem")
        Me.PaymentsToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.shopping_store
        Me.PaymentsToolStripMenuItem.Name = "PaymentsToolStripMenuItem"
        '
        'SalariesAndChargesToolStripMenuItem
        '
        Me.SalariesAndChargesToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.salary
        resources.ApplyResources(Me.SalariesAndChargesToolStripMenuItem, "SalariesAndChargesToolStripMenuItem")
        Me.SalariesAndChargesToolStripMenuItem.Name = "SalariesAndChargesToolStripMenuItem"
        '
        'TaxesToolStripMenuItem
        '
        Me.TaxesToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.tax
        resources.ApplyResources(Me.TaxesToolStripMenuItem, "TaxesToolStripMenuItem")
        Me.TaxesToolStripMenuItem.Name = "TaxesToolStripMenuItem"
        '
        'BillesToolStripMenuItem
        '
        Me.BillesToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.bill
        resources.ApplyResources(Me.BillesToolStripMenuItem, "BillesToolStripMenuItem")
        Me.BillesToolStripMenuItem.Name = "BillesToolStripMenuItem"
        '
        'CalculationOfCostsToolStripMenuItem
        '
        Me.CalculationOfCostsToolStripMenuItem.BackColor = System.Drawing.Color.White
        Me.CalculationOfCostsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ProjectCostsToolStripMenuItem, Me.ALLCostsInTimeToolStripMenuItem, Me.ExcToolStripMenuItem})
        resources.ApplyResources(Me.CalculationOfCostsToolStripMenuItem, "CalculationOfCostsToolStripMenuItem")
        Me.CalculationOfCostsToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.Cash_register_icon
        Me.CalculationOfCostsToolStripMenuItem.Name = "CalculationOfCostsToolStripMenuItem"
        '
        'ProjectCostsToolStripMenuItem
        '
        Me.ProjectCostsToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.Money_Graph_icon
        resources.ApplyResources(Me.ProjectCostsToolStripMenuItem, "ProjectCostsToolStripMenuItem")
        Me.ProjectCostsToolStripMenuItem.Name = "ProjectCostsToolStripMenuItem"
        '
        'ALLCostsInTimeToolStripMenuItem
        '
        Me.ALLCostsInTimeToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.coin_us_dollar_icon
        resources.ApplyResources(Me.ALLCostsInTimeToolStripMenuItem, "ALLCostsInTimeToolStripMenuItem")
        Me.ALLCostsInTimeToolStripMenuItem.Name = "ALLCostsInTimeToolStripMenuItem"
        '
        'ExcToolStripMenuItem
        '
        Me.ExcToolStripMenuItem.Image = Global.FACTORY.My.Resources.Resources.Money_icon
        Me.ExcToolStripMenuItem.Name = "ExcToolStripMenuItem"
        resources.ApplyResources(Me.ExcToolStripMenuItem, "ExcToolStripMenuItem")
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.FACTORY.My.Resources.Resources.markoom_logo
        resources.ApplyResources(Me.PictureBox1, "PictureBox1")
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.TabStop = False
        '
        'Button1
        '
        resources.ApplyResources(Me.Button1, "Button1")
        Me.Button1.Name = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        resources.ApplyResources(Me.DataGridView1, "DataGridView1")
        Me.DataGridView1.Name = "DataGridView1"
        '
        'Form1
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange
        Me.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.ControlBox = False
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.ShowIcon = False
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem2 As ToolStripMenuItem
    Friend WithEvents STOREToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents STOKEINToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents STOKEOUTToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PropertyOfCompanyToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CostsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ManufacturingExpensesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RegularExpensesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PaymentsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SalariesAndChargesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TaxesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents SUPPLERSToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents CalculationOfCostsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ProjectCostsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ALLCostsInTimeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MACHToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TOOLSToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents BillesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents ElectricalStoreINToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ElectricalStoreOUTToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExcToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Button1 As Button
    Friend WithEvents DataGridView1 As DataGridView
End Class
