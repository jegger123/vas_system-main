<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCreateClient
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
        GroupBox2 = New GroupBox()
        txtSearch = New TextBox()
        btnSearch = New Button()
        lvClient = New ListView()
        ColumnHeader1 = New ColumnHeader()
        ColumnHeader2 = New ColumnHeader()
        ColumnHeader3 = New ColumnHeader()
        GroupBox1 = New GroupBox()
        btnSave = New Button()
        btnClear = New Button()
        Label3 = New Label()
        cbStatus = New CheckBox()
        txtFullname = New TextBox()
        Label6 = New Label()
        Panel1.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ActiveCaption
        Panel1.Controls.Add(GroupBox2)
        Panel1.Controls.Add(GroupBox1)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1043, 332)
        Panel1.TabIndex = 0
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(txtSearch)
        GroupBox2.Controls.Add(btnSearch)
        GroupBox2.Controls.Add(lvClient)
        GroupBox2.Location = New Point(404, 3)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(627, 323)
        GroupBox2.TabIndex = 2
        GroupBox2.TabStop = False
        GroupBox2.Text = "List"
        ' 
        ' txtSearch
        ' 
        txtSearch.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtSearch.Location = New Point(7, 18)
        txtSearch.Margin = New Padding(4, 3, 4, 3)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(514, 26)
        txtSearch.TabIndex = 13
        ' 
        ' btnSearch
        ' 
        btnSearch.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point)
        btnSearch.Location = New Point(528, 15)
        btnSearch.Margin = New Padding(4, 3, 4, 3)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(88, 33)
        btnSearch.TabIndex = 14
        btnSearch.Text = "S&earch"
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' lvClient
        ' 
        lvClient.Columns.AddRange(New ColumnHeader() {ColumnHeader1, ColumnHeader2, ColumnHeader3})
        lvClient.FullRowSelect = True
        lvClient.Location = New Point(7, 52)
        lvClient.Margin = New Padding(4, 3, 4, 3)
        lvClient.Name = "lvClient"
        lvClient.Size = New Size(610, 265)
        lvClient.TabIndex = 8
        lvClient.UseCompatibleStateImageBehavior = False
        lvClient.View = View.Details
        ' 
        ' ColumnHeader1
        ' 
        ColumnHeader1.Text = "#"
        ' 
        ' ColumnHeader2
        ' 
        ColumnHeader2.Text = "Fullname"
        ColumnHeader2.Width = 350
        ' 
        ' ColumnHeader3
        ' 
        ColumnHeader3.Text = "Status"
        ColumnHeader3.Width = 100
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(btnSave)
        GroupBox1.Controls.Add(btnClear)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(cbStatus)
        GroupBox1.Controls.Add(txtFullname)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Location = New Point(3, 3)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(396, 164)
        GroupBox1.TabIndex = 1
        GroupBox1.TabStop = False
        GroupBox1.Text = "Client Information"
        ' 
        ' btnSave
        ' 
        btnSave.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point)
        btnSave.Location = New Point(45, 103)
        btnSave.Margin = New Padding(4, 3, 4, 3)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(121, 46)
        btnSave.TabIndex = 6
        btnSave.Text = "&Save"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point)
        btnClear.Location = New Point(218, 103)
        btnClear.Margin = New Padding(4, 3, 4, 3)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(121, 46)
        btnClear.TabIndex = 7
        btnClear.Text = "&Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label3.Location = New Point(9, 26)
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(74, 20)
        Label3.TabIndex = 6
        Label3.Text = "Fullname"
        ' 
        ' cbStatus
        ' 
        cbStatus.AutoSize = True
        cbStatus.Checked = True
        cbStatus.CheckState = CheckState.Checked
        cbStatus.Enabled = False
        cbStatus.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point)
        cbStatus.Location = New Point(144, 54)
        cbStatus.Margin = New Padding(4, 3, 4, 3)
        cbStatus.Name = "cbStatus"
        cbStatus.Size = New Size(138, 24)
        cbStatus.TabIndex = 5
        cbStatus.Text = "Active / Inactive"
        cbStatus.UseVisualStyleBackColor = True
        ' 
        ' txtFullname
        ' 
        txtFullname.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtFullname.Location = New Point(144, 22)
        txtFullname.Margin = New Padding(4, 3, 4, 3)
        txtFullname.Name = "txtFullname"
        txtFullname.Size = New Size(236, 26)
        txtFullname.TabIndex = 2
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label6.Location = New Point(9, 54)
        Label6.Margin = New Padding(4, 0, 4, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(56, 20)
        Label6.TabIndex = 12
        Label6.Text = "Status"
        ' 
        ' frmCreateClient
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1043, 332)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedToolWindow
        Name = "frmCreateClient"
        Text = "Client Form"
        Panel1.ResumeLayout(False)
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents cbStatus As CheckBox
    Friend WithEvents txtFullname As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents lvClient As ListView
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
End Class
