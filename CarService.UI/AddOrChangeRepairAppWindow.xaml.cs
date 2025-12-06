using CarService.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;

namespace CarService.UI
{
    /// <summary>
    /// Логика взаимодействия для AddRepairAppWindow.xaml
    /// </summary>
    public partial class AddRepairAppWindow : Window
    {
        private RepairApplication _result;

        public static RepairApplication Edit(RepairApplication repairApplication)
        {
            var window = new AddRepairAppWindow(repairApplication);
            window.ShowDialog();
            return window._result;
        }

        public AddRepairAppWindow(RepairApplication repairApplication)
        {
            InitializeComponent();
            this.DataContext = repairApplication;
            InitializeForm();
        }
        public AddRepairAppWindow()
        {
            InitializeComponent();
            this.DataContext = new RepairApplication();
            InitializeForm();
        }

        private void InitializeForm()
        {
            MehanicComboBox.ItemsSource = AutoMechanic.ListAutoMechanics;
            StatusRepairApplicationComboBox.ItemsSource = Enum.GetValues<RepairApplicationStatus>();
        }

        private void SaveRepairApplicationButton_Click(object sender, RoutedEventArgs e)
        {
            string clientFirstName = ClientFirstNameTextBox.Text;
            string clientLastName = ClientLastNameTextBox.Text;
            string clientPatronymic = ClientPatronymicTextBox.Text;
            string descriptionOfTheProblem = DescriptionOfTheProblemTextBox.Text;
            string carModel = CarModelTextBox.Text;
            RepairApplicationStatus repairApplicationStatus = (RepairApplicationStatus)StatusRepairApplicationComboBox.SelectedValue;
            Guid repairApplicationID = Guid.Parse(RepairApplicationIDTextBox.Text);
            AutoMechanic autoMechanic = (AutoMechanic)MehanicComboBox.SelectedValue;
            DateTime dateTime = _result?.DateCreated ?? DateTime.Now;

            RepairApplication repairApplication = new RepairApplication(repairApplicationID, clientFirstName, clientLastName, clientPatronymic, descriptionOfTheProblem, 
                carModel, repairApplicationStatus, autoMechanic, dateTime);
            _result = repairApplication;
            this.Close();
        }

        private void CanselAddOrChangeRepairApplicationButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
