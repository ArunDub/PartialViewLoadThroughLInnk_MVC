using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PartialViewLoadThroughLInnk_MVC.Models
{
    public class SecondaryModel
    {
        public int Id { get; set; } 
        [Display(Name = "Secondary Name")]
        [Required(ErrorMessage = "secondary name is required")]
        public string Name { get; set; }
        
        [Display(Name ="Secondary Discription")]
        [Required(ErrorMessage = "secondary Description is required")]
        public string Description { get; set; }
    }
}