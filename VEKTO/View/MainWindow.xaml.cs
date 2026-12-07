using System.Windows;
using VEKTO.ViewModel;
using Wpf.Ui.Controls;

namespace VEKTO 
{
    public partial class MainWindow : FluentWindow
    {
        private MainWindowViewModel vm;

        public MainWindow() 
        {
            InitializeComponent();
            vm = new MainWindowViewModel();
            DataContext = vm;
        }

        private void btnCreateBicycleCase_Click(object sender, RoutedEventArgs e)
        {
            CreateBicycleCaseViewModel createVM = vm.NewBicycleCaseVM();

            Create_BicycleCase winCreate = new Create_BicycleCase(createVM);
            winCreate.Owner = this;

            if (winCreate.ShowDialog() == true)
            {
                vm.BicycleCases.Add(createVM.CreatedCase);
            }
        }

        private void btnSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            if (btnSearch.Text == "Søg sag")
            {
                btnSearch.Text = "";
            }
        }

        private void btnSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(btnSearch.Text))
            {
                btnSearch.Text = "Søg sag";
            }
        }

        private void btnCreateKunde_Click(object sender, RoutedEventArgs e)
        {
            CreateCustomerViewModel createVM = vm.NewCustomerVM();

            CreateCustomer winCreate = new CreateCustomer(createVM);

            if (winCreate.ShowDialog() == true) 
            {
                var messageBox = new Wpf.Ui.Controls.MessageBox
                {
                    Title = "Bekræftelse",
                    Content = $"{createVM.Name} er nu oprettet",
                    CloseButtonText = "OK",
                    Owner = this
                };
                messageBox.ShowDialogAsync();

                return;
            }
        }
    }
}
