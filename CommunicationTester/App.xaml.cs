using System.IO;
using System.Windows;
using Hwans.Wpf.Diagnostics;
using Hwans.Wpf.Theming;

namespace CommunicationTester
{
    /// <summary>
    /// App.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            if (ScreenshotMode.TryRun(this, e.Args, _ => new MainWindow()))
                return;

            Appearance.Load(Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CommunicationTester", "appearance.json"));
            MainWindow = new MainWindow();
            MainWindow.Show();
        }
    }
}
