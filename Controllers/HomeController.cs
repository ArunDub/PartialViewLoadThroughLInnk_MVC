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
            if(ModelState.IsValid)
            {
                string mainName = Request.Form["Name"];
                string address = Request.Form["Address"];

                string primaryName = Request.Form["Primary.Name"];
                string length = Request.Form["Primary.Length"];
                string width = Request.Form["Primary.Width"];

                string secondaryName = Request.Form["Secondary.Name"];
                string description = Request.Form["Secondary.Description"];
            }
           

            // BREAKPOINT YAHAN LAGAO

            return View("Index", model);
        }
    }
}