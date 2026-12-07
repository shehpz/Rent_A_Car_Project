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

        [Required(ErrorMessage = "Ad zorunludur !")]
        [StringLength(30)]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Soyad zorunludur !")]
        [StringLength(30)]
        public string LastName { get; set; }

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        [StringLength(100)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [StringLength(50)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Telefon numarası zorunludur !")]
        [StringLength(20)]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Ehliyet belge numarası zorunludur !")]
        [StringLength(20)]
        public string DriverLicenseNo { get; set; }

        /*
         Bir müşteri birden fazla kiralama yapmış olabilir. 1'e çok ilişkisi.

        "virtual" anahtar kelimesi "lazy loading" özelliğini aktif eder.
        Veritabanından bir müşteriyi çektiğinde (db.Customers.Find(1)), Entity Framework performansı korumak için o müşterinin geçmiş tüm kiralamalarını en başta hafızaya yüklemez. Kodun ilerleyen satırlarında gerçekten customer.Rentals özelliğine dokunduğun (örneğin foreach ile döndüğün) anda, Entity Framework arka planda virtual sayesinde araya girer ve SELECT * FROM Rentals WHERE CustomerId = 1 sorgusunu otomatik olarak çalıştırıp listeyi doldurur.
         */
        public virtual ICollection<RAC_Rental> Rentals { get; set; }

    }
}