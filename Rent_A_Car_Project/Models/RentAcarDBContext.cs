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
        public RentAcarDBContext() : base("name=RentAcarDBContext")
        {
        }


    }
}