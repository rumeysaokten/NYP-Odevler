using System;
using System.Collections.Generic;
using System.Text;

namespace AkilliEv
{
    interface IAyarlanabilir
    {
        string AyarAciklamasi{get;}
        bool Ayarla(int deger);
        
    }

    public abstract class Cihaz
    {
        public int Kimlik { get; set; }
        public string Ad { get; set; }
        public CihazTuru Tur { get; set; }
        public bool AcikMi { get; set; }

        protected Cihaz(int kimlik, string ad, CihazTuru tur)
        {
            Kimlik = kimlik;
            Ad = ad;
            Tur = tur;
            AcikMi = false;
        }

        public void Ac()
        {
            if (AcikMi == true)
            {
                Console.WriteLine(Ad + " zaten açık.");
            }
            else
            {
                AcikMi = true;
                Console.WriteLine(Ad + " açıldı.");
            }
        }

        public void Kapat()
        {
            if (AcikMi == false)
            {
                Console.WriteLine(Ad + " zaten kapalı.");
            }
            else
            {
                AcikMi = false;
                Console.WriteLine(Ad + " kapatıldı.");
            }
        }

        public void BilgileriGoster()
        {
            string durum;
            if (AcikMi)
            {
                durum = "Açık";
            }
            else
            {
                durum = "Kapalı";
            }

            Console.WriteLine("Kimlik: " + Kimlik + " | Ad: " + Ad + " | Tür: " + Tur + " | Durum: " + durum);
        }
    }
    public class Lamba : Cihaz, IAyarlanabilir
    {
        public int parlaklik { get; private set;};
        public Lamba(int kimlik, string ad) : base (kimlik,ad, CihazTuru.Lamba){}
        public string AyarAciklamasi => "Parlaklik (1-100)"; 
        public bool Ayarla(int deger)
        {
            if (deger < 1 || deger > 100) return false;
            parlaklik = deger;
            return true;
        }
        public override void BilgileriGöster()
        {
            base.BilgileriGoster();
            Console.WriteLine($" Parlaklik: %{parlaklik}");
        }

        
    }
    public class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik{get; private set;}=24;
        public string AyarAciklamasi => " Hedef Sicaklik (16-30 derece)";
        public Klima(int kimlik, string ad) : base (kimlik, ad, CihazTuru.Klima){}

        bool Ayarla()
        {
            if( deger < 16 || DelegatingHandler > 30) return false;
            HedefSicaklik = deger;
            return true;
        }
        public override void BilgileriGöster()
        {
            base.BilgileriGöster();
            Console.WriteLine($" Hedef Sicaklik: {HedefSicaklik} derece");
        }
    }
    public class GüvenlikSistemi : Cihaz
    {
       public GüvenlikSistemi(int kimlik, string ad) : base (kimlik, ad, CihazTuru.GüvenlikSistemi){} 
    }

    class Program
    {
        static Cihaz CihazBul(List<Cihaz> cihazlar, int kimlik)
        {
            foreach (Cihaz c in cihazlar)
            {
                if (c.Kimlik == kimlik)
                {
                    return c;
                }
            }
            return null;
        }

        static void CihazlariListele(List<Cihaz> cihazlar)
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde hiç cihaz yok.");
                return;
            }

            Console.WriteLine("--- Cihaz Listesi ---");
            foreach (Cihaz c in cihazlar)
            {
                c.BilgileriGoster();
            }
        }

        static void CihazEkle(List<Cihaz> cihazlar)
        {
            Console.Write("Cihaz kimliği: ");
            int kimlik;
            if (!int.TryParse(Console.ReadLine(), out kimlik))
            {
                Console.WriteLine("Hata: Kimlik sayı olmalıdır!");
                return;
            }
            if (CihazBul(cihazlar, kimlik) != null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten var!");
                return;
            }

            Console.Write("Cihaz adı: ");
            string ad = Console.ReadLine();

            Console.WriteLine("Cihaz türü seçiniz:");
            Console.WriteLine("1 - Lamba");
            Console.WriteLine("2 - Klima");
            Console.WriteLine("3 - Güvenlik Sistemi");
            Console.Write("Seçiminiz: ");
            string turSecim = Console.ReadLine();

            CihazTuru tur;
            if (turSecim == "1")
            {
                tur = CihazTuru.Lamba;
            }
            else if (turSecim == "2")
            {
                tur = CihazTuru.Klima;
            }
            else if (turSecim == "3")
            {
                tur = CihazTuru.GuvenlikSistemi;
            }
            else
            {
                Console.WriteLine("Hata: Geçersiz cihaz türü!");
                return;
            }

            Cihaz yeniCihaz = new Cihaz(kimlik, ad, tur);
            cihazlar.Add(yeniCihaz);
            Console.WriteLine("Cihaz eklendi.");
        }

        static void CihazAc(List<Cihaz> cihazlar)
        {
            Console.Write("Açılacak cihazın kimliği: ");
            int kimlik;
            if (!int.TryParse(Console.ReadLine(), out kimlik))
            {
                Console.WriteLine("Hata: Kimlik sayı olmalıdır!");
                return;
            }

            Cihaz cihaz = CihazBul(cihazlar, kimlik);

            if (cihaz == null)
            {
                Console.WriteLine("Hata: " + kimlik + " kimlikli bir cihaz bulunamadı!");
            }
            else
            {
                cihaz.Ac();
            }
        }

        static void CihazKapat(List<Cihaz> cihazlar)
        {
            Console.Write("Kapatılacak cihazın kimliği: ");
            int kimlik;
            if (!int.TryParse(Console.ReadLine(), out kimlik))
            {
                Console.WriteLine("Hata: Kimlik sayı olmalıdır!");
                return;
            }

            Cihaz cihaz = CihazBul(cihazlar, kimlik);

            if (cihaz == null)
            {
                Console.WriteLine("Hata: " + kimlik + " kimlikli bir cihaz bulunamadı!");
            }
            else
            {
                cihaz.Kapat();
            }
        }
        

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            List<Cihaz> cihazlar = new List<Cihaz>();
            cihazlar.Add(new Cihaz(1, "Salon Lambası", CihazTuru.Lamba));
            cihazlar.Add(new Cihaz(2, "Yatak Odası Kliması", CihazTuru.Klima));
            cihazlar.Add(new Cihaz(3, "Ev Güvenlik Sistemi", CihazTuru.GuvenlikSistemi));

            bool devam = true;
            while (devam)
            {
                Console.WriteLine();
                Console.WriteLine("===== AKILLI EV MENÜSÜ =====");
                Console.WriteLine("1 - Cihazları listele");
                Console.WriteLine("2 - Yeni cihaz ekle");
                Console.WriteLine("3 - Cihaz aç");
                Console.WriteLine("4 - Cihaz kapat");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");
                string secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        CihazlariListele(cihazlar);
                        break;
                    case "2":
                        CihazEkle(cihazlar);
                        break;
                    case "3":
                        CihazAc(cihazlar);
                        break;
                    case "4":
                        CihazKapat(cihazlar);
                        break;
                    case "0":
                        Console.WriteLine("Programdan çıkılıyor...");
                        devam = false;
                        break;
                    default:
                        Console.WriteLine("Hata: Geçersiz seçim, tekrar deneyin!");
                        break;
                }
            }
        }
    }
}