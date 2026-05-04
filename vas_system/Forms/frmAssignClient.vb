Imports Google.Protobuf.Collections
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports MySql.Data.common

Public Class frmAssignClient
    Private htAgent As New Hashtable
    Private htClientV2 As New Hashtable
    Private dt_client As Hashtable

    Private headerCheckBox As CheckBox = New CheckBox()
    Private Sub frmAssignClient_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Load_Agent()
        Load_Client_v2()

        Init_datagridview()
        clearText()
    End Sub

    Private Sub Init_datagridview()
        'Find the Location of Header Cell.
        Dim headerCellLocation As Point = dgClient.GetCellDisplayRectangle(0, -1, False).Location

        'Place the Header CheckBox in the Location of the Header Cell.
        headerCheckBox.Location = New Point(headerCellLocation.X + 8, headerCellLocation.Y + 2)
        headerCheckBox.BackColor = Color.White
        headerCheckBox.Size = New Size(18, 18)

        'Assign Click event to the Header CheckBox.
        AddHandler headerCheckBox.Click, AddressOf HeaderCheckBox_Clicked
        dgClient.Controls.Add(headerCheckBox)
    End Sub

    Private Sub HeaderCheckBox_Clicked(ByVal sender As Object, ByVal e As EventArgs)
        'Necessary to end the edit mode of the Cell.
        dgClient.EndEdit()

        'Loop and check and uncheck all row CheckBoxes based on Header Cell CheckBox.
        For Each row As DataGridViewRow In dgClient.Rows
            Dim checkBox As DataGridViewCheckBoxCell = (TryCast(row.Cells(0), DataGridViewCheckBoxCell))
            checkBox.Value = headerCheckBox.Checked
        Next
    End Sub

    Private Sub Load_Agent()
        Dim strSql As String = "Select * from tbl_user Where status = 1"
        Dim ds As DataSet = LoadSQL(strSql, "tbl_user")

        cboAgent.Items.Clear()
        htAgent.Clear()

        For Each dr As DataRow In ds.Tables(0).Rows
            cboAgent.Items.Add(dr("fullname").ToString)
            htAgent.Add(dr("fullname").ToString, dr("id").ToString)
        Next
    End Sub

    Private Sub Load_Client_v2()
        Dim strSql As String = "Select * from tbl_client_v2 Where status = 1"
        Dim ds As DataSet = LoadSQL(strSql, "tbl_client_v2")

        cboClientV2.Items.Clear()
        htClientV2.Clear()

        For Each dr As DataRow In ds.Tables(0).Rows
            cboClientV2.Items.Add(dr("fullname").ToString)
            htClientV2.Add(dr("fullname").ToString, dr("id").ToString)
        Next
    End Sub



    Private Sub Load_Client(ByVal strState As String,
                        ByVal strCounty As String,
                        ByVal strSicCode As String,
                        ByVal strPhone As String,
                        ByVal strCity As String)

        Dim strSql As String =
        "SELECT * FROM tbl_Clients WHERE 1=1 "



        If strState <> "" Then
            Dim states() As String = strState.Split(","c)

            strSql &= " AND ("

            For i As Integer = 0 To states.Length - 1
                Dim c As String = states(i).Trim()

                If i > 0 Then strSql &= " OR "
                strSql &= " state LIKE '%" & c & "%'"
            Next

            strSql &= ")"
        End If

        If strCounty <> "" Then
            Dim counties() As String = strCounty.Split(","c)

            strSql &= " AND ("

            For i As Integer = 0 To counties.Length - 1
                Dim c As String = counties(i).Trim()

                If i > 0 Then strSql &= " OR "
                strSql &= " county LIKE '%" & c & "%'"
            Next

            strSql &= ")"
        End If


        If strSicCode <> "" Then
            Dim siccode() As String = strSicCode.Split(","c)

            strSql &= " AND ("

            For i As Integer = 0 To siccode.Length - 1
                Dim c As String = siccode(i).Trim()

                If i > 0 Then strSql &= " OR "
                strSql &= " sic_code LIKE '%" & c & "%'"
            Next

            strSql &= ")"
        End If

        If strPhone <> "" Then
            strSql &= " AND phone_no LIKE '%" & strPhone & "%'"
        End If

        If strCity <> "" Then
            strSql &= " AND city LIKE '%" & strCity & "%'"
        End If

        strSql &= " LIMIT 5000"

        Dim ds As DataSet = LoadSQL(strSql, "tbl_clients")


        dgClient.Rows.Clear()

        For Each dr As DataRow In ds.Tables(0).Rows
            dgClient.Rows.Add(False,
                          dr("business_name").ToString,
                          dr("phone_no").ToString,
                          dr("title").ToString,
                          dr("contact_name").ToString,
                          dr("address").ToString,
                          dr("city").ToString,
                          dr("county").ToString,
                          dr("state").ToString,
                          dr("zip_code").ToString,
                          dr("sic_code").ToString,
                          dr("sic_description").ToString,
                          dr("id").ToString)
        Next
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Load_Client(cboState.Text, txtCounty.Text, txtSearch.Text, txtArea.Text, txtCity.Text)
    End Sub

    Private Sub txtSearch_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSearch.KeyPress
        If isEnter(e) Then btnSearch.PerformClick
    End Sub

    Private Sub txtTotalGet_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtTotalGet.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub btnAssign_Click(sender As Object, e As EventArgs) Handles btnAssign.Click

        Dim maxAllowed As Integer = 0

        If txtTotalGet.Text.Trim <> "" Then
            maxAllowed = Convert.ToInt32(txtTotalGet.Text)
        End If

        For Each row As DataGridViewRow In dgClient.Rows

            If row.IsNewRow Then Continue For
            If row.Cells(0).Value Is Nothing Then Continue For
            If CBool(row.Cells(0).Value) = False Then Continue For

            addClient(row)

        Next

        'Update total automatically
        txtTotalGet.Text = lvClient.Items.Count.ToString()

    End Sub



    Private Sub addClient(ByVal gridRows As DataGridViewRow)
        Dim exists As Boolean = False

        For Each item As ListViewItem In lvClient.Items
            If item.SubItems(0).Text = gridRows.Cells(1).Value Then
                exists = True
                Exit For
            End If
        Next

        If exists = False Then

            'Add business name as first column (no number)
            Dim lv As ListViewItem = lvClient.Items.Add(gridRows.Cells(1).Value)

            lv.SubItems.Add(gridRows.Cells(2).Value)
            lv.SubItems.Add(gridRows.Cells(3).Value)
            lv.SubItems.Add(gridRows.Cells(4).Value)
            lv.SubItems.Add(gridRows.Cells(5).Value)
            lv.SubItems.Add(gridRows.Cells(6).Value)
            lv.SubItems.Add(gridRows.Cells(7).Value)
            lv.SubItems.Add(gridRows.Cells(8).Value)
            lv.SubItems.Add(gridRows.Cells(9).Value)
            lv.SubItems.Add(gridRows.Cells(10).Value)
            lv.SubItems.Add(gridRows.Cells(11).Value)

            lv.Tag = gridRows.Cells(12).Value

        Else
            MsgBox(gridRows.Cells(1).Value & " already exist", MsgBoxStyle.Exclamation, "Information")
        End If
    End Sub


    Private Sub dgClient_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgClient.CellContentClick
        If e.RowIndex < 0 OrElse e.ColumnIndex <> 0 Then Exit Sub

        dgClient.EndEdit()

        'If no limit entered, just count normally
        If txtTotalGet.Text.Trim = "" Then
            txtTotalGet.Text = dgClient.Rows.Cast(Of DataGridViewRow)().
            Count(Function(r) Not r.IsNewRow AndAlso CBool(r.Cells(0).Value)).ToString()
            Exit Sub
        End If

        Dim maxAllowed As Integer = Convert.ToInt32(txtTotalGet.Text)


        Dim currentRow As DataGridViewRow = dgClient.Rows(e.RowIndex)
        Dim isChecked As Boolean = CBool(currentRow.Cells(0).Value)

        'If user is checking and exceeds limit → revert
        If e.RowIndex < 0 OrElse e.ColumnIndex <> 0 Then Exit Sub

        dgClient.EndEdit()

        Dim checkedCount As Integer = dgClient.Rows.Cast(Of DataGridViewRow)().
            Count(Function(r) Not r.IsNewRow AndAlso CBool(r.Cells(0).Value))


        'Update display
        txtTotalGet.Text = checkedCount.ToString()
    End Sub


    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If cboAgent.SelectedIndex = -1 Then
            MsgBox("Please select agent", MsgBoxStyle.Critical, "Error")
            Exit Sub
        End If

        If lvClient.Items.Count = 0 Then
            MsgBox("No client assigned", MsgBoxStyle.Critical, "Error")
            Exit Sub
        End If

        Dim ans As DialogResult = MsgBox(
            "Do you want to save this?",
            MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Information,
            "Confirmation"
        )

        If ans = DialogResult.No Then Exit Sub

        ' ===== SAVE HEADER =====
        If ans = DialogResult.No Then Exit Sub

        Dim getLastID As Integer = 0
        Dim cdata As New Assign_Client


        If txtTotalGet.Text.Trim = "" Then
            MsgBox("Please enter total number to assign.", MsgBoxStyle.Critical, "Error")
            Exit Sub
        End If

        Dim totalToSave As Integer = Convert.ToInt32(txtTotalGet.Text)




        If cdata.CheckClientExist(htClientV2(cboClientV2.Text), htAgent(cboAgent.Text)) = False Then

            With cdata
                .Agent_ID = htAgent(cboAgent.Text)
                .Client_v2_ID = htClientV2(cboClientV2.Text)
                .Transdate = Date.Now
                .Total_Get = totalToSave
                .Save_Assign_Client()
                getLastID = .GetLastID
            End With


        Else
            getLastID = cdata.ID
        End If

        ' ===== SAVE DETAILS =====
        Dim counter As Integer = 0

        For Each lv As ListViewItem In lvClient.Items

            If counter >= totalToSave Then Exit For

            Dim cDetail As New Assign_Detail

            If cDetail.CheckExist(getLastID, lv.Tag) = False Then
                With cDetail
                    .Assign_ID = getLastID
                    .Client_ID = lv.Tag
                    .Save_Assign_Detail()
                End With
            End If
        Next

        MsgBox("Successfully Saved", MsgBoxStyle.Information, "Information")
        clearText()

    End Sub






    Private Sub clearText()
        cboAgent.SelectedIndex = -1
        cboClientV2.SelectedIndex = -1

        txtTotalGet.Clear()
        txtSearch.Clear()
        dgClient.Rows.Clear()
        lvClient.Items.Clear()
    End Sub


End Class