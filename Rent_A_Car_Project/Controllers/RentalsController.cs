using Rent_A_Car_Project.Models;
using Rent_A_Car_Project.Models.Rental;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace Rent_A_Car_Project.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RentalsController : Controller
    {
        private RentAcarDBContext db = new RentAcarDBContext();

        public ActionResult Index(string status)
        {
            var rentals = db.Rentals.Include(r => r.Car).Include(r => r.Customer).AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                rentals = rentals.Where(r => r.Status == status);
            }

            ViewBag.Status = status;
            return View(rentals.OrderByDescending(r => r.PickupDate).ToList());
        }

        public ActionResult Create()
        {
            FillLists(null, null);
            return View(new Rental
            {
                PickupDate = DateTime.Today,
                ReturnDate = DateTime.Today.AddDays(1)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Rental rental)
        {
            var car = db.Cars.Find(rental.CarID);
            if (car == null)
            {
                ModelState.AddModelError("CarID", "Araç seçiniz.");
            }
            else if (!car.IsAvailable)
            {
                ModelState.AddModelError("CarID", "Seçilen araç şu an müsait değil.");
            }
            if (rental.CustomerID == 0)
            {
                ModelState.AddModelError("CustomerID", "Müşteri seçiniz.");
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
                FillLists(rental.CarID, rental.CustomerID);
                return View(rental);
            }

            rental.TotalPrice = CalculatePrice(car, rental);
            rental.Status = "Active";
            car.IsAvailable = false;
            db.Rentals.Add(rental);
            db.SaveChanges();
            TempData["Success"] = "Kiralama oluşturuldu.";
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var rental = db.Rentals.Include(r => r.Car).Include(r => r.Customer).FirstOrDefault(r => r.ID == id);
            if (rental == null) return HttpNotFound();
            return View(rental);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Rental model)
        {
            var rental = db.Rentals.Include(r => r.Car).Include(r => r.Customer).FirstOrDefault(r => r.ID == model.ID);
            if (rental == null) return HttpNotFound();

            if (model.ReturnDate <= model.PickupDate)
            {
                ModelState.AddModelError("ReturnDate", "Teslim tarihi alış tarihinden sonra olmalıdır.");
            }
            if (!ModelState.IsValid)
            {
                model.Car = rental.Car;
                model.Customer = rental.Customer;
                return View(model);
            }

            rental.PickupDate = model.PickupDate;
            rental.ReturnDate = model.ReturnDate;
            rental.Status = model.Status;
            rental.TotalPrice = CalculatePrice(rental.Car, rental);
            rental.Car.IsAvailable = rental.Status != "Active";

            db.SaveChanges();
            TempData["Success"] = "Kiralama güncellendi.";
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var rental = db.Rentals.Include(r => r.Car).Include(r => r.Customer).FirstOrDefault(r => r.ID == id);
            if (rental == null) return HttpNotFound();
            return View(rental);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var rental = db.Rentals.Include(r => r.Car).FirstOrDefault(r => r.ID == id);
            if (rental == null) return HttpNotFound();

            if (rental.Status == "Active")
            {
                rental.Car.IsAvailable = true;
            }

            db.Rentals.Remove(rental);
            db.SaveChanges();
            TempData["Success"] = "Kiralama silindi.";
            return RedirectToAction("Index");
        }

        private decimal CalculatePrice(Car car, Rental rental)
        {
            int days = (rental.ReturnDate.Date - rental.PickupDate.Date).Days;
            return days * car.DailyRentalPrice;
        }

        private void FillLists(int? carId, int? customerId)
        {
            var cars = db.Cars.Where(c => c.IsAvailable || c.ID == carId).OrderBy(c => c.Brand).ToList()
                .Select(c => new { c.ID, Name = c.Brand + " " + c.Model + " (" + c.PlateNumber + ")" });
            var customers = db.Customers.OrderBy(c => c.FirstName).ToList()
                .Select(c => new { c.Id, Name = c.FirstName + " " + c.LastName });

            ViewBag.CarID = new SelectList(cars, "ID", "Name", carId);
            ViewBag.CustomerID = new SelectList(customers, "Id", "Name", customerId);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}