using CarService.Data.Interfaces;
using CarService.Domain;
using CarService.Services;
using CarService.UI.Converters;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace CarService.UI
{
    /// <summary>
    /// Логика взаимодействия для StatisticsWindow.xaml
    /// </summary>
    public partial class StatisticsWindow : Window, INotifyPropertyChanged
    {
        private readonly StatisticsService _statisticsService;

        private AutoMechanic? _selectedMechanic;
        private DateTime? _startDate;
        private DateTime? _endDate;

        private PlotModel? _statusPlotModel;
        private PlotModel? _automechanicPlotModel;
        private PlotModel? _monthPlotModel;

        public List<AutoMechanic> FilterableMechanicsList { get; set; }

        public AutoMechanic? SelectedMechanic
        {
            get => _selectedMechanic;
            set
            {
                _selectedMechanic = value;
                OnPropertyChanged();
            }
        }

        public DateTime? StartDate
        {
            get => _startDate;
            set
            {
                _startDate = value;
                OnPropertyChanged();
            }
        }

        public DateTime? EndDate
        {
            get => _endDate;
            set
            {
                _endDate = value;
                OnPropertyChanged();
            }
        }

        public PlotModel? StatusPlotModel
        {
            get => _statusPlotModel;
            set
            {
                _statusPlotModel = value;
                OnPropertyChanged();
            }
        }

        public PlotModel? AutomechanicPlotModel
        {
            get => _automechanicPlotModel;
            set
            {
                _automechanicPlotModel = value;
                OnPropertyChanged();
            }
        }

        public PlotModel? MonthPlotModel
        {
            get => _monthPlotModel;
            set
            {
                _monthPlotModel = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public StatisticsWindow(StatisticsService statisticsService)
        {
            InitializeComponent();
            _statisticsService = statisticsService;

            // Инициализация списка механиков
            FilterableMechanicsList = new List<AutoMechanic>
            {
                new AutoMechanic("AllMechanics")
            };
            FilterableMechanicsList.AddRange(AutoMechanic.ListAutoMechanics);

            _selectedMechanic = FilterableMechanicsList.FirstOrDefault();

            DataContext = this;
            LoadStatistics();
        }


        private void LoadStatistics()
        {
            var filter = new RepairApplicationFilter
            {
                StartDate = StartDate.HasValue ? StartDate.Value : null,
                EndDate = EndDate.HasValue ? EndDate.Value : null,

                AutoMechanic = (SelectedMechanic != null && SelectedMechanic.ID != Guid.Empty)
                                ? SelectedMechanic.ID
                                : null
            };

            LoadStatusChart(filter);
            LoadAutomechanicChart(filter);
            LoadMonthChart(filter);
        }

        private void ApplyFilterButton_Click(object sender, RoutedEventArgs e)
        {
            LoadStatistics();
        }

        private void ResetFilterButton_Click(object sender, RoutedEventArgs e)
        {
            SelectedMechanic = FilterableMechanicsList.FirstOrDefault();
            StartDate = null;
            EndDate = null;
            LoadStatistics();
        }

        private void ReturnMainWindowButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }


        private void LoadStatusChart(RepairApplicationFilter filter)
        {
            var data = _statisticsService.GetByRepairApplicationStatus(filter);

            var model = new PlotModel { Title = "" };

            var pieSeries = new PieSeries
            {
                StrokeThickness = 2.0,
                InsideLabelPosition = 0.5,
                AngleSpan = 360,
                StartAngle = 0
            };

            foreach (var item in data)
            {
                var label = RepairApplicationStatusExtensions.ToPrettyString(item.Status);
                pieSeries.Slices.Add(new PieSlice(label, item.Count) { IsExploded = false });
            }

            model.Series.Add(pieSeries);

            StatusPlotModel = model;
        }

        private void LoadAutomechanicChart(RepairApplicationFilter filter)
        {
            var data = _statisticsService.GetRepairApplicationByAutoMechanic(filter);

            var model = new PlotModel { Title = "" };

            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Left,
                Title = "Автомеханики"
            };

            // Заполняем метки
            foreach (var item in data)
            {
                categoryAxis.Labels.Add(item.Name);
            }
            model.Axes.Add(categoryAxis);

            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Количество заявок",
                MinimumPadding = 0.1,
                MaximumPadding = 0.1
            });

            var barSeries = new BarSeries
            {
                Title = "Количество заявок",
                FillColor = OxyColor.FromRgb(79, 129, 189)
            };

            foreach (var item in data)
            {
                barSeries.Items.Add(new BarItem { Value = item.Count });
            }
            model.Series.Add(barSeries);

            AutomechanicPlotModel = model;
        }

        private void LoadMonthChart(RepairApplicationFilter filter)
        {
            var data = _statisticsService.GetByMonth(filter);

            var model = new PlotModel { Title = "" };

            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                Angle = -15,
                Title = "Месяцы"
            };

            foreach (var item in data)
            {
                categoryAxis.Labels.Add(item.GetMonthName());
            }
            model.Axes.Add(categoryAxis);

            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Количество записей",
                MinimumPadding = 0.1,
                MaximumPadding = 0.1
            });

            var lineSeries = new LineSeries
            {
                Title = "Количество записей",
                Color = OxyColor.FromRgb(79, 129, 189),
                MarkerType = MarkerType.Circle,
                MarkerSize = 4,
                MarkerFill = OxyColor.FromRgb(79, 129, 189)
            };

            for (int i = 0; i < data.Count; i++)
            {
                lineSeries.Points.Add(new DataPoint(i, data[i].Count));
            }

            model.Series.Add(lineSeries);

            MonthPlotModel = model;
        }
    }
}