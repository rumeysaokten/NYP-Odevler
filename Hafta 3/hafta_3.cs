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
    interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }
    public class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine("[BİLDİRİM] " + mesaj );
        }
    }
    public class CihazYoneticisi
    {
        private readonly List<Cihaz> cihazlar;
        private readonly IBildirimServisi _bildirimServisi;
        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            _bildirimServisi = bildirimServisi;
            cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Yatak Odası Kliması"),
                new GuvenlikSistemi(3, "Ev Güvenlik Sistemi")
            };

        }

        public Cihaz CihazBul(int kimlik)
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

        public void CihazlariListele()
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

        public void CihazEkle()
        {
            Console.Write("Cihaz kimliği: ");
            int kimlik;
            if (!int.TryParse(Console.ReadLine(), out kimlik))
            {
                Console.WriteLine("Hata: Kimlik sayı olmalıdır!");
                return;
            }
            if (CihazBul(kimlik) != null)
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

            Cihaz yeniCihaz;
            if (turSecim == "1")
            {
                yeniCihaz = new Lamba(kimlik, ad);
            }
            else if (turSecim == "2")
            {
                yeniCihaz = new Klima(kimlik, ad);
            }
            else if (turSecim == "3")
            {
                yeniCihaz = new GuvenlikSistemi(kimlik, ad);
            }
            else
            {
                Console.WriteLine("Hata: Geçersiz cihaz türü!");
                return;
            }

            cihazlar.Add(yeniCihaz);
            _bildirimServisi.BildirimGonder(yeniCihaz.Ad + " sisteme eklendi.");
            
        }

        public void CihazAc()
        {
            Console.Write("Açılacak cihazın kimliği: ");
            int kimlik;
            

            if (!int.TryParse(Console.ReadLine(), out kimlik))
            {
                Console.WriteLine("Hata: Kimlik sayı olmalıdır!");
                return;
            }
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: " + kimlik + " kimlikli bir cihaz bulunamadı!");
            }
            else if (cihaz.Ac())
            {
                _bildirimServisi.BildirimGonder(cihaz.Ad + " açıldı.");
            }

            
            
        }

        public void CihazKapat()
        {
            Console.Write("Kapatılacak cihazın kimliği: ");
            int kimlik;
            

            if (!int.TryParse(Console.ReadLine(), out kimlik))
            {
                Console.WriteLine("Hata: Kimlik sayı olmalıdır!");
                return;
            }
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: " + kimlik + " kimlikli bir cihaz bulunamadı!");
            }
            
            else if (cihaz.Kapat())
            {
                _bildirimServisi.BildirimGonder(cihaz.Ad + " kapatıldı.");
            }

           
        }
        public void CihazAyarla()
        {
            Console.Write("Cihaz Kimliği");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Kimlik sayı olmalıdır.");
                return;
            }
            

            Cihaz bulunan = CihazBul(kimlik);
            if (bulunan == null)
            {
                Console.WriteLine("Cihaz bulunamadi.");
                return ;
            }
            if(!(bulunan is IAyarlanabilir ayarlanabilir))
            {
                Console.WriteLine("Cihaz ayarlanabilir değil.");
                return;
            }
            if (bulunan.AcikMi == false)
            {
                Console.WriteLine("Cihaz kapali.");
                return;
            }
            Console.WriteLine(ayarlanabilir.AyarAciklamasi + ":");
            if(!int.TryParse(Console.ReadLine(), out int deger))
            {
                Console.WriteLine("Hata: Geçersiz sayı girişi!");
                return;
            }

            if (ayarlanabilir.Ayarla(deger))
            {
                _bildirimServisi.BildirimGonder(bulunan.Ad + " ayarı " + deger + "olarak güncellendi.");

            }
            else
            {
                Console.WriteLine("Geçersiz değer");
            }
        }  
    }


    public abstract class Cihaz
    {
        public int Kimlik { get; set; }
        public string Ad { get; set; }
        public bool AcikMi { get; set; }

        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        public bool Ac()
        {
            if (AcikMi)
            {
                Console.WriteLine(Ad + " zaten açık.");
                return false;
            }
            AcikMi = true;
            return true;
        }

        public bool Kapat()
        {
            if (!AcikMi)
            {
                Console.WriteLine(Ad + " zaten kapalı.");
                return false;
            }
            AcikMi = false;
            return true;
        }

        public virtual void BilgileriGoster()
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

            Console.WriteLine("Kimlik: " + Kimlik + " | Ad: " + Ad +" | Durum: " + durum);
        }
    }
    public class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set;}=50;
        public Lamba(int kimlik, string ad) : base (kimlik,ad){}
        public string AyarAciklamasi => "Parlaklik (1-100)"; 
        public bool Ayarla(int deger)
        {
            if (deger < 1 || deger > 100) return false;
            Parlaklik = deger;
            return true;
        }
        public override void BilgileriGoster()
        {
            base.BilgileriGoster();
            Console.WriteLine($" Parlaklik: %{Parlaklik}");
        }
    }
    public class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik{get; private set;}=24;
        public string AyarAciklamasi => " Hedef Sicaklik (16-30 derece)";
        public Klima(int kimlik, string ad) : base (kimlik, ad){}

        public bool Ayarla(int deger)
        {
            if( deger < 16 || deger > 30) return false;
            HedefSicaklik = deger;
            return true;
        }
        public override void BilgileriGoster()
        {
            base.BilgileriGoster();
            Console.WriteLine($" Hedef Sicaklik: {HedefSicaklik} derece");
        }
    }
    public class GuvenlikSistemi : Cihaz
    {
       public GuvenlikSistemi(int kimlik, string ad) : base (kimlik, ad){} 
    }

    class Program
    {
        
        
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);
            

            bool devam = true;
            while (devam)
            {
                Console.WriteLine();
                Console.WriteLine("===== AKILLI EV MENÜSÜ =====");
                Console.WriteLine("1 - Cihazları listele");
                Console.WriteLine("2 - Yeni cihaz ekle");
                Console.WriteLine("3 - Cihaz aç");
                Console.WriteLine("4 - Cihaz kapat");
                Console.WriteLine("5 - Cihaz ayarla");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");
                string secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        yonetici.CihazlariListele();
                        break;
                    case "2":
                        yonetici.CihazEkle();
                        break;
                    case "3":
                        yonetici.CihazAc();
                        break;
                    case "4":
                        yonetici.CihazKapat();
                        break;
                    case "5":
                        yonetici.CihazAyarla();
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