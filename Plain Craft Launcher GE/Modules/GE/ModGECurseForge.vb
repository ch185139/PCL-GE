Imports System
Imports System.Net.Http

'' <summary>
'' CurseForge 请求头注入。Key 由使用者本机提供，客户端直连，
'' GE 不做中转、不缓存 API 数据、不内置任何人的 Key。
'' </summary>
Public Module ModGECurseForge

    Public Function IsEnabled() As Boolean
        Return ModGEKeyStore.HasKey()
    End Function

    '' <summary>供 ModSecret.SecretHeadersSign 调用；空 Key 时不注入请求头。</summary>
    Public Sub ApplyKeyHeader(url As String, ByRef req As HttpRequestMessage)
        If req Is Nothing OrElse String.IsNullOrEmpty(url) Then Return
        Dim key As String = ModGEKeyStore.ReadKey()
        If String.IsNullOrWhiteSpace(key) Then Return
        If url.Contains("api.curseforge.com") OrElse url.Contains("forgecdn.net") Then
            If Not req.Headers.Contains("x-api-key") Then req.Headers.Add("x-api-key", key)
        End If
    End Sub

End Module
