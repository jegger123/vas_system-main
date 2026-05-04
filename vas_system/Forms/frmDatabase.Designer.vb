<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDatabase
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
        txtDatabasename = New TextBox()
        Label4 = New Label()
        btnSave = New Button()
        txtPass = New TextBox()
        Label3 = New Label()
        txtUser = New TextBox()
        Label2 = New Label()
        btnTestConnection = New Button()
        txtSource = New TextBox()
        Label1 = New Label()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ActiveCaption
        Panel1.Controls.Add(txtDatabasename)
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(btnSave)
        Panel1.Controls.Add(txtPass)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(txtUser)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(btnTestConnection)
        Panel1.Controls.Add(txtSource)
        Panel1.Controls.Add(Label1)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(417, 243)
        Panel1.TabIndex = 0
        ' 
        ' txtDatabasename
        ' 
        txtDatabasename.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtDatabasename.Location = New Point(92, 122)
        txtDatabasename.Name = "txtDatabasename"
        txtDatabasename.Size = New Size(313, 29)
        txtDatabasename.TabIndex = 3
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label4.Location = New Point(12, 125)
        Label4.Name = "Label4"
        Label4.Size = New Size(74, 21)
        Label4.TabIndex = 8
        Label4.Text = "Database"
        ' 
        ' btnSave
        ' 
        btnSave.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point)
        btnSave.Location = New Point(254, 157)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(151, 75)
        btnSave.TabIndex = 5
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' txtPass
        ' 
        txtPass.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtPass.Location = New Point(92, 82)
        txtPass.Name = "txtPass"
        txtPass.Size = New Size(313, 29)
        txtPass.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label3.Location = New Point(12, 85)
        Label3.Name = "Label3"
        Label3.Size = New Size(76, 21)
        Label3.TabIndex = 5
        Label3.Text = "Password"
        ' 
        ' txtUser
        ' 
        txtUser.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtUser.Location = New Point(92, 44)
        txtUser.Name = "txtUser"
        txtUser.Size = New Size(313, 29)
        txtUser.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label2.Location = New Point(12, 47)
        Label2.Name = "Label2"
        Label2.Size = New Size(42, 21)
        Label2.TabIndex = 3
        Label2.Text = "User"
        ' 
        ' btnTestConnection
        ' 
        btnTestConnection.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point)
        btnTestConnection.Location = New Point(92, 157)
        btnTestConnection.Name = "btnTestConnection"
        btnTestConnection.Size = New Size(143, 75)
        btnTestConnection.TabIndex = 4
        btnTestConnection.Text = "Test Connection"
        btnTestConnection.UseVisualStyleBackColor = True
        ' 
        ' txtSource
        ' 
        txtSource.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtSource.Location = New Point(92, 6)
        txtSource.Name = "txtSource"
        txtSource.Size = New Size(313, 29)
        txtSource.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label1.Location = New Point(12, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(58, 21)
        Label1.TabIndex = 0
        Label1.Text = "Source"
        ' 
        ' frmDatabase
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(417, 243)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedToolWindow
        Name = "frmDatabase"
        Text = "Database"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtPass As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtUser As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents btnTestConnection As Button
    Friend WithEvents txtSource As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents txtDatabasename As TextBox
    Friend WithEvents Label4 As Label
End Class
