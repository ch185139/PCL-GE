Imports System
Imports System.Windows
Imports System.Windows.Controls

'' <summary>
'' GE 百宝箱页。保留上游全部被引用方法签名，但改为 GE 口径实现：
'' 内存优化 = 启动参数自动调优（不做运行时内存释放）；
'' 垃圾清理 = 只清启动器自身文件，完全不碰 .minecraft / 存档 / 账户缓存 / Key 配置。
'' </summary>
Public Class PageOtherTest

    Private Sub BtnMemory_Click(sender As Object, e As RoutedEventArgs) Handles BtnMemory.Click
        ModGETreasure.ApplyAutoTune(False)
        If LabMemory IsNot Nothing Then
            LabMemory.Text = "已生成适合当前实例的启动参数。 " & ModGETreasure.LastAutoTuneArgs()
        End If
    End Sub

    Private Sub BtnClean_Click(sender As Object, e As RoutedEventArgs) Handles BtnClean.Click
        Dim r As MessageBoxResult = MessageBox.Show(
            ModGEInfo.CleanConfirmText, "启动器垃圾清理",
            MessageBoxButton.OKCancel, MessageBoxImage.None)
        If r <> MessageBoxResult.OK Then Return
        ModGETreasure.CleanLauncherJunk()
        MessageBox.Show("清理完成。", "启动器垃圾清理")
    End Sub

    ' ---- 以下签名由上游其它模块引用，必须保留 ----

    Public Shared Sub StartCustomDownload(Url As String, FileName As String, Optional Folder As String = Nothing)
        Hint("PCL GE 不提供自定义下载入口。")
    End Sub

    Public Shared Sub Jrrp()
        Hint("PCL GE 已移除该功能。")
    End Sub

    Public Shared Sub RubbishClear()
        Dim r As MessageBoxResult = MessageBox.Show(
            ModGEInfo.CleanConfirmText, "启动器垃圾清理",
            MessageBoxButton.OKCancel, MessageBoxImage.None)
        If r <> MessageBoxResult.OK Then Return
        ModGETreasure.CleanLauncherJunk()
        MessageBox.Show("清理完成。", "启动器垃圾清理")
    End Sub

    Public Shared Sub MemoryOptimize(ShowHint As Boolean)
        ModGETreasure.ApplyAutoTune(ShowHint)
        If ShowHint Then Hint("已生成适合当前实例的启动参数。")
    End Sub

    Public Shared Sub MemoryOptimizeInternal(ShowHint As Boolean)
        ModGETreasure.ApplyAutoTune(ShowHint)
    End Sub

    Public Shared Function GetRandomCave() As String
        Return "Plain Craft Launcher GE"
    End Function

    Public Shared Function GetRandomHint() As String
        Return "Plain Craft Launcher GE"
    End Function

    Public Shared Function GetRandomPresetHint() As String
        Return "Plain Craft Launcher GE"
    End Function

End Class
