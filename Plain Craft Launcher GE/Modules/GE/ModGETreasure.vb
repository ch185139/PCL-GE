Imports System
Imports System.IO
Imports System.Text

'' <summary>
'' 百宝箱两项功能：内存优化（启动参数自动调优）、启动器垃圾清理。
'' 全部免费可用，不设解锁门槛。
'' </summary>
Public Module ModGETreasure

    Private ReadOnly GeFolder As String =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PCL GE")
    Private ReadOnly TuneFile As String = Path.Combine(GeFolder, "auto-jvm-args.txt")

    '' <summary>
    '' 预留接线点：由启动流程注入「把参数写入实例启动参数」的动作。
    '' 第一版默认只计算并保存到本机配置，不改写 PCL 既有设置。
    '' </summary>
    Public ApplyTuneAction As Action(Of String) = Nothing

    '' <summary>按物理内存与可用内存计算 -Xmx / -Xms / GC；不做运行时内存释放。</summary>
    Public Function BuildAutoJvmArgs() As String
        Dim totalMb As Long = CLng(My.Computer.Info.TotalPhysicalMemory / 1024 / 1024)
        Dim freeMb As Long = CLng(My.Computer.Info.AvailablePhysicalMemory / 1024 / 1024)
        Dim usableMb As Long = Math.Max(2048, Math.Min(freeMb, totalMb \ 2))
        Dim xmx As Integer = CInt(Math.Max(2048, Math.Min(8192, usableMb - 1024)))
        Dim xms As Integer = Math.Max(512, xmx \ 2)
        Dim gc As String = If(xmx >= 4096, "-XX:+UseG1GC", "-XX:+UseSerialGC")
        Return $"-Xmx{xmx}m -Xms{xms}m {gc} -XX:+DisableExplicitGC"
    End Function

    Public Sub ApplyAutoTune(showHint As Boolean)
        Dim args As String = BuildAutoJvmArgs()
        Try
            If Not Directory.Exists(GeFolder) Then Directory.CreateDirectory(GeFolder)
            File.WriteAllText(TuneFile, args, Encoding.UTF8)
            If ApplyTuneAction IsNot Nothing Then ApplyTuneAction.Invoke(args)
        Catch
        End Try
    End Sub

    Public Function LastAutoTuneArgs() As String
        Try
            If File.Exists(TuneFile) Then Return File.ReadAllText(TuneFile, Encoding.UTF8)
        Catch
        End Try
        Return ""
    End Function

    '' <summary>
    '' 只清启动器自身日志 / 缓存 / 临时下载 / 更新残留。
    '' 完全不碰 .minecraft、存档、账户缓存；显式跳过使用者填写的 Key 配置。
    '' 不做清理预览，二次确认由调用方负责。
    '' </summary>
    Public Function CleanLauncherJunk() As Integer
        Dim removed As Integer = 0
        Dim baseDir As String = AppDomain.CurrentDomain.BaseDirectory
        Dim root As String = Path.Combine(baseDir, "PCL")
        If Not Directory.Exists(root) Then Return 0

        ' 白名单文件：启动器自身日志
        Try
            For Each f As String In Directory.GetFiles(root, "Log*.txt", SearchOption.TopDirectoryOnly)
                If TryDeleteFile(f) Then removed += 1
            Next
        Catch
        End Try

        ' 白名单目录：启动器自身缓存 / 临时下载 / 更新残留
        For Each name As String In {"Cache", "Temp", "Update", "Download"}
            Dim dir As String = Path.Combine(root, name)
            If Not Directory.Exists(dir) Then Continue For
            Try
                For Each f As String In Directory.GetFiles(dir, "*", SearchOption.AllDirectories)
                    If TryDeleteFile(f) Then removed += 1
                Next
            Catch
            End Try
        Next
        Return removed
    End Function

    Private Function TryDeleteFile(path As String) As Boolean
        If String.IsNullOrEmpty(path) Then Return False
        ' 显式跳过本机 Key 配置与任何账户 / 存档路径
        If String.Equals(path, ModGEKeyStore.KeyFilePath, StringComparison.OrdinalIgnoreCase) Then Return False
        Dim lower As String = path.ToLowerInvariant()
        If lower.Contains(".minecraft") OrElse lower.Contains("\saves") OrElse
           lower.Contains("accounts") OrElse lower.Contains("curseforge.key") Then Return False
        Try
            If File.Exists(path) Then
                File.Delete(path)
                Return True
            End If
        Catch
        End Try
        Return False
    End Function

End Module
