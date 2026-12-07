using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Rent_A_Car_Project.Models
{
    public class RentAcarDBContext : DbContext
    {
        public RentAcarDBContext() : base("name=RentACarDB")
        {
        }
        public DbSet<Account.RAC_Admin> RAC_Admins { get; set; }
        public DbSet<Account.RAC_Customer> RAC_Customers { get; set; }
        public DbSet<Rental.RAC_Car> RAC_Cars { get; set; }
        public DbSet<Rental.RAC_Rental> RAC_Rentals { get; set; }
    }
}