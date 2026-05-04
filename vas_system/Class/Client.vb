Public Class Client
#Region "Properties"
    Private _id As Integer
    Public Property ID() As Integer
        Get
            Return _id
        End Get
        Set(ByVal value As Integer)
            _id = value
        End Set
    End Property

    Private _bussiness_name As String
    Public Property Bussiness_name() As String
        Get
            Return _bussiness_name
        End Get
        Set(ByVal value As String)
            _bussiness_name = value
        End Set
    End Property

    Private _phone_no As String
    Public Property Phone_No() As String
        Get
            Return _phone_no
        End Get
        Set(ByVal value As String)
            _phone_no = value
        End Set
    End Property

    Private _title As String
    Public Property Title() As String
        Get
            Return _title
        End Get
        Set(ByVal value As String)
            _title = value
        End Set
    End Property

    Private _contact_name As String
    Public Property Contact_name() As String
        Get
            Return _contact_name
        End Get
        Set(ByVal value As String)
            _contact_name = value
        End Set
    End Property

    Private _address As String
    Public Property Address() As String
        Get
            Return _address
        End Get
        Set(ByVal value As String)
            _address = value
        End Set
    End Property

    Private _city As String
    Public Property City() As String
        Get
            Return _city
        End Get
        Set(ByVal value As String)
            _city = value
        End Set
    End Property

    Private _country As String
    Public Property Country() As String
        Get
            Return _country
        End Get
        Set(ByVal value As String)
            _country = value
        End Set
    End Property

    Private _state As String
    Public Property State() As String
        Get
            Return _state
        End Get
        Set(ByVal value As String)
            _state = value
        End Set
    End Property

    Private _zip_code As String
    Public Property Zip_code() As String
        Get
            Return _zip_code
        End Get
        Set(ByVal value As String)
            _zip_code = value
        End Set
    End Property

    Private _fax As String
    Public Property Fax() As String
        Get
            Return _fax
        End Get
        Set(ByVal value As String)
            _fax = value
        End Set
    End Property

    Private _annual_sales As String
    Public Property Annul_Sales() As String
        Get
            Return _annual_sales
        End Get
        Set(ByVal value As String)
            _annual_sales = value
        End Set
    End Property

    Private _no_employee As String
    Public Property No_Employee() As String
        Get
            Return _no_employee
        End Get
        Set(ByVal value As String)
            _no_employee = value
        End Set
    End Property

    Private _website As String
    Public Property Website() As String
        Get
            Return _website
        End Get
        Set(ByVal value As String)
            _website = value
        End Set
    End Property

    Private _sic_description As String
    Public Property Sic_Description() As String
        Get
            Return _sic_description
        End Get
        Set(ByVal value As String)
            _sic_description = value
        End Set
    End Property

    Private _naics_description As String
    Public Property Naics_Description() As String
        Get
            Return _naics_description
        End Get
        Set(ByVal value As String)
            _naics_description = value
        End Set
    End Property

    Private _sic_code As String
    Public Property Sic_code() As String
        Get
            Return _sic_code
        End Get
        Set(ByVal value As String)
            _sic_code = value
        End Set
    End Property

    Private _naics_code As String
    Public Property Naics_code() As String
        Get
            Return _naics_code
        End Get
        Set(ByVal value As String)
            _naics_code = value
        End Set
    End Property
#End Region

#Region "Procredures"
    Friend Sub Save_Client()
        Dim mysql As String = "Select * from tbl_clients limit 0"
        Dim ds As DataSet = LoadSQL(mysql, "tbl_clients")

        Dim dsnewRow As DataRow = Nothing
        dsnewRow = ds.Tables("tbl_clients").NewRow
        With dsnewRow
            '.Item("call_result") = _call_result
            '.Item("notes") = _notes
            .Item("business_name") = _bussiness_name
            .Item("phone_no") = _phone_no
            .Item("title") = _title
            .Item("contact_name") = _contact_name
            .Item("address") = _address
            .Item("city") = _city
            .Item("county") = _country
            .Item("state") = _state
            .Item("zip_code") = _zip_code
            .Item("fax") = _fax
            .Item("annual_sales") = _annual_sales
            .Item("no_employee") = _no_employee
            .Item("website") = _website
            .Item("sic_description") = _sic_description
            .Item("sic_code") = _sic_code
            .Item("naics_description") = _naics_description
            .Item("naics_code") = _naics_code
        End With
        ds.Tables("tbl_clients").Rows.Add(dsnewRow)

        database.SaveEntry(ds)
    End Sub

    Friend Sub Update_client()
        Dim mysql As String = "Select * From tbl_clients Where id = " & _id
        Dim ds As DataSet = LoadSQL(mysql, "tbl_clients")

        With ds.Tables(0).Rows(0)
            '.Item("call_result") = _call_result
            '.Item("notes") = _notes
            .Item("business_name") = _bussiness_name
            .Item("phone_no") = _phone_no
            .Item("title") = _title
            .Item("contact_name") = _contact_name
            .Item("address") = _address
            .Item("city") = _city
            .Item("county") = _country
            .Item("state") = _state
            .Item("zip_code") = _zip_code
            .Item("fax") = _fax
            .Item("annual_sales") = _annual_sales
            .Item("no_employee") = _no_employee
            .Item("website") = _website
            .Item("sic_description") = _sic_description
            .Item("sic_code") = _sic_code
            .Item("naics_description") = _naics_description
            .Item("naics_code") = _naics_code
        End With
        database.SaveEntry(ds, False)
    End Sub

    Friend Function Check_client(ByVal strBussiness_name As String) As Boolean
        Dim mysql As String = "Select * from tbl_clients where upper(business_name) = upper('" & strBussiness_name & "') "
        Dim ds As DataSet = LoadSQL(mysql, "tbl_clients")

        If ds.Tables(0).Rows.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                LoadbyRows(dr)
            Next

            Return True
        End If

        Return False
    End Function

    Friend Sub load_client_bussiness_name(ByVal strBussiness_name As String)
        Dim mysql As String = "Select * from tbl_clients where upper(business_name) = upper('" & strBussiness_name & "') "
        Dim ds As DataSet = LoadSQL(mysql, "tbl_clients")

        For Each dr As DataRow In ds.Tables(0).Rows
            LoadbyRows(dr)
        Next
    End Sub

    Private Sub LoadbyRows(ByVal dr As DataRow)
        _id = Convert.ToInt32(dr("ID"))
        '_call_result = dr("call_result").ToString
        '_notes = dr("notes").ToString
        _bussiness_name = dr("business_name").ToString
        _phone_no = dr("phone_no").ToString
        _title = dr("title").ToString
        _contact_name = dr("contact_name").ToString
        _address = dr("address").ToString
        _city = dr("city").ToString
        _country = dr("county").ToString
        _state = dr("state").ToString
        _zip_code = dr("zip_code").ToString
        _fax = dr("fax").ToString
        _annual_sales = dr("annual_sales").ToString
        _no_employee = dr("no_employee").ToString
        _sic_description = dr("sic_description").ToString
        _sic_code = dr("sic_code").ToString
        _naics_description = dr("naics_description").ToString
        _naics_code = dr("naics_code").ToString
    End Sub
#End Region
End Class
