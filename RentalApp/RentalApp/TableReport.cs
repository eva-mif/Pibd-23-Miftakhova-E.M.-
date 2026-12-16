using Microsoft.Extensions.Logging;
using RentalApp.Repositories;

namespace RentalApp
{
    internal class TableReport
    {
        private readonly IRentalRepository _rentalRepository;
        private readonly IMediaProductRepository _mediaProductRepository;
        private readonly ILogger<TableReport> _logger;

        public TableReport(IRentalRepository rentalRepository,
                           IMediaProductRepository mediaProductRepository,
                           ILogger<TableReport> logger)
        {
            _rentalRepository = rentalRepository ?? throw new ArgumentNullException(nameof(rentalRepository));
            _mediaProductRepository = mediaProductRepository ?? throw new ArgumentNullException(nameof(mediaProductRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public bool CreateTable(string filePath, int mediaProductId, DateTime startDate, DateTime endDate)
        {
            _logger.LogInformation("Запрос на создание Excel-отчета. Диск ID: {id}, Период: с {start} по {end}",
                mediaProductId, startDate, endDate);
            try
            {
                var product = _mediaProductRepository.ReadMediaProductById(mediaProductId);
                string title = product?.Title ?? "Диск";

                new ExcelBuilder(filePath)
                    .AddHeader($"Движение диска: {title}", 0, 4)
                    .AddParagraph($"за период с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}", 0)
                    .AddTable(new[] { 12, 25, 25, 12 }, GetData(mediaProductId, startDate, endDate))
                    .Build();

                _logger.LogInformation("Excel-отчет успешно сформирован: {path}", filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании Excel-отчета");
                return false;
            }
        }

        private List<string[]> GetData(int mediaProductId, DateTime startDate, DateTime endDate)
        {
            var header = new[] { "Дата", "Клиент", "Сотрудник", "Количество" };
            var list = new List<string[]> { header };

            // ВАЖНО: Используем .Date, чтобы сравнивать только дни, без учета времени
            var rentals = _rentalRepository.ReadRentals()
                .Where(r => r.RentalDate.Date >= startDate.Date && r.RentalDate.Date <= endDate.Date)
                .ToList();

            var allItems = new List<(DateTime Date, string Client, string Employee, int Quantity)>();

            foreach (var rental in rentals)
            {
                var fullRental = _rentalRepository.ReadRentalById(rental.Id);
                if (fullRental == null) continue;

                var item = fullRental.RentalItems.FirstOrDefault(i => i.MediaProductId == mediaProductId);
                if (item != null)
                {
                    allItems.Add((rental.RentalDate, rental.ClientFullName ?? "", rental.EmployeeFullName ?? "", item.Quantity));
                }
            }

            // Группировка по дате (GroupBy)
            var grouped = allItems
                .GroupBy(x => x.Date.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Client = g.First().Client,
                    Employee = g.First().Employee,
                    TotalQuantity = g.Sum(x => x.Quantity)
                })
                .OrderBy(x => x.Date)
                .ToList();

            int total = 0;
            foreach (var group in grouped)
            {
                list.Add(new string[]
                {
                    group.Date.ToString("dd.MM.yyyy"),
                    group.Client,
                    group.Employee,
                    group.TotalQuantity.ToString()
                });
                total += group.TotalQuantity;
            }

            list.Add(new[] { "Всего", "", "", total.ToString() });
            return list;
        }
    }
}