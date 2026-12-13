Imports System
Imports System.Diagnostics
Imports System.Windows
Imports System.Windows.Controls

'' <summary>
'' Key 填写 / 修改界面。首次填写不弹二次验证；
'' 修改 Key 在确认后追加一个「取消 / 确认」二次验证弹窗，内含一行提示。
'' 已填过时设置页只显示「修改 Key」，不回显 Key（连尾号都不显示）。
'' </summary>
Public Module ModGEKeyDialog

    '' <summary>下载页空 Key 时弹出；返回 True 表示已确认并保存。</summary>
    Public Function ShowFirstFill() As Boolean
        Dim win As Window = BuildKeyWindow("填写 CurseForge API Key", False)
        win.ShowDialog()
        Dim res As KeyDialogResult = TryCast(win.Tag, KeyDialogResult)
        If res Is Nothing OrElse Not res.Confirmed Then Return False
        ModGEKeyStore.SaveKey(res.Box.Password)
        Return True
    End Function

    '' <summary>设置页入口：未填过显示填写框，已填过不回显、直接走「修改 Key」。</summary>
    Public Sub ShowSettingsEntry()
        If ModGEKeyStore.HasKey() Then
            ShowModify()
        Else
            ShowFirstFill()
        End If
    End Sub

    '' <summary>修改 Key：6a 输入新 Key → 6b 二次验证 → 覆盖写入并删除旧 Key。</summary>
    Public Sub ShowModify()
        Dim win As Window = BuildKeyWindow("修改 Key", True)
        win.ShowDialog()
        Dim res As KeyDialogResult = TryCast(win.Tag, KeyDialogResult)
        If res Is Nothing OrElse Not res.Confirmed Then Return   ' 取消：旧 Key 原样保留

        Dim newKey As String = res.Box.Password
        ' 6b 二次验证：按钮「取消 / 确认」，一行提示，无勾选框、无倒计时
        Dim check As MessageBoxResult = MessageBox.Show(
            ModGEInfo.KeyModifyConfirmText, "确认修改 Key",
            MessageBoxButton.OKCancel, MessageBoxImage.None)
        If check <> MessageBoxResult.OK Then Return              ' 取消：旧 Key 原样保留

        ModGEKeyStore.SaveKey(newKey)                            ' 本地只存新 Key，旧 Key 直接删除
        ModGEFeatureGate.RefreshOnce()
    End Sub

    Private Function BuildKeyWindow(title As String, isModify As Boolean) As Window
        Dim w As New Window With {
            .Title = title,
            .Width = 470,
            .Height = 235,
            .WindowStartupLocation = WindowStartupLocation.CenterScreen,
            .ResizeMode = ResizeMode.NoResize
        }
        Dim sp As New StackPanel With {.Margin = New Thickness(20)}

        sp.Children.Add(New TextBlock With {
            .Text = If(isModify,
                       "输入新的 CurseForge API Key。当前已保存的 Key 不会显示。",
                       "请填写你自行申请的 CurseForge API Key："),
            .TextWrapping = TextWrapping.Wrap})

        Dim pwd As New PasswordBox With {.Margin = New Thickness(0, 14, 0, 10), .Height = 28}
        sp.Children.Add(pwd)

        sp.Children.Add(New TextBlock With {
            .Text = ModGEInfo.BuyMinecraftHint,
            .FontSize = 11,
            .Opacity = 0.7,
            .TextWrapping = TextWrapping.Wrap})

        Dim row As New StackPanel With {
            .Orientation = Orientation.Horizontal,
            .HorizontalAlignment = HorizontalAlignment.Left,
            .Margin = New Thickness(0, 16, 0, 0)}

        Dim btnApply As New Button With {
            .Content = "确认", .Width = 92, .Height = 30, .Margin = New Thickness(0, 0, 10, 0)}
        Dim btnCancel As New Button With {
            .Content = "取消", .Width = 92, .Height = 30, .Margin = New Thickness(0, 0, 10, 0)}
        Dim btnHelp As New Button With {
            .Content = "怎么申请 Key？", .Width = 130, .Height = 30}

        Dim result As New KeyDialogResult With {.Box = pwd, .Confirmed = False}
        w.Tag = result
        AddHandler btnApply.Click,
            Sub(s As Object, e As RoutedEventArgs)
                If String.IsNullOrWhiteSpace(pwd.Password) Then Return
                result.Confirmed = True
                w.Close()
            End Sub
        AddHandler btnCancel.Click,
            Sub(s As Object, e As RoutedEventArgs)
                result.Confirmed = False
                w.Close()
            End Sub
        AddHandler btnHelp.Click,
            Sub(s As Object, e As RoutedEventArgs)
                Try
                    Process.Start(ModGEInfo.CurseForgeApplyUrl)
                Catch
                End Try
            End Sub

        row.Children.Add(btnApply)
        row.Children.Add(btnCancel)
        row.Children.Add(btnHelp)
        sp.Children.Add(row)
        w.Content = sp
        Return w
    End Function

    Private Class KeyDialogResult
        Public Property Box As PasswordBox
        Public Property Confirmed As Boolean
    End Class

End Module
