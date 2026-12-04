using System;
using System.Collections.Generic;

namespace RentalApp.Entities
{
    public class Rental
    {
        public int Id { get; private set; }
        public int ClientId { get; private set; }
        public int EmployeeId { get; private set; }
        public DateTime RentalDate { get; private set; }

        public string? ClientFullName { get; set; }
        public string? EmployeeFullName { get; set; }
        // Связь многие-ко-многим
        public List<RentalItem> RentalItems { get; private set; } = new();

        public static Rental CreateEntity(int id, int clientId, int employeeId, DateTime date)
        {
            return new Rental { Id = id, ClientId = clientId, EmployeeId = employeeId, RentalDate = date };
        }

        // Метод для заполнения списка при загрузке из БД (пригодится в ЛР2)
        public void SetRentalItems(List<RentalItem> items)
        {
            RentalItems = items;
        }
    }
}