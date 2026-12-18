using PolislikParkurTakip.Models;

namespace PolislikParkurTakip.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            SeedParkurEtaplari(context);
            SeedCezalar(context);
            SeedOgrenciler(context);
        }

        private static void SeedParkurEtaplari(AppDbContext context)
        {
            if (context.ParkurEtaplari.Any()) return;

            var etaplar = new List<ParkurEtap>
            {
                // Polislik (7 İstasyon)
                new ParkurEtap { Kurum = "Polislik", SiraNo = 1, EtapAdi = "Sıçrama Tahtası", Aciklama = "Sıçrama tahtasının sağ ve sol yanına çift ayakla 6 kez sıçrama yapılır.", CezaBilgisi = "Eksik sıçramada +2 sn ceza.", IdealSure = "4,0", ResimYolu = "/images/parkur/etap1.png" },
                new ParkurEtap { Kurum = "Polislik", SiraNo = 2, EtapAdi = "Lastik Etabı", Aciklama = "6 adet lastiğin her birinin içine basılarak geçilir.", CezaBilgisi = "Basılmayan lastik başına +2 sn ceza.", IdealSure = "3,5", ResimYolu = "/images/parkur/etap2.png" },
                new ParkurEtap { Kurum = "Polislik", SiraNo = 3, EtapAdi = "Ağırlık Taşıma", Aciklama = "İki eldeki ağırlıklarla dubaların etrafından dönülür.", CezaBilgisi = "Duba devirme/ağırlık düşürme +2 sn ceza.", IdealSure = "6,5", ResimYolu = "/images/parkur/etap3.png" },
                new ParkurEtap { Kurum = "Polislik", SiraNo = 4, EtapAdi = "Sağlık Topu", Aciklama = "İki sağlık topu arasında gidilip toplara çift elle dokunulur.", CezaBilgisi = "Dokunulmayan top için +2 sn ceza.", IdealSure = "5,5", ResimYolu = "/images/parkur/etap4.png" },
                new ParkurEtap { Kurum = "Polislik", SiraNo = 5, EtapAdi = "Takla Etabı", Aciklama = "Cimnastik minderi üzerinde öne düz takla atılır.", CezaBilgisi = "Nizami olmayan taklada +2 sn ceza.", IdealSure = "3,0", ResimYolu = "/images/parkur/etap5.png" },
                new ParkurEtap { Kurum = "Polislik", SiraNo = 6, EtapAdi = "Slalom Koşusu", Aciklama = "Slalom çubukları arasından zikzak çizerek koşulur.", CezaBilgisi = "Çubuk devirme/atlama +2 sn ceza.", IdealSure = "5,0", ResimYolu = "/images/parkur/etap6.png" },
                new ParkurEtap { Kurum = "Polislik", SiraNo = 7, EtapAdi = "Engel Geçişi", Aciklama = "Yüksek engelin üstünden atlanır, alçak engelin altından geçilir.", CezaBilgisi = "Engel düşürme/kural ihlali +2 sn ceza.", IdealSure = "4,5", ResimYolu = "/images/parkur/etap7.png" },

                // Jandarma (8 İstasyon)
                new ParkurEtap { Kurum = "Jandarma", SiraNo = 1, EtapAdi = "Sıçrama Tahtası", Aciklama = "Çift ayakla sıçrama tahtası üzerinden geçiş yapılır.", CezaBilgisi = "Çift ayak ihlali +2 sn ceza.", IdealSure = "4,0", ResimYolu = "/images/parkur/etap1.png" },
                new ParkurEtap { Kurum = "Jandarma", SiraNo = 2, EtapAdi = "Lastik Etabı", Aciklama = "6 adet lastik içine basarak hızlı geçiş yapılır.", CezaBilgisi = "Dışarı basma/atlama +2 sn ceza.", IdealSure = "3,5", ResimYolu = "/images/parkur/etap2.png" },
                new ParkurEtap { Kurum = "Jandarma", SiraNo = 3, EtapAdi = "Ağırlık Taşıma", Aciklama = "Ağırlık torbalarıyla duba dönüşü tamamlanır.", CezaBilgisi = "Ağırlık düşürme +2 sn ceza.", IdealSure = "6,5", ResimYolu = "/images/parkur/etap3.png" },
                new ParkurEtap { Kurum = "Jandarma", SiraNo = 4, EtapAdi = "Sağlık Topu", Aciklama = "Sağlık toplarına sırayla dokunulur.", CezaBilgisi = "Eksik dokunuş +2 sn ceza.", IdealSure = "5,5", ResimYolu = "/images/parkur/etap4.png" },
                new ParkurEtap { Kurum = "Jandarma", SiraNo = 5, EtapAdi = "Takla Etabı", Aciklama = "Minderde nizami öne düz takla atılır.", CezaBilgisi = "Nizami atmama +2 sn ceza.", IdealSure = "3,0", ResimYolu = "/images/parkur/etap5.png" },
                new ParkurEtap { Kurum = "Jandarma", SiraNo = 6, EtapAdi = "Slalom Koşusu", Aciklama = "Slalom çubukları etrafından dönülür.", CezaBilgisi = "Çubuk devirme +2 sn ceza.", IdealSure = "5,0", ResimYolu = "/images/parkur/etap6.png" },
                new ParkurEtap { Kurum = "Jandarma", SiraNo = 7, EtapAdi = "Engel Geçişi", Aciklama = "Üstten atlama ve alttan eğilerek geçme etabı.", CezaBilgisi = "Engel ihlali +2 sn ceza.", IdealSure = "4,5", ResimYolu = "/images/parkur/etap7.png" },
                new ParkurEtap { Kurum = "Jandarma", SiraNo = 8, EtapAdi = "Koordinasyon ve Bitiş Deparı", Aciklama = "Jandarmaya özel 8. etap denge ve bitiş deparı.", CezaBilgisi = "Hat ihlali +2 sn ceza.", IdealSure = "5,5", ResimYolu = "/images/parkur/etap8.png" },

                // TSK (MSÜ) FYT
                new ParkurEtap { Kurum = "TSK (MSÜ)", SiraNo = 1, EtapAdi = "400m Koşu", Aciklama = "Atletizm pistinde 400 metre koşu süresi ölçülür.", CezaBilgisi = "Kulvar/çıkış ihlali +2 sn ceza.", IdealSure = "60,0", ResimYolu = "/images/parkur/etap9.png" },
                new ParkurEtap { Kurum = "TSK (MSÜ)", SiraNo = 2, EtapAdi = "Mekik (1 Dakika)", Aciklama = "1 dakika içinde nizami mekik tekrar sayısı ölçülür.", CezaBilgisi = "Form bozulması +2 sn ceza.", IdealSure = "60,0", ResimYolu = "/images/parkur/etap10.png" },
                new ParkurEtap { Kurum = "TSK (MSÜ)", SiraNo = 3, EtapAdi = "Şınav (1 Dakika)", Aciklama = "1 dakika içinde nizami şınav tekrar sayısı ölçülür.", CezaBilgisi = "Form bozulması +2 sn ceza.", IdealSure = "60,0", ResimYolu = "/images/parkur/etap11.png" }
            };

            context.ParkurEtaplari.AddRange(etaplar);
            context.SaveChanges();
        }

        private static void SeedCezalar(AppDbContext context)
        {
            if (context.Cezalar.Any()) return;

            var cezalar = new List<Ceza>
            {
                // Polislik
                new Ceza { Kurum = "Polislik", CezaNedeni = "Engel geçişinde üstten/alttan kuralına uymama veya engeli düşürme", CezaSuresi = 2, Aciklama = "Engel çıtasını düşürme veya kural dışı geçiş." },
                new Ceza { Kurum = "Polislik", CezaNedeni = "Sağlık topuna dokunmama / eksik dokunma", CezaSuresi = 2, Aciklama = "Sağlık topuna çift elle dokunmama." },
                new Ceza { Kurum = "Polislik", CezaNedeni = "Sıçrama tahtasında çift ayak kuralını ihlal etme", CezaSuresi = 2, Aciklama = "Çift ayak 6 sıçrama kuralını ihlal etme." },
                new Ceza { Kurum = "Polislik", CezaNedeni = "Lastiklerden atlama veya dışarı basma", CezaSuresi = 2, Aciklama = "Lastik içine basmadan atlama." },
                new Ceza { Kurum = "Polislik", CezaNedeni = "Takla etabını nizami atmama", CezaSuresi = 2, Aciklama = "Minderde nizami öne takla atmama." },
                new Ceza { Kurum = "Polislik", CezaNedeni = "Ağırlık torbalarını düşürme", CezaSuresi = 2, Aciklama = "Ağırlıkları düşürme veya dubaya çarpma." },

                // Jandarma
                new Ceza { Kurum = "Jandarma", CezaNedeni = "Engel geçişinde üstten/alttan kuralına uymama veya engeli düşürme", CezaSuresi = 2, Aciklama = "Jandarma parkurunda engel ihlali." },
                new Ceza { Kurum = "Jandarma", CezaNedeni = "Sağlık topuna dokunmama / eksik dokunma", CezaSuresi = 2, Aciklama = "Sağlık topuna dokunmama." },
                new Ceza { Kurum = "Jandarma", CezaNedeni = "Sıçrama tahtasında çift ayak kuralını ihlal etme", CezaSuresi = 2, Aciklama = "Sıçrama tahtası kural ihlali." },
                new Ceza { Kurum = "Jandarma", CezaNedeni = "Lastiklerden atlama veya dışarı basma", CezaSuresi = 2, Aciklama = "Lastik dışına basma." },
                new Ceza { Kurum = "Jandarma", CezaNedeni = "Takla etabını nizami atmama", CezaSuresi = 2, Aciklama = "Takla minderi ihlali." },
                new Ceza { Kurum = "Jandarma", CezaNedeni = "Ağırlık torbalarını düşürme", CezaSuresi = 2, Aciklama = "Ağırlık torbasını düşürme." },
                new Ceza { Kurum = "Jandarma", CezaNedeni = "Koordinasyon ve bitiş deparı hat ihlali", CezaSuresi = 2, Aciklama = "8. etap hat ihlali." },

                // TSK (MSÜ)
                new Ceza { Kurum = "TSK (MSÜ)", CezaNedeni = "400m koşuda kulvar dışına çıkma veya hatalı çıkış", CezaSuresi = 2, Aciklama = "Atletizm pisti kulvar ihlali." },
                new Ceza { Kurum = "TSK (MSÜ)", CezaNedeni = "Mekik / Şınav etabında nizami form ihlali", CezaSuresi = 2, Aciklama = "Nizami tekrar formunu bozma." },
                new Ceza { Kurum = "TSK (MSÜ)", CezaNedeni = "FYT istasyon geçiş veya komut kuralını ihlal etme", CezaSuresi = 3, Aciklama = "Gözetmen komutuna uymama." }
            };

            context.Cezalar.AddRange(cezalar);
            context.SaveChanges();
        }

        private static void SeedOgrenciler(AppDbContext context)
        {
            if (context.Ogrenciler.Any()) return;

            var bugun = DateTime.Today;
            var ogrenciler = new List<Ogrenci>
            {
                new Ogrenci { AdSoyad = "Ahmet Yılmaz", Kurum = "Polislik (POMEM)", Cinsiyet = "Erkek", GuncelSure = 39.40, CezaSuresi = 0, HedefSure = 38.50, KayitTarihi = bugun.AddDays(-5) },
                new Ogrenci { AdSoyad = "Murat Demir", Kurum = "Polislik (POMEM)", Cinsiyet = "Erkek", GuncelSure = 46.80, CezaSuresi = 2, HedefSure = 44.00, KayitTarihi = bugun.AddDays(-4) },
                new Ogrenci { AdSoyad = "Emre Arslan", Kurum = "Polislik (PMYO)", Cinsiyet = "Erkek", GuncelSure = 44.20, CezaSuresi = 0, HedefSure = 42.00, KayitTarihi = bugun.AddDays(-3) },
                new Ogrenci { AdSoyad = "Caner Özkan", Kurum = "Jandarma (JSGA - JAMYO)", Cinsiyet = "Erkek", GuncelSure = 52.40, CezaSuresi = 2, HedefSure = 49.00, KayitTarihi = bugun.AddDays(-2) },
                new Ogrenci { AdSoyad = "Kaan Aktaş", Kurum = "TSK (MSÜ)", Cinsiyet = "Erkek", GuncelSure = 72.50, CezaSuresi = 0, HedefSure = 65.00, KayitTarihi = bugun.AddDays(-1) },

                // Fotoğraflı Kayıtlı Adaylar
                new Ogrenci { AdSoyad = "Emine Aksoy", Kurum = "Jandarma (JSGA - JAMYO)", Cinsiyet = "Kadın", GuncelSure = 43.00, CezaSuresi = 2, HedefSure = 39.00, ResimYolu = "/images/c6b44ec5-3edd-4962-a3f3-bcdb5b44376b_emine_aksoy.jpg", KayitTarihi = bugun },
                new Ogrenci { AdSoyad = "Zeynep Aksoy", Kurum = "TSK (MSÜ)", Cinsiyet = "Kadın", GuncelSure = 116.00, CezaSuresi = 0, HedefSure = 90.00, ResimYolu = "/images/2993b5b6-33f4-49d5-a91e-436c12070a85_zeynep_aksoy.jpg", KayitTarihi = bugun },
                new Ogrenci { AdSoyad = "Ayşe Kutlucan", Kurum = "TSK (MSÜ)", Cinsiyet = "Kadın", GuncelSure = 95.00, CezaSuresi = 0, HedefSure = 75.00, ResimYolu = "/images/0845eadf-a18e-401f-a27b-99c7e9f13d71_ayse_kutlucan.jpg", KayitTarihi = bugun },
                new Ogrenci { AdSoyad = "Ekrem Doğan", Kurum = "Polislik (POMEM)", Cinsiyet = "Erkek", GuncelSure = 43.00, CezaSuresi = 0, HedefSure = 38.00, ResimYolu = "/images/7fcd2a2b-0374-4f1d-997e-6fd6d8969245_ekrem_dogan.jpg", KayitTarihi = bugun },
                new Ogrenci { AdSoyad = "Eren Karakoca", Kurum = "Polislik (PMYO)", Cinsiyet = "Erkek", GuncelSure = 40.00, CezaSuresi = 0, HedefSure = 38.00, ResimYolu = "/images/29a34465-a67c-49c4-814c-5b4217f7c2bb_eren_karakoca.jpg", KayitTarihi = bugun },
                new Ogrenci { AdSoyad = "Ali Alperen Deniz", Kurum = "Jandarma (Uzman Erbaş)", Cinsiyet = "Erkek", GuncelSure = 65.00, CezaSuresi = 4, HedefSure = 55.00, ResimYolu = "/images/e64b7c06-6ee0-4190-a61c-d47507c1edf0_ali_alperen_deniz.jpg", KayitTarihi = bugun }
            };

            context.Ogrenciler.AddRange(ogrenciler);
            context.SaveChanges();
        }
    }
}
