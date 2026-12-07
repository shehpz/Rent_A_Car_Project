using Rent_A_Car_Project.Models.Account;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Rent_A_Car_Project.Models.Rental
{
    public class RAC_Rental
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public int CarID { get; set; }

        [Required]
        public int CustomerID { get; set; }


        /*
         [DataType(DataType.Date)] anatosyano -> C#'taki DateTime tipi varsayılan olarak hem tarih hem saat tutar (04.12.2026 00:00:00). Bu niteliği eklediğinde Razor (@Html.EditorFor kullanırsan) tarayıcıda doğrudan takvim seçici (<input type="date">) açar ve saat kısmını gizler. Kiralama işlemini günlük yaptığımız için saatle uğraşmanı engeller.
         */

        [Required(ErrorMessage = "Alış tarihi zorunludur !")]
        [DataType(DataType.Date)]
        public DateTime PickupDate { get; set; }

        [Required(ErrorMessage = "Teslim tarihi zorunludur.")]
        [DataType(DataType.Date)]
        public DateTime ReturnDate { get; set; }

        public decimal TotalPrice { get; set; }


        /*
        Active (Aktif): Araç şu an müşteride, kirada.

        Completed (Tamamlandı): Müşteri aracı teslim etti, kiralama bitti. (Admin durumu Completed yaptığında aracın IsAvailable değerini otomatik true yapacağız.)

        Cancelled (İptal): Kiralama iptal edildi.
         */
        [StringLength(20)]
        public string Status { get; set; } = "Active";



        /*
         Hayır, veritabanında Car ve Customer diye sütunlar oluşmaz. Rentals tablosunda sadece CarId ve CustomerId (int) sütunları oluşur ve bunlar Foreign Key olarak bağlanır.

        public virtual Car Car ve public virtual Customer Customer özellikleri tıpkı ICollection gibi birer Navigation Property'dir.

        Amacı şudur: Kiralama listesini ekrana basarken sadece CarId: 3 görmek yerine, C# tarafında doğrudan @item.Car.Brand (örneğin "Fiat") veya @item.Customer.FullName yazarak ilişkili tablodaki bilgilere tek satırda ulaşabilmeni sağlar.
         */

        [ForeignKey("CarID")]
        public virtual RAC_Car Car { get; set; }

        [ForeignKey("CustomerID")]
        public virtual RAC_Customer Customer { get; set; }
    }

}