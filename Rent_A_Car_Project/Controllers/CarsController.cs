using Rent_A_Car_Project.Models;
using Rent_A_Car_Project.Models.Rental;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace Rent_A_Car_Project.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CarsController : Controller
    {
        private RentAcarDBContext db = new RentAcarDBContext();

        public ActionResult Index(string search, string status)
        {
            var cars = db.Cars.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                cars = cars.Where(c => c.Brand.Contains(search) || c.Model.Contains(search) || c.PlateNumber.Contains(search));
            }
            if (status == "available")
            {
                cars = cars.Where(c => c.IsAvailable);
            }
            else if (status == "rented")
            {
                cars = cars.Where(c => !c.IsAvailable);
            }

            ViewBag.Search = search;
            ViewBag.Status = status;
            return View(cars.OrderBy(c => c.Brand).ThenBy(c => c.Model).ToList());
        }

        public ActionResult Create()
        {
            return View(new Car());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Car car)
        {
            if (db.Cars.Any(c => c.PlateNumber == car.PlateNumber))
            {
                ModelState.AddModelError("PlateNumber", "Bu plaka zaten kayıtlı.");
            }
            if (!ModelState.IsValid)
            {
                return View(car);
            }

            db.Cars.Add(car);
            db.SaveChanges();
            TempData["Success"] = "Araç eklendi.";
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var car = db.Cars.Find(id);
            if (car == null) return HttpNotFound();
            return View(car);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Car car)
        {
            if (db.Cars.Any(c => c.PlateNumber == car.PlateNumber && c.ID != car.ID))
            {
                ModelState.AddModelError("PlateNumber", "Bu plaka başka bir araca ait.");
            }
            if (!ModelState.IsValid)
            {
                return View(car);
            }

            db.Entry(car).State = EntityState.Modified;
            db.SaveChanges();
            TempData["Success"] = "Araç güncellendi.";
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var car = db.Cars.Find(id);
            if (car == null) return HttpNotFound();
            return View(car);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var car = db.Cars.Find(id);
            if (car == null) return HttpNotFound();

            if (db.Rentals.Any(r => r.CarID == id))
            {
                TempData["Error"] = "Kiralama kaydı bulunan araç silinemez.";
                return RedirectToAction("Index");
            }

            db.Cars.Remove(car);
            db.SaveChanges();
            TempData["Success"] = "Araç silindi.";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}