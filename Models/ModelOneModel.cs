using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace PartialViewLoadThroughLInnk_MVC.Models 
{  

    public class ModelOneModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Model One Name is required")]
        [Display(Name = "Model One Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Model One Description is required")]
        [Display(Name = "Model One Description")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Model One Code is required")]
        [Display(Name = "Model One Code")]
        public string Code { get; set; }
    }
}