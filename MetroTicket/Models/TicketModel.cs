using System;
using System.Collections.Generic;
using System.Linq;

namespace MetroTicket.Models
{
    public class Station
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double BaseFare { get; set; } 
    }
    public class TicketOrder
    {
        public string OrderID { get; set; }
        public string DestinationName { get; set; }
        public int Quantity { get; set; }
        public double TotalAmount { get; set; }
        public string Status { get; set; } 
        public string QRCodeUrl { get; set; }
    }
    public class CreditCardViewModel
    {
        public string OrderID { get; set; }
        public double TotalAmount { get; set; }
        public string SelectBank { get; set; }
        public string AccountNumber { get; set; }
        public string FullName { get; set; }
        public string CitizenID { get; set; }
    }
    public static class MockDatabase
    {
        public static List<Station> Stations = new List<Station>
        {
            new Station { Id = 1, Name = "Ga Suối Tiên", BaseFare = 5000 },
            new Station { Id = 2, Name = "Ga Thảo Điền", BaseFare = 5000 },
            new Station { Id = 3, Name = "Ga Tân Cảng", BaseFare = 5000 },
            new Station { Id = 4, Name = "Ga Thủ Đức", BaseFare = 5000 },
            new Station { Id = 5, Name = "Ga Đại học Quốc Gia", BaseFare = 5000 }
        };

        public static List<TicketOrder> Orders = new List<TicketOrder>();
    }
}