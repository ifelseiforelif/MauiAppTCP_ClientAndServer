namespace TCP_Client_Desktop
{
    public partial class MainPage : ContentPage
    {
        private Task task;
  
        public MainPage()
        {
            InitializeComponent();
            MyTcpClient.OnLog += (message) =>
            {
                MainThread.BeginInvokeOnMainThread(() => {
                    ContentEditor.Text += $"{message}\n";
                    MessageEntry.IsVisible = true ; 
                    SendBtn.IsVisible = true ;
                });
                
            };
        }

       

        private void OnConnectClicked(object sender, EventArgs e)
        {
            task = Task.Run(() =>
            {
                string? url = UrlEntry.Text;
                if (Int32.TryParse(PortEntry.Text, out int port) == true && url.Count() > 0)
                {
                    _=MyTcpClient.RunConnectToServerAsync(url, port);
                    
                }

            });
            ((Button)sender).IsEnabled = false;
        }

        private void OnSendMessageClecked(object sender, EventArgs e)
        {
            if(task.IsCompletedSuccessfully)
            {
                _ = MyTcpClient.HandleClientAsync(MessageEntry.Text);
                MessageEntry.Text = string.Empty;
            }
           
        }
    }
}
