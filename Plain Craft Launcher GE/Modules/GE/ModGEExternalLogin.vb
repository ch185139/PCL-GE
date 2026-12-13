Imports System

'' <summary>
'' 外置登录（authlib-injector / 自定义 Yggdrasil）接入层。
'' 不预置任何认证服务器：地址由玩家自填，或拖入前缀地址自动补全。
'' 不代管账号密码、不内置任何皮肤站域名。
'' </summary>
Public Module ModGEExternalLogin

    Public Const AuthlibPrefix As String = "authlib-injector:yggdrasil-server:"

    Public Function ParseServer(input As String) As String
        If String.IsNullOrWhiteSpace(input) Then Return ""
        Dim raw As String = input.Trim()
        If raw.StartsWith(AuthlibPrefix, StringComparison.OrdinalIgnoreCase) Then
            raw = raw.Substring(AuthlibPrefix.Length).Trim()
        End If
        Return Uri.UnescapeDataString(raw)
    End Function

    '' <summary>只接受使用者自行填写的 http(s) 地址；不含任何内置站点。</summary>
    Public Function IsUserSupplied(url As String) As Boolean
        If String.IsNullOrWhiteSpace(url) Then Return False
        Dim u As Uri = Nothing
        If Not Uri.TryCreate(url, UriKind.Absolute, u) Then Return False
        Return u.Scheme = Uri.UriSchemeHttp OrElse u.Scheme = Uri.UriSchemeHttps
    End Function

End Module
