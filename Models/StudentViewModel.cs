
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PartialViewLoadThroughLInnk_MVC.Models
{
    public class StudentViewModel
    {
        public int Id { get; set; }
        [Display(Name ="Main Name")]
        [Required]
        public string Name { get; set; }
        [Display(Name = "Main Address")]
        [Required]
        public string Address { get; set; }
        public PrimaryModel Primary { get; set; }

        public SecondaryModel Secondary { get; set; }
        public ModelOneModel ModelOne { get; set; }

        public ModelTwoModel ModelTwo { get; set; }

        public string SelectedOption { get; set; }
        public string ValidationMessage { get; set; }

        public string ValidationSection { get; set; }

    }
}