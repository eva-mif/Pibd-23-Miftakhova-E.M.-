using RentalApp.Repositories;
using RentalApp.Repositories.Implementations;
using Serilog;
using Unity;
using Unity.Lifetime;
using Unity.Microsoft.Logging;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

namespace RentalApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var container = CreateContainer();

            // Инициализируем базу данных (создаем таблицы, если их нет)
            var connectionString = container.Resolve<IConnectionString>().ConnectionString;
            DbInitializer.Initialize(connectionString);

            // ЗАПУСК ГЛАВНОЙ ФОРМЫ. 
            // ВНИМАНИЕ: Если твоя главная форма называется не FormMain, а, например, FormZoo или Form1, 
            // напиши её название здесь!
            Application.Run(container.Resolve<FormMain>());
        }

        private static UnityContainer CreateContainer()
        {
            var container = new UnityContainer();
            container.AddExtension(new LoggingExtension(CreateLoggerFactory()));

            container.RegisterType<IConnectionString, SqliteConnectionString>(new SingletonLifetimeManager());
            // Регистрируем все твои репозитории
            container.RegisterType<IClientRepository, ClientRepository>(new TransientLifetimeManager());
            container.RegisterType<IEmployeeRepository, EmployeeRepository>(new TransientLifetimeManager());
            container.RegisterType<IGenreRepository, GenreRepository>(new TransientLifetimeManager());
            container.RegisterType<IMediaProductRepository, MediaProductRepository>(new TransientLifetimeManager());
            container.RegisterType<IRentalRepository, RentalRepository>(new TransientLifetimeManager());
            container.RegisterType<IRentalItemRepository, RentalItemRepository>(new TransientLifetimeManager());
            container.RegisterType<DocReport>(new TransientLifetimeManager());
            container.RegisterType<TableReport>(new TransientLifetimeManager());
            container.RegisterType<FormMediaProductReport>(new TransientLifetimeManager());
            container.RegisterType<ChartReport>(new TransientLifetimeManager());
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