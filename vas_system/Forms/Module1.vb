Imports MySql.Data.MySqlClient

Module modDB

    Public strConnection As String = "server=localhost;userid=root;password=;database=your_db;"


    Public Function LoadSQL(ByVal strSQL As String) As DataSet
        Dim ds As New DataSet
        Try
            Using conn As New MySqlConnection(strConnection)
                conn.Open()
                Using da As New MySqlDataAdapter(strSQL, conn)
                    da.Fill(ds)
                End Using
            End Using
        Catch ex As Exception
            MsgBox("LoadSQL Error: " & ex.Message)
        End Try
        Return ds
    End Function

    '========================
    ' EXECUTE SQL (INSERT/UPDATE/DELETE)
    '========================
    Public Sub ExecuteSQL(ByVal strSQL As String)
        Try
            Using conn As New MySqlConnection(strConnection)
                conn.Open()
                Using cmd As New MySqlCommand(strSQL, conn)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            MsgBox("ExecuteSQL Error: " & ex.Message & vbNewLine & strSQL)
        End Try
    End Sub

End Module