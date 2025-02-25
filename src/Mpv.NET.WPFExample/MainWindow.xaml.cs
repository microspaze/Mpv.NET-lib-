using System.Windows;
using Mpv.NET.Player;

namespace Mpv.NET.WPFExample
{
	public partial class MainWindow : Window
	{
		private MpvPlayer player;

		public MainWindow()
		{
			InitializeComponent();
        }

		private void WindowOnClosing(object sender, System.ComponentModel.CancelEventArgs e)
		{
			player?.Dispose();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
			player?.Dispose();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            LoadPlayer();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            LoadPlayer(2);
        }

        private void LoadPlayer(int libVersion = 1)
		{
            player = new MpvPlayer(PlayerHost.Handle, $"C:\\Works\\ZZGithub\\Mpv.NET-lib-\\src\\Mpv.NET.WPFExample\\lib\\mpv-{libVersion}.dll")
            {
                Loop = true,
                Volume = 50
            };
            player.Load("C:\\Users\\ZMARK\\Desktop\\outfile.mp4");
            player.Resume();
        }
    }
}