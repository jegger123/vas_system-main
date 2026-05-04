Public Class Transaction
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

    Private _client_id As Long
    Public Property Client_ID() As Long
        Get
            Return _client_id
        End Get
        Set(ByVal value As Long)
            _client_id = value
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

    Private _agent_id As Long
    Public Property Agent_ID() As Long
        Get
            Return _agent_id
        End Get
        Set(ByVal value As Long)
            _agent_id = value
        End Set
    End Property

    Private _notes As String
    Public Property Notes() As String
        Get
            Return _notes
        End Get
        Set(ByVal value As String)
            _notes = value
        End Set
    End Property

    Private _call_result As String
    Public Property Call_Result() As String
        Get
            Return _call_result
        End Get
        Set(ByVal value As String)
            _call_result = value
        End Set
    End Property

    Private _call_count As Integer
    Public Property Call_Count() As Integer
        Get
            Return _call_count
        End Get
        Set(ByVal value As Integer)
            _call_count = value
        End Set
    End Property


    Public Property Updated_By As String

    Public Property UpdatedBy As String
#End Region

#Region "Procedures"
    Friend Sub Save_Transaction()
        Dim mysql As String = "Select * from tbl_transaction limit 0"
        Dim ds As DataSet = database.LoadSQL(mysql, "tbl_transaction")

        Dim dsnewRow As DataRow = Nothing
        dsnewRow = ds.Tables("tbl_transaction").NewRow
        With dsnewRow
            .Item("client_id") = _client_id
            .Item("agent_id") = _agent_id
            .Item("transdate") = _transdate
            .Item("notes") = _notes
            .Item("call_result") = _call_result
            .Item("call_count") = _call_count
            .Item("updatedby") = _UpdatedBy
        End With
        ds.Tables("tbl_transaction").Rows.Add(dsnewRow)

        database.SaveEntry(ds)
    End Sub

    Friend Sub Update_LeadList(ByVal intClientID As Integer, ByVal strCall_Result As String, text As String, ByVal intCall_Count As Integer,
                               ByVal strUserName As String, ByVal strContactName As String,
                               ByVal strContactNo As String, ByVal strNotes As String)
        Dim strSql As String = "Update tbl_clients Set call_result = '" & strCall_Result & "', call_count = '" & intCall_Count & "', "
        strSql &= "contact_name = '" & strContactName & "', phone_no = '" & strContactNo & "', "
        strSql &= "updated_by = '" & strUserName & "', notes = '" & strNotes & "' Where id = " & intClientID
        SQLCommand(strSql)
    End Sub
#End Region
End Class
