using PartialViewLoadThroughLInnk_MVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
 
namespace PartialViewLoadThroughLInnk_MVC.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            StudentViewModel model = new StudentViewModel();
            model.Primary = new PrimaryModel();
            model.Secondary = new SecondaryModel();
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(StudentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Validation fail hone par same data ke saath View wapas
                return View("Index", model);
            }

            // Main View ka data
            string name = model.Name;
            string address = model.Address;

            // Primary Partial ka data
            var primary = model.Primary;

            // Secondary Partial ka data
            var secondary = model.Secondary;


            // Yahan database mein save karna hai

            // Example:
            // db.Students.Add(...);
            // db.SaveChanges();


            return RedirectToAction("Index");
        }
    }
}