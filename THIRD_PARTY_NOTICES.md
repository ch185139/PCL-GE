# 第三方组件与许可提示

PCL GE 保留上游 2.14.0.0 的全部第三方组件与许可文本，详见关于页「许可与版权声明」卡片。

新增 / 调整的接入层（**只放接入代码，不内联二进制、不改写实现**）：

| 组件 | 用途 | 来源 |
|---|---|---|
| EasyTier（LGPL-3.0） | P2P 陶瓦联机（只直连） | https://github.com/EasyTier/EasyTier · 官方 Release v2.6.4 Windows 命令行包 |
| authlib-injector | 外置登录（玩家自填 Yggdrasil 服务器） | https://github.com/yushijinhun/authlib-injector |
| CurseForge Core API | 社区资源与地图下载（使用者自填 Key） | https://support.curseforge.com/en/support/solutions/articles/9000208346 |
| Modrinth | 免 Key 资源源 | https://modrinth.com |

- 联机模块二进制**不内联进仓库**：运行时按 `config/pcl-ge-server.json` 中的官方 Release 地址下载，
  官方共享节点 `tcp://public.easytier.cn:11010` 仅作发现节点（NAT 打洞），GE 只直连、不提供中继
- EasyTier 为 LGPL-3.0，其源码与许可见官方仓库；GE 只做接入，不改写其实现
- 上游 `LICENCE` 原文一字未改，随仓库分发
- 使用者自行申请 CurseForge Key 时需自行同意 CurseForge 第三方 API 条款
- 本仓库不分发任何人的 API Key、账号或 Client Secret
