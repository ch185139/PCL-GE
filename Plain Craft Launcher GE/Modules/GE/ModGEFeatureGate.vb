Imports System

'' <summary>
'' 下载页 Key 协调：空 Key 弹填写界面；填完自动刷新一次；
'' 无 Key / 取消则只走 Modrinth，CurseForge 与地图显示不可用提示。
'' </summary>
Public Module ModGEFeatureGate

    '' <summary>由下载页注入的「刷新一次资源」动作；未注入时为空操作。</summary>
    Public RefreshAction As Action = Nothing

    Private DontAskThisSession As Boolean = False

    Public Sub OnDownloadPageEnter()
        DontAskThisSession = False
        EnsureKeyOrFallback()
    End Sub

    Public Sub EnsureKeyOrFallback()
        If ModGEKeyStore.HasKey() Then
            RefreshOnce()
            Return
        End If
        If DontAskThisSession Then Return
        DontAskThisSession = True   ' 本次打开不再重复弹窗；下次进入下载页仍会给一次机会
        If ModGEKeyDialog.ShowFirstFill() Then RefreshOnce()
    End Sub

    '' <summary>仅在填写/修改确认后触发一次，不轮询。</summary>
    Public Sub RefreshOnce()
        If RefreshAction Is Nothing Then Return
        Try
            RefreshAction.Invoke()
        Catch
        End Try
    End Sub

    Public Function ModrinthOnly() As Boolean
        Return Not ModGEKeyStore.HasKey()
    End Function

    Public Function CurseForgeStatusText() As String
        Return If(ModGEKeyStore.HasKey(), "", ModGEInfo.KeyUnavailableHint)
    End Function

End Module
