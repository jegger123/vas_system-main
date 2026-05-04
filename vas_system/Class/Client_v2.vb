Public Class Client_v2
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
#End Region
#Region "Procedures"
    Friend Sub SaveClient()
        Dim mysql As String = "Select * from tbl_client_v2 limit 0"
        Dim ds As DataSet = LoadSQL(mysql, "tbl_client_v2")

        Dim dsnewRow As DataRow = Nothing
        dsnewRow = ds.Tables("tbl_client_v2").NewRow
        With dsnewRow
            .Item("fullname") = _fullname
            .Item("status") = _status
        End With
        ds.Tables("tbl_client_v2").Rows.Add(dsnewRow)

        database.SaveEntry(ds)
    End Sub

    Friend Sub UpdateClient()
        Dim mysql As String = "Select * From tbl_client_v2 Where id = " & _id
        Dim ds As DataSet = LoadSQL(mysql, "tbl_client_v2")

        With ds.Tables(0).Rows(0)
            .Item("fullname") = _fullname
            .Item("status") = _status
        End With
        database.SaveEntry(ds, False)
    End Sub

    Friend Sub load_client(ByVal intID As Integer)
        Dim mysql As String = "Select * from tbl_client_v2 where id =" & intID
        Dim ds As DataSet = database.LoadSQL(mysql, "tbl_client_v2")

        For Each dr As DataRow In ds.Tables(0).Rows
            LoadbyRows(dr)
        Next
    End Sub

    Private Sub LoadbyRows(ByVal dr As DataRow)
        _id = Convert.ToInt32(dr("ID"))
        _fullname = dr("fullname").ToString
        _status = dr("status").ToString
    End Sub

#End Region
End Class
