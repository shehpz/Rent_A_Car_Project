using Rent_A_Car_Project.Helpers;
using Rent_A_Car_Project.Models;
using Rent_A_Car_Project.Models.Account;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace Rent_A_Car_Project.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CustomersController : Controller
    {
        private RentAcarDBContext db = new RentAcarDBContext();

        public ActionResult Index(string search)
        {
            var customers = db.Customers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                customers = customers.Where(c => c.FirstName.Contains(search) || c.LastName.Contains(search)
                    || c.Email.Contains(search) || c.PhoneNumber.Contains(search));
            }

            ViewBag.Search = search;
            return View(customers.OrderBy(c => c.FirstName).ThenBy(c => c.LastName).ToList());
        }

        public ActionResult Create()
        {
            return View(new Customer());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Customer customer)
        {
            if (db.Customers.Any(c => c.Email == customer.Email))
            {
                ModelState.AddModelError("Email", "Bu e-posta adresi zaten kayıtlı.");
            }
            if (!ModelState.IsValid)
            {
                return View(customer);
            }

            customer.Password = PasswordHelper.Hash(customer.Password);
            db.Customers.Add(customer);
            db.SaveChanges();
            TempData["Success"] = "Müşteri eklendi.";
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var customer = db.Customers.Find(id);
            if (customer == null) return HttpNotFound();
            customer.Password = null;
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Customer customer)
        {
            string oldPassword = db.Customers.AsNoTracking().Where(c => c.Id == customer.Id).Select(c => c.Password).FirstOrDefault();

            // blank password means keep the current one
            if (string.IsNullOrEmpty(customer.Password))
            {
                ModelState.Remove("Password");
            }
            if (db.Customers.Any(c => c.Email == customer.Email && c.Id != customer.Id))
            {
                ModelState.AddModelError("Email", "Bu e-posta adresi başka bir müşteriye ait.");
            }
            if (!ModelState.IsValid)
            {
                return View(customer);
            }

            customer.Password = string.IsNullOrEmpty(customer.Password) ? oldPassword : PasswordHelper.Hash(customer.Password);
            db.Entry(customer).State = EntityState.Modified;
            db.SaveChanges();
            TempData["Success"] = "Müşteri güncellendi.";
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var customer = db.Customers.Find(id);
            if (customer == null) return HttpNotFound();
            return View(customer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var customer = db.Customers.Find(id);
            if (customer == null) return HttpNotFound();

            if (db.Rentals.Any(r => r.CustomerID == id))
            {
                TempData["Error"] = "Kiralama kaydı bulunan müşteri silinemez.";
                return RedirectToAction("Index");
            }

            db.Customers.Remove(customer);
            db.SaveChanges();
            TempData["Success"] = "Müşteri silindi.";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}