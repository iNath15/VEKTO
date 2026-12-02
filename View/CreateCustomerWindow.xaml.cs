using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using VEKTO.ViewModel;

namespace VEKTO
{
    /// <summary>
    /// Interaction logic for CreateCustomer.xaml
    /// </summary>
    public partial class CreateCustomer : Window
    {
        private CreateCustomerViewModel vm;

        public CreateCustomer(CreateCustomerViewModel vm)
        {
            InitializeComponent();
            this.vm = vm;
            DataContext = vm;
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e) {
            string error = vm.Create();
            if (error != null) {
                MessageBox.Show(error);
                return;
            }
            DialogResult = true;
        }
    }
}
