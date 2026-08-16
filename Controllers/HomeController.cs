using PartialViewLoadThroughLInnk_MVC.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace PartialViewLoadThroughLInnk_MVC.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            var model = new StudentViewModel
            {
                Primary = new PrimaryModel(),
                Secondary = new SecondaryModel(),
                ModelOne = new ModelOneModel(),
                ModelTwo = new ModelTwoModel(),
                SelectedOption = "",
                ValidationSection = "",
                ValidationMessage = ""
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(StudentViewModel model)
        {
            // 1. Unselected models ki validation ModelState se remove karein
            if (model.SelectedOption == "NO_FIRST")
            {
                RemoveModelState("ModelOne");
                RemoveModelState("ModelTwo");
            }
            else if (model.SelectedOption == "MODEL1")
            {
                RemoveModelState("ModelTwo");
            }
            else if (model.SelectedOption == "MODEL2")
            {
                RemoveModelState("ModelOne");
            }
            else
            {
                ModelState.AddModelError("", "Please select an option.");
            }

            // 2. Section-wise Error Checks
            bool mainError = HasErrorPrefixForMain();
            bool primaryError = HasErrorPrefix("Primary");
            bool secondaryError = HasErrorPrefix("Secondary");
            bool modelOneError = HasErrorPrefix("ModelOne");
            bool modelTwoError = HasErrorPrefix("ModelTwo");

            // 3. Validation Fail Handling
            if (!ModelState.IsValid)
            {
                // Null models initialize karein taaki View Partial crash na ho
                model.Primary = model.Primary ?? new PrimaryModel();
                model.Secondary = model.Secondary ?? new SecondaryModel();
                model.ModelOne = model.ModelOne ?? new ModelOneModel();
                model.ModelTwo = model.ModelTwo ?? new ModelTwoModel();

                List<string> failedSections = new List<string>();
                List<string> failedViews = new List<string>();

                if (mainError) { failedSections.Add("Main"); failedViews.Add("Main"); }
                if (primaryError) { failedSections.Add("Primary"); failedViews.Add("Primary"); }
                if (secondaryError) { failedSections.Add("Secondary"); failedViews.Add("Secondary"); }
                if (modelOneError) { failedSections.Add("ModelOne"); failedViews.Add("Model One"); }
                if (modelTwoError) { failedSections.Add("ModelTwo"); failedViews.Add("Model Two"); }

                model.ValidationSection = string.Join(",", failedSections);

                // Top Alert Message (e.g., "Primary + Secondary view me validation fail hai.")
                if (failedViews.Count > 0)
                {
                    model.ValidationMessage = string.Join(" + ", failedViews) + " view me validation fail hai.";
                }
                else
                {
                    model.ValidationMessage = "Validation fail hai.";
                }

                // IMPORTANT: Same model return hoga -> Values reset nahi hongi, popup nahi aayega
                return View("Index", model);
            }
            string ss = "hello";
            // 4. Validation Success -> DB Save Code
            return RedirectToAction("Index");
        }

        private void RemoveModelState(string prefix)
        {
            var keys = ModelState.Keys
                .Where(x => x.Equals(prefix) || x.StartsWith(prefix + "."))
                .ToList();

            foreach (var key in keys)
            {
                ModelState.Remove(key);
            }
        }

        private bool HasErrorPrefixForMain()
        {
            return ModelState
                .Where(x => x.Key == "Name" || x.Key == "Address")
                .Any(x => x.Value.Errors.Count > 0);
        }

        private bool HasErrorPrefix(string prefix)
        {
            return ModelState
                .Where(x => x.Key.Equals(prefix) || x.Key.StartsWith(prefix + "."))
                .Any(x => x.Value.Errors.Count > 0);
        }
    }
}