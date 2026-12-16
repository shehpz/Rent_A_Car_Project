using Rent_A_Car_Project.Helpers;
using Rent_A_Car_Project.Models;
using Rent_A_Car_Project.Models.Account;
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace Rent_A_Car_Project.Controllers
{
    public class AccountController : Controller
    {
        private RentAcarDBContext db = new RentAcarDBContext();

        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string hash = PasswordHelper.Hash(model.Password);
            string role = null;

            if (db.Admins.Any(a => a.Email == model.Email && a.Password == hash))
            {
                role = "Admin";
            }
            else if (db.Customers.Any(c => c.Email == model.Email && c.Password == hash))
            {
                role = "Customer";
            }

            if (role == null)
            {
                ModelState.AddModelError("", "E-posta veya şifre hatalı.");
                return View(model);
            }

            SignIn(model.Email, role);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return role == "Admin" ? RedirectToAction("Dashboard", "Admin") : RedirectToAction("Index", "Panel");
        }

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (db.Customers.Any(c => c.Email == model.Email) || db.Admins.Any(a => a.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Bu e-posta adresi zaten kayıtlı.");
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            db.Customers.Add(new Customer
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                DriverLicenseNo = model.DriverLicenseNo,
                Password = PasswordHelper.Hash(model.Password)
            });
            db.SaveChanges();

            SignIn(model.Email, "Customer");
            return RedirectToAction("Index", "Panel");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Index", "Home");
        }

        private void SignIn(string email, string role)
        {
            var ticket = new FormsAuthenticationTicket(1, email, DateTime.Now, DateTime.Now.AddMinutes(60), false, role);
            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket))
            {
                HttpOnly = true
            };
            Response.Cookies.Add(cookie);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}