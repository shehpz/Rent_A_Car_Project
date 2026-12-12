using System.Collections.Generic;

namespace Rent_A_Car_Project.Models
{
    public class DashboardViewModel
    {
        public int TotalCars { get; set; }
        public int AvailableCars { get; set; }
        public int RentedCars { get; set; }
        public int TotalCustomers { get; set; }
        public int ActiveRentals { get; set; }
        public int OverdueRentals { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<Rental.Rental> RecentRentals { get; set; }
        public List<Rental.Rental> ActiveRentalList { get; set; }
    }
}