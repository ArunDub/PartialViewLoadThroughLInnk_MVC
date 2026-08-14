using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PartialViewLoadThroughLInnk_MVC.Models
{
    public class PrimaryModel
    {
       
        public int Id { get; set; }
        [Required(ErrorMessage = "primary name is required")]
        [Display(Name = "primary name")]
        public string Name { get; set; }
        [Display(Name = "primary Length")]
        [Required(ErrorMessage = "primary decimal is required")]
        public decimal Length { get; set; }
        [Display(Name = "primary width")]
        [Required(ErrorMessage = "primary width  is required")]
        public decimal Width { get; set; }
    }
}