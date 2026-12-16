using Rent_A_Car_Project.Models;
using Rent_A_Car_Project.Models.Rental;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace Rent_A_Car_Project.Controllers
{
    [Authorize(Roles = "Customer")]
    public class PanelController : Controller
    {
        private RentAcarDBContext db = new RentAcarDBContext();

        public ActionResult Index(string search, string fuel)
        {
            var cars = db.Cars.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                cars = cars.Where(c => c.Brand.Contains(search) || c.Model.Contains(search));
            }
            if (!string.IsNullOrEmpty(fuel))
            {
                cars = cars.Where(c => c.FuelType == fuel);
            }

            ViewBag.Search = search;
            ViewBag.Fuel = fuel;
            return View(cars.OrderByDescending(c => c.IsAvailable).ThenBy(c => c.DailyRentalPrice).ToList());
        }

        public ActionResult Rent(int? id)
        {
            var car = id == null ? null : db.Cars.Find(id);
            if (car == null || !car.IsAvailable) return RedirectToAction("Index");

            ViewBag.Car = car;
            return View(new Rental
            {
                CarID = car.ID,
                PickupDate = DateTime.Today,
                ReturnDate = DateTime.Today.AddDays(1)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Rent(Rental rental)
        {
            var car = db.Cars.Find(rental.CarID);
            if (car == null || !car.IsAvailable)
            {
                TempData["Error"] = "Seçilen araç şu an müsait değil.";
                return RedirectToAction("Index");
            }

            if (rental.ReturnDate <= rental.PickupDate)
            {
                ModelState.AddModelError("ReturnDate", "Teslim tarihi alış tarihinden sonra olmalıdır.");
            }
            if (rental.PickupDate < DateTime.Today)
            {
                ModelState.AddModelError("PickupDate", "Alış tarihi geçmiş bir tarih olamaz.");
            }
            if (!ModelState.IsValid)
            {
                ViewBag.Car = car;
                return View(rental);
            }

            string email = User.Identity.Name;
            var customer = db.Customers.First(c => c.Email == email);

            rental.CustomerID = customer.Id;
            rental.Status = "Active";
            rental.TotalPrice = (rental.ReturnDate.Date - rental.PickupDate.Date).Days * car.DailyRentalPrice;
            car.IsAvailable = false;
            db.Rentals.Add(rental);
            db.SaveChanges();

            TempData["Success"] = "Kiralama işleminiz oluşturuldu.";
            return RedirectToAction("MyRentals");
        }

        public ActionResult MyRentals()
        {
            string email = User.Identity.Name;
            var rentals = db.Rentals.Include(r => r.Car)
                .Where(r => r.Customer.Email == email)
                .OrderByDescending(r => r.PickupDate)
                .ToList();
            return View(rentals);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cancel(int id)
        {
            string email = User.Identity.Name;
            var rental = db.Rentals.Include(r => r.Car).FirstOrDefault(r => r.ID == id && r.Customer.Email == email);

            if (rental != null && rental.Status == "Active")
            {
                rental.Status = "Cancelled";
                rental.Car.IsAvailable = true;
                db.SaveChanges();
                TempData["Success"] = "Kiralama iptal edildi.";
            }
            return RedirectToAction("MyRentals");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}