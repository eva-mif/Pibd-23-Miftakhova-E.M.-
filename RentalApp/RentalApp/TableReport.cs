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
            try
            {
                var product = _mediaProductRepository.ReadMediaProductById(mediaProductId);
                string title = product?.Title ?? "Диск";

                new ExcelBuilder(filePath)
                    .AddHeader($"Движение диска: {title}", 0, 4)
                    .AddParagraph($"за период с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}", 0)
                    .AddTable(new[] { 12, 25, 25, 12 }, GetData(mediaProductId, startDate, endDate))
                    .Build();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании Excel-отчёта");
                return false;
            }
        }

        private List<string[]> GetData(int mediaProductId, DateTime startDate, DateTime endDate)
        {
            var header = new[] { "Дата", "Клиент", "Сотрудник", "Количество" };
            var list = new List<string[]> { header };

            var rentals = _rentalRepository.ReadRentals()
                .Where(r => r.RentalDate >= startDate && r.RentalDate <= endDate)
                .ToList();

            int total = 0;
            foreach (var rental in rentals)
            {
                var fullRental = _rentalRepository.ReadRentalById(rental.Id);
                if (fullRental == null) continue;

                var item = fullRental.RentalItems.FirstOrDefault(i => i.MediaProductId == mediaProductId);
                if (item == null) continue;

                list.Add(new string[]
                {
                    rental.RentalDate.ToString("dd.MM.yyyy"),
                    rental.ClientFullName ?? "",
                    rental.EmployeeFullName ?? "",
                    item.Quantity.ToString()
                });
                total += item.Quantity;
            }

            list.Add(new[] { "Всего", "", "", total.ToString() });
            return list;
        }
    }
}