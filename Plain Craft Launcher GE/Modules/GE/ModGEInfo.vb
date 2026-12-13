Imports System

'' PCL GE 全局常量与声明文本。
'' 本项目为第三方基于 Plain Craft Launcher (PCL) 独立二次创作的修改版。
Public Module ModGEInfo

    Public Const DisplayName As String = "Plain Craft Launcher GE"
    Public Const ShortName As String = "PCL GE"
    Public Const GEVersion As String = "0.1.0"

    ' 用户自有仓库
    Public Const RepoUrl As String = "https://github.com/ch185139/PCL-GE"
    Public Const WorkflowUrl As String = "https://github.com/ch185139/PCL-GE/.github/workflows/build.yml"

    Public Const LicenceUrl As String = "https://github.com/Meloong-Git/PCL/blob/main/LICENCE"
    Public Const LegalNoticeUrl As String = "https://shimo.im/docs/rGrd8pY8xWkt6ryW"
    Public Const CurseForgeApplyUrl As String =
        "https://support.curseforge.com/en/support/solutions/articles/9000208346-about-the-curseforge-api-and-how-to-apply-for-a-key"

    ' 自动更新与联机配置源（由 ModGEUpdate 使用）
    Public Const ReleasesApiUrl As String = "https://api.github.com/repos/ch185139/PCL-GE/releases/latest"
    Public Const ServerConfigUrl As String = "https://raw.githubusercontent.com/ch185139/PCL-GE/main/config/pcl-ge-server.json"

    ' CurseForge 地图分类 ID。0 表示不写死，由 ModGEMaps 通过官方 Categories 接口动态发现。
    ' 若已知官方 Maps / Worlds 分类 ID，可在此填入以省去一次请求。
    Public Const CurseForgeMapsClassId As Integer = 0

    ' ---- 陶瓦联机（EasyTier）公开来源 ----
    ' 只记录官方公开地址，不内联二进制、不改写 EasyTier 实现。
    Public Const EasyTierVersion As Integer = 264
    Public Const EasyTierDownloadUrl As String =
        "https://github.com/EasyTier/EasyTier/releases/download/v2.6.4/easytier-windows-{arch}-v2.6.4.zip"
    ' EasyTier 官方公开共享节点，仅作发现节点兜底（用于 NAT 打洞，不是中继转发）。
    Public Const DefaultDiscoverPeer As String = "tcp://public.easytier.cn:11010"
    ' 上游 GetTargetPeers 原本就使用的官方节点列表 API，用于动态选取发现节点。
    Public Const EasyTierNodesApiUrl As String = "https://uptime.easytier.cn/api/nodes?page=1&per_page=1000"

    Public Const KeyUnavailableHint As String = "目前不可用，请到设置页填写"
    Public Const KeyModifyConfirmText As String = "修改后本地只存新key，旧key会被直接删除"
    Public Const CleanConfirmText As String =
        "即将清理启动器自身产生的日志、缓存、临时下载与更新残留，不会触碰 .minecraft、存档或账户缓存，是否继续？"

    '' 关于页「使用者自填 Key 声明」正文（功能使用声明，不替代 PCL 法律声明）。
    Public Const AboutKeyStatement As String =
        "本启动器不内置、不代管、不回传任何 CurseForge API Key。CurseForge 资源与地图下载需要使用者自行申请 Key 并在本机填写；Key 仅保存在使用者本机，由使用者自行阅读并同意 CurseForge 第三方 API 条款。Key 申请为审核制，可能不通过；本启动器不承诺 Key 可获批，也不承诺资源一定可用。未填写或取消时，相关资源仅走 Modrinth。"

    '' 关于页陶瓦联机声明。
    Public Const LinkStatement As String =
        "联机功能基于 EasyTier 的 P2P 直连，不取代 Java 版服务器，稳定性低于中继方案，非官方产品。PCL GE 仅提供点对点直连，不提供中继节点、公网房间或服务器中转。"

    Public Const BuyMinecraftHint As String = "不能代替正版，请考虑购买正版 Minecraft"

End Module
