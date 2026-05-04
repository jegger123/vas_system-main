Imports Microsoft.VisualBasic.ApplicationServices
Imports Org.BouncyCastle.Bcpg.Sig


Public Class frmTransaction
    Private ht_ClientV2 As New Hashtable
    Dim intClientID As Integer
    Dim intCnt_temp As Integer = 0
    Private Sub frmTransaction_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Load_Client()
        Load_Business_Notes() ' ✅ load history on start

    End Sub

    Private Sub Load_Client()
        Dim strSql As String = "Select b.fullname, a.client_v2_id From tbl_assign_client a Inner Join tbl_client_v2 b on a.client_v2_id = b.id "
        strSql &= "Where a.agent_id = " & ComputerUser.ID
        Dim ds As DataSet = LoadSQL(strSql)

        If ds.Tables(0).Rows.Count = 0 Then MsgBox("No client assign", MsgBoxStyle.Information, "Information") : Exit Sub

        cboClientname.Items.Clear()

        For Each dr As DataRow In ds.Tables(0).Rows
            cboClientname.Items.Add(dr("fullname").ToString)
            ht_ClientV2.Add(dr("fullname").ToString, dr("client_v2_id").ToString)
        Next

        If cboClientname.Items.Count <> 0 Then
            cboClientname.SelectedIndex = 0
        End If

    End Sub

    Private Sub Load_Assign_Client(ByVal intClientID As Integer, Optional ByVal strSearch As String = "")
        Dim strSql As String = String.Empty
        If strSearch <> "" Then
            strSql = "Select c.business_name, c.phone_no, c.title, c.contact_name, c.address, "
            strSql &= "c.city, c.county, c.state, c.zip_code, c.sic_code, c.sic_description, c.id, c.call_count, c.call_result, c.notes, c.updated_by "
            strSql &= "From tbl_assign_client a "
            strSql &= "Inner Join tbl_assign_detail b On b.assign_id = a.id "
            strSql &= "Inner Join tbl_clients c On c.id = b.client_id "
            strSql &= "Where (c.business_name like '%" & strSearch & "%' or c.sic_code like '%" & strSearch & "%' "
            strSql &= "or c.sic_description like '%" & strSearch & "%') and a.client_v2_id = '" & intClientID & "' and a.agent_id = " & ComputerUser.ID
        Else
            strSql = "Select c.business_name, c.phone_no, c.title, c.contact_name, c.address, "
            strSql &= "c.city, c.county, c.state, c.zip_code, c.sic_code, c.sic_description, c.id, c.call_count, c.call_result, c.notes, c.updated_by "
            strSql &= "From tbl_assign_client a "
            strSql &= "Inner Join tbl_assign_detail b On b.assign_id = a.id "
            strSql &= "Inner Join tbl_clients c On c.id = b.client_id "
            strSql &= "Where a.client_v2_id = '" & intClientID & "' and a.agent_id = " & ComputerUser.ID
        End If
        Dim ds As DataSet = LoadSQL(strSql)
        Dim cnt As Integer

        lvAssignList.Items.Clear()
        For Each dr As DataRow In ds.Tables(0).Rows
            cnt += 1
            Dim lv As ListViewItem = lvAssignList.Items.Add(cnt)
            lv.SubItems.Add(dr("call_count").ToString)
            lv.SubItems.Add(dr("call_result").ToString)
            lv.SubItems.Add(dr("notes").ToString)
            lv.SubItems.Add(dr("business_name").ToString)
            lv.SubItems.Add(dr("phone_no").ToString)
            lv.SubItems.Add(dr("title").ToString)
            lv.SubItems.Add(dr("contact_name").ToString)
            lv.SubItems.Add(dr("address").ToString)
            lv.SubItems.Add(dr("city").ToString)
            lv.SubItems.Add(dr("county").ToString)
            lv.SubItems.Add(dr("state").ToString)
            lv.SubItems.Add(dr("zip_code").ToString)
            lv.SubItems.Add(dr("sic_code").ToString)
            lv.SubItems.Add(dr("sic_description").ToString)
            lv.SubItems.Add(dr("updated_by").ToString)
            lv.Tag = dr("id").ToString
        Next
    End Sub

    'Private Sub Load_Business_Notes(Optional ByVal strSearch As String = "")
    '    Dim strSql As String = String.Empty
    '    If strSearch <> "" Then
    '        strSql = "Select b.business_name, b.phone_no, b.id, a.agent_id, a.notes, a.transdate, a.call_result, a.call_count "
    '        strSql &= "From tbl_transaction a "
    '        strSql &= "Inner Join tbl_clients b On a.client_id = b.id "
    '        strSql &= "Where a.agent_id = " & ComputerUser.ID & " And b.business_name Like '%" & strSearch & "%'"
    '    Else
    '        strSql = "Select b.business_name, b.phone_no, b.id, a.agent_id, a.notes, a.transdate, a.call_result, a.call_count "
    '        strSql &= "From tbl_transaction a "
    '        strSql &= "Inner Join tbl_clients b on a.client_id = b.id "
    '        strSql &= "Where a.agent_id = " & ComputerUser.ID
    '        strSql &= " Order by a.id desc limit 100"
    '    End If

    '    Dim ds As DataSet = LoadSQL(strSql)
    '    Dim cnt As Integer

    '    If ds.Tables(0).Rows.Count = 0 Then Exit Sub

    '    lvTransaction.Items.Clear()
    '    For Each dr As DataRow In ds.Tables(0).Rows
    '        cnt += 1
    '        Dim lv As ListViewItem = lvTransaction.Items.Add(cnt)
    '        lv.SubItems.Add(dr("business_name").ToString)
    '        lv.SubItems.Add(dr("phone_no").ToString)
    '        lv.SubItems.Add(CDate(dr("transdate").ToString))
    '        lv.SubItems.Add(dr("notes").ToString)
    '        lv.SubItems.Add(dr("call_result").ToString)
    '        lv.SubItems.Add(IIf(dr("call_count").ToString = "", "0", dr("call_count").ToString))
    '    Next
    'End Sub

    'Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
    '    Load_Business_Notes(txtSearch.Text)
    'End Sub


    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearText()
    End Sub

    Private Sub ClearText()
        'cboClientname.SelectedIndex = -1
        txtNotes.Clear()
        'txtCallResult.Clear()
        cboCall_Result.SelectedIndex = -1
        intClientID = 0
        txtBusinessName.Clear()
        txtCity.Clear()
        txtAddress.Clear()
        txtCounty.Clear()
        txtState.Clear()
        txtPhoneNo.Clear()
        txtContactname.Clear()
        txtCallCount.Clear()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If lvTransaction.Items.Count = 0 Then MsgBox("Transaction list is empty", MsgBoxStyle.Critical, "Error") : Exit Sub

        Dim ans As DialogResult = MsgBox("Do you want to save this?", MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Information, "User Creation")
        If ans = Windows.Forms.DialogResult.No Then Exit Sub

        Dim cdata As Transaction
        For Each lv As ListViewItem In lvTransaction.Items
            cdata = New Transaction
            With cdata
                .Agent_ID = ComputerUser.ID
                .Client_ID = Convert.ToInt64(lv.Tag)
                .Transdate = CDate(lv.SubItems(3).Text)
                .Notes = lv.SubItems(4).Text
                .Call_Result = lv.SubItems(5).Text
                .Call_Count = lv.SubItems(6).Text
                .UpdatedBy = ComputerUser.Fullname

                .Save_Transaction()

                .Update_LeadList(
        Convert.ToInt32(lv.Tag),
        lv.SubItems(5).Text,
        lv.SubItems(2).Text,
        Convert.ToInt32(lv.SubItems(6).Text),
        ComputerUser.Fullname,
        lv.SubItems(7).Text,
        lv.SubItems(8).Text,
        lv.SubItems(4).Text
    )
            End With
        Next

        MsgBox("Successfully Save", MsgBoxStyle.Information, "Information")

        Load_Assign_Client(ht_ClientV2(cboClientname.Text))
        ClearText()
        lvTransaction.Items.Clear()
        intCnt_temp = 0
    End Sub

    Private Sub cboClientname_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboClientname.SelectedIndexChanged
        Load_Assign_Client(ht_ClientV2(cboClientname.Text))
    End Sub

    Private Sub lvAssignList_DoubleClick(sender As Object, e As EventArgs) Handles lvAssignList.DoubleClick
        If lvAssignList.SelectedItems.Count = 0 Then Exit Sub

        Dim idx As Integer = lvAssignList.FocusedItem.Tag
        intClientID = idx

        txtBusinessName.Text = lvAssignList.FocusedItem.SubItems(4).Text
        txtPhoneNo.Text = lvAssignList.FocusedItem.SubItems(5).Text
        txtContactname.Text = lvAssignList.FocusedItem.SubItems(7).Text
        txtAddress.Text = lvAssignList.FocusedItem.SubItems(8).Text
        txtCity.Text = lvAssignList.FocusedItem.SubItems(9).Text
        txtCounty.Text = lvAssignList.FocusedItem.SubItems(10).Text
        txtState.Text = lvAssignList.FocusedItem.SubItems(11).Text


        txtCallCount.Text = Convert.ToInt64(lvAssignList.FocusedItem.SubItems(1).Text) + 1


        Load_Business_Notes(txtBusinessName.Text)
    End Sub

    Private Sub btnAssign_Search_Click(sender As Object, e As EventArgs) Handles btnAssign_Search.Click
        If cboClientname.SelectedIndex = -1 Then MsgBox("No client selected", MsgBoxStyle.Critical, "Error") : Exit Sub
        Load_Assign_Client(ht_ClientV2(cboClientname.Text), txtAssign_Search.Text)
    End Sub

    Private Sub txtAssign_Search_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAssign_Search.KeyPress
        If isEnter(e) Then btnAssign_Search.PerformClick()
    End Sub

    Private Sub txtCallCount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCallCount.KeyPress
        DigitOnly(e, True)
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If intClientID = 0 Then MsgBox("No client selected", MsgBoxStyle.Critical, "Error") : Exit Sub
        If cboCall_Result.SelectedIndex = -1 Then MsgBox("Call result is required", MsgBoxStyle.Critical, "Error") : Exit Sub

        intCnt_temp += 1
        Dim lv = lvTransaction.Items.Add(intCnt_temp)
        lv.SubItems.Add(txtBusinessName.Text)
        lv.SubItems.Add(txtPhoneNo.Text)
        lv.SubItems.Add(Date.Now)
        lv.SubItems.Add(txtNotes.Text)
        lv.SubItems.Add(cboCall_Result.Text)
        lv.SubItems.Add(txtCallCount.Text)
        lv.SubItems.Add(txtContactname.Text)
        lv.SubItems.Add(txtPhoneNo.Text)
        lv.Tag = intClientID

        ClearText()
    End Sub

    Private Sub frmTransaction(sender As Object, e As EventArgs) Handles MyBase.Load
        Load_Business_Notes()
    End Sub

    Private Sub Load_Business_Notes(Optional ByVal strSearch As String = "")
        Dim strSql As String = String.Empty

        If strSearch <> "" Then
            strSql = "Select b.business_name, b.phone_no, b.id, a.agent_id, a.updatedby,  a.transdate, a.call_result, a.call_count "
            strSql &= "From tbl_transaction a "
            strSql &= "Inner Join tbl_clients b On a.client_id = b.id "
            strSql &= "Where b.business_name Like '%" & strSearch & "%' "
            strSql &= "Order by a.id desc limit 100"
        Else
            strSql = "Select b.business_name, b.phone_no, b.id, a.agent_id,   a.updatedby, a.transdate, a.call_result, a.call_count "
            strSql &= "From tbl_transaction a "
            strSql &= "Inner Join tbl_clients b on a.client_id = b.id "
            strSql &= "Order by a.id desc limit 0"
        End If
        Dim ds As DataSet = LoadSQL(strSql)
        Dim cnt As Integer

        lvHistory.Items.Clear()

        If ds.Tables(0).Rows.Count = 0 Then Exit Sub

        For Each dr As DataRow In ds.Tables(0).Rows
            cnt += 1
            Dim lv As ListViewItem = lvHistory.Items.Add(cnt)
            lv.SubItems.Add(dr("business_name").ToString)
            lv.SubItems.Add(dr("phone_no").ToString)
            lv.SubItems.Add(CDate(dr("transdate").ToString))
            lv.SubItems.Add(dr("updatedby").ToString)
            lv.SubItems.Add(dr("call_result").ToString)
            lv.SubItems.Add(If(dr("call_count").ToString = "", "0", dr("call_count").ToString))
        Next
    End Sub



End Class
