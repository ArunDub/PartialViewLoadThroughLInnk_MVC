using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace PartialViewLoadThroughLInnk_MVC.Models 
{

    public class ModelTwoModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Model Two Name is required")]
        [Display(Name = "Model Two Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Model Two Description is required")]
        [Display(Name = "Model Two Description")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Model Two Type is required")]
        [Display(Name = "Model Two Type")]
        public string Type { get; set; }
    }
}