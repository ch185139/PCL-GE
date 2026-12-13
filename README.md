# Plain Craft Launcher GE (PCL GE)
第三方基于Plain Craft Launcher (PCL)独立进行二次创作的修改版,非官方作品,不与Mojang/Microsoft关联。
本项目 Plain Craft Launcher GE (PCL GE) 基于 Meloong-Git/PCL tag 2.14.0.0(移除MC下载前最后一版公开源码,地址:https://github.com/Meloong-Git/PCL/tree/2.14.0.0) 修改，技术线 VB.NET+WPF/.NET Framework 4.8,长期维护，源码公开。
下载:https://github.com/ch185139/PCL-GE/releases/latest (解压即用，推荐Windows 10/11 64位+.NET Framework 4.8)

一、 声明与合规
1. 遵守《PCL分发许可》+《PCL存储库合理使用指南》LICENCE,文件在仓库中可见,原文件地址:https://github.com/Meloong-Git/PCL/blob/main/LICENCE
2. 本项目沿用 PCL法律声明 (用户协议与免责声明沿用,GE第三方修改版免责)，地址详见:https://shimo.im/docs/rGrd8pY8xWkt6ryW
3. 陶瓦联机声明:
   联机功能基于EasyTier的P2P直连，不取代Java版服务器，稳定性低于中继方案，非官方产品。Plain Craft Launcher GE(PCL GE)仅提供点对点直连，不提供任何中继节点、公网房间或服务器中转。

4.本项目非官方产品/版权信息:
  非MINECRAFT官方产品，未经MOJANG 或 MICROSOFT批准，也不与其关联。

5.Windows主色相保持蓝色、不出现类赞助解锁的主题表现;图标主题资源全量替换为蓝系带PCL GE字样、不沿用原视觉到会被误认;不分发快照版PCL

6.使用者自填Key声明：
  CurseForge相关功能由使用者自己填 CurseForge API Key,Key只在使用者本地保存，不进行任何形式的上传，使用者自行阅读同意CurseForge第三方API条款、审核制可能不通过，不承诺Key可获批或资源一定可用、未填写或取消时相关资源走Modrinth,如果在已有一个Key的情况下更改Key，那你以前的Key在本地会清除!!!请使用时谨慎决定!!!仓库中有申请教程地址(https://github.com/ch185139/Curseforge.API.Keyshenqingjc) ,启动器关于页也有申请API Key的地址(https://support.curseforge.com/en/support/solutions/articles/9000208346-about-the-curseforge-api-and-how-to-apply-for-a-key) ,无Key的用户自己申请!!!启动器不以任何形式提供任何CurseForge API Key!!!

7.正版提示:
  不能代替正版，请考虑购买正版Minecraft

8.赞助链接原值:
https://meloong.com/afd/a/LTCat

二、 功能概述
基线2.14.0.0已有功能全量保留，仅两处删除:
1. 自动收集:遥测/埋点/使用统计/环境信息采集/崩溃自动回传/行为上报，仅保留自动更新(自动更新指向自有仓库，仓库地址:https://github.com/ch185139/PCL-GE) 、下载请求、登录必须请求、使用者主动触发的操作。
2. 新功能投票:入口、页面、卡片、请求、文案全部删除
  删除后Plain Craft Launcher GE (PCL GE) 不向任何第三方静默上报使用者数据，也不引入替代统计SDK。
3. Plain Craft Launcher GE(PCL GE)新增：
3.1 登录:保留原生正版(微软) +离线;新增外置登录 (authlib-injector/自定义Yggdrasil)。不预置任何认证服务器，地址一律玩家自填或拖入 authlib-injector:yggdrasil-server:前缀补全;不代管账号密码
3.2 联机:内置P2P陶瓦联机 (EasyTier/Scaffolding),只直连，不提供中继节点、公网房间或服务器中转
3.3 下载页:新增地图下载入口，走CurseForge社区;Key 由使用者自填，无Key/取消时资源走Modrinth
3.4 百宝箱:独立保留页，全部条目免费可用，当前仅2个槽位
3.5 关于页:新增Key声明、联机声明、Key申请地址、LICENCE/源码/workflow 并列链接(workflow完整地址:https://github.com/ch185139/PCL-GE/blob/main/.github/workflows/build.yml)

三、 CurseForge API Key是怎么运作的
Plain Craft Launcher GE 不内置、不代管、不回传任何人的Key。使用者自己申请、自己同意条款、自己填在本地。
1. 打开下载页->读本地Key
2. 为空->弹填写界面 (密码掩码+怎么申请Key+确认/取消)
3. 确认->存本地->自动刷新一次资源->之后都走这个Key
4. 没有Key或点取消->只走Modrinth;CurseForge区与地图显示“目前不可用,请到设置页填写(本次不再重复弹，下次进入下载页仍给一次机会)”
5. 设置页:未填过显示输入框;已填过不回显,只显示修改Key
6. 修改Key两段确认:输入新Key确认后二次确认通过后删除旧Key,沿用新Key   Key存进本地用户级位置 %AppData%\PCL GE\,不进exe、不进仓库、不进日志、不回传、不写.minecraft;客户端直连CurseForge(x-api-key),启动器不做中转、不缓存API数据。完整说明见docs/CurseForge_API_Key_申请与填写.md。

四、百宝箱
1. 内存优化
  说明： 根据本机内存与当前实例，自动调整启动参数；不会在游戏运行时释放内存。
  按钮： 应用自动调优  · 状态： 已生成适合当前实例的启动参数。
  走  -Xmx  /  -Xms  / GC 等启动参数自动调优，不做运行时内存释放
2. 启动器垃圾清理
  说明： 仅清理启动器自身日志、缓存、临时下载与更新残留；不会扫描或改动 .minecraft、存档、账户缓存。
  按钮： 开始清理  · 完成提示： 清理完成。
  二次确认： 即将清理启动器自身产生的日志、缓存、临时下载与更新残留，不会触碰 .minecraft、存档或账户缓存，是否继续？
  完全不碰  .minecraft 、存档、账户缓存；不做清理预览；显式跳过本机 Key 配置

五、许可与来源
1. 本项目属《PCL 存储库合理使用指南》所称重度使用：基于本存储库进行修改。仓库内  LICENCE  原文随分发，一字未改
2. 上游源码： https://github.com/Meloong-Git/PCL  · tag  2.14.0.0
3. 第三方组件来源与许可见  THIRD_PARTY_NOTICES.md ；鸣谢见  CREDITS.md （关于页首位龙腾猫跃署名与原值赞助链接按指南保留）
4. 使用者自行申请 CurseForge Key 时需自行同意 CurseForge 第三方 API 条款
5. 本仓库不分发任何人的 API Key、账号或 Client Secret
