using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
namespace PartialViewLoadThroughLInnk_MVC.Models
{
    public class _dbcontext:DbContext
    {
        public DbSet<StudentViewModel> studentViewModels { get; set; }
        public DbSet<PrimaryModel> PrimaryModel { get; set; }
        public DbSet<SecondaryModel> SecondaryModel { get; set; }
        public DbSet<TertiaryModel> TertiaryModel { get; set; }
        public DbSet<RequiredModel> RequiredModel { get; set; }
        public DbSet<ModelOneModel> Model1{ get; set; }
        public DbSet<ModelTwoModel> Model2 { get; set; } 




    }
}