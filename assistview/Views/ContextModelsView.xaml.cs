using syncfusion.assistviewdemo.wpf.ViewModel;
using syncfusion.demoscommon.wpf;
using Syncfusion.UI.Xaml.Chat;
using System;
using System.Diagnostics;
using System.Windows;

namespace syncfusion.assistviewdemo.wpf.Views
{
    /// <summary>
    /// Code-behind for the Context, Telemetry and Model Selector sample. It forwards control events to the
    /// <see cref="ContextModelsViewModel"/>.
    /// </summary>
    public partial class ContextModelsView : DemoControl
    {
        public ContextModelsView()
        {
            InitializeComponent();
        }

        private ContextModelsViewModel ViewModel => (ContextModelsViewModel)this.DataContext;

        private async void Chat_PromptRequest(object sender, PromptRequestEventArgs e)
        {
            e.Handled = true;
            var message = e.InputMessage as ITextMessage;
            if (message == null || string.IsNullOrWhiteSpace(message.Text))
            {
                return;
            }

            ViewModel.Chats.Add(new TextMessage { Text = message.Text, DateTime = DateTime.Now, Author = chat.CurrentUser });
            try
            {
                await ViewModel.SendAsync(message.Text);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }
        
    }
}
