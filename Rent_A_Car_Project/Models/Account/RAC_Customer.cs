using Rent_A_Car_Project.Models.Rental;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Rent_A_Car_Project.Models.Account
{
    public class RAC_Customer
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "First name is required!")]
        [StringLength(30)]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required!")]
        [StringLength(30)]
        public string LastName { get; set; }

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";

        [Required(ErrorMessage = "Email is required!")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(100)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required!")]
        [StringLength(50)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Phone number is required!")]
        [StringLength(20)]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Driver license number is required!")]
        [StringLength(20)]
        public string DriverLicenseNo { get; set; }

        public virtual ICollection<RAC_Rental> Rentals { get; set; }

    }
}