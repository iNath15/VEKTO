using System.Windows;
using VEKTO.ViewModel;
using Wpf.Ui.Controls;

namespace VEKTO
{
    /// <summary>
    /// Interaction logic for CreateCustomer.xaml
    /// </summary>
    public partial class CreateCustomer : FluentWindow
    {
        private CreateCustomerViewModel vm;

        public CreateCustomer(CreateCustomerViewModel vm)
        {
            InitializeComponent();
            this.vm = vm;
            DataContext = vm;
        }

        private async void btnCreate_Click(object sender, RoutedEventArgs e) 
        {
            string error = vm.Create();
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
