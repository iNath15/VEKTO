using System.Windows;
using VEKTO.ViewModel;
using Wpf.Ui.Controls;

namespace VEKTO
{
    public partial class Create_BicycleCase : FluentWindow
    {
        private CreateBicycleCaseViewModel vm;

        public Create_BicycleCase(CreateBicycleCaseViewModel vm)
        {
            InitializeComponent();
            this.vm = vm;
            DataContext = vm;
        }

        private async void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            string? error = vm.Create();
            if (error != null)
            {
                var messageBox = new Wpf.Ui.Controls.MessageBox
                {
                    Title = "Fejl ved oprettelse",
                    Content = error,
                    CloseButtonText = "OK",
                    Owner = this
                };
                await messageBox.ShowDialogAsync();

                return;
            }
            DialogResult = true;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
