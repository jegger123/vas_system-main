Public Class frmMain
    Friend dateSet As Boolean = False

    Friend Sub NotYetLogin(Optional ByVal st As Boolean = True)
        If st Then
            tsUser.Text = "No User yet"
            'tsUsertype.Text = " "
            tsCashInBank.Text = "N/A"
            LoginToolStripMenuItem.Text = "&Login"
        Else
            tsUser.Text = ComputerUser.Fullname
            'tsUsertype.Text = ComputerUser.UserType
            LoginToolStripMenuItem.Text = "&Logout"
        End If

        TransactionToolStripMenuItem.Enabled = Not st
        ImportClientRecordsToolStripMenuItem.Enabled = Not st
        'ReportsToolStripMenuItem.Enabled = Not st
        MaintenanceToolStripMenuItem.Enabled = Not st
        ReportsToolStripMenuItem.Enabled = Not st
        dateSet = Not st
    End Sub

    Friend Sub Init_Menu_Visible()
        If ComputerUser.Role.ToLower = "admin" Then
            ClientToolStripMenuItem.Visible = True
            ClientListToolStripMenuItem.Visible = True
            AssignClientToolStripMenuItem.Visible = True
            AssignListToolStripMenuItem.Visible = True
            MaintenanceToolStripMenuItem.Visible = True
            ImportClientRecordsToolStripMenuItem.Visible = True
            ReportsToolStripMenuItem.Visible = False
        Else
            ClientToolStripMenuItem.Visible = False
            ClientListToolStripMenuItem.Visible = False
            AssignClientToolStripMenuItem.Visible = False
            AssignListToolStripMenuItem.Visible = False
            MaintenanceToolStripMenuItem.Visible = False
            ImportClientRecordsToolStripMenuItem.Visible = False
            ReportsToolStripMenuItem.Visible = False
        End If
    End Sub

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "VAS" & " | Version " & Me.GetType.Assembly.GetName.Version.ToString
        Init_Database_Config()

        If ComputerUser.Username = "" Then
            NotYetLogin()
        Else
            NotYetLogin(False)
        End If

        'Me.MaximizedBounds = Screen.FromControl(Me).WorkingArea
    End Sub

    Private Sub LoginToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LoginToolStripMenuItem.Click
        If LoginToolStripMenuItem.Text = "&Login" Then
            frmLogin.Show()
        Else
            Dim ans As DialogResult = MsgBox("Do you want to LOGOUT?", MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Information, "Logout")
            If ans = Windows.Forms.DialogResult.No Then Exit Sub

            ComputerUser = Nothing
            Dim formNames As New List(Of String)
            For Each Form In My.Application.OpenForms
                If Form.Name <> "frmMain" Or Not Form.name <> "frmLogin" Then
                    formNames.Add(Form.Name)
                End If
            Next
            For Each currentFormName As String In formNames
                Application.OpenForms(currentFormName).Close()
            Next
            MsgBox("Thank you!", MsgBoxStyle.Information)
            NotYetLogin()
            frmLogin.Show()
        End If
    End Sub

    Private Sub tmrCurrent_Tick(sender As Object, e As EventArgs) Handles tmrCurrent.Tick
        If dateSet Then
            tsCurrentDate.Text = CurrentDate.ToLongDateString & " " & Now.ToString("T")
        Else
            tsCurrentDate.Text = "Date not set"
        End If

    End Sub

    Private Sub Init_Database_Config()

    End Sub

    Private Sub UserManagementToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UserManagementToolStripMenuItem.Click
        If ComputerUser.Role <> "Admin" Then MsgBox("You don’t have access to this module", MsgBoxStyle.Exclamation, "Information") : Exit Sub
        OpenWindowsForm(frmUserManagement)
    End Sub

    Private Sub ClientToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClientToolStripMenuItem.Click
        OpenWindowsForm(frmClient)
    End Sub

    Private Sub ImportClientRecordsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ImportClientRecordsToolStripMenuItem.Click
        If ComputerUser.Role <> "Admin" Then MsgBox("You don’t have access to this module", MsgBoxStyle.Exclamation, "Information") : Exit Sub
        OpenWindowsForm(frmImport_client_records)
    End Sub

    Private Sub AssignClientToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AssignClientToolStripMenuItem.Click
        If ComputerUser.Role <> "Admin" Then MsgBox("You don’t have access to this module", MsgBoxStyle.Exclamation, "Information") : Exit Sub
        OpenWindowsForm(frmAssignClient)
    End Sub

    Private Sub AssisstClientToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AssisstClientToolStripMenuItem.Click
        OpenWindowsForm(frmTransaction)
    End Sub

    Private Sub ClientListToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClientListToolStripMenuItem.Click
        If ComputerUser.Role <> "Admin" Then MsgBox("You don’t have access to this module", MsgBoxStyle.Exclamation, "Information") : Exit Sub
        OpenWindowsForm(frmCreateClient)
    End Sub

    Private Sub AssignListToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AssignListToolStripMenuItem.Click
        If ComputerUser.Role <> "Admin" Then MsgBox("You don’t have access to this module", MsgBoxStyle.Exclamation, "Information") : Exit Sub
        OpenWindowsForm(frmAssign_list)
    End Sub

    Private Sub TransactionToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles TransactionToolStripMenuItem1.Click
        OpenWindowsForm(frmTransaction_list)
    End Sub
End Class