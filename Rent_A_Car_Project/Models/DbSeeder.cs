using Rent_A_Car_Project.Helpers;
using Rent_A_Car_Project.Models.Account;
using Rent_A_Car_Project.Models.Rental;
using System;
using System.Linq;

namespace Rent_A_Car_Project.Models
{
    public static class DbSeeder
    {
        public static void Seed()
        {
            using (var db = new RentAcarDBContext())
            {
                if (!db.Admins.Any())
                {
                    db.Admins.Add(new Admin
                    {
                        FirstName = "Salih",
                        LastName = "Yönetici",
                        Email = "admin@rentacar.com",
                        Password = PasswordHelper.Hash("Admin123")
                    });
                }

                if (!db.Customers.Any())
                {
                    db.Customers.Add(new Customer { FirstName = "Ahmet", LastName = "Yılmaz", Email = "musteri@rentacar.com", Password = PasswordHelper.Hash("Musteri123"), PhoneNumber = "05321112233", DriverLicenseNo = "TR123456" });
                    db.Customers.Add(new Customer { FirstName = "Ayşe", LastName = "Demir", Email = "ayse@rentacar.com", Password = PasswordHelper.Hash("Musteri123"), PhoneNumber = "05334445566", DriverLicenseNo = "TR654321" });
                    db.Customers.Add(new Customer { FirstName = "Mehmet", LastName = "Kaya", Email = "mehmet@rentacar.com", Password = PasswordHelper.Hash("Musteri123"), PhoneNumber = "05447778899", DriverLicenseNo = "TR987654" });
                }

                if (!db.Cars.Any())
                {
                    db.Cars.Add(new Car { Brand = "Fiat", Model = "Egea", Year = 2022, PlateNumber = "34 ABC 101", DailyRentalPrice = 900, FuelType = "Dizel", TransmissionType = "Manuel" });
                    db.Cars.Add(new Car { Brand = "Renault", Model = "Clio", Year = 2021, PlateNumber = "34 ABC 102", DailyRentalPrice = 800, FuelType = "Benzin", TransmissionType = "Manuel" });
                    db.Cars.Add(new Car { Brand = "Toyota", Model = "Corolla", Year = 2023, PlateNumber = "06 DEF 201", DailyRentalPrice = 1200, FuelType = "Hibrit", TransmissionType = "Otomatik" });
                    db.Cars.Add(new Car { Brand = "Volkswagen", Model = "Passat", Year = 2020, PlateNumber = "06 DEF 202", DailyRentalPrice = 1500, FuelType = "Dizel", TransmissionType = "Otomatik" });
                    db.Cars.Add(new Car { Brand = "Honda", Model = "Civic", Year = 2022, PlateNumber = "35 GHI 301", DailyRentalPrice = 1300, FuelType = "Benzin", TransmissionType = "Otomatik" });
                    db.Cars.Add(new Car { Brand = "Hyundai", Model = "i20", Year = 2021, PlateNumber = "35 GHI 302", DailyRentalPrice = 750, FuelType = "Benzin", TransmissionType = "Manuel" });
                    db.Cars.Add(new Car { Brand = "Tesla", Model = "Model Y", Year = 2023, PlateNumber = "34 TES 001", DailyRentalPrice = 2500, FuelType = "Elektrik", TransmissionType = "Otomatik" });
                    db.Cars.Add(new Car { Brand = "Ford", Model = "Focus", Year = 2019, PlateNumber = "16 JKL 401", DailyRentalPrice = 700, FuelType = "Dizel", TransmissionType = "Manuel" });
                }

                db.SaveChanges();

                if (!db.Rentals.Any())
                {
                    var customers = db.Customers.OrderBy(c => c.Id).ToList();
                    var cars = db.Cars.OrderBy(c => c.ID).ToList();
                    var today = DateTime.Today;

                    var active = new Rental.Rental { CarID = cars[0].ID, CustomerID = customers[0].Id, PickupDate = today.AddDays(-1), ReturnDate = today.AddDays(3), Status = "Active" };
                    active.TotalPrice = 4 * cars[0].DailyRentalPrice;
                    cars[0].IsAvailable = false;

                    var done = new Rental.Rental { CarID = cars[2].ID, CustomerID = customers[1].Id, PickupDate = today.AddDays(-10), ReturnDate = today.AddDays(-7), Status = "Completed" };
                    done.TotalPrice = 3 * cars[2].DailyRentalPrice;

                    var cancelled = new Rental.Rental { CarID = cars[4].ID, CustomerID = customers[2].Id, PickupDate = today.AddDays(-5), ReturnDate = today.AddDays(-3), Status = "Cancelled" };
                    cancelled.TotalPrice = 2 * cars[4].DailyRentalPrice;

                    db.Rentals.Add(active);
                    db.Rentals.Add(done);
                    db.Rentals.Add(cancelled);
                    db.SaveChanges();
                }
            }
        }
    }
}