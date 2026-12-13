Imports System
Imports System.Windows
Imports System.Windows.Controls

'' 地图下载页（CurseForge 社区）。用使用者本机 Key 直连 CF 官方 API 搜索，
'' 不写死分类 ID、不缓存 API 数据、不做中转。
Public Class PageDownloadMap

    Private Sub PageDownloadMap_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded
        RefreshStatus()
    End Sub

    Public Sub RefreshStatus()
        If LabMapStatus Is Nothing Then Return
        LabMapStatus.Text = If(ModGEFeatureGate.ModrinthOnly(),
                               ModGEInfo.KeyUnavailableHint,
                               "CurseForge 地图下载（使用你本机填写的 Key）")
        If BtnMapSearch IsNot Nothing Then BtnMapSearch.IsEnabled = Not ModGEFeatureGate.ModrinthOnly()
    End Sub

    Private Sub BtnMapKey_Click(sender As Object, e As RoutedEventArgs) Handles BtnMapKey.Click
        ModGEKeyDialog.ShowSettingsEntry()
        RefreshStatus()
        ModGEFeatureGate.RefreshOnce()
    End Sub

    Private Sub BtnMapSearch_Click(sender As Object, e As RoutedEventArgs) Handles BtnMapSearch.Click
        If ModGEFeatureGate.ModrinthOnly() Then
            RefreshStatus()
            Return
        End If
        Dim Keyword As String = If(TxtMapSearch Is Nothing, "", TxtMapSearch.Text)
        RunInNewThread(
        Sub()
            Try
                Dim Items As List(Of String) = ModGEMaps.SearchMaps(Keyword)
                RunInUi(
                Sub()
                    If ListMaps Is Nothing Then Return
                    ListMaps.Items.Clear()
                    For Each S As String In Items
                        ListMaps.Items.Add(S)
                    Next
                    If Items.Count = 0 Then Hint("没有找到地图，换个关键词试试。", HintType.Blue)
                End Sub)
            Catch ex As Exception
                Logger.Warn(ex, "地图搜索失败")
                RunInUi(Sub() Hint("地图搜索失败，请检查 Key 与网络连接。", HintType.Red))
            End Try
        End Sub, "GE Map Search", ThreadPriority.BelowNormal)
    End Sub

    Private Sub ListMaps_DoubleClick(sender As Object, e As System.Windows.Input.MouseButtonEventArgs)
        If ListMaps.SelectedItem Is Nothing Then Return
        Dim Text As String = ListMaps.SelectedItem.ToString()
        If Not Text.Contains(" | ") Then Return
        Dim Url As String = Text.AfterLast(" | ")
        If Url.StartsWith("http") Then OpenWebsite(Url)
    End Sub

End Class
