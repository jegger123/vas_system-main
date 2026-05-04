Imports Microsoft.VisualBasic
Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.Data
Imports System.Drawing
Imports System.Diagnostics
Imports System.Windows.Forms
Imports System.Linq
Imports System.Xml.Linq
Imports MySql.Data.MySqlClient
Imports System.Data.SqlClient
Module database
    Public con As MySqlConnection
    Public ReaderCon As MySqlConnection
    Friend dbName As String = String.Empty
    Friend uid As String = String.Empty
    Friend fbPass As String = String.Empty
    Friend server As String = String.Empty 'localhost
    Friend fbDataSet As DataSet = New DataSet()
    Friend conStr As String = String.Empty
    Private DBversion As String = "1"
    Private language As String() = {"Connection error failed."}

    Sub dbOpen()
        conStr = "SERVER=" & server & ";PORT=3306;" & "DATABASE=" & dbName & ";" & "UID=" & uid & ";" & "PASSWORD=" & fbPass & ";"
        con = New MySqlConnection(conStr)

        Try
            con.Open()
        Catch ex As Exception
            con.Dispose()
            Return
        End Try
    End Sub

    Sub dbClose()
        con.Close()
    End Sub

    Friend Function isReady() As Boolean
        Dim ready As Boolean = False

        Try
            dbOpen()
            ready = True
        Catch ex As Exception
            Console.WriteLine("[ERROR] " & ex.Message.ToString())
            Return False
        End Try

        Return ready
    End Function

    Friend Function SaveEntry(ByVal dsEntry As DataSet, ByVal Optional isNew As Boolean = True) As Boolean
        If dsEntry Is Nothing Then
            Return False
        End If

        dbOpen()
        Dim da As MySqlDataAdapter = Nothing
        Dim ds As DataSet = New DataSet()
        Dim mySql As String = Nothing
        Dim fillData As String = Nothing
        ds = dsEntry

        For Each dsTable As DataTable In dsEntry.Tables
            fillData = dsTable.TableName
            mySql = "SELECT * FROM " & fillData

            If Not isNew Then
                Dim colName As String = dsTable.Columns(0).ColumnName
                Dim idx As Integer = Convert.ToInt32(ds.Tables(0).Rows(0)(0))
                mySql += String.Format(" WHERE {0} = {1}", colName, idx)
                Console.WriteLine("ModifySQL: " & mySql)
            End If

            da = New MySqlDataAdapter(mySql, con)
            Dim cb As MySqlCommandBuilder = New MySqlCommandBuilder(da)
            da.Update(ds, fillData)
        Next

        dbClose()
        Return True
    End Function

    Friend Function GetDataTable(ByVal sql As String)
        conStr = "SERVER=" & server & ";" & "DATABASE=" & dbName & ";" & "UID=" & uid & ";" & "PASSWORD=" & fbPass & ";"
        con = New MySqlConnection(conStr)
        Dim cmd As MySqlCommand = Nothing
        Dim da As New MySqlDataAdapter
        cmd = New MySqlCommand(sql, con)
        Dim dt As New DataTable

        Try
            con.Open()
            da.SelectCommand = cmd
            da.Fill(dt)
            con.Close()
        Catch ex As Exception
            con.Dispose()
        End Try

        da.Dispose()

        System.Threading.Thread.Sleep(1000)
        Return dt
    End Function

    Friend Sub SQLCommand(ByVal sql As String)
        conStr = "SERVER=" & server & ";" & "DATABASE=" & dbName & ";" & "UID=" & uid & ";" & "PASSWORD=" & fbPass & ";"
        con = New MySqlConnection(conStr)
        Dim cmd As MySqlCommand = Nothing
        cmd = New MySqlCommand(sql, con)

        Try
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        Catch ex As Exception
            con.Dispose()
            Return
        End Try

        System.Threading.Thread.Sleep(1000)
    End Sub

    Friend Function LoadSQL(ByVal mySql As String, ByVal Optional tblName As String = "QuickSQL") As DataSet
        dbOpen()
        Dim da As MySqlDataAdapter = Nothing
        Dim ds As DataSet = New DataSet()
        Dim fillData As String = tblName

        Try
            da = New MySqlDataAdapter(mySql, con)
            da.Fill(ds, fillData)
        Catch ex As Exception
            Console.WriteLine(">>>>>" & mySql)
            ds = Nothing
        End Try

        dbClose()
        Return ds
    End Function

    Friend Function LoadSQL_byDataReader(ByVal mySql As String) As MySqlDataReader
        Dim myCom As MySqlCommand = New MySqlCommand(mySql, ReaderCon)
        Dim reader As MySqlDataReader = myCom.ExecuteReader()
        Return reader
    End Function
    Sub dbReaderOpen()
        conStr = "SERVER=" & server & ";" & "DATABASE=" & dbName & ";" & "UID=" & uid & ";" & "PASSWORD=" & fbPass & ";"
        ReaderCon = New MySqlConnection(conStr)

        Try
            ReaderCon.Open()
        Catch ex As Exception
            ReaderCon.Dispose()
            MessageBox.Show(ex.Message)
            Return
        End Try
    End Sub
    Sub dbReaderClose()
        ReaderCon.Close()
    End Sub

End Module
