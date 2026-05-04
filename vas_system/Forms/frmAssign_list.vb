Imports Microsoft.VisualBasic.ApplicationServices

Public Class frmAssign_list

    '========================
    ' FORM LOAD
    '========================
    Private Sub frmAssign_list_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Load_Assign()
        Load_Agents()
    End Sub


    '========================
    ' LOAD MAIN LIST
    '========================
    Private Sub Load_Assign(Optional ByVal strSearch As String = "")
        Dim strSql As String

        If strSearch <> "" Then
            strSql = "SELECT b.fullname AS agent, c.fullname AS client, a.total_get, a.transdate, a.id " &
                     "FROM tbl_assign_client a " &
                     "INNER JOIN tbl_user b ON a.agent_id = b.id " &
                     "INNER JOIN tbl_client_v2 c ON c.id = a.client_v2_id " &
                     "WHERE b.fullname LIKE '%" & strSearch & "%' OR c.fullname LIKE '%" & strSearch & "%'"
        Else
            strSql = "SELECT b.fullname AS agent, c.fullname AS client, a.total_get, a.transdate, a.id " &
                     "FROM tbl_assign_client a " &
                     "INNER JOIN tbl_user b ON a.agent_id = b.id " &
                     "INNER JOIN tbl_client_v2 c ON c.id = a.client_v2_id " &
                     "ORDER BY a.id DESC LIMIT 100"
        End If

        Dim ds As DataSet = LoadSQL(strSql, "tbl_assign_client")

        lvAssign.Items.Clear()

        Dim cnt As Integer = 0
        For Each dr As DataRow In ds.Tables(0).Rows
            cnt += 1

            Dim lv As ListViewItem = lvAssign.Items.Add(cnt)
            lv.SubItems.Add(dr("agent").ToString())
            lv.SubItems.Add(dr("client").ToString())
            lv.SubItems.Add(dr("total_get").ToString())
            lv.SubItems.Add(dr("transdate").ToString())

            lv.Tag = dr("id")
        Next
    End Sub


    '========================
    ' LOAD DETAILS
    '========================
    Private Sub Load_Assign_Detail(ByVal intAssign_id As Integer)
        Dim strSql As String =
            "SELECT b.business_name, b.phone_no, b.title, b.contact_name, b.address, b.city, " &
            "b.county, b.state, b.zip_code, b.sic_code, b.sic_description, a.assign_id, a.id " &
            "FROM tbl_assign_detail a " &
            "INNER JOIN tbl_clients b ON b.id = a.client_id " &
            "WHERE a.assign_id = " & intAssign_id

        Dim ds As DataSet = LoadSQL(strSql)

        lvAssign_Detail.Items.Clear()

        Dim cnt As Integer = 0
        For Each dr As DataRow In ds.Tables(0).Rows
            cnt += 1

            Dim lv As ListViewItem = lvAssign_Detail.Items.Add(cnt)
            lv.SubItems.Add(dr("business_name").ToString())
            lv.SubItems.Add(dr("phone_no").ToString())
            lv.SubItems.Add(dr("title").ToString())
            lv.SubItems.Add(dr("contact_name").ToString())
            lv.SubItems.Add(dr("address").ToString())
            lv.SubItems.Add(dr("city").ToString())
            lv.SubItems.Add(dr("county").ToString())
            lv.SubItems.Add(dr("state").ToString())
            lv.SubItems.Add(dr("zip_code").ToString())
            lv.SubItems.Add(dr("sic_code").ToString())
            lv.SubItems.Add(dr("sic_description").ToString())

            lv.SubItems.Add(intAssign_id)
            lv.Tag = dr("id")
        Next
    End Sub


    '========================
    ' LOAD AGENTS
    '========================
    Private Sub Load_Agents()
        Dim strSql As String = "SELECT id, fullname FROM tbl_user ORDER BY fullname"
        Dim ds As DataSet = LoadSQL(strSql)

        cbAgent.DataSource = ds.Tables(0)
        cbAgent.DisplayMember = "fullname"
        cbAgent.ValueMember = "id"
    End Sub


    '========================
    ' EVENTS
    '========================

    ' CLICK → load detail + set agent
    Private Sub lvAssign_Click(sender As Object, e As EventArgs) Handles lvAssign.Click
        If lvAssign.SelectedItems.Count = 0 Then Exit Sub

        Dim assignId As Integer = lvAssign.FocusedItem.Tag

        cbAgent.Text = lvAssign.FocusedItem.SubItems(1).Text

        '🔥 AUTO LOAD DETAILS
        Load_Assign_Detail(assignId)
    End Sub


    ' DOUBLE CLICK (optional)
    Private Sub lvAssign_DoubleClick(sender As Object, e As EventArgs) Handles lvAssign.DoubleClick
        If lvAssign.SelectedItems.Count = 0 Then Exit Sub

        Dim assignId As Integer = lvAssign.FocusedItem.Tag
        Load_Assign_Detail(assignId)
    End Sub


    '========================
    ' DELETE DETAIL
    '========================
    Private Sub lvAssign_Detail_KeyDown(sender As Object, e As KeyEventArgs) Handles lvAssign_Detail.KeyDown
        If e.KeyCode = Keys.Delete Then
            If lvAssign_Detail.SelectedItems.Count = 0 Then Exit Sub

            Dim idx As Integer = lvAssign_Detail.FocusedItem.Tag
            Dim assignId As Integer = lvAssign_Detail.FocusedItem.SubItems(12).Text

            If MsgBox("Delete this record?", MsgBoxStyle.YesNo + MsgBoxStyle.Information) = DialogResult.No Then Exit Sub

            SQLCommand("DELETE FROM tbl_assign_detail WHERE id = " & idx)

            MsgBox("Deleted successfully!", MsgBoxStyle.Information)

            Load_Assign_Detail(assignId)
        End If
    End Sub


    '========================
    ' DELETE MAIN
    '========================
    Private Sub lvAssign_KeyDown(sender As Object, e As KeyEventArgs) Handles lvAssign.KeyDown
        If e.KeyCode = Keys.Delete Then
            If lvAssign.SelectedItems.Count = 0 Then Exit Sub

            Dim idx As Integer = lvAssign.FocusedItem.Tag

            If MsgBox("Delete this record?", MsgBoxStyle.YesNo + MsgBoxStyle.Information) = DialogResult.No Then Exit Sub

            SQLCommand("DELETE FROM tbl_assign_client WHERE id = " & idx)
            SQLCommand("DELETE FROM tbl_assign_detail WHERE assign_id = " & idx)

            lvAssign_Detail.Items.Clear()

            MsgBox("Deleted successfully!", MsgBoxStyle.Information)

            Load_Assign()
        End If
    End Sub


    '========================
    ' UPDATE AGENT (FIXED)
    '========================
    Private Sub btnUpdateAgent_Click(sender As Object, e As EventArgs) Handles btnUpdateAgent.Click
        If lvAssign.SelectedItems.Count = 0 Then
            MsgBox("Select a record first.", MsgBoxStyle.Critical)
            Exit Sub
        End If

        Dim assignId As Integer = lvAssign.FocusedItem.Tag
        Dim newAgentId As Integer = cbAgent.SelectedValue

        'UPDATE MAIN TABLE
        SQLCommand("UPDATE tbl_assign_client SET agent_id = " & newAgentId & " WHERE id = " & assignId)

        MsgBox("Agent updated successfully!", MsgBoxStyle.Information)

        'REFRESH MAIN LIST
        Load_Assign()

        'RESTORE SELECTION
        For Each item As ListViewItem In lvAssign.Items
            If item.Tag = assignId Then
                item.Selected = True
                item.Focused = True
                Exit For
            End If
        Next

        '🔥 REFRESH DETAILS (IMPORTANT FIX)
        Load_Assign_Detail(assignId)
    End Sub


    '========================
    ' SEARCH
    '========================
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Load_Assign(txtSearch.Text)
    End Sub

End Class