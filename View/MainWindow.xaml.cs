using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using VEKTO.Model;

namespace VEKTO {
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window 
    {
        public MainWindow() 
        {
            InitializeComponent();
        }

        private void btnCreateBicycleCase_Click(object sender, RoutedEventArgs e)
        {
            Create_BicycleCase winCreate = new Create_BicycleCase();

            if (winCreate.ShowDialog() == true)
            {
                // Add BicycleCase to list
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
            CreateCustomer winCreate = new CreateCustomer();

            if (winCreate.ShowDialog() == true) {
                // Add customer to list
            }
        }
    }
}