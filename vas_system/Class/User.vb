Public Class User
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

    Private _username As String
    Public Property Username() As String
        Get
            Return _username
        End Get
        Set(ByVal value As String)
            _username = value
        End Set
    End Property

    Private _password As String
    Public Property Password() As String
        Get
            Return _password
        End Get
        Set(ByVal value As String)
            _password = value
        End Set
    End Property

    Private _fullname As String
    Public Property Fullname() As String
        Get
            Return _fullname
        End Get
        Set(ByVal value As String)
            _fullname = value
        End Set
    End Property

    Private _status As String
    Public Property Status() As String
        Get
            Return _status
        End Get
        Set(ByVal value As String)
            _status = value
        End Set
    End Property

    Private _role As String
    Public Property Role() As String
        Get
            Return _role
        End Get
        Set(ByVal value As String)
            _role = value
        End Set
    End Property
#End Region

#Region "Procedures"

    Friend Sub SaveUser()
        Dim mysql As String = "Select * From tbl_user Limit 0"
        Dim ds As DataSet = database.LoadSQL(mysql, "tbl_user")
        Dim dsnewRow As DataRow = Nothing
        dsnewRow = ds.Tables("tbl_user").NewRow
        With dsnewRow
            .Item("uname") = _username
            .Item("upass") = _password
            .Item("fullname") = _fullname
            .Item("status") = _status
            .Item("role") = _role
        End With
        ds.Tables("tbl_user").Rows.Add(dsnewRow)

        database.SaveEntry(ds)

    End Sub

    Friend Sub UpdateUser()
        Dim mysql As String = "Select * From tbl_user Where id = " & _id
        Dim ds As DataSet = database.LoadSQL(mysql, "tbl_user")

        With ds.Tables(0).Rows(0)
            .Item("fullname") = _fullname
            .Item("upass") = _password
            .Item("status") = _status
            .Item("role") = _role
        End With
        database.SaveEntry(ds, False)
    End Sub

    Friend Sub LoadUser(ByVal id As Integer)
        Dim mysql As String = "Select * From tbl_user Where ID = " & id
        Dim ds As DataSet = database.LoadSQL(mysql, "tbl_user")

        For Each dr As DataRow In ds.Tables(0).Rows
            LoadbyRows(dr)
        Next
    End Sub

    Private Sub LoadbyRows(ByVal dr As DataRow)
        _id = Convert.ToInt32(dr("ID"))
        _username = dr("uname").ToString()
        _password = dr("upass").ToString()
        _fullname = dr("fullname").ToString()
        _status = dr("Status").ToString()
        _role = dr("role").ToString()
    End Sub

    Public Function LoginUser(ByVal user As String, ByVal password As String) As Boolean
        Dim mysql As String = "SELECT id, LOWER(uname) FROM tbl_user"
        mysql &= vbCrLf & String.Format(" WHERE LOWER(uname) = LOWER('{0}') AND upass = '{1}' AND STATUS <> '0'", user, password)
        Dim ds As DataSet

        ds = database.LoadSQL(mysql)

        If ds.Tables(0).Rows.Count = 0 Then Return False

        LoadUser(ds.Tables(0).Rows(0).Item("id"))

        Return True
    End Function

    'Friend Sub UpdateLogin()
    '    SQLCommand("EXECUTE PROCEDURE UPDATED_LOGIN( '" & _id & "', '" & Now.ToString("MM/dd/yyyy HH:mm:ss") & "');")
    'End Sub
#End Region
End Class
