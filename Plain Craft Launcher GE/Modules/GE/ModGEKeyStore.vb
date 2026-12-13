Imports System
Imports System.IO
Imports System.Text

'' <summary>
'' 使用者自行填写的 CurseForge API Key，仅保存在本机用户级目录。
'' 不进 exe、不进任何仓库、不进日志、不回传、不写 .minecraft。
'' </summary>
Public Module ModGEKeyStore

    Private ReadOnly GeFolder As String =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PCL GE")
    Private ReadOnly KeyFile As String = Path.Combine(GeFolder, "curseforge.key")

    '' <summary>本机配置文件路径（垃圾清理必须显式跳过）。</summary>
    Public ReadOnly Property KeyFilePath As String
        Get
            Return KeyFile
        End Get
    End Property

    Public Function HasKey() As Boolean
        Return Not String.IsNullOrWhiteSpace(ReadKey())
    End Function

    Public Function ReadKey() As String
        Try
            If Not File.Exists(KeyFile) Then Return ""
            Return File.ReadAllText(KeyFile, Encoding.UTF8).Trim()
        Catch
            Return ""
        End Try
    End Function

    '' <summary>
    '' 覆盖写入新 Key。修改流程确认后调用：本地只留新 Key，旧 Key 直接被覆盖删除；
    '' 不保留旧值副本、不写日志、不进备份或回收站式留存。
    '' </summary>
    Public Sub SaveKey(newKey As String)
        If Not Directory.Exists(GeFolder) Then Directory.CreateDirectory(GeFolder)
        File.WriteAllText(KeyFile, If(newKey, "").Trim(), Encoding.UTF8)
    End Sub

    Public Sub DeleteKey()
        Try
            If File.Exists(KeyFile) Then File.Delete(KeyFile)
        Catch
        End Try
    End Sub

End Module
