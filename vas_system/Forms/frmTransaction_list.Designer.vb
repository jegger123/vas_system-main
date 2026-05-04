<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTransaction_list
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Panel1 = New Panel()
        TableLayoutPanel1 = New TableLayoutPanel()
        lvTransaction = New ListView()
        ColumnHeader1 = New ColumnHeader()
        ColumnHeader2 = New ColumnHeader()
        ColumnHeader18 = New ColumnHeader()
        ColumnHeader3 = New ColumnHeader()
        ColumnHeader4 = New ColumnHeader()
        ColumnHeader5 = New ColumnHeader()
        ColumnHeader19 = New ColumnHeader()
        ColumnHeader24 = New ColumnHeader()
        ColumnHeader25 = New ColumnHeader()
        TableLayoutPanel2 = New TableLayoutPanel()
        txtSearch = New TextBox()
        btnSearch = New Button()
        Panel1.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ActiveCaption
        Panel1.Controls.Add(TableLayoutPanel1)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(984, 834)
        Panel1.TabIndex = 0
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 1
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Controls.Add(lvTransaction, 0, 1)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 0, 0)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 2
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 5F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 95F))
        TableLayoutPanel1.Size = New Size(984, 834)
        TableLayoutPanel1.TabIndex = 2
        ' 
        ' lvTransaction
        ' 
        lvTransaction.Columns.AddRange(New ColumnHeader() {ColumnHeader1, ColumnHeader2, ColumnHeader18, ColumnHeader3, ColumnHeader4, ColumnHeader5, ColumnHeader19, ColumnHeader24, ColumnHeader25})
        lvTransaction.Dock = DockStyle.Fill
        lvTransaction.FullRowSelect = True
        lvTransaction.Location = New Point(3, 44)
        lvTransaction.Name = "lvTransaction"
        lvTransaction.Size = New Size(978, 787)
        lvTransaction.TabIndex = 1
        lvTransaction.UseCompatibleStateImageBehavior = False
        lvTransaction.View = View.Details
        ' 
        ' ColumnHeader1
        ' 
        ColumnHeader1.Text = "#"
        ' 
        ' ColumnHeader2
        ' 
        ColumnHeader2.Text = "Bussiness Name"
        ColumnHeader2.Width = 250
        ' 
        ' ColumnHeader18
        ' 
        ColumnHeader18.Text = "Phone No"
        ColumnHeader18.Width = 100
        ' 
        ' ColumnHeader3
        ' 
        ColumnHeader3.Text = "Date"
        ColumnHeader3.Width = 100
        ' 
        ' ColumnHeader4
        ' 
        ColumnHeader4.Text = "Notes"
        ColumnHeader4.Width = 250
        ' 
        ' ColumnHeader5
        ' 
        ColumnHeader5.Text = "Call Result"
        ColumnHeader5.Width = 100
        ' 
        ' ColumnHeader19
        ' 
        ColumnHeader19.Text = "Call Count"
        ColumnHeader19.Width = 100
        ' 
        ' ColumnHeader24
        ' 
        ColumnHeader24.Text = "contactname"
        ColumnHeader24.Width = 0
        ' 
        ' ColumnHeader25
        ' 
        ColumnHeader25.Text = "phoneno"
        ColumnHeader25.Width = 0
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 2
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 90F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 10F))
        TableLayoutPanel2.Controls.Add(txtSearch, 0, 0)
        TableLayoutPanel2.Controls.Add(btnSearch, 1, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(3, 3)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 1
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.Size = New Size(978, 35)
        TableLayoutPanel2.TabIndex = 2
        ' 
        ' txtSearch
        ' 
        txtSearch.Dock = DockStyle.Fill
        txtSearch.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtSearch.Location = New Point(3, 3)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(874, 29)
        txtSearch.TabIndex = 0
        ' 
        ' btnSearch
        ' 
        btnSearch.Dock = DockStyle.Fill
        btnSearch.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point)
        btnSearch.Location = New Point(883, 3)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(92, 29)
        btnSearch.TabIndex = 1
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' frmTransaction_list
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(984, 834)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedToolWindow
        Name = "frmTransaction_list"
        Text = "Transaction List"
        Panel1.ResumeLayout(False)
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel2.ResumeLayout(False)
        TableLayoutPanel2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents lvTransaction As ListView
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader18 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents ColumnHeader4 As ColumnHeader
    Friend WithEvents ColumnHeader5 As ColumnHeader
    Friend WithEvents ColumnHeader19 As ColumnHeader
    Friend WithEvents ColumnHeader24 As ColumnHeader
    Friend WithEvents ColumnHeader25 As ColumnHeader
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
End Class
