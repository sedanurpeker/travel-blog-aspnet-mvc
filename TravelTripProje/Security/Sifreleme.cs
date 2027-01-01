using System;
using System.Web.Helpers;

namespace TravelTripProje.Security
{
    /// <summary>Şifreleri PBKDF2 ile hash'ler ve doğrular.</summary>
    public static class Sifreleme
    {
        // Crypto.HashPassword çıktısı: 1 bayt sürüm + 16 bayt salt + 32 bayt hash
        private const int HashUzunlugu = 49;

        public static string Hashle(string sifre)
        {
            return Crypto.HashPassword(sifre);
        }

        /// <param name="eskiKayit">Kayıtlı şifre hash değil, düz metinse true olur.</param>
        public static bool Dogrula(string kayitli, string girilen, out bool eskiKayit)
        {
            eskiKayit = false;
            if (string.IsNullOrEmpty(kayitli) || string.IsNullOrEmpty(girilen))
            {
                return false;
            }
            if (HashMi(kayitli))
            {
                return Crypto.VerifyHashedPassword(kayitli, girilen);
            }
            eskiKayit = string.Equals(kayitli, girilen, StringComparison.Ordinal);
            return eskiKayit;
        }

        private static bool HashMi(string deger)
        {
            try
            {
                byte[] veri = Convert.FromBase64String(deger);
                return veri.Length == HashUzunlugu && veri[0] == 0;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
