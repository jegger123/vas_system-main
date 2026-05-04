Imports DeathCodez.Security
Public Class frmLogin
    Private ini As New IniFile
    ' TODO: Insert code to perform custom authentication using the provided username and password 
    ' (See https://go.microsoft.com/fwlink/?LinkId=35339).  
    ' The custom principal can then be attached to the current thread's principal as follows: 
    '     My.User.CurrentPrincipal = CustomPrincipal
    ' where CustomPrincipal is the IPrincipal implementation used to perform authentication. 
    ' Subsequently, My.User will return identity information encapsulated in the CustomPrincipal object
    ' such as the username, display name, etc.

    Private Sub OK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK.Click
        Dim wrongLogin As Integer

        Dim user As String = cleanup(txtusername.Text)
        'Dim user As String = txtUser.Text
        Dim pass As String = Encrypt(txtpassword.Text)

        Dim loginUser As New User
        If Not loginUser.LoginUser(user, pass) Then
            wrongLogin += 1
            If wrongLogin >= 3 Then
                MsgBox("You have reached the MAXIMUM logins. This is a recording.", MsgBoxStyle.Critical, "User Login")
                End
            End If
            MsgBox("Invalid Username and password", MsgBoxStyle.Critical, "User Login")
            Exit Sub
        End If

        ' Success!
        ComputerUser = loginUser

        frmMain.Show()
        frmMain.NotYetLogin(False)
        frmMain.Init_Menu_Visible()

        Me.Close()
    End Sub

    Private Sub Cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim strPath As String = Application.StartupPath & "\DatabaseConfig.ini"
        If System.IO.File.Exists(strPath) Then
            ini.Load(strPath)
            With ini.GetSection("DATABASE_CONFIG")
                server = Decrypt(.GetKey("SOURCE").Value)
                uid = Decrypt(.GetKey("SA").Value)
                fbPass = Decrypt(.GetKey("PASS").Value)
                dbName = Decrypt(.GetKey("DATABASE").Value)
            End With
        End If
    End Sub
End Class
