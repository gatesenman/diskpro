using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using Gatesenman.Shared;

namespace DiskPro.App.Views;

public partial class AboutPage : UserControl
{
    public AboutPage() => InitializeComponent();

    private async void OnCheckUpdate(object sender, RoutedEventArgs e)
    {
        try
        {
            UpdateStatus.Text = "正在检查更新…";
            var ver = typeof(AboutPage).Assembly.GetName().Version?.ToString(3) ?? "0.0.0";
            var info = await GitHubReleaseUpdate.CheckForUpdateAsync("gatesenman", "diskpro", ver);
            UpdateStatus.Text = info.Message + (string.IsNullOrEmpty(info.Latest) ? "" : $"\n最新：{info.Latest}");
            if (info.Available && !string.IsNullOrEmpty(info.DownloadUrl))
            {
                var r = MessageBox.Show(info.Message + "\n\n是否打开下载？\n" + GitHubReleaseUpdate.Copyright,
                    "DiskPro 更新", MessageBoxButton.YesNo, MessageBoxImage.Information);
                if (r == MessageBoxResult.Yes)
                    Process.Start(new ProcessStartInfo(info.DownloadUrl!) { UseShellExecute = true });
            }
            else if (!string.IsNullOrEmpty(info.ReleaseUrl) && info.Available)
            {
                Process.Start(new ProcessStartInfo(info.ReleaseUrl!) { UseShellExecute = true });
            }
        }
        catch (Exception ex)
        {
            UpdateStatus.Text = "检查更新失败：" + ex.Message;
        }
    }

    private void OnOpenRelease(object sender, RoutedEventArgs e)
    {
        Process.Start(new ProcessStartInfo("https://github.com/gatesenman/diskpro/releases/latest") { UseShellExecute = true });
    }
}
