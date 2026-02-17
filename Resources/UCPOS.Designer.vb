<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCPOS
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnSaleSave = New Guna.UI2.WinForms.Guna2Button()
        Me.btnSaleCancel = New Guna.UI2.WinForms.Guna2Button()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtSaleStockLeft = New System.Windows.Forms.TextBox()
        Me.txtSaleItemSold = New System.Windows.Forms.TextBox()
        Me.txtSaleCategory = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtSaleDiscount = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtSalePrice = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtSaleProductName = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtSaleProductID = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnSaleSave)
        Me.Panel1.Controls.Add(Me.btnSaleCancel)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.txtSaleStockLeft)
        Me.Panel1.Controls.Add(Me.txtSaleItemSold)
        Me.Panel1.Controls.Add(Me.txtSaleCategory)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Controls.Add(Me.txtSaleDiscount)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Controls.Add(Me.txtSalePrice)
        Me.Panel1.Controls.Add(Me.Label11)
        Me.Panel1.Controls.Add(Me.txtSaleProductName)
        Me.Panel1.Controls.Add(Me.Label12)
        Me.Panel1.Location = New System.Drawing.Point(242, 219)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(404, 197)
        Me.Panel1.TabIndex = 13
        '
        'btnSaleSave
        '
        Me.btnSaleSave.BorderRadius = 5
        Me.btnSaleSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSaleSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSaleSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaleSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSaleSave.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSaleSave.ForeColor = System.Drawing.Color.White
        Me.btnSaleSave.Location = New System.Drawing.Point(314, 131)
        Me.btnSaleSave.Margin = New System.Windows.Forms.Padding(2)
        Me.btnSaleSave.Name = "btnSaleSave"
        Me.btnSaleSave.Size = New System.Drawing.Size(70, 19)
        Me.btnSaleSave.TabIndex = 41
        Me.btnSaleSave.Text = "Save"
        '
        'btnSaleCancel
        '
        Me.btnSaleCancel.BorderRadius = 5
        Me.btnSaleCancel.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSaleCancel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSaleCancel.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaleCancel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSaleCancel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSaleCancel.ForeColor = System.Drawing.Color.White
        Me.btnSaleCancel.Location = New System.Drawing.Point(314, 159)
        Me.btnSaleCancel.Margin = New System.Windows.Forms.Padding(2)
        Me.btnSaleCancel.Name = "btnSaleCancel"
        Me.btnSaleCancel.Size = New System.Drawing.Size(70, 19)
        Me.btnSaleCancel.TabIndex = 40
        Me.btnSaleCancel.Text = "Cancel"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(16, 131)
        Me.Label8.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(91, 20)
        Me.Label8.TabIndex = 16
        Me.Label8.Text = "Item Sold:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(16, 159)
        Me.Label7.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(97, 20)
        Me.Label7.TabIndex = 15
        Me.Label7.Text = "Stock Left:"
        '
        'txtSaleStockLeft
        '
        Me.txtSaleStockLeft.Location = New System.Drawing.Point(145, 162)
        Me.txtSaleStockLeft.Margin = New System.Windows.Forms.Padding(2)
        Me.txtSaleStockLeft.Name = "txtSaleStockLeft"
        Me.txtSaleStockLeft.Size = New System.Drawing.Size(147, 20)
        Me.txtSaleStockLeft.TabIndex = 14
        '
        'txtSaleItemSold
        '
        Me.txtSaleItemSold.Location = New System.Drawing.Point(145, 133)
        Me.txtSaleItemSold.Margin = New System.Windows.Forms.Padding(2)
        Me.txtSaleItemSold.Name = "txtSaleItemSold"
        Me.txtSaleItemSold.Size = New System.Drawing.Size(147, 20)
        Me.txtSaleItemSold.TabIndex = 13
        '
        'txtSaleCategory
        '
        Me.txtSaleCategory.Location = New System.Drawing.Point(145, 104)
        Me.txtSaleCategory.Margin = New System.Windows.Forms.Padding(2)
        Me.txtSaleCategory.Name = "txtSaleCategory"
        Me.txtSaleCategory.Size = New System.Drawing.Size(147, 20)
        Me.txtSaleCategory.TabIndex = 12
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(16, 102)
        Me.Label9.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(86, 20)
        Me.Label9.TabIndex = 11
        Me.Label9.Text = "Category:"
        '
        'txtSaleDiscount
        '
        Me.txtSaleDiscount.Location = New System.Drawing.Point(145, 75)
        Me.txtSaleDiscount.Margin = New System.Windows.Forms.Padding(2)
        Me.txtSaleDiscount.Name = "txtSaleDiscount"
        Me.txtSaleDiscount.Size = New System.Drawing.Size(147, 20)
        Me.txtSaleDiscount.TabIndex = 10
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(16, 72)
        Me.Label10.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(85, 20)
        Me.Label10.TabIndex = 9
        Me.Label10.Text = "Discount:"
        '
        'txtSalePrice
        '
        Me.txtSalePrice.Location = New System.Drawing.Point(145, 44)
        Me.txtSalePrice.Margin = New System.Windows.Forms.Padding(2)
        Me.txtSalePrice.Name = "txtSalePrice"
        Me.txtSalePrice.Size = New System.Drawing.Size(147, 20)
        Me.txtSalePrice.TabIndex = 8
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(16, 41)
        Me.Label11.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(54, 20)
        Me.Label11.TabIndex = 7
        Me.Label11.Text = "Price:"
        '
        'txtSaleProductName
        '
        Me.txtSaleProductName.Location = New System.Drawing.Point(145, 16)
        Me.txtSaleProductName.Margin = New System.Windows.Forms.Padding(2)
        Me.txtSaleProductName.Name = "txtSaleProductName"
        Me.txtSaleProductName.Size = New System.Drawing.Size(147, 20)
        Me.txtSaleProductName.TabIndex = 6
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(16, 14)
        Me.Label12.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(127, 20)
        Me.Label12.TabIndex = 5
        Me.Label12.Text = "Product Name:"
        '
        'txtSaleProductID
        '
        Me.txtSaleProductID.Location = New System.Drawing.Point(332, 172)
        Me.txtSaleProductID.Margin = New System.Windows.Forms.Padding(2)
        Me.txtSaleProductID.Name = "txtSaleProductID"
        Me.txtSaleProductID.Size = New System.Drawing.Size(147, 20)
        Me.txtSaleProductID.TabIndex = 12
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.Red
        Me.Label13.Location = New System.Drawing.Point(340, 99)
        Me.Label13.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(247, 44)
        Me.Label13.TabIndex = 11
        Me.Label13.Text = "Point of Sale"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(238, 172)
        Me.Label14.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(95, 20)
        Me.Label14.TabIndex = 10
        Me.Label14.Text = "Product ID"
        '
        'UCPOS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.txtSaleProductID)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label14)
        Me.Name = "UCPOS"
        Me.Size = New System.Drawing.Size(884, 523)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnSaleSave As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnSaleCancel As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtSaleStockLeft As TextBox
    Friend WithEvents txtSaleItemSold As TextBox
    Friend WithEvents txtSaleCategory As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtSaleDiscount As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtSalePrice As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtSaleProductName As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents txtSaleProductID As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
End Class
