using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Rent_A_Car_Project.Models.Rental
{
    public class RAC_Car
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Brand is required!")]
        [StringLength(30)]
        public string Brand { get; set; }

        [Required(ErrorMessage = "Model is required!")]
        [StringLength(30)]
        public string Model { get; set; }

        [Required(ErrorMessage = "Year is required!")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Plate number is required!")]
        [StringLength(15)]
        public string PlateNumber { get; set; }

        [Required(ErrorMessage = "Daily rental price is required!")]
        [Range(1, 100000, ErrorMessage = "Please enter a valid rental price.")]
        public decimal DailyRentalPrice { get; set; }

        [StringLength(20)]
        [Required(ErrorMessage = "Fuel type is required!")]
        public string FuelType { get; set; }

        [StringLength(20)]
        [Required(ErrorMessage = "Transmission type is required!")]
        public string TransmissionType { get; set; }
        public bool IsAvailable { get; set; } = true;

        
        public virtual ICollection<RAC_Rental> Rentals { get; set; }

    }
}