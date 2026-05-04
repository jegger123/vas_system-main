Public Class frmTransaction_list
    Private Sub frmTransaction_list_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Load_Business_Notes()
    End Sub

    Private Sub Load_Business_Notes(Optional ByVal strSearch As String = "")
        Dim strSql As String = String.Empty
        If strSearch <> "" Then
            strSql = "Select b.business_name, b.phone_no, b.id, a.agent_id, a.notes, a.transdate, a.call_result, a.call_count "
            strSql &= "From tbl_transaction a "
            strSql &= "Inner Join tbl_clients b On a.client_id = b.id "
            strSql &= "Where a.agent_id = " & ComputerUser.ID & " And b.phone_no Like '%" & strSearch & "%'"
        Else
            strSql = "Select b.business_name, b.phone_no, b.id, a.agent_id, a.notes, a.transdate, a.call_result, a.call_count "
            strSql &= "From tbl_transaction a "
            strSql &= "Inner Join tbl_clients b on a.client_id = b.id "
            strSql &= "Where a.agent_id = " & ComputerUser.ID
            strSql &= " Order by a.id desc limit 100"
        End If

        Dim ds As DataSet = LoadSQL(strSql)
        Dim cnt As Integer

        If ds.Tables(0).Rows.Count = 0 Then Exit Sub

        lvTransaction.Items.Clear()
        For Each dr As DataRow In ds.Tables(0).Rows
            cnt += 1
            Dim lv As ListViewItem = lvTransaction.Items.Add(cnt)
            lv.SubItems.Add(dr("business_name").ToString)
            lv.SubItems.Add(dr("phone_no").ToString)
            lv.SubItems.Add(CDate(dr("transdate").ToString))
            lv.SubItems.Add(dr("notes").ToString)
            lv.SubItems.Add(dr("call_result").ToString)
            lv.SubItems.Add(IIf(dr("call_count").ToString = "", "0", dr("call_count").ToString))
        Next
    End Sub

    Private Sub txtSearch_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSearch.KeyPress
        If isEnter(e) Then btnSearch.PerformClick()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Load_Business_Notes(txtSearch.Text)
    End Sub

End Class