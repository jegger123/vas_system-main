Imports Microsoft.VisualBasic.ApplicationServices

Public Class frmCreateClient
    Private tmpID As Integer
    Private Sub frmCreateClient_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Load_Client()
    End Sub

    Private Sub Load_Client(Optional ByVal str As String = "")
        Dim mysql As String = String.Empty
        If str = "" Then
            mysql = "Select * From tbl_client_v2 Order by id desc limit 100"
        Else
            mysql = "Select * from tbl_client_v2 Where fullname like '%" & str & "%'"
        End If

        Dim ds As DataSet = LoadSQL(mysql, "tbl_client_v2")
        Dim cnt As Integer
        lvClient.Items.Clear()
        For Each dr As DataRow In ds.Tables(0).Rows
            cnt += 1
            Dim lv As ListViewItem = lvClient.Items.Add(cnt)
            lv.SubItems.Add(dr("fullname").ToString())
            lv.SubItems.Add(IIf(dr("status").ToString() = "1", "Active", "Inactive"))
            lv.Tag = dr("id").ToString()
        Next

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Load_Client(txtSearch.Text)
    End Sub

    Private Sub txtSearch_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSearch.KeyPress
        If isEnter(e) Then btnSearch.PerformClick()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If btnSave.Text = "&Save" Then
            If Not isValid() Then Exit Sub

            Dim ans As DialogResult = MsgBox("Do you want to save this client?", MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Information, "User Creation")
            If ans = Windows.Forms.DialogResult.No Then Exit Sub

            Dim clt As New Client_v2
            With clt
                .Fullname = txtFullname.Text
                .Status = IIf(cbStatus.Checked = True, 1, 0)
                .SaveClient()
            End With

            MsgBox("Successfully Save", MsgBoxStyle.Information, "Information")
        Else

            Dim ans As DialogResult = MsgBox("Do you want to update this client?", MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Information, "User Creation")
            If ans = Windows.Forms.DialogResult.No Then Exit Sub

            Dim clt As New Client_v2
            With clt
                .load_client(tmpID)
                .Fullname = txtFullname.Text
                .Status = IIf(cbStatus.Checked = True, "1", "0")
                .UpdateClient()
            End With

            MsgBox("Successfully Updated", MsgBoxStyle.Information, "Information")
        End If

        Load_Client()
        txtFullname.Clear()
    End Sub

    Private Function isValid() As Boolean
        If txtFullname.Text = "" Then Return False : MsgBox("Invalid Fullname", MsgBoxStyle.Critical, "Error")

        Return True
    End Function

    Private Sub lvClient_DoubleClick(sender As Object, e As EventArgs) Handles lvClient.DoubleClick
        If lvClient.SelectedItems.Count = 0 Then Exit Sub

        Dim clt As New Client_v2

        Dim idx As Integer = lvClient.FocusedItem.Tag
        With clt
            .load_client(idx)
            tmpID = .ID
            txtFullname.Text = .Fullname
            cbStatus.Checked = IIf(.Status = 1, True, False)
        End With

        cbStatus.Enabled = True
        btnSave.Text = "&Update"
    End Sub
    Private Sub lvClient_KeyDown(sender As Object, e As KeyEventArgs) Handles lvClient.KeyDown
        If e.KeyCode = Keys.Delete Then

            If lvClient.SelectedItems.Count = 0 Then Exit Sub

            Dim idx As Integer
            If Not Integer.TryParse(lvClient.FocusedItem.Tag.ToString(), idx) Then Exit Sub

            ' Get the correct fullname (SubItem(1), not Text which is just the counter)
            Dim fullname As String = lvClient.FocusedItem.SubItems(1).Text

            Dim ans As DialogResult = MsgBox("Delete client: " & fullname & " ?",
                                        MsgBoxStyle.YesNo + MsgBoxStyle.Question,
                                        "Delete Client")
            If ans = DialogResult.No Then Exit Sub

            ' ✅ FIX: Delete from correct table
            SQLCommand("DELETE FROM tbl_client_v2 WHERE id = " & idx)

            MsgBox("Client deleted successfully!", MsgBoxStyle.Information)

            ' Refresh list after delete
            Load_Client()
        End If
    End Sub

    Private Sub ListBox1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub
End Class