using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Metotlar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Karsilama();
        }

        public static void Karsilama()
        {
            Console.WriteLine("Hoşgeldiniz");
        }

        // Geri dönüşsüz ve parametresiz metot
        public static void kullaniciGiris(string kulAdi)
        {
            Console.WriteLine("Hoşgeldiniz, " + kulAdi);
        }

        public static void Topla(int a, int b)
        {
            int sonuc = a + b;
            Console.WriteLine("Sonuç = " +  sonuc);
        }


    }
}    