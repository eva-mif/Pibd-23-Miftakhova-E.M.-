using Microsoft.Extensions.Logging;
using RentalApp.Repositories;

namespace RentalApp
{
    internal class DocReport
    {
        private readonly IClientRepository _clientRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IMediaProductRepository _mediaProductRepository;
        private readonly ILogger<DocReport> _logger;

        public DocReport(IClientRepository clientRepository,
                         IEmployeeRepository employeeRepository,
                         IMediaProductRepository mediaProductRepository,
                         ILogger<DocReport> logger)
        {
            _clientRepository = clientRepository ?? throw new ArgumentNullException(nameof(clientRepository));
            _employeeRepository = employeeRepository ?? throw new ArgumentNullException(nameof(employeeRepository));
            _mediaProductRepository = mediaProductRepository ?? throw new ArgumentNullException(nameof(mediaProductRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public bool CreateDoc(string filePath, bool includeClients, bool includeEmployees, bool includeMediaProducts)
        {
            _logger.LogInformation("Запрос на создание Word-отчета. Клиенты: {c}, Сотрудники: {e}, Диски: {m}",
                includeClients, includeEmployees, includeMediaProducts);
            try
            {
                var builder = new WordBuilder(filePath)
                    .AddHeader("Документ со справочниками (Система проката)");

                if (includeClients)
                {
                    builder.AddParagraph("Клиенты")
                        .AddTable(new[] { 2400, 2400, 2400 }, GetClients());
                }

                if (includeEmployees)
                {
                    builder.AddParagraph("Сотрудники")
                        .AddTable(new[] { 2400, 2400, 2400 }, GetEmployees());
                }

                if (includeMediaProducts)
                {
                    builder.AddParagraph("Медиапродукты (Диски)")
                        .AddTable(new[] { 3000, 2000, 1500, 1500 }, GetMediaProducts());
                }

                builder.Build();
                _logger.LogInformation("Word-отчет успешно сформирован и сохранен: {path}", filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании документа Word");
                return false;
            }
        }

        private List<string[]> GetClients()
        {
            return new List<string[]>
            {
                new[] { "Имя", "Фамилия", "Телефон" }
            }.Concat(_clientRepository.ReadClients()
                .Select(x => new[] { x.FirstName, x.LastName, x.Phone }))
                .ToList();
        }

        private List<string[]> GetEmployees()
        {
            return new List<string[]>
            {
                new[] { "Имя", "Фамилия", "Должность" }
            }.Concat(_employeeRepository.ReadEmployees()
                .Select(x => new[] { x.FirstName, x.LastName, x.Post.ToString() }))
                .ToList();
        }

        private List<string[]> GetMediaProducts()
        {
            return new List<string[]>
            {
                new[] { "Название", "Жанр", "Формат", "Цена" }
            }.Concat(_mediaProductRepository.ReadMediaProducts()
                .Select(x => new[] { x.Title, x.GenreName ?? "", x.Format.ToString(), x.Price.ToString("F2") }))
                .ToList();
        }
    }
}