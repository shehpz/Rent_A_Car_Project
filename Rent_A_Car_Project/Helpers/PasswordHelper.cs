using System;
using System.Security.Cryptography;
using System.Text;

namespace Rent_A_Car_Project.Helpers
{
    public static class PasswordHelper
    {
        public static string Hash(string password)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes("RentACar_" + password));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}