using Microsoft.Maui.Graphics;
namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {
      
        public MainPage()
        {
            InitializeComponent();
            MyTcpServer.OnLog += (message) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                { 
                    LogEditor.Text += message + "\n";

                });
            };
            //вивести порт

        }

        private void OnStartClicked(object? sender, EventArgs e)
        {
       
            Task.Run(() => MyTcpServer.RunAsync());
            StartBtn.IsEnabled = false;

        }

       
    }
}
