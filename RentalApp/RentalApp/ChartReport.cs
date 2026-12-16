using Microsoft.Extensions.Logging;
using RentalApp.Entities;
using RentalApp.Repositories;
using System.Collections.Generic;

namespace RentalApp
{
    internal class ChartReport
    {
        private readonly IRentalRepository _rentalRepository;
        private readonly IMediaProductRepository _mediaProductRepository;
        private readonly ILogger<ChartReport> _logger;

        public ChartReport(IRentalRepository rentalRepository,
                           IMediaProductRepository mediaProductRepository,
                           ILogger<ChartReport> logger)
        {
            _rentalRepository = rentalRepository ?? throw new ArgumentNullException(nameof(rentalRepository));
            _mediaProductRepository = mediaProductRepository ?? throw new ArgumentNullException(nameof(mediaProductRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public bool CreateChart(string filePath, DateTime date)
        {
            _logger.LogInformation("Запрос на создание PDF-отчета с диаграммой на дату: {date}", date);
            try
            {
                new PdfBuilder(filePath)
                    .AddHeader($"Распределение выданных дисков за {date:dd.MM.yyyy}")
                    .AddPieChart("Выданные диски", GetData(date))
                    .Build();

                _logger.LogInformation("PDF-отчет успешно сформирован: {path}", filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании PDF-отчета");
                return false;
            }
        }

        private List<(string Caption, double Value)> GetData(DateTime date)
        {
            // Сравниваем только дату (.Date), игнорируя время
            var rentals = _rentalRepository.ReadRentals()
                .Where(r => r.RentalDate.Date == date.Date)
                .ToList();

            var items = new List<RentalItem>();
            foreach (var rental in rentals)
            {
                var full = _rentalRepository.ReadRentalById(rental.Id);
                if (full != null) items.AddRange(full.RentalItems);
            }

            if (items.Count == 0)
            {
                return new List<(string, double)> { ("Нет данных", 1) };
            }

            // GroupBy для подсчета количества каждого диска
            return items
                .GroupBy(x => x.MediaProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    Total = g.Sum(x => x.Quantity)
                })
                .Select(x =>
                {
                    var product = _mediaProductRepository.ReadMediaProductById(x.ProductId);
                    string caption = product?.Title ?? $"Диск #{x.ProductId}";
                    return (Caption: caption, Value: (double)x.Total);
                })
                .ToList();
        }
    }
}