Imports System.Text.Json

Public Class Assign_Client
#Region "Properties"
    Private _id As Long
    Public Property ID() As Long
        Get
            Return _id
        End Get
        Set(ByVal value As Long)
            _id = value
        End Set
    End Property

    'Private _client_id As Long
    'Public Property Client_ID() As Long
    '    Get
    '        Return _client_id
    '    End Get
    '    Set(ByVal value As Long)
    '        _client_id = value
    '    End Set
    'End Property

    Private _agent_id As Long
    Public Property Agent_ID() As Long
        Get
            Return _agent_id
        End Get
        Set(ByVal value As Long)
            _agent_id = value
        End Set
    End Property

    Private _client_v2_id As Integer
    Public Property Client_v2_ID() As Integer
        Get
            Return _client_v2_id
        End Get
        Set(ByVal value As Integer)
            _client_v2_id = value
        End Set
    End Property

    Private _transdate As Date
    Public Property Transdate() As Date
        Get
            Return _transdate
        End Get
        Set(ByVal value As Date)
            _transdate = value
        End Set
    End Property

    Private _total_get As Double
    Public Property Total_Get() As Double
        Get
            Return _total_get
        End Get
        Set(ByVal value As Double)
            _total_get = value
        End Set
    End Property
#End Region

#Region "Prcedures"
    Friend Sub Save_Assign_Client()
        Dim mysql As String = "Select * from tbl_assign_client limit 0"
        Dim ds As DataSet = LoadSQL(mysql, "tbl_assign_client")

        Dim dsnewRow As DataRow = Nothing
        dsnewRow = ds.Tables("tbl_assign_client").NewRow
        With dsnewRow
            '.Item("client_id") = _client_id
            .Item("agent_id") = _agent_id
            .Item("client_v2_id") = _client_v2_id
            .Item("transdate") = _transdate
            .Item("total_get") = _total_get
        End With
        ds.Tables("tbl_assign_client").Rows.Add(dsnewRow)

        database.SaveEntry(ds)
    End Sub

    Friend Function GetLastID()
        Dim strSql As String = "Select * from tbl_assign_client Order by id desc limit 1"
        Dim ds As DataSet = database.LoadSQL(strSql, "tbl_assign_client")

        Return ds.Tables(0).Rows(0).Item("id").ToString
    End Function

    Friend Function CheckClientExist(ByVal intID As Integer, ByVal intAgentID As Integer) As Boolean
        Dim strSql As String = "Select * From tbl_assign_client Where client_v2_id = " & intID & " and agent_id = " & intAgentID
        Dim ds As DataSet = database.LoadSQL(strSql, "tbl_assign_client")

        If ds.Tables(0).Rows.Count <> 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                LoadbyRows(dr)
            Next

            Return True
        End If


        Return False
    End Function

    Private Sub LoadbyRows(ByVal dr As DataRow)
        _id = Convert.ToInt32(dr("ID"))
        _agent_id = dr("agent_id").ToString
        _client_v2_id = dr("client_v2_id").ToString
        _transdate = dr("transdate").ToString
        _total_get = dr("total_get").ToString
    End Sub
#End Region
End Class
