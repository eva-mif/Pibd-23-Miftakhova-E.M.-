using RentalApp.Repositories;
using RentalApp.Repositories.Implementations;
using Serilog;
using Unity;
using Unity.Lifetime;
using Unity.Microsoft.Logging;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Windows.Forms;

namespace RentalApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var container = CreateContainer();

            // ВАЖНО: Мы удалили DbInitializer. 
            // Теперь EF Core сам создаст базу данных, когда мы применим миграцию.

            Application.Run(container.Resolve<FormMain>());
        }
        //форма запрашивается через контейнер
        private static UnityContainer CreateContainer()
        {
            var container = new UnityContainer();
            container.AddExtension(new LoggingExtension(CreateLoggerFactory()));

            // Регистрируем наш DataContext для Entity Framework Core
            container.RegisterType<DataContext>(new TransientLifetimeManager());

            // Регистрируем репозитории
            container.RegisterType<IClientRepository, ClientRepository>(new TransientLifetimeManager());
            container.RegisterType<IEmployeeRepository, EmployeeRepository>(new TransientLifetimeManager());
            container.RegisterType<IGenreRepository, GenreRepository>(new TransientLifetimeManager());
            container.RegisterType<IMediaProductRepository, MediaProductRepository>(new TransientLifetimeManager());
            container.RegisterType<IRentalRepository, RentalRepository>(new TransientLifetimeManager());
            container.RegisterType<IRentalItemRepository, RentalItemRepository>(new TransientLifetimeManager());

            // Регистрируем отчеты и формы отчетов (для 3-й лабы)
            container.RegisterType<DocReport>(new TransientLifetimeManager());
            container.RegisterType<TableReport>(new TransientLifetimeManager());
            container.RegisterType<ChartReport>(new TransientLifetimeManager());
            container.RegisterType<FormDirectoryReport>(new TransientLifetimeManager());
            container.RegisterType<FormMediaProductReport>(new TransientLifetimeManager());
            container.RegisterType<FormMediaProductChartReport>(new TransientLifetimeManager());

            return container;
        }

        private static LoggerFactory CreateLoggerFactory()
        {
            var loggerFactory = new LoggerFactory();
            loggerFactory.AddSerilog(new LoggerConfiguration()
                .ReadFrom.Configuration(new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json")
                    .Build())
                .CreateLogger());
            return loggerFactory;
        }
    }
}