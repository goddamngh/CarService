using CarService.Data.InMemory;
using CarService.Data.Interfaces;
using CarService.Data.SqlServer;
using CarService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Windows;
using RepairApplicationsRepository = CarService.Data.SqlServer.RepairApplicationsRepository;

namespace CarService.UI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IRepairApplicationsRepository _repairApplicationRepository = null!;
        private CarServiceDbContext _dbContext = null!;
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // 1. Чтение конфигурации из файла
            var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.database.json")
            .Build();
            // 2. Создание DbContext через фабрику
            var factory = new CarServiceDbContextFactory();
            _dbContext = factory.CreateDbContext(configuration);
            // 3. ВАЖНО: Применение миграций автоматически при запуске
            _dbContext.Database.Migrate();
            // 4. Создание репозиториев на основе DbContext
            _repairApplicationRepository = new RepairApplicationsRepository(_dbContext);
            // 5. Заполнение тестовыми данными (только если БД пустая)
            SeedInitData();
            // 6. Запуск главного окна
            var mainWindow = new MainWindow(_repairApplicationRepository);
            mainWindow.Show();
        }
        private void SeedInitData()
        {
            RepairApplicationFilter filter = new();

            //var existingData = _repairApplicationRepository.GetAll(filter);
            //// Удаляем существующие записи, если они есть
            //if (existingData.Any())
            //{
            //    MessageBox.Show($"Удаляем {existingData.Count} старых записей...", "Очистка");

            //    foreach (var record in existingData)
            //    {
            //        _repairApplicationRepository.Delete(record);
            //    }

            //    MessageBox.Show("Старые записи удалены", "Готово");
            //}

            // Проверяем, есть ли уже данные в БД
            if (_repairApplicationRepository.GetAll(filter).Any())
            {
                // Данные уже есть, пропускаем заполнение
                return;
            }

            for (int i = 0; i < 200; i++)
            {
                _repairApplicationRepository.Add(new RepairApplication("RandomRepairApplication"));
            }

            MessageBox.Show($"Добавлено {200} тестовых заявок");
        }
        protected override void OnExit(ExitEventArgs e)
        {
            // ВАЖНО: Освобождаем ресурсы DbContext при закрытии приложения
            _dbContext?.Dispose();
            base.OnExit(e);
        }

    }
}
