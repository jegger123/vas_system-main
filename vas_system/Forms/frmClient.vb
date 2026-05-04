Imports Microsoft.Office.Interop
Imports Org.BouncyCastle.Asn1.Cmp
Imports Org.BouncyCastle.Crypto
Imports System.IO

Public Class frmClient
    Private get_report_result As DataTable
    Private dt_client As Hashtable
    Private headerCheckBox As CheckBox = New CheckBox()
    Private Sub frmClient_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dt_client = New Hashtable
        Init_datagridview()
        Load_client()
    End Sub

    Private Sub Init_datagridview()
        'Find the Location of Header Cell.
        Dim headerCellLocation As Point = dgClient.GetCellDisplayRectangle(1, -1, False).Location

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
            Dim checkBox As DataGridViewCheckBoxCell = (TryCast(row.Cells(1), DataGridViewCheckBoxCell))
            checkBox.Value = headerCheckBox.Checked

            Dim intID As Integer = row.Cells(0).Value
            Dim strBussines_name As String = row.Cells(5).Value

            If dt_client.ContainsKey(intID) Then
                If headerCheckBox.Checked = False Then
                    dt_client.Remove(intID)
                End If
            Else
                dt_client.Add(intID, strBussines_name)
            End If
        Next
    End Sub
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Load_client(txtSearch.Text)
        Load_client(txtSearch.Text)
    End Sub

    Private Sub Load_client(Optional ByVal strSearch As String = "")
        Dim clean_str As String = cleanup(strSearch)
        Dim mysql As String = ""
        If clean_str = "" Then
            mysql = "Select * from tbl_clients Order by 1 desc limit 100"
        Else
            mysql = "Select * from tbl_clients where state like '%" & clean_str & "%'"
        End If
        Dim ds As DataSet = LoadSQL(mysql, "tbl_clients")

        dgClient.Rows.Clear()
        Dim is_exist As Boolean = False
        For Each dr As DataRow In ds.Tables(0).Rows
            If dt_client.ContainsKey(CType(dr("id").ToString, Integer)) Then
                is_exist = True
            Else
                is_exist = False
            End If
            dgClient.Rows.Add(dr("id").ToString, is_exist, dr("business_name").ToString,
                dr("phone_no").ToString, dr("title").ToString, dr("contact_name").ToString, dr("address").ToString, dr("city").ToString,
                dr("county").ToString, dr("state").ToString, dr("zip_code").ToString, dr("fax").ToString, dr("annual_sales").ToString,
                dr("no_employee").ToString, dr("website").ToString, dr("sic_description").ToString, dr("sic_code").ToString, dr("naics_description").ToString, dr("naics_code").ToString)
        Next
    End Sub

    Private Sub Export_excel(ByVal data_lists As DataTable, ByVal headers As String(), ByVal dest As String)
        Try
            If dest = "" Then Exit Sub

            pbStatus.Maximum = data_lists.Rows.Count
            'Load Excel
            Dim oXL As New Excel.Application
            If oXL Is Nothing Then
                MessageBox.Show("Excel is not properly installed!!")
                Return
            End If

            Dim oWB As Excel.Workbook
            Dim oSheet As Excel.Worksheet

            oXL = CreateObject("Excel.Application")
            oXL.Visible = False

            oWB = oXL.Workbooks.Add
            oSheet = oWB.ActiveSheet

            ' HEADERS
            Dim cnt As Integer = 0
            For Each hr In headers
                cnt += 1 : oSheet.Cells(1, cnt) = hr
            Next

            ' EXTRACTING
            'Log_Report("Extracting")
            Dim rowCnt As Integer = 2
            'lblStatus.Left = (Me.ClientSize.Width / 2) - (lblStatus.Width / 2)

            For Each dr As DataRow In data_lists.Rows
                For colCnt As Integer = 0 To headers.Count - 1
                    oSheet.Cells(rowCnt, colCnt + 1) = dr(colCnt)
                Next
                rowCnt += 1
                pbStatus.Value += 1
                lblStatus.Text = ((pbStatus.Value - pbStatus.Minimum) * 100 / (pbStatus.Maximum - pbStatus.Minimum)).ToString("f2")
                Application.DoEvents()
            Next

            oWB.SaveAs(dest)
            oSheet = Nothing
            oWB.Close(False)
            oWB = Nothing
            oXL.Quit()
            oXL = Nothing

            'Log_Report("Successfully Data Extracted")
            lblStatus.Text = ". . . . . .  . .  N/A. . . . . . . . . . ."
            pbStatus.Value = 0
            MsgBox("Data Successfully Extracted")
        Catch ex As Exception
            'Log_Report(ex.Message)
        End Try
    End Sub

    Private Function get_header(ByVal data_lists As DataTable) As String()
        Dim tmpTableName As New TextBox, strHeader As String

        For Each column In get_report_result.Columns
            tmpTableName.AppendText(column.ColumnName & " ")
        Next

        strHeader = tmpTableName.Text.TrimEnd
        Dim tmpheader() As String = strHeader.Split(CChar(" "))

        Return tmpheader
    End Function

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        If dt_client.Count = 0 Then MsgBox("No Record Selected", MsgBoxStyle.Information, "Information") : Exit Sub

        btnExport.Enabled = False
        Dim mysql As String = "Select CURDATE() as docdate, a.business_name, a.phone_no, a.title, a.contact_name, "
        mysql &= "a.address, a.city, a.county, a.state, a.zip_code, a.fax, a.annual_sales, a.no_employee, a.website, "
        mysql &= "a.sic_description, a.sic_code, a.naics_description, a.naics_code "
        mysql &= "FROM tbl_clients a where id in (0"
        For Each dic As DictionaryEntry In dt_client
            mysql &= "," & dic.Key
        Next
        mysql &= ")"
        get_report_result = GetDataTable(mysql)
        Dim desktop_path As String = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)

        Dim excel_header As String() = get_header(get_report_result)
        Dim save_path As String = desktop_path & "\vas_client_" & Now.ToString("yyyyMMddHHmm") & ".xlsx"
        Export_excel(get_report_result, excel_header, save_path)
        btnExport.Enabled = True
    End Sub

    Private Sub txtSearch_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSearch.KeyPress
        If isEnter(e) Then btnSearch.PerformClick()
    End Sub

    Private Sub dgClient_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgClient.CellContentClick
        Dim i As Integer = e.RowIndex
        Dim intID As Integer = dgClient.Item(0, i).Value
        Dim strBussines_name As String = dgClient.Item(5, i).Value

        'Set the CheckBox selection.
        dgClient.Rows(i).Cells(1).Value = Convert.ToBoolean(dgClient.Rows(i).Cells(1).EditedFormattedValue)

        Dim bcheck As Boolean = CType(dgClient.Item(1, i).Value, Boolean)
        If dt_client.ContainsKey(intID) Then
            If bcheck = False Then
                dt_client.Remove(intID)
            End If
        Else
            dt_client.Add(intID, strBussines_name)
        End If

    End Sub


End Class