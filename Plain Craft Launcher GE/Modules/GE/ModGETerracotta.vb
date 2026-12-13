Imports System
Imports System.Text.RegularExpressions

'' 陶瓦联机（Terracotta / EasyTier）接入层：只直连。
'' 仅放接入代码与房间码校验，不内联第三方二进制、不改写其实现。
Public Module ModGETerracotta

    '' 只直连：不提供中继节点、公网房间、服务器中转。
    Public Const DirectOnly As Boolean = True

    Public Const RoomCodePattern As String = "^U/[A-Z0-9]{4}-[A-Z0-9]{4}-[A-Z0-9]{4}-[A-Z0-9]{4}$"

    Public Function IsRoomCodeValid(Code As String) As Boolean
        If String.IsNullOrWhiteSpace(Code) Then Return False
        Return Regex.IsMatch(Code.Trim().ToUpperInvariant(), RoomCodePattern)
    End Function

    '' 直连约束：GE 不向 EasyTier 注入任何未经上游确认的 CLI 开关，
    '' 而是保证传入的节点列表只含发现节点（用于打洞），不含中继 / 公共 / 强制节点。
    '' 返回过滤后的节点列表。
    Public Function FilterDirectPeers(RawPeers As List(Of String), DiscoverPeer As String) As List(Of String)
        If RawPeers Is Nothing Then Return New List(Of String)
        Dim Result As New List(Of String)
        If Not String.IsNullOrEmpty(DiscoverPeer) Then Result.Add(DiscoverPeer)
        Return Result
    End Function

End Module
