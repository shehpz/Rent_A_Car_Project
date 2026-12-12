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
        public DbSet<Account.Admin> Admins { get; set; }
        public DbSet<Account.Customer> Customers { get; set; }
        public DbSet<Rental.Car> Cars { get; set; }
        public DbSet<Rental.Rental> Rentals { get; set; }
    }
}