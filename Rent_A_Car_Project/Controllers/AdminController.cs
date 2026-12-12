using Rent_A_Car_Project.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace Rent_A_Car_Project.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private RentAcarDBContext db = new RentAcarDBContext();

        public ActionResult Dashboard()
        {
            var today = DateTime.Today;
            var active = db.Rentals.Include(r => r.Car).Include(r => r.Customer).Where(r => r.Status == "Active");

            var model = new DashboardViewModel
            {
                TotalCars = db.Cars.Count(),
                AvailableCars = db.Cars.Count(c => c.IsAvailable),
                RentedCars = db.Cars.Count(c => !c.IsAvailable),
                TotalCustomers = db.Customers.Count(),
                ActiveRentals = active.Count(),
                OverdueRentals = active.Count(r => r.ReturnDate < today),
                TotalRevenue = db.Rentals.Where(r => r.Status != "Cancelled").Select(r => (decimal?)r.TotalPrice).Sum() ?? 0,
                RecentRentals = db.Rentals.Include(r => r.Car).Include(r => r.Customer).OrderByDescending(r => r.ID).Take(5).ToList(),
                ActiveRentalList = active.OrderBy(r => r.ReturnDate).Take(5).ToList()
            };
            return View(model);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}