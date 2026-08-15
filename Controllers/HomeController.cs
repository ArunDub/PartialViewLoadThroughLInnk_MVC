using PartialViewLoadThroughLInnk_MVC.Models;
using System.Linq;
using System.Web.Mvc;

namespace PartialViewLoadThroughLInnk_MVC.Controllers
{
    public class HomeController : Controller
    {
        // =====================================================
        // GET : Home/Index
        // =====================================================

        [HttpGet]
        public ActionResult Index()
        {
            var model = new StudentViewModel();

            // Mandatory Models
            model.Primary = new PrimaryModel();
            model.Secondary = new SecondaryModel();

            // Conditional Models
            model.ModelOne = new ModelOneModel();
            model.ModelTwo = new ModelTwoModel();

            // Default
            model.SelectedOption = "";

            return View(model);
        }


        // =====================================================
        // POST : Home/Index
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(StudentViewModel model)
        {
            // =================================================
            // FIRST POPUP -> NO
            // Main + Primary + Secondary only
            // =================================================

            if (model.SelectedOption == "NO_FIRST")
            {
                // ModelOne mandatory nahi hai
                RemoveModelState("ModelOne");

                // ModelTwo mandatory nahi hai
                RemoveModelState("ModelTwo");
            }


            // =================================================
            // FIRST POPUP -> YES
            // SECOND POPUP -> NO
            // Main + Primary + Secondary + ModelOne
            // =================================================

            else if (model.SelectedOption == "MODEL1")
            {
                // ModelTwo mandatory nahi hai
                RemoveModelState("ModelTwo");
            }


            // =================================================
            // FIRST POPUP -> YES
            // SECOND POPUP -> YES
            // Main + Primary + Secondary + ModelTwo
            // =================================================

            else if (model.SelectedOption == "MODEL2")
            {
                // ModelOne mandatory nahi hai
                RemoveModelState("ModelOne");
            }


            // =================================================
            // Agar koi option select hi nahi hua
            // =================================================

            else
            {
                ModelState.AddModelError(
                    "",
                    "Please select an option."
                );
            }


            // =================================================
            // VALIDATION
            // =================================================

            if (!ModelState.IsValid)
            {
                // Null models se bachne ke liye
                if (model.Primary == null)
                    model.Primary = new PrimaryModel();

                if (model.Secondary == null)
                    model.Secondary = new SecondaryModel();

                if (model.ModelOne == null)
                    model.ModelOne = new ModelOneModel();

                if (model.ModelTwo == null)
                    model.ModelTwo = new ModelTwoModel();

                return View("Index", model);
            }


            // =================================================
            // MAIN DATA
            // =================================================

            string name = model.Name;
            string address = model.Address;


            // =================================================
            // PRIMARY DATA
            // =================================================

            PrimaryModel primary = model.Primary;


            // =================================================
            // SECONDARY DATA
            // =================================================

            SecondaryModel secondary = model.Secondary;


            // =================================================
            // CONDITIONAL DATA
            // =================================================

            if (model.SelectedOption == "NO_FIRST")
            {
                // ---------------------------------------------
                // Main + Primary + Secondary save
                // ---------------------------------------------

                // Example:
                // SaveMain(model);
                // SavePrimary(model.Primary);
                // SaveSecondary(model.Secondary);
            }


            else if (model.SelectedOption == "MODEL1")
            {
                // ---------------------------------------------
                // Main + Primary + Secondary + ModelOne
                // ---------------------------------------------

                ModelOneModel modelOne = model.ModelOne;

                // Example:
                // SaveMain(model);
                // SavePrimary(model.Primary);
                // SaveSecondary(model.Secondary);
                // SaveModelOne(model.ModelOne);
            }


            else if (model.SelectedOption == "MODEL2")
            {
                // ---------------------------------------------
                // Main + Primary + Secondary + ModelTwo
                // ---------------------------------------------

                ModelTwoModel modelTwo = model.ModelTwo;

                // Example:
                // SaveMain(model);
                // SavePrimary(model.Primary);
                // SaveSecondary(model.Secondary);
                // SaveModelTwo(model.ModelTwo);
            }


            // =================================================
            // DATABASE SAVE
            // =================================================

            // Yahan actual database code aayega.
            //
            // Example:
            //
            // db.Students.Add(...);
            // db.PrimaryModels.Add(...);
            // db.SecondaryModels.Add(...);
            //
            // if (model.SelectedOption == "MODEL1")
            //     db.ModelOneModels.Add(...);
            //
            // if (model.SelectedOption == "MODEL2")
            //     db.ModelTwoModels.Add(...);
            //
            // db.SaveChanges();


            // =================================================
            // SUCCESS
            // =================================================

            return RedirectToAction("Index");
        }


        // =====================================================
        // REMOVE MODEL STATE
        // =====================================================

        private void RemoveModelState(string prefix)
        {
            var keys = ModelState.Keys
                .Where(x => x.StartsWith(prefix + "."))
                .ToList();

            foreach (var key in keys)
            {
                ModelState.Remove(key);
            }
        }
    }
}