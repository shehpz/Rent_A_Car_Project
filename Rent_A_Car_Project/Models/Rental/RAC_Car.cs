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

        [Required(ErrorMessage = "Marka zorunludur.")]
        [StringLength(30)]
        public string Brand { get; set; }

        [Required(ErrorMessage = "Model zorunludur.")]
        [StringLength(30)]
        public string Model { get; set; }

        [Required(ErrorMessage = "Yıl zorunludur.")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Plaka zorunludur.")]
        [StringLength(15)]
        public string PlateNumber { get; set; }

        [Required(ErrorMessage = "Günlük ücret zorunludur.")]
        [Range(1, 100000, ErrorMessage = "Geçerli bir ücret giriniz.")]
        public decimal DailyRentalPrice { get; set; }

        [StringLength(20)]
        public string FuelType { get; set; }

        [StringLength(20)]
        public string TransmissionType { get; set; }

        public bool IsAvailable { get; set; } = true;

        /*
         Bir araç birden fazla defa kiralanabilir. 1'e çok ilişkisi
         */
        public virtual ICollection<RAC_Rental> Rentals { get; set; }

    }
}