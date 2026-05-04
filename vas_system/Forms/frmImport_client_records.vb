Imports Microsoft.Office.Interop
Public Class frmImport_client_records
    Const INTEGRITY_CHECK As String = "2av48w45g1WwbGZ0mzfR1wNPFDC+/6TYQT7X8IZgOOEjvAb4b+uvDzZqyApL3nVPOFOCRhh7KKj0SGkS5f/aAX/MirIGA3D6eA3D68yoqkBOe024i3SrtEA7hc1JxFlv+I5GbgsLJyGwH/vcF+OLvNF6p03GBy5xi0BhYtkFc8aZ2dpWx6AUqWZL2777akS0GRkNdkCP1FnII1YQ+Sl0lQ=="
    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        ofdImport.ShowDialog()
        If ofdImport.FileName = "" Then Exit Sub
        txtPath.Text = ofdImport.FileName
    End Sub

    Private Sub btnImport_Click(sender As Object, e As EventArgs) Handles btnImport.Click
        If txtPath.Text = "" Then MsgBox("No File Selected", MsgBoxStyle.Critical, "Error") : Exit Sub

        'Load Excel
        Dim oXL As New Excel.Application
        Dim oWB As Excel.Workbook
        Dim oSheet As Excel.Worksheet
        Dim rng As Excel.Range

        oWB = oXL.Workbooks.Open(txtPath.Text)
        oSheet = oWB.Worksheets(1)

        'Dim MaxColumn As Integer = oSheet.Cells(1, oSheet.Columns.Count).End(Excel.XlDirection.xlToLeft).column
        'Dim MaxEntries As Integer = oSheet.Cells(oSheet.Rows.Count, 1).End(Excel.XlDirection.xlUp).row
        Dim MaxColumn As Integer = oSheet.UsedRange.CurrentRegion.Columns.Count
        Dim MaxEntries As Integer = oSheet.UsedRange.CurrentRegion.Rows.Count

        Dim checkHeaders(MaxColumn) As String

        For cnt As Integer = 0 To MaxColumn - 1
            rng = CType(oSheet.Cells(1, cnt + 1), Excel.Range)
            checkHeaders(cnt) = rng.Value
        Next
        'checkHeaders(MaxColumn) = oWB.Worksheets(1).name

        If Not TemplateCheck(checkHeaders) Then
            MsgBox("Wrong File or Template was tampered", MsgBoxStyle.Critical, "Error")
            GoTo unloadObj
        End If

        Me.Enabled = False

        pbStatus.Maximum = MaxEntries - 1
        For cnt = 2 To MaxEntries
            'Dim tmpCall_Result As String = cleanup(CType(oSheet.Cells(cnt, 1), Excel.Range).Value)
            'Dim tmpNotes As String = ""
            'If CType(oSheet.Cells(cnt, 2), Excel.Range).Value IsNot Nothing Then tmpNotes = cleanup(CType(oSheet.Cells(cnt, 2), Excel.Range).Value)
            Dim tmpBussiness_name As String = cleanup(CType(oSheet.Cells(cnt, 1), Excel.Range).Value)
            Dim tmpAddress As String = cleanup(CType(oSheet.Cells(cnt, 2), Excel.Range).Value)
            Dim tmpCity As String = cleanup(CType(oSheet.Cells(cnt, 3), Excel.Range).Value)
            Dim tmpCountry As String = cleanup(CType(oSheet.Cells(cnt, 4), Excel.Range).Value)
            Dim tmpState As String = ""
            If CType(oSheet.Cells(cnt, 5), Excel.Range).Value IsNot Nothing Then tmpState = cleanup(CType(oSheet.Cells(cnt, 5), Excel.Range).Value)
            Dim tmpZip_code As String = cleanup(CType(oSheet.Cells(cnt, 6), Excel.Range).Value)
            Dim tmpPhone_no As String = ""
            If CType(oSheet.Cells(cnt, 7), Excel.Range).Value IsNot Nothing Then tmpPhone_no = cleanup(CType(oSheet.Cells(cnt, 7), Excel.Range).Value)
            Dim tmpFax As String = ""
            If CType(oSheet.Cells(cnt, 8), Excel.Range).Value IsNot Nothing Then tmpFax = cleanup(CType(oSheet.Cells(cnt, 8), Excel.Range).Value)
            Dim tmpAnnual_sales As String = ""
            If CType(oSheet.Cells(cnt, 9), Excel.Range).Value IsNot Nothing Then tmpAnnual_sales = cleanup(CType(oSheet.Cells(cnt, 9), Excel.Range).Value)
            Dim tmpNo_employee As String = ""
            If CType(oSheet.Cells(cnt, 10), Excel.Range).Value IsNot Nothing Then tmpNo_employee = cleanup(CType(oSheet.Cells(cnt, 10), Excel.Range).Value)
            Dim tmpTitle As String = ""
            If CType(oSheet.Cells(cnt, 11), Excel.Range).Value IsNot Nothing Then tmpTitle = cleanup(CType(oSheet.Cells(cnt, 11), Excel.Range).Value)
            Dim tmpContact_name As String = ""
            If CType(oSheet.Cells(cnt, 12), Excel.Range).Value IsNot Nothing Then tmpContact_name = cleanup(CType(oSheet.Cells(cnt, 12), Excel.Range).Value)
            Dim tmpWebsite As String = ""
            If CType(oSheet.Cells(cnt, 13), Excel.Range).Value IsNot Nothing Then tmpWebsite = cleanup(CType(oSheet.Cells(cnt, 13), Excel.Range).Value)
            Dim tmp_Sic_code As String = ""
            If CType(oSheet.Cells(cnt, 14), Excel.Range).Value IsNot Nothing Then tmp_Sic_code = cleanup(CType(oSheet.Cells(cnt, 14), Excel.Range).Value)
            Dim tmpSic_description As String = ""
            If CType(oSheet.Cells(cnt, 15), Excel.Range).Value IsNot Nothing Then tmpSic_description = cleanup(CType(oSheet.Cells(cnt, 15), Excel.Range).Value)
            Dim tmpNaics_code As String = ""
            If CType(oSheet.Cells(cnt, 16), Excel.Range).Value IsNot Nothing Then tmpNaics_code = cleanup(CType(oSheet.Cells(cnt, 16), Excel.Range).Value)
            Dim tmpNaics_description As String = ""
            If CType(oSheet.Cells(cnt, 17), Excel.Range).Value IsNot Nothing Then tmpNaics_description = cleanup(CType(oSheet.Cells(cnt, 17), Excel.Range).Value)

            Dim cls As New Client
            If cls.Check_client(tmpBussiness_name) = False Then
                With cls
                    '.Call_Result = ""
                    '.Notes = ""
                    .Bussiness_name = tmpBussiness_name
                    .Phone_No = tmpPhone_no
                    .Title = tmpTitle
                    .Contact_name = tmpContact_name
                    .Address = tmpAddress
                    .City = tmpCity
                    .Country = tmpCountry
                    .State = tmpState
                    .Zip_code = tmpZip_code
                    .Fax = tmpFax
                    .Annul_Sales = tmpAnnual_sales
                    .No_Employee = tmpNo_employee
                    .Website = tmpWebsite
                    .Sic_Description = tmpSic_description
                    .Sic_code = tmp_Sic_code
                    .Naics_Description = tmpNaics_description
                    .Naics_code = tmpNaics_code
                    .Save_Client()
                End With
            Else
                With cls
                    '.Call_Result = ""
                    '.Notes = ""
                    .Phone_No = tmpPhone_no
                    .Title = tmpTitle
                    .Contact_name = tmpContact_name
                    .Address = tmpAddress
                    .City = tmpCity
                    .Country = tmpCountry
                    .State = tmpState
                    .Zip_code = tmpZip_code
                    .Fax = tmpFax
                    .Annul_Sales = tmpAnnual_sales
                    .No_Employee = tmpNo_employee
                    .Website = tmpWebsite
                    .Sic_Description = tmpSic_description
                    .Sic_code = tmp_Sic_code
                    .Naics_Description = tmpNaics_description
                    .Naics_code = tmpNaics_code
                    .Update_client()
                End With
            End If


            pbStatus.Value += 1
            lblStatus.Text = ((pbStatus.Value - pbStatus.Minimum) * 100 / (pbStatus.Maximum - pbStatus.Minimum)).ToString("f2")
            Application.DoEvents()

        Next

        'isDone = True
        MsgBox("Client Loaded", MsgBoxStyle.Information, "Information")
        pbStatus.Value = 0
        lblStatus.Text = "0.00"

unloadObj:
        Me.Enabled = True
        'Memory Unload
        oSheet = Nothing
        oWB = Nothing
        oXL.Quit()
        oXL = Nothing
    End Sub

    Private Function TemplateCheck(ByVal headers() As String) As Boolean
        Dim mergeHeaders As String = ""
        For Each head In headers
            mergeHeaders &= head
        Next

        Debug.WriteLine("Template " & HashString(mergeHeaders))
        If HashString(mergeHeaders) = INTEGRITY_CHECK Then Return True
        Return False
    End Function
End Class