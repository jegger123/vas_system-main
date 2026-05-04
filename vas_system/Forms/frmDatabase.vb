Imports System.Text.RegularExpressions
Imports MySql.Data.MySqlClient

Public Class frmDatabase
    Private ini As New IniFile
    Private Sub btnTestConnection_Click(sender As Object, e As EventArgs) Handles btnTestConnection.Click
        Dim msSqlCon As String = String.Empty
        If txtSource.Text = "" Then MsgBox("Invalid Source", MsgBoxStyle.Critical, "Error") : Exit Sub
        If txtUser.Text = "" Then MsgBox("Invalid User", MsgBoxStyle.Critical, "Error") : Exit Sub
        If txtDatabasename.Text = "" Then MsgBox("Invalid Databasename", MsgBoxStyle.Critical, "Error") : Exit Sub

        msSqlCon = "SERVER=" & txtSource.Text & ";PORT=3306;" & "DATABASE=" & txtDatabasename.Text & ";" & "UID=" & txtUser.Text & ";" & "PASSWORD=" & txtPass.Text & ";"

        Try
            Dim cn As MySqlConnection
            cn = New MySqlConnection(msSqlCon)
            cn.Open()

            If cn.State = ConnectionState.Open Then
                MsgBox("Connection Successful", MsgBoxStyle.Information, "Information")
            Else
                MsgBox("Invalid Connection", MsgBoxStyle.Critical, "Error")
            End If
        Catch ex As Exception
            MsgBox("Invalid Connection", MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub frmDatabase_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim strPath As String = Application.StartupPath & "\DatabaseConfig.ini"
        If System.IO.File.Exists(strPath) Then
            ini.Load(strPath)
            With ini.GetSection("DATABASE_CONFIG")
                txtSource.Text = DecryptString(.GetKey("SOURCE").Value)
                txtUser.Text = DecryptString(.GetKey("SA").Value)
                txtPass.Text = DecryptString(.GetKey("PASS").Value)
                txtDatabasename.Text = DecryptString(.GetKey("DATABASE").Value)
            End With
        End If
    End Sub

    Private Sub txtSource_LostFocus(sender As Object, e As EventArgs) Handles txtSource.LostFocus
        'Dim regex As Regex = New Regex("\b(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\b")
        'Dim match As Match = regex.Match(txtSource.Text)
        'If Not match.Success Then
        '    MsgBox("Invalid Ip Addres", MsgBoxStyle.Critical, "Error")
        '    txtSource.Select()
        'End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtSource.Text = "" Then MsgBox("Invalid Source", MsgBoxStyle.Critical, "Error") : Exit Sub
        If txtUser.Text = "" Then MsgBox("Invalid User", MsgBoxStyle.Critical, "Error") : Exit Sub
        If txtDatabasename.Text = "" Then MsgBox("Invalid Databasename", MsgBoxStyle.Critical, "Error") : Exit Sub

        Dim strPath As String = Application.StartupPath & "\DatabaseConfig.ini"
        With ini
            .SetKeyValue("DATABASE_CONFIG", "SOURCE", EncryptString(txtSource.Text))
            .SetKeyValue("DATABASE_CONFIG", "SA", EncryptString(txtUser.Text))
            .SetKeyValue("DATABASE_CONFIG", "PASS", EncryptString(txtPass.Text))
            .SetKeyValue("DATABASE_CONFIG", "DATABASE", EncryptString(txtDatabasename.Text))
            .Save(strPath)
        End With

        MsgBox("Config Successfully Setup")
        Me.Close()
    End Sub
End Class