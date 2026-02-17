<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCProductM
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.rbProductWithoutExpiration = New Guna.UI2.WinForms.Guna2RadioButton()
        Me.rbWithExpiration = New Guna.UI2.WinForms.Guna2RadioButton()
        Me.Guna2HtmlLabel9 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel10 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel11 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.cmbProductCategory = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.Guna2Panel5 = New Guna.UI2.WinForms.Guna2Panel()
        Me.dgvProduct = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.txtProductSellingPrice = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtProductDescription = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtProductBarcodeNo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtProductItemName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Guna2HtmlLabel12 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel13 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2Panel5.SuspendLayout()
        CType(Me.dgvProduct, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 25.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Red
        Me.Label3.Location = New System.Drawing.Point(247, 33)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(363, 39)
        Me.Label3.TabIndex = 30
        Me.Label3.Text = "Product Maintenance"
        '
        'rbProductWithoutExpiration
        '
        Me.rbProductWithoutExpiration.AutoSize = True
        Me.rbProductWithoutExpiration.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.rbProductWithoutExpiration.CheckedState.BorderThickness = 0
        Me.rbProductWithoutExpiration.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.rbProductWithoutExpiration.CheckedState.InnerColor = System.Drawing.Color.White
        Me.rbProductWithoutExpiration.CheckedState.InnerOffset = -4
        Me.rbProductWithoutExpiration.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbProductWithoutExpiration.Location = New System.Drawing.Point(589, 193)
        Me.rbProductWithoutExpiration.Margin = New System.Windows.Forms.Padding(2)
        Me.rbProductWithoutExpiration.Name = "rbProductWithoutExpiration"
        Me.rbProductWithoutExpiration.Size = New System.Drawing.Size(174, 24)
        Me.rbProductWithoutExpiration.TabIndex = 42
        Me.rbProductWithoutExpiration.Text = "Without Expiration"
        Me.rbProductWithoutExpiration.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.rbProductWithoutExpiration.UncheckedState.BorderThickness = 2
        Me.rbProductWithoutExpiration.UncheckedState.FillColor = System.Drawing.Color.Transparent
        Me.rbProductWithoutExpiration.UncheckedState.InnerColor = System.Drawing.Color.Transparent
        '
        'rbWithExpiration
        '
        Me.rbWithExpiration.AutoSize = True
        Me.rbWithExpiration.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.rbWithExpiration.CheckedState.BorderThickness = 0
        Me.rbWithExpiration.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.rbWithExpiration.CheckedState.InnerColor = System.Drawing.Color.White
        Me.rbWithExpiration.CheckedState.InnerOffset = -4
        Me.rbWithExpiration.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbWithExpiration.Location = New System.Drawing.Point(436, 191)
        Me.rbWithExpiration.Margin = New System.Windows.Forms.Padding(2)
        Me.rbWithExpiration.Name = "rbWithExpiration"
        Me.rbWithExpiration.Size = New System.Drawing.Size(148, 24)
        Me.rbWithExpiration.TabIndex = 43
        Me.rbWithExpiration.Text = "With Expiration"
        Me.rbWithExpiration.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.rbWithExpiration.UncheckedState.BorderThickness = 2
        Me.rbWithExpiration.UncheckedState.FillColor = System.Drawing.Color.Transparent
        Me.rbWithExpiration.UncheckedState.InnerColor = System.Drawing.Color.Transparent
        '
        'Guna2HtmlLabel9
        '
        Me.Guna2HtmlLabel9.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel9.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel9.Location = New System.Drawing.Point(448, 149)
        Me.Guna2HtmlLabel9.Margin = New System.Windows.Forms.Padding(2)
        Me.Guna2HtmlLabel9.Name = "Guna2HtmlLabel9"
        Me.Guna2HtmlLabel9.Size = New System.Drawing.Size(99, 22)
        Me.Guna2HtmlLabel9.TabIndex = 39
        Me.Guna2HtmlLabel9.Text = "Description:"
        '
        'Guna2HtmlLabel10
        '
        Me.Guna2HtmlLabel10.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel10.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel10.Location = New System.Drawing.Point(127, 193)
        Me.Guna2HtmlLabel10.Margin = New System.Windows.Forms.Padding(2)
        Me.Guna2HtmlLabel10.Name = "Guna2HtmlLabel10"
        Me.Guna2HtmlLabel10.Size = New System.Drawing.Size(107, 22)
        Me.Guna2HtmlLabel10.TabIndex = 40
        Me.Guna2HtmlLabel10.Text = "Selling Price:"
        '
        'Guna2HtmlLabel11
        '
        Me.Guna2HtmlLabel11.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel11.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel11.Location = New System.Drawing.Point(127, 153)
        Me.Guna2HtmlLabel11.Margin = New System.Windows.Forms.Padding(2)
        Me.Guna2HtmlLabel11.Name = "Guna2HtmlLabel11"
        Me.Guna2HtmlLabel11.Size = New System.Drawing.Size(102, 22)
        Me.Guna2HtmlLabel11.TabIndex = 41
        Me.Guna2HtmlLabel11.Text = "Barcode No:"
        '
        'cmbProductCategory
        '
        Me.cmbProductCategory.BackColor = System.Drawing.Color.Transparent
        Me.cmbProductCategory.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbProductCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbProductCategory.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbProductCategory.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbProductCategory.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbProductCategory.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.cmbProductCategory.ItemHeight = 30
        Me.cmbProductCategory.Location = New System.Drawing.Point(565, 110)
        Me.cmbProductCategory.Margin = New System.Windows.Forms.Padding(2)
        Me.cmbProductCategory.Name = "cmbProductCategory"
        Me.cmbProductCategory.Size = New System.Drawing.Size(168, 36)
        Me.cmbProductCategory.TabIndex = 38
        '
        'Guna2Panel5
        '
        Me.Guna2Panel5.Controls.Add(Me.dgvProduct)
        Me.Guna2Panel5.Location = New System.Drawing.Point(121, 284)
        Me.Guna2Panel5.Margin = New System.Windows.Forms.Padding(2)
        Me.Guna2Panel5.Name = "Guna2Panel5"
        Me.Guna2Panel5.Size = New System.Drawing.Size(614, 206)
        Me.Guna2Panel5.TabIndex = 37
        '
        'dgvProduct
        '
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        Me.dgvProduct.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvProduct.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvProduct.ColumnHeadersHeight = 4
        Me.dgvProduct.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvProduct.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgvProduct.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvProduct.Location = New System.Drawing.Point(2, 2)
        Me.dgvProduct.Margin = New System.Windows.Forms.Padding(2)
        Me.dgvProduct.Name = "dgvProduct"
        Me.dgvProduct.RowHeadersVisible = False
        Me.dgvProduct.RowHeadersWidth = 51
        Me.dgvProduct.RowTemplate.Height = 24
        Me.dgvProduct.Size = New System.Drawing.Size(622, 202)
        Me.dgvProduct.TabIndex = 1
        Me.dgvProduct.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvProduct.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgvProduct.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgvProduct.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgvProduct.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgvProduct.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvProduct.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvProduct.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvProduct.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvProduct.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvProduct.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White
        Me.dgvProduct.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgvProduct.ThemeStyle.HeaderStyle.Height = 4
        Me.dgvProduct.ThemeStyle.ReadOnly = False
        Me.dgvProduct.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvProduct.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvProduct.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvProduct.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.dgvProduct.ThemeStyle.RowsStyle.Height = 24
        Me.dgvProduct.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvProduct.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        '
        'txtProductSellingPrice
        '
        Me.txtProductSellingPrice.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtProductSellingPrice.DefaultText = ""
        Me.txtProductSellingPrice.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtProductSellingPrice.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtProductSellingPrice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtProductSellingPrice.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtProductSellingPrice.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtProductSellingPrice.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtProductSellingPrice.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtProductSellingPrice.Location = New System.Drawing.Point(243, 191)
        Me.txtProductSellingPrice.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.txtProductSellingPrice.Name = "txtProductSellingPrice"
        Me.txtProductSellingPrice.PlaceholderText = ""
        Me.txtProductSellingPrice.SelectedText = ""
        Me.txtProductSellingPrice.Size = New System.Drawing.Size(166, 24)
        Me.txtProductSellingPrice.TabIndex = 33
        '
        'txtProductDescription
        '
        Me.txtProductDescription.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtProductDescription.DefaultText = ""
        Me.txtProductDescription.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtProductDescription.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtProductDescription.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtProductDescription.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtProductDescription.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtProductDescription.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtProductDescription.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtProductDescription.Location = New System.Drawing.Point(565, 153)
        Me.txtProductDescription.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.txtProductDescription.Name = "txtProductDescription"
        Me.txtProductDescription.PlaceholderText = ""
        Me.txtProductDescription.SelectedText = ""
        Me.txtProductDescription.Size = New System.Drawing.Size(166, 24)
        Me.txtProductDescription.TabIndex = 34
        '
        'txtProductBarcodeNo
        '
        Me.txtProductBarcodeNo.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtProductBarcodeNo.DefaultText = ""
        Me.txtProductBarcodeNo.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtProductBarcodeNo.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtProductBarcodeNo.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtProductBarcodeNo.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtProductBarcodeNo.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtProductBarcodeNo.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtProductBarcodeNo.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtProductBarcodeNo.Location = New System.Drawing.Point(243, 151)
        Me.txtProductBarcodeNo.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.txtProductBarcodeNo.Name = "txtProductBarcodeNo"
        Me.txtProductBarcodeNo.PlaceholderText = ""
        Me.txtProductBarcodeNo.SelectedText = ""
        Me.txtProductBarcodeNo.Size = New System.Drawing.Size(166, 24)
        Me.txtProductBarcodeNo.TabIndex = 35
        '
        'txtProductItemName
        '
        Me.txtProductItemName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtProductItemName.DefaultText = ""
        Me.txtProductItemName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtProductItemName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtProductItemName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtProductItemName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtProductItemName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtProductItemName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtProductItemName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtProductItemName.Location = New System.Drawing.Point(243, 115)
        Me.txtProductItemName.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.txtProductItemName.Name = "txtProductItemName"
        Me.txtProductItemName.PlaceholderText = ""
        Me.txtProductItemName.SelectedText = ""
        Me.txtProductItemName.Size = New System.Drawing.Size(166, 24)
        Me.txtProductItemName.TabIndex = 36
        '
        'Guna2HtmlLabel12
        '
        Me.Guna2HtmlLabel12.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel12.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel12.Location = New System.Drawing.Point(448, 115)
        Me.Guna2HtmlLabel12.Margin = New System.Windows.Forms.Padding(2)
        Me.Guna2HtmlLabel12.Name = "Guna2HtmlLabel12"
        Me.Guna2HtmlLabel12.Size = New System.Drawing.Size(80, 22)
        Me.Guna2HtmlLabel12.TabIndex = 31
        Me.Guna2HtmlLabel12.Text = "Category:"
        '
        'Guna2HtmlLabel13
        '
        Me.Guna2HtmlLabel13.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel13.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel13.Location = New System.Drawing.Point(127, 115)
        Me.Guna2HtmlLabel13.Margin = New System.Windows.Forms.Padding(2)
        Me.Guna2HtmlLabel13.Name = "Guna2HtmlLabel13"
        Me.Guna2HtmlLabel13.Size = New System.Drawing.Size(95, 22)
        Me.Guna2HtmlLabel13.TabIndex = 32
        Me.Guna2HtmlLabel13.Text = "Item Name:"
        '
        'UCProductM
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.rbProductWithoutExpiration)
        Me.Controls.Add(Me.rbWithExpiration)
        Me.Controls.Add(Me.Guna2HtmlLabel9)
        Me.Controls.Add(Me.Guna2HtmlLabel10)
        Me.Controls.Add(Me.Guna2HtmlLabel11)
        Me.Controls.Add(Me.cmbProductCategory)
        Me.Controls.Add(Me.Guna2Panel5)
        Me.Controls.Add(Me.txtProductSellingPrice)
        Me.Controls.Add(Me.txtProductDescription)
        Me.Controls.Add(Me.txtProductBarcodeNo)
        Me.Controls.Add(Me.txtProductItemName)
        Me.Controls.Add(Me.Guna2HtmlLabel12)
        Me.Controls.Add(Me.Guna2HtmlLabel13)
        Me.Name = "UCProductM"
        Me.Size = New System.Drawing.Size(884, 523)
        Me.Guna2Panel5.ResumeLayout(False)
        CType(Me.dgvProduct, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label3 As Label
    Friend WithEvents rbProductWithoutExpiration As Guna.UI2.WinForms.Guna2RadioButton
    Friend WithEvents rbWithExpiration As Guna.UI2.WinForms.Guna2RadioButton
    Friend WithEvents Guna2HtmlLabel9 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel10 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel11 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents cmbProductCategory As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents Guna2Panel5 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents dgvProduct As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents txtProductSellingPrice As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtProductDescription As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtProductBarcodeNo As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtProductItemName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Guna2HtmlLabel12 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel13 As Guna.UI2.WinForms.Guna2HtmlLabel
End Class
