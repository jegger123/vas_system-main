Public Class Assign_Detail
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

    Private _assign_id As Integer
    Public Property Assign_ID() As Integer
        Get
            Return _assign_id
        End Get
        Set(ByVal value As Integer)
            _assign_id = value
        End Set
    End Property

    Private _client_id As Integer
    Public Property Client_ID() As Integer
        Get
            Return _client_id
        End Get
        Set(ByVal value As Integer)
            _client_id = value
        End Set
    End Property
#End Region

#Region "Procedures"
    Friend Sub Save_Assign_Detail()
        Dim mysql As String = "Select * from tbl_assign_detail limit 0"
        Dim ds As DataSet = LoadSQL(mysql, "tbl_assign_detail")

        Dim dsnewRow As DataRow = Nothing
        dsnewRow = ds.Tables("tbl_assign_detail").NewRow
        With dsnewRow
            .Item("assign_id") = _assign_id
            .Item("client_id") = _client_id
        End With
        ds.Tables("tbl_assign_detail").Rows.Add(dsnewRow)

        database.SaveEntry(ds)
    End Sub

    Friend Function CheckExist(ByVal intAssignID As Integer, ByVal intClientID As Integer)
        Dim strSql As String = "Select * From tbl_assign_detail Where assign_id = " & intAssignID & " and client_id = " & intClientID
        Dim ds As DataSet = LoadSQL(strSql, "tbl_assign_detail")

        If ds.Tables(0).Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If
    End Function
#End Region
End Class
