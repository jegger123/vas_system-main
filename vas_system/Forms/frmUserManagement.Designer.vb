<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUserManagement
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
        btnSave = New Button()
        Label1 = New Label()
        txtUsername = New TextBox()
        lvUser = New ListView()
        ColumnHeader1 = New ColumnHeader()
        ColumnHeader2 = New ColumnHeader()
        ColumnHeader5 = New ColumnHeader()
        ColumnHeader3 = New ColumnHeader()
        txtPassword = New TextBox()
        Label2 = New Label()
        txtFullname = New TextBox()
        Label3 = New Label()
        Label6 = New Label()
        cbStatus = New CheckBox()
        btnClear = New Button()
        txtSearch = New TextBox()
        btnSearch = New Button()
        Label4 = New Label()
        cboRole = New ComboBox()
        Panel1 = New Panel()
        GroupBox1 = New GroupBox()
        GroupBox2 = New GroupBox()
        Panel1.SuspendLayout()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnSave
        ' 
        btnSave.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point)
        btnSave.Location = New Point(42, 234)
        btnSave.Margin = New Padding(4, 3, 4, 3)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(121, 46)
        btnSave.TabIndex = 6
        btnSave.Text = "&Save"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label1.Location = New Point(9, 24)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(83, 20)
        Label1.TabIndex = 1
        Label1.Text = "Username"
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtUsername.Location = New Point(144, 22)
        txtUsername.Margin = New Padding(4, 3, 4, 3)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(236, 26)
        txtUsername.TabIndex = 0
        ' 
        ' lvUser
        ' 
        lvUser.Columns.AddRange(New ColumnHeader() {ColumnHeader1, ColumnHeader2, ColumnHeader5, ColumnHeader3})
        lvUser.FullRowSelect = True
        lvUser.Location = New Point(7, 52)
        lvUser.Margin = New Padding(4, 3, 4, 3)
        lvUser.Name = "lvUser"
        lvUser.Size = New Size(610, 265)
        lvUser.TabIndex = 8
        lvUser.UseCompatibleStateImageBehavior = False
        lvUser.View = View.Details
        ' 
        ' ColumnHeader1
        ' 
        ColumnHeader1.Text = "Username"
        ColumnHeader1.Width = 150
        ' 
        ' ColumnHeader2
        ' 
        ColumnHeader2.Text = "Fullname"
        ColumnHeader2.Width = 250
        ' 
        ' ColumnHeader5
        ' 
        ColumnHeader5.Text = "Status"
        ColumnHeader5.Width = 70
        ' 
        ' ColumnHeader3
        ' 
        ColumnHeader3.Text = "Role"
        ColumnHeader3.Width = 150
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtPassword.Location = New Point(144, 59)
        txtPassword.Margin = New Padding(4, 3, 4, 3)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(236, 26)
        txtPassword.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label2.Location = New Point(9, 62)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(78, 20)
        Label2.TabIndex = 4
        Label2.Text = "Password"
        ' 
        ' txtFullname
        ' 
        txtFullname.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtFullname.Location = New Point(144, 96)
        txtFullname.Margin = New Padding(4, 3, 4, 3)
        txtFullname.Name = "txtFullname"
        txtFullname.Size = New Size(236, 26)
        txtFullname.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label3.Location = New Point(9, 100)
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(74, 20)
        Label3.TabIndex = 6
        Label3.Text = "Fullname"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label6.Location = New Point(9, 181)
        Label6.Margin = New Padding(4, 0, 4, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(56, 20)
        Label6.TabIndex = 12
        Label6.Text = "Status"
        ' 
        ' cbStatus
        ' 
        cbStatus.AutoSize = True
        cbStatus.Checked = True
        cbStatus.CheckState = CheckState.Checked
        cbStatus.Enabled = False
        cbStatus.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point)
        cbStatus.Location = New Point(144, 181)
        cbStatus.Margin = New Padding(4, 3, 4, 3)
        cbStatus.Name = "cbStatus"
        cbStatus.Size = New Size(138, 24)
        cbStatus.TabIndex = 5
        cbStatus.Text = "Active / Inactive"
        cbStatus.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point)
        btnClear.Location = New Point(215, 234)
        btnClear.Margin = New Padding(4, 3, 4, 3)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(121, 46)
        btnClear.TabIndex = 7
        btnClear.Text = "&Clear"
        btnClear.UseVisualStyleBackColor = True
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
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label4.Location = New Point(9, 142)
        Label4.Margin = New Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(42, 20)
        Label4.TabIndex = 16
        Label4.Text = "Role"
        ' 
        ' cboRole
        ' 
        cboRole.DropDownStyle = ComboBoxStyle.DropDownList
        cboRole.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        cboRole.FormattingEnabled = True
        cboRole.Items.AddRange(New Object() {"User", "Admin"})
        cboRole.Location = New Point(144, 133)
        cboRole.Name = "cboRole"
        cboRole.Size = New Size(236, 29)
        cboRole.TabIndex = 17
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
        Panel1.TabIndex = 18
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(txtUsername)
        GroupBox1.Controls.Add(cboRole)
        GroupBox1.Controls.Add(btnSave)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(txtPassword)
        GroupBox1.Controls.Add(btnClear)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(cbStatus)
        GroupBox1.Controls.Add(txtFullname)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Location = New Point(3, 3)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(396, 323)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "User Information"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(txtSearch)
        GroupBox2.Controls.Add(btnSearch)
        GroupBox2.Controls.Add(lvUser)
        GroupBox2.Location = New Point(405, 3)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(627, 323)
        GroupBox2.TabIndex = 1
        GroupBox2.TabStop = False
        GroupBox2.Text = "List"
        ' 
        ' frmUserManagement
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1043, 332)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedToolWindow
        Margin = New Padding(4, 3, 4, 3)
        Name = "frmUserManagement"
        Text = "User Management"
        Panel1.ResumeLayout(False)
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        ResumeLayout(False)

    End Sub

    Friend WithEvents btnSave As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lvUser As ListView
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtFullname As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents cbStatus As CheckBox
    Friend WithEvents btnClear As Button
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader5 As ColumnHeader
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents cboRole As ComboBox
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents Panel1 As Panel
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox1 As GroupBox
End Class
