<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAssignClient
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
        btnSave = New Button()
        GroupBox1 = New GroupBox()
        cboState = New TextBox()
        txtCity = New TextBox()
        Label8 = New Label()
        Label7 = New Label()
        txtArea = New TextBox()
        Label6 = New Label()
        txtCounty = New TextBox()
        Label5 = New Label()
        txtTotalGet = New TextBox()
        Label4 = New Label()
        lvClient = New ListView()
        ColumnHeader1 = New ColumnHeader()
        ColumnHeader2 = New ColumnHeader()
        ColumnHeader3 = New ColumnHeader()
        ColumnHeader4 = New ColumnHeader()
        ColumnHeader5 = New ColumnHeader()
        ColumnHeader6 = New ColumnHeader()
        ColumnHeader7 = New ColumnHeader()
        ColumnHeader8 = New ColumnHeader()
        ColumnHeader9 = New ColumnHeader()
        ColumnHeader10 = New ColumnHeader()
        ColumnHeader11 = New ColumnHeader()
        ColumnHeader12 = New ColumnHeader()
        Label3 = New Label()
        cboClientV2 = New ComboBox()
        Label2 = New Label()
        dgClient = New DataGridView()
        Column1 = New DataGridViewCheckBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        Column6 = New DataGridViewTextBoxColumn()
        Column7 = New DataGridViewTextBoxColumn()
        Column8 = New DataGridViewTextBoxColumn()
        Column9 = New DataGridViewTextBoxColumn()
        Column10 = New DataGridViewTextBoxColumn()
        Column11 = New DataGridViewTextBoxColumn()
        Column12 = New DataGridViewTextBoxColumn()
        Column13 = New DataGridViewTextBoxColumn()
        btnAssign = New Button()
        btnSearch = New Button()
        txtSearch = New TextBox()
        cboAgent = New ComboBox()
        Label1 = New Label()
        Panel1.SuspendLayout()
        GroupBox1.SuspendLayout()
        CType(dgClient, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ActiveCaption
        Panel1.Controls.Add(btnSave)
        Panel1.Controls.Add(GroupBox1)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(910, 614)
        Panel1.TabIndex = 0
        ' 
        ' btnSave
        ' 
        btnSave.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point)
        btnSave.Location = New Point(394, 570)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(93, 36)
        btnSave.TabIndex = 6
        btnSave.Text = "&Save"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(cboState)
        GroupBox1.Controls.Add(txtCity)
        GroupBox1.Controls.Add(Label8)
        GroupBox1.Controls.Add(Label7)
        GroupBox1.Controls.Add(txtArea)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(txtCounty)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(txtTotalGet)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(lvClient)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(cboClientV2)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(dgClient)
        GroupBox1.Controls.Add(btnAssign)
        GroupBox1.Controls.Add(btnSearch)
        GroupBox1.Controls.Add(txtSearch)
        GroupBox1.Controls.Add(cboAgent)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Location = New Point(12, 3)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(890, 561)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        ' 
        ' cboState
        ' 
        cboState.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        cboState.Location = New Point(82, 64)
        cboState.Name = "cboState"
        cboState.Size = New Size(112, 29)
        cboState.TabIndex = 18
        ' 
        ' txtCity
        ' 
        txtCity.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtCity.Location = New Point(304, 110)
        txtCity.Name = "txtCity"
        txtCity.Size = New Size(112, 29)
        txtCity.TabIndex = 17
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label8.Location = New Point(271, 111)
        Label8.Name = "Label8"
        Label8.Size = New Size(37, 21)
        Label8.TabIndex = 16
        Label8.Text = "City"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label7.Location = New Point(441, 113)
        Label7.Name = "Label7"
        Label7.Size = New Size(82, 21)
        Label7.TabIndex = 15
        Label7.Text = "Area Code"
        ' 
        ' txtArea
        ' 
        txtArea.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtArea.Location = New Point(526, 111)
        txtArea.Name = "txtArea"
        txtArea.Size = New Size(112, 29)
        txtArea.TabIndex = 14
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label6.Location = New Point(304, 66)
        Label6.Name = "Label6"
        Label6.Size = New Size(60, 21)
        Label6.TabIndex = 13
        Label6.Text = "County"
        ' 
        ' txtCounty
        ' 
        txtCounty.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtCounty.Location = New Point(365, 62)
        txtCounty.Name = "txtCounty"
        txtCounty.Size = New Size(112, 29)
        txtCounty.TabIndex = 12
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label5.Location = New Point(502, 63)
        Label5.Name = "Label5"
        Label5.Size = New Size(73, 21)
        Label5.TabIndex = 11
        Label5.Text = "SIC Code"
        ' 
        ' txtTotalGet
        ' 
        txtTotalGet.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtTotalGet.Location = New Point(83, 106)
        txtTotalGet.Name = "txtTotalGet"
        txtTotalGet.Size = New Size(140, 29)
        txtTotalGet.TabIndex = 10
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label4.Location = New Point(7, 109)
        Label4.Name = "Label4"
        Label4.Size = New Size(70, 21)
        Label4.TabIndex = 9
        Label4.Text = "Total Get"
        ' 
        ' lvClient
        ' 
        lvClient.Columns.AddRange(New ColumnHeader() {ColumnHeader1, ColumnHeader2, ColumnHeader3, ColumnHeader4, ColumnHeader5, ColumnHeader6, ColumnHeader7, ColumnHeader8, ColumnHeader9, ColumnHeader10, ColumnHeader11, ColumnHeader12})
        lvClient.FullRowSelect = True
        lvClient.Location = New Point(6, 347)
        lvClient.Name = "lvClient"
        lvClient.Size = New Size(872, 206)
        lvClient.TabIndex = 1
        lvClient.UseCompatibleStateImageBehavior = False
        lvClient.View = View.Details
        ' 
        ' ColumnHeader1
        ' 
        ColumnHeader1.Text = "#"
        ' 
        ' ColumnHeader2
        ' 
        ColumnHeader2.Text = "Business Name"
        ColumnHeader2.Width = 150
        ' 
        ' ColumnHeader3
        ' 
        ColumnHeader3.Text = "Phone No"
        ' 
        ' ColumnHeader4
        ' 
        ColumnHeader4.Text = "Title"
        ' 
        ' ColumnHeader5
        ' 
        ColumnHeader5.Text = "Contact Name"
        ' 
        ' ColumnHeader6
        ' 
        ColumnHeader6.Text = "Address"
        ' 
        ' ColumnHeader7
        ' 
        ColumnHeader7.Text = "City"
        ' 
        ' ColumnHeader8
        ' 
        ColumnHeader8.Text = "Country"
        ' 
        ' ColumnHeader9
        ' 
        ColumnHeader9.Text = "State"
        ' 
        ' ColumnHeader10
        ' 
        ColumnHeader10.Text = "Zip Code"
        ' 
        ' ColumnHeader11
        ' 
        ColumnHeader11.Text = "SIC Code"
        ' 
        ' ColumnHeader12
        ' 
        ColumnHeader12.Text = "SIC Description"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label3.Location = New Point(7, 65)
        Label3.Name = "Label3"
        Label3.Size = New Size(44, 21)
        Label3.TabIndex = 7
        Label3.Text = "State"
        ' 
        ' cboClientV2
        ' 
        cboClientV2.DropDownStyle = ComboBoxStyle.DropDownList
        cboClientV2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        cboClientV2.FormattingEnabled = True
        cboClientV2.Location = New Point(487, 22)
        cboClientV2.Name = "cboClientV2"
        cboClientV2.Size = New Size(391, 29)
        cboClientV2.TabIndex = 4
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label2.Location = New Point(425, 25)
        Label2.Name = "Label2"
        Label2.Size = New Size(50, 21)
        Label2.TabIndex = 3
        Label2.Text = "Client"
        ' 
        ' dgClient
        ' 
        dgClient.AllowUserToAddRows = False
        dgClient.AllowUserToOrderColumns = True
        dgClient.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgClient.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3, Column4, Column5, Column6, Column7, Column8, Column9, Column10, Column11, Column12, Column13})
        dgClient.Location = New Point(7, 157)
        dgClient.Name = "dgClient"
        dgClient.RowHeadersVisible = False
        dgClient.RowTemplate.Height = 25
        dgClient.Size = New Size(871, 184)
        dgClient.TabIndex = 6
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "#"
        Column1.Name = "Column1"
        Column1.Width = 30
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "Business Name"
        Column2.Name = "Column2"
        Column2.Width = 150
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "Phone No"
        Column3.Name = "Column3"
        ' 
        ' Column4
        ' 
        Column4.HeaderText = "Title"
        Column4.Name = "Column4"
        ' 
        ' Column5
        ' 
        Column5.HeaderText = "Contact Name"
        Column5.Name = "Column5"
        Column5.Width = 150
        ' 
        ' Column6
        ' 
        Column6.HeaderText = "Address"
        Column6.Name = "Column6"
        Column6.Width = 250
        ' 
        ' Column7
        ' 
        Column7.HeaderText = "City"
        Column7.Name = "Column7"
        ' 
        ' Column8
        ' 
        Column8.HeaderText = "Country"
        Column8.Name = "Column8"
        ' 
        ' Column9
        ' 
        Column9.HeaderText = "State"
        Column9.Name = "Column9"
        ' 
        ' Column10
        ' 
        Column10.HeaderText = "Zip Code"
        Column10.Name = "Column10"
        ' 
        ' Column11
        ' 
        Column11.HeaderText = "SIC Code"
        Column11.Name = "Column11"
        ' 
        ' Column12
        ' 
        Column12.HeaderText = "SIC Description"
        Column12.Name = "Column12"
        Column12.Width = 250
        ' 
        ' Column13
        ' 
        Column13.HeaderText = "client_id"
        Column13.Name = "Column13"
        Column13.Visible = False
        ' 
        ' btnAssign
        ' 
        btnAssign.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point)
        btnAssign.Location = New Point(785, 109)
        btnAssign.Name = "btnAssign"
        btnAssign.Size = New Size(93, 36)
        btnAssign.TabIndex = 5
        btnAssign.Text = "&Assign"
        btnAssign.UseVisualStyleBackColor = True
        ' 
        ' btnSearch
        ' 
        btnSearch.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point)
        btnSearch.Location = New Point(785, 57)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(93, 36)
        btnSearch.TabIndex = 3
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' txtSearch
        ' 
        txtSearch.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtSearch.Location = New Point(578, 59)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(112, 29)
        txtSearch.TabIndex = 2
        ' 
        ' cboAgent
        ' 
        cboAgent.DropDownStyle = ComboBoxStyle.DropDownList
        cboAgent.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        cboAgent.FormattingEnabled = True
        cboAgent.Location = New Point(82, 22)
        cboAgent.Name = "cboAgent"
        cboAgent.Size = New Size(339, 29)
        cboAgent.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label1.Location = New Point(6, 25)
        Label1.Name = "Label1"
        Label1.Size = New Size(51, 21)
        Label1.TabIndex = 0
        Label1.Text = "Agent"
        ' 
        ' frmAssignClient
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(910, 614)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedToolWindow
        Name = "frmAssignClient"
        Text = "Assign Client"
        Panel1.ResumeLayout(False)
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(dgClient, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cboAgent As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents lvClient As ListView
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnAssign As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents dgClient As DataGridView
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents cboClientV2 As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents ColumnHeader4 As ColumnHeader
    Friend WithEvents ColumnHeader5 As ColumnHeader
    Friend WithEvents ColumnHeader6 As ColumnHeader
    Friend WithEvents ColumnHeader7 As ColumnHeader
    Friend WithEvents ColumnHeader8 As ColumnHeader
    Friend WithEvents ColumnHeader9 As ColumnHeader
    Friend WithEvents ColumnHeader10 As ColumnHeader
    Friend WithEvents ColumnHeader11 As ColumnHeader
    Friend WithEvents ColumnHeader12 As ColumnHeader
    Friend WithEvents txtTotalGet As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Column1 As DataGridViewCheckBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Column7 As DataGridViewTextBoxColumn
    Friend WithEvents Column8 As DataGridViewTextBoxColumn
    Friend WithEvents Column9 As DataGridViewTextBoxColumn
    Friend WithEvents Column10 As DataGridViewTextBoxColumn
    Friend WithEvents Column11 As DataGridViewTextBoxColumn
    Friend WithEvents Column12 As DataGridViewTextBoxColumn
    Friend WithEvents Column13 As DataGridViewTextBoxColumn
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtCounty As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtArea As TextBox
    Friend WithEvents txtCity As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents cboState As TextBox
End Class
