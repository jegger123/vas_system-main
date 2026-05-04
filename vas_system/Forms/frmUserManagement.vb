Imports Org.BouncyCastle.Asn1.X509
Imports DeathCodez.Security
Imports Org.BouncyCastle.Bcpg.Sig

Public Class frmUserManagement
    Private tmpID As Integer

    Private Sub ClearText()
        txtUsername.Clear()
        txtPassword.Clear()
        'txtContact.Clear()
        txtFullname.Clear()

        'cboUsertype.SelectedIndex = -1
        btnSave.Text = "&Save"
    End Sub
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearText()
    End Sub
    Private Function isValid() As Boolean
        If txtUsername.Text = "" Then txtUsername.Focus() : Return False
        If txtPassword.Text = "" Then txtPassword.Focus() : Return False
        If txtFullname.Text = "" Then txtFullname.Focus() : Return False
        Return True
    End Function
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If btnSave.Text = "&Save" Then
            If Not isValid() Then Exit Sub

            Dim ans As DialogResult = MsgBox("Do you want to save this user?", MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Information, "User Creation")
            If ans = Windows.Forms.DialogResult.No Then Exit Sub

            Dim usr As New User
            With usr
                .Username = txtUsername.Text
                .Password = HashString(txtPassword.Text)
                .Fullname = txtFullname.Text
                '.ContactNumber = txtContact.Text
                .Role = cboRole.Text
                .Status = IIf(cbStatus.Checked = True, 1, 0)
                .SaveUser()
            End With

            MsgBox("Successfully Save", MsgBoxStyle.Information, "User Creation")
        Else
            Dim ans As DialogResult = MsgBox("Do you want to update this user?", MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Information, "User Update")
            If ans = Windows.Forms.DialogResult.No Then Exit Sub

            Dim usr As New User
            With usr
                .LoadUser(tmpID)
                .Username = txtUsername.Text
                If txtPassword.Text <> "" Then
                    .Password = Encrypt(txtPassword.Text)
                End If
                .Fullname = txtFullname.Text
                '.ContactNumber = txtContact.Text
                .Role = cboRole.Text
                .Status = IIf(cbStatus.Checked = True, 1, 0)
                .UpdateUser()
            End With

            MsgBox("Successfully Update", MsgBoxStyle.Information, "User Update")
        End If
        LoadUser()
        ClearText()
    End Sub

    Private Sub LoadUser()
        Dim mysql As String = "Select * From tbl_user"
        Dim ds As DataSet = LoadSQL(mysql, "tbl_user")
        lvUser.Items.Clear()

        For Each dr As DataRow In ds.Tables(0).Rows
            Dim lv As ListViewItem = lvUser.Items.Add(dr("uname").ToString())
            lv.SubItems.Add(dr("fullname").ToString())
            'lv.SubItems.Add(dr("contactnum").ToString())
            'lv.SubItems.Add(dr("utype").ToString())
            lv.SubItems.Add(IIf(dr("status").ToString() = "1", "Active", "Inactive"))
            lv.SubItems.Add(dr("role").ToString())
            lv.Tag = dr("id").ToString()
        Next
    End Sub
    Private Sub frmUserManagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUser()
    End Sub
    Private Sub lvUser_DoubleClick(sender As Object, e As EventArgs) Handles lvUser.DoubleClick
        If lvUser.SelectedItems.Count = 0 Then Exit Sub

        Dim usr As New User

        Dim idx As Integer = lvUser.FocusedItem.Tag
        With usr
            .LoadUser(idx)
            tmpID = .ID
            txtUsername.Text = .Username
            'txtPassword.Text = .Password
            txtFullname.Text = .Fullname
            'txtContact.Text = .ContactNumber
            'cboUsertype.Text = .UserType
            cbStatus.Checked = IIf(.Status = 1, True, False)
            cboRole.Text = .Role
        End With
        txtUsername.Enabled = False
        txtPassword.Clear()
        cbStatus.Enabled = True
        btnSave.Text = "&Update"
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        If txtSearch.Text = "" Then Exit Sub

        Dim mysql As String = "Select * From tbl_user where UPPER(uname) like UPPER('%" & txtSearch.Text & "%') or "
        mysql &= "UPPER(fullname) like UPPER('%" & txtSearch.Text & "%')"
        Dim ds As DataSet = LoadSQL(mysql, "tbl_user")
        lvUser.Items.Clear()

        For Each dr As DataRow In ds.Tables(0).Rows
            Dim lv As ListViewItem = lvUser.Items.Add(dr("uname").ToString())
            lv.SubItems.Add(dr("fullname").ToString())
            'lv.SubItems.Add(dr("contactnum").ToString())
            'lv.SubItems.Add(dr("utype").ToString())
            lv.SubItems.Add(IIf(dr("status").ToString() = "1", "Active", "Inactive"))
            lv.SubItems.Add(dr("role").ToString())
            lv.Tag = dr("id").ToString()
        Next
    End Sub

    Private Sub txtSearch_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSearch.KeyPress
        If isEnter(e) Then
            btnSearch.PerformClick()
        End If
    End Sub
    Private Sub lvUser_KeyDown(sender As Object, e As KeyEventArgs) Handles lvUser.KeyDown
        If e.KeyCode = Keys.Delete Then

            If lvUser.SelectedItems.Count = 0 Then Exit Sub

            Dim idx As Integer
            If Not Integer.TryParse(lvUser.FocusedItem.Tag.ToString(), idx) Then Exit Sub

            Dim username As String = lvUser.FocusedItem.Text

            Dim ans As DialogResult = MsgBox("Delete user: " & username & " ?", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Delete User")
            If ans = DialogResult.No Then Exit Sub

            ' MAIN DELETE
            SQLCommand("DELETE FROM tbl_user WHERE id = " & idx)

            MsgBox("User deleted successfully!", MsgBoxStyle.Information)

            LoadUser()
        End If
    End Sub


End Class