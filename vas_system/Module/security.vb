' VERSION 1.1
'  - Include GetFileMD5 for file integrity check

Imports DeathCodez.Security
Imports System
Imports System.IO
Imports System.Xml
Imports System.Xml.Linq
Imports System.Text
Imports System.Runtime.Serialization
Imports System.Security.Cryptography
Imports System.Reflection
Imports System.Linq

Module security
    Public CurrentDate As Date = Now
    Public ComputerUser As New User

    Friend Function HashString(ByVal src As String) As String
        Return Encrypt(src)
    End Function

    Friend Function EncryptString(ByVal src As String) As String
        Return Encrypt(src)
    End Function

    Friend Function DecryptString(ByVal src As String) As String
        Return Decrypt(src)
    End Function

    Friend Function BackupPassword(ByVal dt As Date, Optional ByVal salt As String = "220588") As String
        If Len(salt) < 6 Then MsgBox("Salt must be six digit", MsgBoxStyle.Critical) : Return "FAILED"

        Dim strDate As Double = dt.ToString("Mdyyyy")
        Dim curDay As Double = dt.ToString("dd")
        Dim code As String

        code = ((strDate + curDay) * 2) - salt

        Return code
    End Function

    Friend Function GetFileMD5(ByVal url As String) As String
        Dim fileByte() As Byte
        Dim fs As FileStream = File.OpenRead(url)
        fs.Position = 0

        fileByte = MD5.Create.ComputeHash(fs)

        Return Convert.ToBase64String(fileByte)
    End Function

    Friend Function isEnter(ByVal e As KeyPressEventArgs) As Boolean
        If Asc(e.KeyChar) = 13 Then
            Return True
        End If
        Return False
    End Function
    Friend Function cleanup(ByVal str As String, Optional ByVal special As String = Nothing) As String
        str = str.Replace("'", "''")
        str = str.Replace("""", """""")

        If special <> Nothing Then
            str = str.Replace(special, "")
        End If

        Return str
    End Function

    Friend Sub OpenWindowsForm(ByVal FormName As Windows.Forms.Form)
        If Application.OpenForms().OfType(Of FormName).Any Then
            FormName.BringToFront()
        Else
            FormName.MdiParent = frmMain
            frmMain.pChild.Controls.Add(FormName)
            frmMain.pChild.Tag = FormName
            FormName.Size = frmMain.pChild.Size
            FormName.Show()
            FormName.BringToFront()
        End If
    End Sub

    Friend Function DigitOnly(ByVal e As System.Windows.Forms.KeyPressEventArgs, Optional isWhole As Boolean = False)
        Console.WriteLine("char: " & e.KeyChar & " -" & Char.IsDigit(e.KeyChar))
        If e.KeyChar <> ControlChars.Back Then
            If isWhole Then
                e.Handled = Not (Char.IsDigit(e.KeyChar))
            Else
                e.Handled = Not (Char.IsDigit(e.KeyChar) Or e.KeyChar = ".")
            End If

        End If

        Return Not (Char.IsDigit(e.KeyChar))
    End Function

    Const LOG_FILE As String = "syslog.txt"
    Private Sub CreateLog()
        Dim lg As New System.IO.FileStream(LOG_FILE, IO.FileMode.CreateNew)
        lg.Close()
    End Sub

    Friend Sub Log_Report(ByVal str As String)
        If Not System.IO.File.Exists(LOG_FILE) Then CreateLog()

        Dim recorded_log As String =
            String.Format("[{0}] ", Now.ToString("MM/dd/yyyy HH:mm:ss")) & str

        Dim fs As New System.IO.FileStream(LOG_FILE, IO.FileMode.Append, IO.FileAccess.Write)
        Dim fw As New System.IO.StreamWriter(fs)
        fw.WriteLine(recorded_log)
        fw.Close()
        fs.Close()
    End Sub

End Module
