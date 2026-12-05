using System;
using System.Collections.Generic;

namespace RentalApp.Entities
{
    public class Rental
    {
        public int Id { get;  set; }
        public int ClientId { get;  set; }
        public int EmployeeId { get;  set; }
        public DateTime RentalDate { get;  set; }

        public string? ClientFullName { get; set; }
        public string? EmployeeFullName { get; set; }
        // Связь многие-ко-многим
        public List<RentalItem> RentalItems { get;  set; } = new();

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