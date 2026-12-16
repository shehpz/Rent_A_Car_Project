using Rent_A_Car_Project.Models;
using System.Linq;
using System.Web.Mvc;

namespace Rent_A_Car_Project.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            using (var db = new RentAcarDBContext())
            {
                var cars = db.Cars.Where(c => c.IsAvailable).OrderBy(c => c.DailyRentalPrice).Take(6).ToList();
                return View(cars);
            }
        }
    }
}