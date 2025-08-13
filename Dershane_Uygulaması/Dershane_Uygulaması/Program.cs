using System.Runtime.CompilerServices;
using System.Transactions;

namespace Dershane_Uygulaması
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int secim = 0, not1, not2, final;
            Yonetim yonetim = new Yonetim();
            do
            {

                Console.Clear();
                Console.Write("== DERSHANE ANA MENU == \n\n[1] - Öğretmen Ekle\n[2] - Öğretmenleri Listele\n[3] - Öğretmen Sil\n\n[4] - Öğrenci Ekle\n[5] - Öğrenci Listele\n[6] - Öğrenci Ara\n[7] - Öğrenci Sil\n[8] - Öğrenci Durum Sorgulama\n\nİşlem Seçiniz\n-->");
                try
                {
                    secim = int.Parse(Console.ReadLine());
                }
                catch (Exception)
                {
                    Console.WriteLine("Hatalı giriş");
                    secim = 0;
                    Console.ReadKey();
                }
                Console.Clear();
                switch (secim)
                {
                    case 1:
                        Ogretmen ogretmen = new Ogretmen();
                        Console.Write("Eklenilecek Öğretmenin ismi: ");//İsim
                        string isim = Console.ReadLine();
                        if (isim.Any(char.IsDigit) || string.IsNullOrWhiteSpace(isim))
                        {
                            Console.WriteLine("Hatalı Giriş");
                            Console.ReadKey(true);
                            continue;
                        }
                        else
                            ogretmen.Ad = isim;

                        Console.Write("Eklenilecek Öğretmenin soyismi: ");//Soyisim
                        string soyisim = Console.ReadLine();
                        if (soyisim.Any(char.IsDigit) || string.IsNullOrWhiteSpace(soyisim))
                        {
                            Console.WriteLine("Hatalı Giriş");
                            Console.ReadKey(true);
                            continue;
                        }
                        else
                            ogretmen.Soyad = soyisim;

                        Console.Write("Eklenilecek Öğretmenin branşı: ");//Branş
                        string brans = Console.ReadLine();
                        if (brans.Any(char.IsDigit) || string.IsNullOrWhiteSpace(brans))
                        {
                            Console.WriteLine("Hatalı Giriş");
                            Console.ReadKey(true);
                            continue;
                        }
                        else
                            ogretmen.Brans = brans;

                        Console.Write("Eklenilecek Öğretmenin sınıfı: ");//Sınıf
                        ogretmen.Sınıf = Console.ReadLine();
                        yonetim.OgretmenEkle(ogretmen);

                        Console.Clear();
                        Console.WriteLine("Öğretmen başarıyla eklenmiştir.");
                        Console.ReadKey(true);
                        break; // Öğretmen Ekle
                    case 2:
                        yonetim.OgretmenListele();
                        Console.ReadKey();
                        break; // Öğretmen Listele
                    case 3:
                        yonetim.OgretmenListele();
                        Console.Write("\nSilinecek öğretmenin ID'sini Giriniz: ");
                        int ogrID = int.Parse(Console.ReadLine());
                        yonetim.OgretmenSil(ogrID);
                        Console.Clear();
                        Console.WriteLine("Öğretmen Başarıyla Silindi");
                        Console.ReadKey(true);
                        break; // Öğretmen Sil

                    case 4:
                        Ogrenci ogrenci = new Ogrenci();

                        if (yonetim.ogretmenler.Count > 0)
                        {
                            Console.Write("Öğrencinin Adını Giriniz: ");
                            string ad = Console.ReadLine();
                            if (ad.Any(char.IsDigit) || string.IsNullOrWhiteSpace(ad))
                            {
                                Console.WriteLine("Hatalı Giriş");
                                Console.ReadKey(true);
                                continue;
                            }
                            else { ogrenci.Ad = ad; }

                            Console.Write("Öğrencinin Soyadını Giriniz: ");
                            string soyad = Console.ReadLine();
                            if (soyad.Any(char.IsDigit) || string.IsNullOrWhiteSpace(soyad))
                            {
                                Console.WriteLine("Hatalı Giriş");
                                Console.ReadKey(true);
                                continue;
                            }
                            else { ogrenci.Soyad = soyad; }

                            Console.Write("Öğrencinin Birinci Notunu Giriniz: ");
                            try
                            {
                                not1 = int.Parse(Console.ReadLine());
                                ogrenci.Not1 = not1;
                            }
                            catch (Exception)
                            {
                                Console.WriteLine("Hatalı Giriş");
                                Console.ReadKey(true);
                                continue;
                            }

                            Console.Write("Öğrencinin İkinci Notunu Giriniz: ");
                            try
                            {
                                not2 = int.Parse(Console.ReadLine());
                                ogrenci.Not2 = not2;
                            }
                            catch (Exception)
                            {
                                Console.WriteLine("Hatalı Giriş");
                                Console.ReadKey(true);
                                continue;
                            }

                            Console.Write("Öğrencinin Final Notunu Giriniz: ");
                            try
                            {
                                final = int.Parse(Console.ReadLine());
                                ogrenci.Final = final;
                            }
                            catch (Exception)
                            {
                                Console.WriteLine("Hatalı Giriş");
                                Console.ReadKey(true);
                                continue;
                            }


                            Console.Clear();
                            yonetim.OgretmenListele();
                            Console.Write("Bir Öğretmen Seçiniz (ID)\n-->");
                            try
                            {
                                int OgrSecimID = int.Parse(Console.ReadLine());
                                yonetim.OgrenciEkle(ogrenci, OgrSecimID);
                            }
                            catch (Exception)
                            {
                                Console.WriteLine("Hatalı Giriş");
                                Console.ReadKey(true);
                            }
                        }
                        else
                        {
                            Console.WriteLine("Önce Öğretmen Ekleyin");
                            Console.ReadKey();
                        }

                            break; // Öğrenci Ekle
                    case 5:
                        yonetim.OgrenciListele();
                        Console.ReadKey();
                        break; // Öğrenci Listele
                    case 6:
                        Console.Write("Aranan öğrencinin ismini giriniz: ");
                        string arananIsim = Console.ReadLine();
                        Console.Clear();
                        yonetim.OgrenciAra(arananIsim);
                        break; // Öğerenci Ara
                    case 7:
                        yonetim.OgrenciListele();
                        Console.WriteLine("\nSilinecek Öğrencinin ID'sini giriniz: ");
                        int ogrenciID = int.Parse(Console.ReadLine());
                        yonetim.OgrenciSil(ogrenciID);
                        break; // Öğrenci Sil
                    case 8:
                        yonetim.OgrenciListele();
                        Console.WriteLine("Durumu Sorgulanıcak Öğrencinin ID'sini Giriniz: ");
                        int ogrenciSorguID = int.Parse(Console.ReadLine());
                        yonetim.OgrenciDurum(ogrenciSorguID);
                        Console.ReadKey();
                        break; // Öğrenci Sorgula
                    default:
                        break;
                }

            } while (true);
        }
    }

    class Ogretmen
    {
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Brans { get; set; }
        public string Sınıf { get; set; }
    }

    class Ogrenci
    {
        public int OgrenciNo { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public int Not1 { get; set; }
        public int Not2 { get; set; }
        public int Final { get; set; }

        public Ogretmen Ogretmen { get; set; }
    }

    class Yonetim
    {
        List<Ogrenci> ogrenciler = new();
        public List<Ogretmen> ogretmenler = new();

        //öğretmen ---------------------
        public void OgretmenEkle(Ogretmen ogr)
        {
            ogretmenler.Add(ogr);
        }

        public void OgretmenListele()
        {
            if (ogretmenler.Count <= 0)
            {
                Console.WriteLine("Sıralanıcak Bir Öğretmen Bulunamamıştır !");
            }
            else
            {
                for (int i = 0; i < ogretmenler.Count; i++)
                {
                    Console.WriteLine($"[{i}] - {ogretmenler[i].Ad} {ogretmenler[i].Soyad} ({ogretmenler[i].Brans})");
                }
            }
        }

        public void OgretmenSil(int ID)
        {
            try
            {
                ogretmenler.RemoveAt(ID);
            }
            catch (Exception)
            {
                Console.WriteLine("Hatalı Giriş");
                Console.ReadKey();
            }
        }

        //Öğrenciler ------------------
        Random no = new Random();

        public void OgrenciEkle(Ogrenci ogrenci, int ogretmenID)
        {
            ogrenci.OgrenciNo = no.Next(1000);
            try
            {
                ogrenci.Ogretmen = ogretmenler[ogretmenID];
                ogrenciler.Add(ogrenci);
            }
            catch (Exception)
            {
                Console.WriteLine("Hatalı Giriş");
                Console.ReadKey();
            }
        }

        public void OgrenciListele()
        {
            if (ogrenciler.Count > 0)
            {
                for (int i = 0; i < ogrenciler.Count; i++)
                {
                    Console.WriteLine($"[{i}] - {ogrenciler[i].Ad} {ogrenciler[i].Soyad} ({(ogrenciler[i].Not1 + ogrenciler[i].Not2 + ogrenciler[i].Final) / 3}) / Öğretmen: {ogrenciler[i].Ogretmen.Ad} {ogrenciler[i].Ogretmen.Soyad}");
                }
            }
            else
            {
                Console.WriteLine("Listelenecek Öğrenci Bulunamadı..");
            }
        }

        public void OgrenciAra(string isim)
        {
            bool bulunduMu = false;
            for (int i = 0; i < ogrenciler.Count; i++)
            {
                if (isim == ogrenciler[i].Ad)
                {
                    bulunduMu = true;
                    Console.WriteLine($"[{i}] - {ogrenciler[i].Ad} {ogrenciler[i].Soyad} ({(ogrenciler[i].Not1 + ogrenciler[i].Not2 + ogrenciler[i].Final) / 3}) / Öğretmen: {ogrenciler[i].Ogretmen.Ad} {ogrenciler[i].Ogretmen.Soyad}");
                    Console.ReadKey();
                }
            }
            if (!bulunduMu)
            {
                Console.WriteLine("Öğrenci Bulunamamıştır!");
                Console.ReadKey(true);
            }
        }

        public void OgrenciSil(int ID)
        {
            try
            {
                ogrenciler.RemoveAt(ID);
            }
            catch (Exception)
            {
                Console.WriteLine("Hatalı Giriş");
                Console.ReadKey();
            }

        }

        public void OgrenciDurum(int ID)
        {
            try
            {
                if (ogrenciler[ID].Not1 + ogrenciler[ID].Not2 + ogrenciler[ID].Final / 3 >= 50)
                {
                    Console.WriteLine($"{ogrenciler[ID].Ad} {ogrenciler[ID].Soyad} - {(ogrenciler[ID].Not1 + ogrenciler[ID].Not2 + ogrenciler[ID].Final) / 3} not ortalaması ile öğrenci Geçmiştir");
                }
                else
                {
                    Console.WriteLine($"{ogrenciler[ID].Ad} {ogrenciler[ID].Soyad} - {(ogrenciler[ID].Not1 + ogrenciler[ID].Not2 + ogrenciler[ID].Final) / 3} not ortalaması ile öğrenci Kalmıştır");
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Hatalı Giriş");
                Console.ReadKey();
            }
        }
    }
}
