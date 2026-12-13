Imports System
Imports System.Windows
Imports System.Windows.Controls

'' 地图下载页：UI 与 PCL 社区资源页一致；只取 CurseForge 官方地图 / 世界分类资源，
'' 使用使用者本机自填的 Key 直连请求，不写死分类 ID、不缓存 API 数据、不做中转。
'' 点击条目进入与 PCL FE 相同的资源详情页（版本分组 + 文件列表）。
Public Class PageDownloadMap

    Private Sub PageDownloadMap_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded
        RefreshStatus()
    End Sub

    Public Sub RefreshStatus()
        Dim NoKey As Boolean = ModGEFeatureGate.ModrinthOnly()
        If BtnSearchRun IsNot Nothing Then BtnSearchRun.IsEnabled = Not NoKey
        If HintMap Is Nothing Then Return
        If NoKey Then
            HintMap.Text = ModGEInfo.KeyUnavailableHint & " CurseForge API Key；未填写或取消时，相关资源仅走 Modrinth。"
            HintMap.Visibility = Visibility.Visible
        Else
            HintMap.Visibility = Visibility.Collapsed
        End If
    End Sub

    '搜索
    Private Sub StartNewSearch() Handles BtnSearchRun.Click
        If ModGEFeatureGate.ModrinthOnly() Then
            RefreshStatus()
            Return
        End If
        Dim Keyword As String = If(TextSearchName Is Nothing, "", TextSearchName.Text)
        Dim Version As String = If(TextSearchVersion Is Nothing, "", TextSearchVersion.Text)
        If Version = "全部 (也可自行输入)" Then Version = ""
        RunInNewThread(
        Sub()
            Try
                Dim Items As List(Of ModGEMaps.MapItem) = ModGEMaps.SearchMaps(Keyword, Version)
                RunInUi(Sub() RenderItems(Items))
            Catch ex As Exception
                Logger.Warn(ex, "地图搜索失败")
                RunInUi(Sub() Hint("地图搜索失败，请检查 Key 与网络连接。", HintType.Red))
            End Try
        End Sub, "GE Map Search", ThreadPriority.BelowNormal)
    End Sub

    Private Sub EnterTrigger(sender As Object, e As KeyEventArgs) Handles TextSearchName.KeyDown, TextSearchVersion.KeyDown
        If e.Key = Key.Enter Then StartNewSearch()
    End Sub

    '重置条件
    Private Sub ResetFilter() Handles BtnSearchReset.Click
        TextSearchName.Text = ""
        TextSearchVersion.Text = "全部 (也可自行输入)"
        TextSearchVersion.SelectedIndex = 0
        ComboSearchSource.SelectedIndex = 0
        ComboSearchTag.SelectedIndex = 0
        PanProjects.Children.Clear()
        RefreshStatus()
    End Sub

    '结果条目：与社区资源页同款 MyListItem（图标、标题、副信息、收藏位、来源标注）
    Private Sub RenderItems(Items As List(Of ModGEMaps.MapItem))
        PanProjects.Children.Clear()
        For Each M As ModGEMaps.MapItem In Items
            Dim Data As ModGEMaps.MapItem = M
            Dim It As New MyListItem With {
                .Title = M.Name,
                .Info = BuildInfo(M),
                .Logo = M.LogoUrl,
                .Height = 56,
                .Type = MyListItem.CheckType.Clickable
            }
            Dim BtnFav As New MyIconButton With {.Logo = Logo.IconButtonLikeLine, .LogoScale = 1.05, .ToolTip = "收藏（暂未开放）"}
            AddHandler BtnFav.Click, Sub() Hint("PCL GE 暂不支持收藏，点击条目可查看地图版本与文件。", HintType.Blue)
            It.Buttons = {BtnFav}
            AddHandler It.Click, Sub() OpenDetail(Data)
            PanProjects.Children.Add(It)
        Next
        If Items.Count = 0 Then Hint("没有找到地图，换个关键词试试；若长期为空请检查 Key 能否访问 CurseForge 分类接口。", HintType.Blue)
    End Sub

    '' 进入资源详情页（PCL FE 同款：转到 CurseForge / 复制名称 / 版本筛选 / 文件列表）。
    Private Sub OpenDetail(M As ModGEMaps.MapItem)
        Try
            If M.Raw IsNot Nothing Then
                Dim Project As New ResourceProject(M.Raw)
                Dim TargetVersion As String = If(TextSearchVersion Is Nothing, "", TextSearchVersion.Text)
                If TargetVersion = "全部 (也可自行输入)" Then TargetVersion = Nothing
                FrmMain.PageChange(New FormMain.PageStackData With {
                    .Page = FormMain.PageType.ResourceDetail,
                    .Additional = {Project, New List(Of String), TargetVersion, ModLoaders.None, ResourceTypes.Any}})
                Return
            End If
        Catch ex As Exception
            Logger.Warn(ex, "打开地图详情失败，回退到项目主页")
        End Try
        If Not String.IsNullOrEmpty(M.WebsiteUrl) AndAlso M.WebsiteUrl.StartsWith("http") Then OpenWebsite(M.WebsiteUrl)
    End Sub

    Private Function BuildInfo(M As ModGEMaps.MapItem) As String
        Dim Parts As New List(Of String)
        Dim Summary As String = M.Summary.Replace(vbCr, " ").Replace(vbLf, " ")
        If Summary.Length > 88 Then Summary = Summary.Substring(0, 88) & "…"
        If Summary <> "" Then Parts.Add(Summary)
        If M.Downloads > 0 Then Parts.Add(FormatDownloads(M.Downloads))
        If M.Modified <> "" Then Parts.Add(M.Modified)
        Parts.Add("CurseForge")
        Return String.Join(" · ", Parts)
    End Function

    Private Function FormatDownloads(N As Long) As String
        If N >= 10000 Then Return (N / 10000).ToString("0.#") & " 万"
        Return N.ToString()
    End Function

End Class
