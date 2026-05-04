<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmImport_client_records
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
        txtPath = New TextBox()
        btnBrowse = New Button()
        lblStatus = New Label()
        pbStatus = New ProgressBar()
        btnImport = New Button()
        ofdImport = New OpenFileDialog()
        Panel1 = New Panel()
        GroupBox2 = New GroupBox()
        GroupBox1.SuspendLayout()
        Panel1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        GroupBox1.Controls.Add(txtPath)
        GroupBox1.Controls.Add(btnBrowse)
        GroupBox1.Location = New Point(3, 2)
        GroupBox1.Margin = New Padding(2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(2)
        GroupBox1.Size = New Size(954, 60)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Select Import Template"
        ' 
        ' txtPath
        ' 
        txtPath.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtPath.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtPath.Location = New Point(4, 23)
        txtPath.Margin = New Padding(2)
        txtPath.Name = "txtPath"
        txtPath.ReadOnly = True
        txtPath.Size = New Size(810, 29)
        txtPath.TabIndex = 3
        ' 
        ' btnBrowse
        ' 
        btnBrowse.Dock = DockStyle.Right
        btnBrowse.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        btnBrowse.Location = New Point(838, 18)
        btnBrowse.Margin = New Padding(2)
        btnBrowse.Name = "btnBrowse"
        btnBrowse.Size = New Size(114, 40)
        btnBrowse.TabIndex = 1
        btnBrowse.Text = "&Browse"
        btnBrowse.UseVisualStyleBackColor = True
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Dock = DockStyle.Bottom
        lblStatus.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        lblStatus.Location = New Point(3, 59)
        lblStatus.Margin = New Padding(2, 0, 2, 0)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(38, 21)
        lblStatus.TabIndex = 2
        lblStatus.Text = "N/A"
        ' 
        ' pbStatus
        ' 
        pbStatus.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pbStatus.Location = New Point(5, 21)
        pbStatus.Margin = New Padding(2)
        pbStatus.Name = "pbStatus"
        pbStatus.Size = New Size(813, 20)
        pbStatus.TabIndex = 4
        ' 
        ' btnImport
        ' 
        btnImport.Dock = DockStyle.Right
        btnImport.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        btnImport.Location = New Point(840, 19)
        btnImport.Margin = New Padding(2)
        btnImport.Name = "btnImport"
        btnImport.Size = New Size(114, 61)
        btnImport.TabIndex = 5
        btnImport.Text = "&Import"
        btnImport.UseVisualStyleBackColor = True
        ' 
        ' ofdImport
        ' 
        ofdImport.Filter = "Client Template|*.xlsx"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ActiveCaption
        Panel1.Controls.Add(GroupBox2)
        Panel1.Controls.Add(GroupBox1)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(963, 160)
        Panel1.TabIndex = 6
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        GroupBox2.Controls.Add(pbStatus)
        GroupBox2.Controls.Add(lblStatus)
        GroupBox2.Controls.Add(btnImport)
        GroupBox2.Location = New Point(0, 67)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(957, 83)
        GroupBox2.TabIndex = 6
        GroupBox2.TabStop = False
        ' 
        ' frmImport_client_records
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(963, 159)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedToolWindow
        Margin = New Padding(2)
        Name = "frmImport_client_records"
        Text = "Import Client Records"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        Panel1.ResumeLayout(False)
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtPath As TextBox
    Friend WithEvents btnBrowse As Button
    Friend WithEvents lblStatus As Label
    Friend WithEvents pbStatus As ProgressBar
    Friend WithEvents btnImport As Button
    Friend WithEvents ofdImport As OpenFileDialog
    Friend WithEvents Panel1 As Panel
    Friend WithEvents GroupBox2 As GroupBox
End Class
