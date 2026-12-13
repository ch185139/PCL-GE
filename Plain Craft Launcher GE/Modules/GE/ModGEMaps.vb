Imports System
Imports Newtonsoft.Json.Linq

'' 地图下载：只取 CurseForge 官方「地图 / 世界」分类下的资源，
'' 使用使用者本机自填的 Key 直连请求，不写死分类 ID、不缓存 API 数据、不做中转。
Public Module ModGEMaps

    '' 单条地图搜索结果（用于社区资源页同款条目 UI，并携带官方原始 JSON 供详情页复用）。
    Public Class MapItem
        Public Name As String = ""
        Public Summary As String = ""
        Public Downloads As Long = 0
        Public Modified As String = ""
        Public LogoUrl As String = ""
        Public WebsiteUrl As String = ""
        Public Raw As JObject = Nothing
    End Class

    Private CachedMapsClassId As Integer = 0

    '' 返回 CurseForge 中「地图 / 世界」分类的 classId；找不到返回 0。
    Public Function GetMapsClassId() As Integer
        If ModGEInfo.CurseForgeMapsClassId > 0 Then Return ModGEInfo.CurseForgeMapsClassId
        If CachedMapsClassId > 0 Then Return CachedMapsClassId
        Try
            Dim Raw As JObject = NetRequestByClient("https://api.curseforge.com/v1/categories?gameId=432", RequireJson:=True).DeserializeJson()
            If Raw("data") Is Nothing Then Return 0
            For Each C As JObject In Raw("data")
                If C("isClass") Is Nothing OrElse Not C("isClass").ToObject(Of Boolean) Then Continue For
                Dim Name As String = If(C("name") IsNot Nothing, C("name").ToString(), "")
                Dim Slug As String = If(C("slug") IsNot Nothing, C("slug").ToString(), "")
                Dim Text As String = (Name & " " & Slug).ToLowerInvariant()
                If Text.Contains("world") OrElse Text.Contains("map") Then
                    Dim Id As Integer = C("id").ToObject(Of Integer)
                    Logger.Info($"CurseForge 地图分类：{Name} (classId {Id})")
                    CachedMapsClassId = Id
                    Return Id
                End If
            Next
        Catch ex As Exception
            Logger.Warn(ex, "获取 CurseForge 地图分类失败")
        End Try
        Return 0
    End Function

    '' 拉取地图列表。永远带地图 classId；拿不到分类时不请求，避免返回 Mod 类结果。
    Public Function SearchMaps(Keyword As String, Optional GameVersion As String = "") As List(Of MapItem)
        Dim Result As New List(Of MapItem)
        If Not ModGECurseForge.IsEnabled() Then Return Result
        Dim ClassId As Integer = GetMapsClassId()
        If ClassId <= 0 Then
            Logger.Warn("未能确认 CurseForge 地图分类，本次不返回 Mod 类结果")
            Return Result
        End If
        Dim Url As String = "https://api.curseforge.com/v1/mods/search?gameId=432&sortField=2&sortOrder=desc&pageSize=30&classId=" & ClassId
        If Not String.IsNullOrWhiteSpace(Keyword) Then Url &= "&searchFilter=" & StringUtils.UrlEscape(Keyword)
        If Not String.IsNullOrWhiteSpace(GameVersion) Then Url &= "&gameVersion=" & StringUtils.UrlEscape(GameVersion)
        Dim Raw As JObject = NetRequestByClient(Url, RequireJson:=True).DeserializeJson()
        If Raw("data") Is Nothing Then Return Result
        For Each P As JObject In Raw("data")
            Dim Item As New MapItem()
            Item.Raw = P
            If P("name") IsNot Nothing Then Item.Name = P("name").ToString()
            If P("summary") IsNot Nothing Then Item.Summary = P("summary").ToString()
            If P("downloadCount") IsNot Nothing Then Item.Downloads = P("downloadCount").ToObject(Of Long)
            If P("dateModified") IsNot Nothing Then
                Dim D As String = P("dateModified").ToString()
                If D.Length >= 10 Then Item.Modified = D.Substring(0, 10)
            End If
            If P("logo") IsNot Nothing AndAlso P("logo")("thumbnailUrl") IsNot Nothing Then
                Item.LogoUrl = P("logo")("thumbnailUrl").ToString()
            End If
            If P("links") IsNot Nothing AndAlso P("links")("websiteUrl") IsNot Nothing Then
                Item.WebsiteUrl = P("links")("websiteUrl").ToString()
            End If
            Result.Add(Item)
        Next
        Return Result
    End Function

End Module
