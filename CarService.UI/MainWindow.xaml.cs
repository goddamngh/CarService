using CarService.Data.InMemory;
using CarService.Data.Interfaces;
using CarService.Domain;
using CarService.Services;
using Microsoft.Extensions.Options;
using System;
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
using CarService.Data.SqlServer;
using RepairApplicationsRepository = CarService.Data.SqlServer.RepairApplicationsRepository;

namespace CarService.UI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private IRepairApplicationsRepository repairApplications;
        RepairApplicationFilter Filter = new RepairApplicationFilter();
        //public MainWindow()
        //{
        //    InitializeComponent();
        //    //SeedDate(200);
        //    UpdateMainList();
        //}
        public MainWindow(IRepairApplicationsRepository repairApps)
        {
            InitializeComponent();
            repairApplications = repairApps;
            UpdateMainList();
        }
        private void AddRepairApplicationButton_Click(object sender, RoutedEventArgs e)
        {
            var result = AddRepairAppWindow.Edit(new RepairApplication());
            if (result is not null)
            {
                repairApplications.Add(result);
                UpdateMainList();
            }
        }

        private void ChangeRepairApplicationButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = (RepairApplication)MainList.SelectedItem;
            if (selectedItem != null)
            {
                var result = AddRepairAppWindow.Edit(selectedItem);
                if (result is not null)
                {
                    repairApplications.Update(result);
                    UpdateMainList();
                }
            }
        }

        private void DeleteRepairApplicationButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = (RepairApplication)MainList.SelectedItem;
            if (selectedItem != null)
            {
                repairApplications.Delete(selectedItem);
                UpdateMainList();
            }
        }
        void UpdateMainList()
        {
            MainList.ItemsSource = null;
            var items = repairApplications.GetAll(Filter);
            MainList.ItemsSource = items;
        }

        private void OpenStatisticsWindowButton_Click(object sender, RoutedEventArgs e)
        {
            var statisticsService = new StatisticsService(repairApplications);
            var window = new StatisticsWindow(statisticsService);
            window.ShowDialog();
        }

        //private void SeedDate(int countRepairApplication)
        //{
        //    for (int i = 0; i < countRepairApplication; i++)
        //    {
        //        repairApplications.Add(new RepairApplication("RandomRepairApplication"));
        //    }
        //}
    }
}