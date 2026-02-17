<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCCategoryM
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
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Guna2Panel4 = New Guna.UI2.WinForms.Guna2Panel()
        Me.dgvCategory = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnCategoryDelete = New Guna.UI2.WinForms.Guna2Button()
        Me.btnCategoryEdit = New Guna.UI2.WinForms.Guna2Button()
        Me.btnCategoryAdd = New Guna.UI2.WinForms.Guna2Button()
        Me.txtCategoryDescription = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtCategoryName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Guna2HtmlLabel7 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel8 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2Panel4.SuspendLayout()
        CType(Me.dgvCategory, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 25.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Red
        Me.Label2.Location = New System.Drawing.Point(270, 61)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(385, 39)
        Me.Label2.TabIndex = 18
        Me.Label2.Text = "Category Maintenance"
        '
        'Guna2Panel4
        '
        Me.Guna2Panel4.Controls.Add(Me.dgvCategory)
        Me.Guna2Panel4.Location = New System.Drawing.Point(222, 285)
        Me.Guna2Panel4.Margin = New System.Windows.Forms.Padding(2)
        Me.Guna2Panel4.Name = "Guna2Panel4"
        Me.Guna2Panel4.Size = New System.Drawing.Size(440, 177)
        Me.Guna2Panel4.TabIndex = 26
        '
        'dgvCategory
        '
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        Me.dgvCategory.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvCategory.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvCategory.ColumnHeadersHeight = 4
        Me.dgvCategory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvCategory.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgvCategory.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvCategory.Location = New System.Drawing.Point(0, 0)
        Me.dgvCategory.Margin = New System.Windows.Forms.Padding(2)
        Me.dgvCategory.Name = "dgvCategory"
        Me.dgvCategory.RowHeadersVisible = False
        Me.dgvCategory.RowHeadersWidth = 51
        Me.dgvCategory.RowTemplate.Height = 24
        Me.dgvCategory.Size = New System.Drawing.Size(438, 172)
        Me.dgvCategory.TabIndex = 0
        Me.dgvCategory.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvCategory.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgvCategory.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgvCategory.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgvCategory.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgvCategory.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvCategory.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvCategory.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvCategory.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvCategory.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvCategory.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White
        Me.dgvCategory.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgvCategory.ThemeStyle.HeaderStyle.Height = 4
        Me.dgvCategory.ThemeStyle.ReadOnly = False
        Me.dgvCategory.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvCategory.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvCategory.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvCategory.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.dgvCategory.ThemeStyle.RowsStyle.Height = 24
        Me.dgvCategory.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvCategory.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        '
        'btnCategoryDelete
        '
        Me.btnCategoryDelete.BorderRadius = 5
        Me.btnCategoryDelete.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnCategoryDelete.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnCategoryDelete.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnCategoryDelete.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnCategoryDelete.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCategoryDelete.ForeColor = System.Drawing.Color.White
        Me.btnCategoryDelete.Location = New System.Drawing.Point(526, 239)
        Me.btnCategoryDelete.Margin = New System.Windows.Forms.Padding(2)
        Me.btnCategoryDelete.Name = "btnCategoryDelete"
        Me.btnCategoryDelete.Size = New System.Drawing.Size(80, 24)
        Me.btnCategoryDelete.TabIndex = 23
        Me.btnCategoryDelete.Text = "DELETE"
        '
        'btnCategoryEdit
        '
        Me.btnCategoryEdit.BorderRadius = 5
        Me.btnCategoryEdit.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnCategoryEdit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnCategoryEdit.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnCategoryEdit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnCategoryEdit.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCategoryEdit.ForeColor = System.Drawing.Color.White
        Me.btnCategoryEdit.Location = New System.Drawing.Point(414, 239)
        Me.btnCategoryEdit.Margin = New System.Windows.Forms.Padding(2)
        Me.btnCategoryEdit.Name = "btnCategoryEdit"
        Me.btnCategoryEdit.Size = New System.Drawing.Size(80, 24)
        Me.btnCategoryEdit.TabIndex = 24
        Me.btnCategoryEdit.Text = "EDIT"
        '
        'btnCategoryAdd
        '
        Me.btnCategoryAdd.BorderRadius = 5
        Me.btnCategoryAdd.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnCategoryAdd.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnCategoryAdd.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnCategoryAdd.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnCategoryAdd.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCategoryAdd.ForeColor = System.Drawing.Color.White
        Me.btnCategoryAdd.Location = New System.Drawing.Point(304, 239)
        Me.btnCategoryAdd.Margin = New System.Windows.Forms.Padding(2)
        Me.btnCategoryAdd.Name = "btnCategoryAdd"
        Me.btnCategoryAdd.Size = New System.Drawing.Size(80, 24)
        Me.btnCategoryAdd.TabIndex = 25
        Me.btnCategoryAdd.Text = "ADD"
        '
        'txtCategoryDescription
        '
        Me.txtCategoryDescription.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtCategoryDescription.DefaultText = ""
        Me.txtCategoryDescription.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtCategoryDescription.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtCategoryDescription.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCategoryDescription.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCategoryDescription.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCategoryDescription.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCategoryDescription.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCategoryDescription.Location = New System.Drawing.Point(456, 195)
        Me.txtCategoryDescription.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.txtCategoryDescription.Name = "txtCategoryDescription"
        Me.txtCategoryDescription.PlaceholderText = ""
        Me.txtCategoryDescription.SelectedText = ""
        Me.txtCategoryDescription.Size = New System.Drawing.Size(166, 24)
        Me.txtCategoryDescription.TabIndex = 21
        '
        'txtCategoryName
        '
        Me.txtCategoryName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtCategoryName.DefaultText = ""
        Me.txtCategoryName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtCategoryName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtCategoryName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCategoryName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCategoryName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCategoryName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCategoryName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCategoryName.Location = New System.Drawing.Point(456, 152)
        Me.txtCategoryName.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.txtCategoryName.Name = "txtCategoryName"
        Me.txtCategoryName.PlaceholderText = ""
        Me.txtCategoryName.SelectedText = ""
        Me.txtCategoryName.Size = New System.Drawing.Size(166, 24)
        Me.txtCategoryName.TabIndex = 22
        '
        'Guna2HtmlLabel7
        '
        Me.Guna2HtmlLabel7.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel7.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel7.Location = New System.Drawing.Point(272, 195)
        Me.Guna2HtmlLabel7.Margin = New System.Windows.Forms.Padding(2)
        Me.Guna2HtmlLabel7.Name = "Guna2HtmlLabel7"
        Me.Guna2HtmlLabel7.Size = New System.Drawing.Size(176, 22)
        Me.Guna2HtmlLabel7.TabIndex = 19
        Me.Guna2HtmlLabel7.Text = "Category Description:"
        '
        'Guna2HtmlLabel8
        '
        Me.Guna2HtmlLabel8.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel8.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel8.Location = New System.Drawing.Point(272, 154)
        Me.Guna2HtmlLabel8.Margin = New System.Windows.Forms.Padding(2)
        Me.Guna2HtmlLabel8.Name = "Guna2HtmlLabel8"
        Me.Guna2HtmlLabel8.Size = New System.Drawing.Size(131, 22)
        Me.Guna2HtmlLabel8.TabIndex = 20
        Me.Guna2HtmlLabel8.Text = "Category Name:"
        '
        'UCCategoryM
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Guna2Panel4)
        Me.Controls.Add(Me.btnCategoryDelete)
        Me.Controls.Add(Me.btnCategoryEdit)
        Me.Controls.Add(Me.btnCategoryAdd)
        Me.Controls.Add(Me.txtCategoryDescription)
        Me.Controls.Add(Me.txtCategoryName)
        Me.Controls.Add(Me.Guna2HtmlLabel7)
        Me.Controls.Add(Me.Guna2HtmlLabel8)
        Me.Name = "UCCategoryM"
        Me.Size = New System.Drawing.Size(884, 523)
        Me.Guna2Panel4.ResumeLayout(False)
        CType(Me.dgvCategory, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents Guna2Panel4 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents dgvCategory As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents btnCategoryDelete As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnCategoryEdit As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnCategoryAdd As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtCategoryDescription As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtCategoryName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Guna2HtmlLabel7 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel8 As Guna.UI2.WinForms.Guna2HtmlLabel
End Class
