<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmClient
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
        GroupBox1 = New GroupBox()
        TableLayoutPanel1 = New TableLayoutPanel()
        btnSearch = New Button()
        btnExport = New Button()
        txtSearch = New TextBox()
        dgClient = New DataGridView()
        sfd = New SaveFileDialog()
        pbStatus = New ProgressBar()
        lblStatus = New Label()
        Panel1 = New Panel()
        Panel3 = New Panel()
        Panel2 = New Panel()
        Column18 = New DataGridViewTextBoxColumn()
        Column1 = New DataGridViewCheckBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        title = New DataGridViewTextBoxColumn()
        Column6 = New DataGridViewTextBoxColumn()
        Column7 = New DataGridViewTextBoxColumn()
        Column8 = New DataGridViewTextBoxColumn()
        Column9 = New DataGridViewTextBoxColumn()
        Column10 = New DataGridViewTextBoxColumn()
        Column11 = New DataGridViewTextBoxColumn()
        Column12 = New DataGridViewTextBoxColumn()
        Column13 = New DataGridViewTextBoxColumn()
        Column14 = New DataGridViewTextBoxColumn()
        Column15 = New DataGridViewTextBoxColumn()
        Column16 = New DataGridViewTextBoxColumn()
        Column19 = New DataGridViewTextBoxColumn()
        Column17 = New DataGridViewTextBoxColumn()
        Column20 = New DataGridViewTextBoxColumn()
        GroupBox1.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        CType(dgClient, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        Panel3.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        GroupBox1.Controls.Add(TableLayoutPanel1)
        GroupBox1.Controls.Add(txtSearch)
        GroupBox1.Location = New Point(3, 2)
        GroupBox1.Margin = New Padding(3, 2, 3, 2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(3, 2, 3, 2)
        GroupBox1.Size = New Size(1300, 57)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Search"
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 2
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel1.Controls.Add(btnSearch, 0, 0)
        TableLayoutPanel1.Controls.Add(btnExport, 1, 0)
        TableLayoutPanel1.Dock = DockStyle.Right
        TableLayoutPanel1.Location = New Point(1055, 18)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 1
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Size = New Size(242, 37)
        TableLayoutPanel1.TabIndex = 3
        ' 
        ' btnSearch
        ' 
        btnSearch.Dock = DockStyle.Fill
        btnSearch.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        btnSearch.Location = New Point(2, 2)
        btnSearch.Margin = New Padding(2)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(117, 33)
        btnSearch.TabIndex = 5
        btnSearch.Text = "&Search"
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' btnExport
        ' 
        btnExport.AutoSize = True
        btnExport.Dock = DockStyle.Fill
        btnExport.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        btnExport.Location = New Point(124, 2)
        btnExport.Margin = New Padding(3, 2, 3, 2)
        btnExport.Name = "btnExport"
        btnExport.Size = New Size(115, 33)
        btnExport.TabIndex = 2
        btnExport.Text = "&Export"
        btnExport.UseVisualStyleBackColor = True
        ' 
        ' txtSearch
        ' 
        txtSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtSearch.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtSearch.Location = New Point(6, 19)
        txtSearch.Margin = New Padding(3, 2, 3, 2)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(1043, 29)
        txtSearch.TabIndex = 1
        ' 
        ' dgClient
        ' 
        dgClient.AllowUserToAddRows = False
        dgClient.AllowUserToOrderColumns = True
        dgClient.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgClient.Columns.AddRange(New DataGridViewColumn() {Column18, Column1, Column4, Column5, title, Column6, Column7, Column8, Column9, Column10, Column11, Column12, Column13, Column14, Column15, Column16, Column19, Column17, Column20})
        dgClient.Dock = DockStyle.Fill
        dgClient.Location = New Point(0, 0)
        dgClient.Margin = New Padding(3, 2, 3, 2)
        dgClient.Name = "dgClient"
        dgClient.RowHeadersVisible = False
        dgClient.RowHeadersWidth = 51
        dgClient.RowTemplate.Height = 29
        dgClient.Size = New Size(1300, 552)
        dgClient.TabIndex = 1
        ' 
        ' pbStatus
        ' 
        pbStatus.Location = New Point(8, 571)
        pbStatus.Margin = New Padding(2)
        pbStatus.Name = "pbStatus"
        pbStatus.Size = New Size(1240, 11)
        pbStatus.TabIndex = 3
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(564, 584)
        lblStatus.Margin = New Padding(2, 0, 2, 0)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(29, 15)
        lblStatus.TabIndex = 4
        lblStatus.Text = "N/A"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ActiveCaption
        Panel1.Controls.Add(Panel3)
        Panel1.Controls.Add(Panel2)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1311, 628)
        Panel1.TabIndex = 5
        ' 
        ' Panel3
        ' 
        Panel3.Controls.Add(GroupBox1)
        Panel3.Dock = DockStyle.Top
        Panel3.Location = New Point(0, 0)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1311, 67)
        Panel3.TabIndex = 3
        ' 
        ' Panel2
        ' 
        Panel2.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Panel2.Controls.Add(dgClient)
        Panel2.Location = New Point(3, 73)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1300, 552)
        Panel2.TabIndex = 2
        ' 
        ' Column18
        ' 
        Column18.HeaderText = "ID"
        Column18.MinimumWidth = 8
        Column18.Name = "Column18"
        Column18.ReadOnly = True
        Column18.Visible = False
        Column18.Width = 150
        ' 
        ' Column1
        ' 
        Column1.FalseValue = ""
        Column1.FillWeight = 50F
        Column1.HeaderText = ""
        Column1.MinimumWidth = 6
        Column1.Name = "Column1"
        Column1.Width = 30
        ' 
        ' Column4
        ' 
        Column4.HeaderText = "business_name"
        Column4.MinimumWidth = 6
        Column4.Name = "Column4"
        Column4.ReadOnly = True
        Column4.Width = 200
        ' 
        ' Column5
        ' 
        Column5.HeaderText = "phone_no"
        Column5.MinimumWidth = 6
        Column5.Name = "Column5"
        Column5.ReadOnly = True
        Column5.Width = 125
        ' 
        ' title
        ' 
        title.HeaderText = "title"
        title.Name = "title"
        ' 
        ' Column6
        ' 
        Column6.HeaderText = "contact_name"
        Column6.MinimumWidth = 6
        Column6.Name = "Column6"
        Column6.ReadOnly = True
        Column6.Width = 125
        ' 
        ' Column7
        ' 
        Column7.HeaderText = "address"
        Column7.MinimumWidth = 6
        Column7.Name = "Column7"
        Column7.ReadOnly = True
        Column7.Width = 125
        ' 
        ' Column8
        ' 
        Column8.HeaderText = "city"
        Column8.MinimumWidth = 6
        Column8.Name = "Column8"
        Column8.ReadOnly = True
        Column8.Width = 125
        ' 
        ' Column9
        ' 
        Column9.HeaderText = "country"
        Column9.MinimumWidth = 6
        Column9.Name = "Column9"
        Column9.ReadOnly = True
        Column9.Width = 125
        ' 
        ' Column10
        ' 
        Column10.HeaderText = "state"
        Column10.MinimumWidth = 6
        Column10.Name = "Column10"
        Column10.ReadOnly = True
        Column10.Width = 125
        ' 
        ' Column11
        ' 
        Column11.HeaderText = "zip_code"
        Column11.MinimumWidth = 6
        Column11.Name = "Column11"
        Column11.ReadOnly = True
        Column11.Width = 125
        ' 
        ' Column12
        ' 
        Column12.HeaderText = "fax"
        Column12.MinimumWidth = 6
        Column12.Name = "Column12"
        Column12.ReadOnly = True
        Column12.Width = 125
        ' 
        ' Column13
        ' 
        Column13.HeaderText = "annual_sales"
        Column13.MinimumWidth = 6
        Column13.Name = "Column13"
        Column13.ReadOnly = True
        Column13.Width = 125
        ' 
        ' Column14
        ' 
        Column14.HeaderText = "no_employee"
        Column14.MinimumWidth = 6
        Column14.Name = "Column14"
        Column14.ReadOnly = True
        Column14.Width = 125
        ' 
        ' Column15
        ' 
        Column15.HeaderText = "website"
        Column15.MinimumWidth = 6
        Column15.Name = "Column15"
        Column15.ReadOnly = True
        Column15.Width = 125
        ' 
        ' Column16
        ' 
        Column16.HeaderText = "sic_description"
        Column16.MinimumWidth = 6
        Column16.Name = "Column16"
        Column16.ReadOnly = True
        Column16.Width = 125
        ' 
        ' Column19
        ' 
        Column19.HeaderText = "sic_code"
        Column19.MinimumWidth = 8
        Column19.Name = "Column19"
        Column19.Width = 150
        ' 
        ' Column17
        ' 
        Column17.HeaderText = "naics_description"
        Column17.MinimumWidth = 6
        Column17.Name = "Column17"
        Column17.ReadOnly = True
        Column17.Width = 125
        ' 
        ' Column20
        ' 
        Column20.HeaderText = "naics_code"
        Column20.MinimumWidth = 8
        Column20.Name = "Column20"
        Column20.Width = 150
        ' 
        ' frmClient
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1311, 628)
        Controls.Add(Panel1)
        Controls.Add(lblStatus)
        Controls.Add(pbStatus)
        FormBorderStyle = FormBorderStyle.FixedToolWindow
        Margin = New Padding(3, 2, 3, 2)
        Name = "frmClient"
        Text = "Lead List"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        CType(dgClient, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel3.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents dgClient As DataGridView
    Friend WithEvents btnExport As Button
    Friend WithEvents btnSearch As Button
    Friend WithEvents sfd As SaveFileDialog
    Friend WithEvents pbStatus As ProgressBar
    Friend WithEvents lblStatus As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Column18 As DataGridViewTextBoxColumn
    Friend WithEvents Column1 As DataGridViewCheckBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents title As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Column7 As DataGridViewTextBoxColumn
    Friend WithEvents Column8 As DataGridViewTextBoxColumn
    Friend WithEvents Column9 As DataGridViewTextBoxColumn
    Friend WithEvents Column10 As DataGridViewTextBoxColumn
    Friend WithEvents Column11 As DataGridViewTextBoxColumn
    Friend WithEvents Column12 As DataGridViewTextBoxColumn
    Friend WithEvents Column13 As DataGridViewTextBoxColumn
    Friend WithEvents Column14 As DataGridViewTextBoxColumn
    Friend WithEvents Column15 As DataGridViewTextBoxColumn
    Friend WithEvents Column16 As DataGridViewTextBoxColumn
    Friend WithEvents Column19 As DataGridViewTextBoxColumn
    Friend WithEvents Column17 As DataGridViewTextBoxColumn
    Friend WithEvents Column20 As DataGridViewTextBoxColumn
End Class
