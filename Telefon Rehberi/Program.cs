using System;
using System.Collections.Generic;

namespace TelefonRehberi
{
    class Program
    {
        static void Main(string[] args)
        {
            // Telefon rehberi oluştur
            Dictionary<string, string> rehber = new Dictionary<string, string>()
            {
                { "Ali Yılmaz", "05550000001" },
                { "Ayşe Kaya", "05550000002" },
                { "Mehmet Demir", "05550000003" }
            };

            // Kullanıcıdan isim al
            Console.Write("İsim girin: ");
            string isim = Console.ReadLine();

            // Kişi var mı kontrol et
            if (rehber.ContainsKey(isim))
            {
                Console.WriteLine("Bu kişi zaten var, numarasını güncelleyin.");
                Console.Write("Yeni numara: ");
                string yeniNo = Console.ReadLine();

                rehber[isim] = yeniNo; // güncelleme
            }
            else
            {
                Console.Write("Numara girin: ");
                string numara = Console.ReadLine();

                rehber.Add(isim, numara); // ekleme
                Console.WriteLine("Kişi eklendi.");
            }

            // Silme işlemi
            Console.Write("\nSilmek istediğiniz ismi girin: ");
            string silinecekIsim = Console.ReadLine();

            if (rehber.ContainsKey(silinecekIsim))
            {
                rehber.Remove(silinecekIsim);
                Console.WriteLine("Kişi silindi.");
            }
            else
            {
                Console.WriteLine("Kişi bulunamadı.");
            }

            // Count ve listeleme
            Console.WriteLine("\nRehberdeki kişi sayısı: " + rehber.Count);

            Console.WriteLine("\nRehber Listesi:");
            foreach (var kisi in rehber)
            {
                Console.WriteLine($"Ad: {kisi.Key} - Telefon: {kisi.Value}");
            }

            Console.ReadLine();
        }
    }
}