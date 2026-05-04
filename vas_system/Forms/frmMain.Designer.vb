<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMain))
        msMenu = New MenuStrip()
        FileToolStripMenuItem = New ToolStripMenuItem()
        ImportClientRecordsToolStripMenuItem = New ToolStripMenuItem()
        LoginToolStripMenuItem = New ToolStripMenuItem()
        TransactionToolStripMenuItem = New ToolStripMenuItem()
        ClientToolStripMenuItem = New ToolStripMenuItem()
        ClientListToolStripMenuItem = New ToolStripMenuItem()
        AssignClientToolStripMenuItem = New ToolStripMenuItem()
        AssignListToolStripMenuItem = New ToolStripMenuItem()
        AssisstClientToolStripMenuItem = New ToolStripMenuItem()
        TransactionToolStripMenuItem1 = New ToolStripMenuItem()
        MaintenanceToolStripMenuItem = New ToolStripMenuItem()
        UserManagementToolStripMenuItem = New ToolStripMenuItem()
        ReportsToolStripMenuItem = New ToolStripMenuItem()
        TransactionReportToolStripMenuItem = New ToolStripMenuItem()
        pChild = New Panel()
        sStatus = New StatusStrip()
        tsUser = New ToolStripStatusLabel()
        tsCurrentDate = New ToolStripStatusLabel()
        tsCashInBank = New ToolStripStatusLabel()
        tmrCurrent = New Timer(components)
        msMenu.SuspendLayout()
        sStatus.SuspendLayout()
        SuspendLayout()
        ' 
        ' msMenu
        ' 
        msMenu.ImageScalingSize = New Size(24, 24)
        msMenu.Items.AddRange(New ToolStripItem() {FileToolStripMenuItem, TransactionToolStripMenuItem, MaintenanceToolStripMenuItem, ReportsToolStripMenuItem})
        msMenu.Location = New Point(0, 0)
        msMenu.Name = "msMenu"
        msMenu.Padding = New Padding(7, 1, 0, 1)
        msMenu.Size = New Size(1081, 24)
        msMenu.TabIndex = 0
        msMenu.Text = "MenuStrip1"
        ' 
        ' FileToolStripMenuItem
        ' 
        FileToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ImportClientRecordsToolStripMenuItem, LoginToolStripMenuItem})
        FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        FileToolStripMenuItem.Size = New Size(37, 22)
        FileToolStripMenuItem.Text = "File"
        ' 
        ' ImportClientRecordsToolStripMenuItem
        ' 
        ImportClientRecordsToolStripMenuItem.Name = "ImportClientRecordsToolStripMenuItem"
        ImportClientRecordsToolStripMenuItem.Size = New Size(189, 22)
        ImportClientRecordsToolStripMenuItem.Text = "Import Client Records"
        ' 
        ' LoginToolStripMenuItem
        ' 
        LoginToolStripMenuItem.Name = "LoginToolStripMenuItem"
        LoginToolStripMenuItem.Size = New Size(189, 22)
        LoginToolStripMenuItem.Text = "&Login"
        ' 
        ' TransactionToolStripMenuItem
        ' 
        TransactionToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ClientToolStripMenuItem, ClientListToolStripMenuItem, AssignClientToolStripMenuItem, AssignListToolStripMenuItem, AssisstClientToolStripMenuItem, TransactionToolStripMenuItem1})
        TransactionToolStripMenuItem.Name = "TransactionToolStripMenuItem"
        TransactionToolStripMenuItem.Size = New Size(79, 22)
        TransactionToolStripMenuItem.Text = "Transaction"
        ' 
        ' ClientToolStripMenuItem
        ' 
        ClientToolStripMenuItem.Name = "ClientToolStripMenuItem"
        ClientToolStripMenuItem.Size = New Size(143, 22)
        ClientToolStripMenuItem.Text = "Lead List"
        ' 
        ' ClientListToolStripMenuItem
        ' 
        ClientListToolStripMenuItem.Name = "ClientListToolStripMenuItem"
        ClientListToolStripMenuItem.Size = New Size(143, 22)
        ClientListToolStripMenuItem.Text = "Client List"
        ' 
        ' AssignClientToolStripMenuItem
        ' 
        AssignClientToolStripMenuItem.Name = "AssignClientToolStripMenuItem"
        AssignClientToolStripMenuItem.Size = New Size(143, 22)
        AssignClientToolStripMenuItem.Text = "Assign Client"
        ' 
        ' AssignListToolStripMenuItem
        ' 
        AssignListToolStripMenuItem.Name = "AssignListToolStripMenuItem"
        AssignListToolStripMenuItem.Size = New Size(143, 22)
        AssignListToolStripMenuItem.Text = "Assign List"
        ' 
        ' AssisstClientToolStripMenuItem
        ' 
        AssisstClientToolStripMenuItem.Name = "AssisstClientToolStripMenuItem"
        AssisstClientToolStripMenuItem.Size = New Size(143, 22)
        AssisstClientToolStripMenuItem.Text = "Assist Client"
        ' 
        ' TransactionToolStripMenuItem1
        ' 
        TransactionToolStripMenuItem1.Name = "TransactionToolStripMenuItem1"
        TransactionToolStripMenuItem1.Size = New Size(143, 22)
        TransactionToolStripMenuItem1.Text = "Transaction"
        ' 
        ' MaintenanceToolStripMenuItem
        ' 
        MaintenanceToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {UserManagementToolStripMenuItem})
        MaintenanceToolStripMenuItem.Name = "MaintenanceToolStripMenuItem"
        MaintenanceToolStripMenuItem.Size = New Size(88, 22)
        MaintenanceToolStripMenuItem.Text = "Maintenance"
        ' 
        ' UserManagementToolStripMenuItem
        ' 
        UserManagementToolStripMenuItem.Name = "UserManagementToolStripMenuItem"
        UserManagementToolStripMenuItem.Size = New Size(180, 22)
        UserManagementToolStripMenuItem.Text = "User Management"
        ' 
        ' ReportsToolStripMenuItem
        ' 
        ReportsToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {TransactionReportToolStripMenuItem})
        ReportsToolStripMenuItem.Name = "ReportsToolStripMenuItem"
        ReportsToolStripMenuItem.Size = New Size(59, 22)
        ReportsToolStripMenuItem.Text = "Reports"
        ReportsToolStripMenuItem.Visible = False
        ' 
        ' TransactionReportToolStripMenuItem
        ' 
        TransactionReportToolStripMenuItem.Name = "TransactionReportToolStripMenuItem"
        TransactionReportToolStripMenuItem.Size = New Size(172, 22)
        TransactionReportToolStripMenuItem.Text = "Transaction Report"
        ' 
        ' pChild
        ' 
        pChild.BackgroundImage = CType(resources.GetObject("pChild.BackgroundImage"), Image)
        pChild.BackgroundImageLayout = ImageLayout.Stretch
        pChild.Dock = DockStyle.Fill
        pChild.Location = New Point(0, 24)
        pChild.Margin = New Padding(4, 3, 4, 3)
        pChild.Name = "pChild"
        pChild.Size = New Size(1081, 582)
        pChild.TabIndex = 1
        ' 
        ' sStatus
        ' 
        sStatus.ImageScalingSize = New Size(24, 24)
        sStatus.Items.AddRange(New ToolStripItem() {tsUser, tsCurrentDate, tsCashInBank})
        sStatus.Location = New Point(0, 584)
        sStatus.Name = "sStatus"
        sStatus.Padding = New Padding(1, 0, 15, 0)
        sStatus.RenderMode = ToolStripRenderMode.Professional
        sStatus.Size = New Size(1081, 22)
        sStatus.TabIndex = 2
        sStatus.Text = "StatusStrip1"
        ' 
        ' tsUser
        ' 
        tsUser.Name = "tsUser"
        tsUser.Size = New Size(30, 17)
        tsUser.Text = "User"
        ' 
        ' tsCurrentDate
        ' 
        tsCurrentDate.Name = "tsCurrentDate"
        tsCurrentDate.Size = New Size(31, 17)
        tsCurrentDate.Text = "Date"
        ' 
        ' tsCashInBank
        ' 
        tsCashInBank.Name = "tsCashInBank"
        tsCashInBank.Size = New Size(29, 17)
        tsCashInBank.Text = "N/A"
        ' 
        ' tmrCurrent
        ' 
        tmrCurrent.Enabled = True
        ' 
        ' frmMain
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1081, 606)
        Controls.Add(sStatus)
        Controls.Add(pChild)
        Controls.Add(msMenu)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        IsMdiContainer = True
        MainMenuStrip = msMenu
        Margin = New Padding(4, 3, 4, 3)
        MaximizeBox = False
        Name = "frmMain"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Main Form"
        WindowState = FormWindowState.Maximized
        msMenu.ResumeLayout(False)
        msMenu.PerformLayout()
        sStatus.ResumeLayout(False)
        sStatus.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents msMenu As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LoginToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents pChild As Panel
    Friend WithEvents sStatus As StatusStrip
    Friend WithEvents tsCurrentDate As ToolStripStatusLabel
    Friend WithEvents tsUser As ToolStripStatusLabel
    Friend WithEvents TransactionToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents tmrCurrent As Timer
    Friend WithEvents tsCashInBank As ToolStripStatusLabel
    Friend WithEvents ClientToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MaintenanceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UserManagementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ImportClientRecordsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AssignClientToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AssisstClientToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClientListToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AssignListToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReportsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TransactionReportToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TransactionToolStripMenuItem1 As ToolStripMenuItem
End Class
