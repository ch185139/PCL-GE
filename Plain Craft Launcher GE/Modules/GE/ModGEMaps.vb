Imports System
Imports Newtonsoft.Json.Linq

'' 地图下载：走 CurseForge 社区，使用使用者本机自填的 Key 直连请求。
'' 不写死分类 ID，优先通过官方 Categories 接口动态发现 Maps / Worlds 类。
Public Module ModGEMaps

    '' 单条地图搜索结果（用于社区资源页同款条目 UI）。
    Public Class MapItem
        Public Name As String = ""
        Public Summary As String = ""
        Public Downloads As Long = 0
        Public Modified As String = ""
        Public LogoUrl As String = ""
        Public WebsiteUrl As String = ""
    End Class

    '' 返回 CurseForge 中「地图 / 世界」分类的 classId；找不到返回 0（不按分类过滤）。
    Public Function GetMapsClassId() As Integer
        If ModGEInfo.CurseForgeMapsClassId > 0 Then Return ModGEInfo.CurseForgeMapsClassId
        Try
            Dim Raw As JObject = NetRequestByClient("https://api.curseforge.com/v1/categories?gameId=432", RequireJson:=True).DeserializeJson()
            If Raw("data") Is Nothing Then Return 0
            For Each C As JObject In Raw("data")
                If C("isClass") Is Nothing OrElse Not C("isClass").ToObject(Of Boolean) Then Continue For
                Dim Name As String = C("name").ToString()
                Dim Slug As String = If(C("slug") IsNot Nothing, C("slug").ToString(), "")
                If Slug.Contains("world") OrElse Slug.Contains("map") OrElse
                   Name.Contains("World") OrElse Name.Contains("Map") Then
                    Dim Id As Integer = C("id").ToObject(Of Integer)
                    Logger.Info($"CurseForge 地图分类：{Name} (classId {Id})")
                    Return Id
                End If
            Next
        Catch ex As Exception
            Logger.Warn(ex, "获取 CurseForge 地图分类失败")
        End Try
        Return 0
    End Function

    '' 拉取地图列表。名称、版本、类型均作为官方 API 参数传入，不写死分类 ID。
    Public Function SearchMaps(Keyword As String, Optional GameVersion As String = "", Optional MapsOnly As Boolean = False) As List(Of MapItem)
        Dim Result As New List(Of MapItem)
        If Not ModGECurseForge.IsEnabled() Then Return Result
        Dim Url As String = "https://api.curseforge.com/v1/mods/search?gameId=432&sortField=2&sortOrder=desc&pageSize=30"
        Dim ClassId As Integer = GetMapsClassId()
        If MapsOnly AndAlso ClassId > 0 Then Url &= "&classId=" & ClassId
        If Not String.IsNullOrWhiteSpace(Keyword) Then Url &= "&searchFilter=" & StringUtils.UrlEscape(Keyword)
        If Not String.IsNullOrWhiteSpace(GameVersion) Then Url &= "&gameVersion=" & StringUtils.UrlEscape(GameVersion)
        Dim Raw As JObject = NetRequestByClient(Url, RequireJson:=True).DeserializeJson()
        If Raw("data") Is Nothing Then Return Result
        For Each P As JObject In Raw("data")
            Dim Item As New MapItem()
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
