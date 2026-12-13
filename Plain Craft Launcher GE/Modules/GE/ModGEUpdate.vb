Imports System
Imports Newtonsoft.Json.Linq

'' 自动更新与联网配置：全部指向 PCL GE 自有公开仓库。
'' 不涉及任何账号、密钥或第三方统计上报。
Public Module ModGEUpdate

    '' 检查 GitHub Releases 的最新版本，不自动下载、不自动替换 exe。
    Public Sub CheckUpdate()
        RunInNewThread(
        Sub()
            Try
                Dim Raw As JObject = NetRequestByClient(ModGEInfo.ReleasesApiUrl, RequireJson:=True).DeserializeJson()
                Dim Tag As String = If(Raw("tag_name") IsNot Nothing, Raw("tag_name").ToString(), "")
                If String.IsNullOrWhiteSpace(Tag) Then
                    RunInUi(Sub() Hint("未查到发布版本，请稍后再试。", HintType.Blue))
                    Return
                End If
                Dim Latest As String = Tag.TrimStart("v"c, "V"c)
                If Latest = ModGEInfo.GEVersion Then
                    RunInUi(Sub() Hint("已是最新版本。", HintType.Green))
                Else
                    RunInUi(Sub() Hint($"发现新版本 {Tag}，已打开发布页。", HintType.Blue))
                    OpenWebsite(ModGEInfo.RepoUrl & "/releases/latest")
                End If
            Catch ex As Exception
                Logger.Warn(ex, "检查更新失败")
                RunInUi(Sub() Hint("检查更新失败，请检查网络连接。", HintType.Red))
            End Try
        End Sub, "GE Update Check", ThreadPriority.BelowNormal)
    End Sub

    '' 构建默认联机配置：全部使用 EasyTier 官方公开地址，不编造任何节点。
    '' 节点列表仍由上游 GetTargetPeers 从官方 nodes API 动态获取，GE 只提供发现节点兜底。
    Private Function BuildDefaultServerConfig() As JObject
        Dim Link As New JObject From {
            {"Argument", ""},
            {"DiscoverPeer", ModGEInfo.DefaultDiscoverPeer},
            {"DiscoverPeerId", 0},
            {"PeersBlackList", New JArray()},
            {"Peers", New JArray()},
            {"RandomPeer", 0},
            {"MandatoryPeers", New JArray()},
            {"EasyTierVersion", ModGEInfo.EasyTierVersion},
            {"Downloads", New JArray From {ModGEInfo.EasyTierDownloadUrl}},
            {"DisableReason2", ""},
            {"MinVersionCode", 0}
        }
        Return New JObject From {{"_ready", True}, {"Link", Link}}
    End Function

    '' 从自有仓库 raw 拉取联机配置；拉取失败或模板未启用时回退到内置默认配置。
    '' 保证 ServerConfig 始终可用，联机不再因「开源版无法联网获取配置」而直接失败。
    Public Sub LoadServerConfig()
        Dim Config As JObject = Nothing
        Try
            Dim Raw As JObject = NetRequestByClient(ModGEInfo.ServerConfigUrl, RequireJson:=True).DeserializeJson()
            If Raw("_ready") IsNot Nothing AndAlso Raw("_ready").ToObject(Of Boolean) AndAlso
               Raw("Link") IsNot Nothing AndAlso Raw("Link")("Downloads") IsNot Nothing Then
                Config = Raw
                Logger.Info("已从 PCL GE 仓库加载联机配置")
            End If
        Catch ex As Exception
            Logger.Warn(ex, "拉取自有联机配置失败，将使用内置默认配置")
        End Try
        If Config Is Nothing Then
            Config = BuildDefaultServerConfig()
            Logger.Info("已使用 EasyTier 官方公开来源构建默认联机配置")
        End If
        ServerConfig = Config
    End Sub

End Module
