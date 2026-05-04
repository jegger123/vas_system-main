<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAssign_list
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
        GroupBox1 = New GroupBox()
        btnUpdateAgent = New Button()
        Label3 = New Label()
        cbAgent = New ComboBox()
        btnSearch = New Button()
        lvAssign = New ListView()
        ColumnHeader1 = New ColumnHeader()
        ColumnHeader2 = New ColumnHeader()
        ColumnHeader3 = New ColumnHeader()
        ColumnHeader4 = New ColumnHeader()
        ColumnHeader16 = New ColumnHeader()
        txtSearch = New TextBox()
        lvAssign_Detail = New ListView()
        ColumnHeader5 = New ColumnHeader()
        ColumnHeader6 = New ColumnHeader()
        ColumnHeader7 = New ColumnHeader()
        ColumnHeader8 = New ColumnHeader()
        ColumnHeader9 = New ColumnHeader()
        ColumnHeader10 = New ColumnHeader()
        ColumnHeader11 = New ColumnHeader()
        ColumnHeader12 = New ColumnHeader()
        ColumnHeader13 = New ColumnHeader()
        ColumnHeader14 = New ColumnHeader()
        ColumnHeader15 = New ColumnHeader()
        ColumnHeader17 = New ColumnHeader()
        Panel1.SuspendLayout()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ActiveCaption
        Panel1.Controls.Add(GroupBox1)
        Panel1.Controls.Add(lvAssign_Detail)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1187, 578)
        Panel1.TabIndex = 0
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        GroupBox1.Controls.Add(btnUpdateAgent)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(cbAgent)
        GroupBox1.Controls.Add(btnSearch)
        GroupBox1.Controls.Add(lvAssign)
        GroupBox1.Controls.Add(txtSearch)
        GroupBox1.Location = New Point(0, 0)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(375, 380)
        GroupBox1.TabIndex = 4
        GroupBox1.TabStop = False
        ' 
        ' btnUpdateAgent
        ' 
        btnUpdateAgent.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point)
        btnUpdateAgent.Location = New Point(237, 308)
        btnUpdateAgent.Name = "btnUpdateAgent"
        btnUpdateAgent.Size = New Size(92, 38)
        btnUpdateAgent.TabIndex = 10
        btnUpdateAgent.Text = "&Update"
        btnUpdateAgent.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label3.Location = New Point(21, 311)
        Label3.Name = "Label3"
        Label3.Size = New Size(51, 21)
        Label3.TabIndex = 9
        Label3.Text = "Agent"
        ' 
        ' cbAgent
        ' 
        cbAgent.DropDownStyle = ComboBoxStyle.DropDownList
        cbAgent.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        cbAgent.FormattingEnabled = True
        cbAgent.Location = New Point(78, 308)
        cbAgent.Name = "cbAgent"
        cbAgent.Size = New Size(153, 29)
        cbAgent.TabIndex = 5
        ' 
        ' btnSearch
        ' 
        btnSearch.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point)
        btnSearch.Location = New Point(277, 16)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(92, 38)
        btnSearch.TabIndex = 1
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' lvAssign
        ' 
        lvAssign.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lvAssign.Columns.AddRange(New ColumnHeader() {ColumnHeader1, ColumnHeader2, ColumnHeader3, ColumnHeader4, ColumnHeader16})
        lvAssign.FullRowSelect = True
        lvAssign.Location = New Point(6, 60)
        lvAssign.Name = "lvAssign"
        lvAssign.Size = New Size(363, 223)
        lvAssign.TabIndex = 0
        lvAssign.UseCompatibleStateImageBehavior = False
        lvAssign.View = View.Details
        ' 
        ' ColumnHeader1
        ' 
        ColumnHeader1.Text = "#"
        ' 
        ' ColumnHeader2
        ' 
        ColumnHeader2.Text = "Agent Name"
        ColumnHeader2.Width = 100
        ' 
        ' ColumnHeader3
        ' 
        ColumnHeader3.Text = "Client Name"
        ColumnHeader3.Width = 100
        ' 
        ' ColumnHeader4
        ' 
        ColumnHeader4.Text = "Total Get"
        ColumnHeader4.Width = 100
        ' 
        ' ColumnHeader16
        ' 
        ColumnHeader16.Text = "Date"
        ColumnHeader16.Width = 100
        ' 
        ' txtSearch
        ' 
        txtSearch.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtSearch.Location = New Point(6, 22)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(265, 29)
        txtSearch.TabIndex = 2
        ' 
        ' lvAssign_Detail
        ' 
        lvAssign_Detail.Columns.AddRange(New ColumnHeader() {ColumnHeader5, ColumnHeader6, ColumnHeader7, ColumnHeader8, ColumnHeader9, ColumnHeader10, ColumnHeader11, ColumnHeader12, ColumnHeader13, ColumnHeader14, ColumnHeader15, ColumnHeader17})
        lvAssign_Detail.Dock = DockStyle.Right
        lvAssign_Detail.FullRowSelect = True
        lvAssign_Detail.Location = New Point(375, 0)
        lvAssign_Detail.Name = "lvAssign_Detail"
        lvAssign_Detail.Size = New Size(812, 578)
        lvAssign_Detail.TabIndex = 3
        lvAssign_Detail.UseCompatibleStateImageBehavior = False
        lvAssign_Detail.View = View.Details
        ' 
        ' ColumnHeader5
        ' 
        ColumnHeader5.Text = "#"
        ' 
        ' ColumnHeader6
        ' 
        ColumnHeader6.Text = "Business Name"
        ColumnHeader6.Width = 250
        ' 
        ' ColumnHeader7
        ' 
        ColumnHeader7.Text = "Phone No"
        ColumnHeader7.Width = 100
        ' 
        ' ColumnHeader8
        ' 
        ColumnHeader8.Text = "Title"
        ColumnHeader8.Width = 100
        ' 
        ' ColumnHeader9
        ' 
        ColumnHeader9.Text = "Contact Name"
        ColumnHeader9.Width = 100
        ' 
        ' ColumnHeader10
        ' 
        ColumnHeader10.Text = "Address"
        ' 
        ' ColumnHeader11
        ' 
        ColumnHeader11.Text = "City"
        ' 
        ' ColumnHeader12
        ' 
        ColumnHeader12.Text = "Country"
        ' 
        ' ColumnHeader13
        ' 
        ColumnHeader13.Text = "State"
        ' 
        ' ColumnHeader14
        ' 
        ColumnHeader14.Text = "SIC Code"
        ' 
        ' ColumnHeader15
        ' 
        ColumnHeader15.Text = "SIC Description"
        ' 
        ' ColumnHeader17
        ' 
        ColumnHeader17.Text = "AssignID"
        ColumnHeader17.Width = 0
        ' 
        ' frmAssign_list
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1187, 578)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedToolWindow
        Name = "frmAssign_list"
        Text = "Assign List"
        Panel1.ResumeLayout(False)
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents lvAssign As ListView
    Friend WithEvents lvAssign_Detail As ListView
    Friend WithEvents ColumnHeader5 As ColumnHeader
    Friend WithEvents ColumnHeader6 As ColumnHeader
    Friend WithEvents ColumnHeader7 As ColumnHeader
    Friend WithEvents ColumnHeader8 As ColumnHeader
    Friend WithEvents ColumnHeader9 As ColumnHeader
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents ColumnHeader4 As ColumnHeader
    Friend WithEvents ColumnHeader10 As ColumnHeader
    Friend WithEvents ColumnHeader11 As ColumnHeader
    Friend WithEvents ColumnHeader12 As ColumnHeader
    Friend WithEvents ColumnHeader13 As ColumnHeader
    Friend WithEvents ColumnHeader14 As ColumnHeader
    Friend WithEvents ColumnHeader15 As ColumnHeader
    Friend WithEvents ColumnHeader16 As ColumnHeader
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents ColumnHeader17 As ColumnHeader
    Friend WithEvents cbAgent As ComboBox
    Friend WithEvents btnUpdateAgent As Button
    Friend WithEvents Label3 As Label
End Class
