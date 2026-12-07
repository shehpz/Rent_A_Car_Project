using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Rent_A_Car_Project.Controllers
{
    public class AdminController : Controller
    {
        // GET: Admin
        public ActionResult Dashboard()
        {
            return View();
        }
        public ActionResult Vehicles()
        {
            return View();
        }
        public ActionResult Customers()
        {
            return View();
        }
        public ActionResult Rentals()
        {
            return View();
        }   
    }
}