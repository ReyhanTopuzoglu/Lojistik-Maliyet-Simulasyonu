using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojistikSimulasyonu
{
    public enum GonderiTipi
    {
        StandartKargo,
        TehlikeliMadde,
        SogukZincir,
        KirilabilirEsya
    }

    public enum Incoterms
    {
        EXW,
        FOB,
        CIF,
        DDP
    }

    public enum UrunKategorisi
    {
        Tekstil,
        Elektronik,
        Gida,
        Kimyasal,
        Otomotiv
    }

    public enum OzelDegerTuru
    {
        Yok,
        SogutmaDerecesi_C,
        TehlikeSinifi_ADR,
        SigortaCarpani
    }

    public interface IHesaplanabilir
    {
        SimulasyonSonucu Hesapla(Gonderi g);
    }

    public interface IRaporlanabilir
    {
        string RaporSatiriGetir();
    }

    public class LojistikKuralHatasi : Exception
    {
        public LojistikKuralHatasi(string mesaj) : base(mesaj) { }
    }

    public abstract class Gonderi : IRaporlanabilir
    {
        private string _id;
        private double _agirlikKg;
        private decimal _malBedeliTL;
        private double _enCm;
        private double _boyCm;
        private double _yukseklikCm;
        private double _mesafeKm;

        public string Id
        {
            get { return _id; }
            private set { _id = value; }
        }

        public abstract GonderiTipi Tip { get; }
        public Incoterms Incoterm { get; set; }
        public UrunKategorisi Kategori { get; set; }
        public OzelDegerTuru OzelTur { get; set; }
        public double OzelDeger { get; set; }

        public double AgirlikKg
        {
            get { return _agirlikKg; }
            set
            {
                if (value <= 0) throw new LojistikKuralHatasi("Ağırlık 0'dan büyük olmalıdır.");
                _agirlikKg = value;
            }
        }

        public decimal MalBedeliTL
        {
            get { return _malBedeliTL; }
            set
            {
                if (value <= 0) throw new LojistikKuralHatasi("Mal bedeli 0'dan büyük olmalıdır.");
                _malBedeliTL = value;
            }
        }

        public double EnCm
        {
            get { return _enCm; }
            set
            {
                if (value <= 0) throw new LojistikKuralHatasi("En değeri 0'dan büyük olmalıdır.");
                _enCm = value;
            }
        }

        public double BoyCm
        {
            get { return _boyCm; }
            set
            {
                if (value <= 0) throw new LojistikKuralHatasi("Boy değeri 0'dan büyük olmalıdır.");
                _boyCm = value;
            }
        }

        public double YukseklikCm
        {
            get { return _yukseklikCm; }
            set
            {
                if (value <= 0) throw new LojistikKuralHatasi("Yükseklik değeri 0'dan büyük olmalıdır.");
                _yukseklikCm = value;
            }
        }

        public double MesafeKm
        {
            get { return _mesafeKm; }
            set
            {
                if (value <= 0) throw new LojistikKuralHatasi("Mesafe 0'dan büyük olmalıdır.");
                _mesafeKm = value;
            }
        }

        protected Gonderi()
        {
            Id = Guid.NewGuid().ToString().Substring(0, 6).ToUpper();
        }

        public double Desi => (EnCm * BoyCm * YukseklikCm) / 3000.0;
        public double UcretlendirilenAgirlik => Math.Max(AgirlikKg, Desi);

        public decimal SigortaKatsayisi => OzelTur == OzelDegerTuru.SigortaCarpani ? (decimal)OzelDeger : 1m;

        public virtual bool HavayoluylaTasinabilir => true;

        public abstract decimal EkHizmetUcretiHesapla();

        public virtual void Dogrula()
        {
            if (OzelTur == OzelDegerTuru.SigortaCarpani && OzelDeger <= 0)
                throw new LojistikKuralHatasi("Sigorta çarpanı 0'dan büyük olmalıdır.");
        }

        public string RaporSatiriGetir()
        {
            return $"Gönderi ID: {Id} | Tip: {Tip} | Kategori: {Kategori} | Incoterm: {Incoterm}\n" +
                   $"Gerçek Ağırlık: {AgirlikKg:N2} kg | Desi: {Desi:N2} | Esas Ağırlık: {UcretlendirilenAgirlik:N2} kg";
        }
    }

    public class StandartGonderi : Gonderi
    {
        public override GonderiTipi Tip => GonderiTipi.StandartKargo;

        public override decimal EkHizmetUcretiHesapla() => 0m;
    }

    public class KirilabilirGonderi : Gonderi
    {
        public override GonderiTipi Tip => GonderiTipi.KirilabilirEsya;

        public override decimal EkHizmetUcretiHesapla() => 850m;
    }

    public class SogukZincirGonderisi : Gonderi
    {
        public override GonderiTipi Tip => GonderiTipi.SogukZincir;

        public override decimal EkHizmetUcretiHesapla() => 1500m + (decimal)Math.Abs(OzelDeger) * 40m;

        public override void Dogrula()
        {
            base.Dogrula();
            if (OzelTur != OzelDegerTuru.SogutmaDerecesi_C)
                throw new LojistikKuralHatasi("Soğuk zincir gönderisi için Özel Değer olarak 'SogutmaDerecesi_C' seçilmelidir.");
        }
    }

    public class TehlikeliMaddeGonderisi : Gonderi
    {
        public override GonderiTipi Tip => GonderiTipi.TehlikeliMadde;

        public override bool HavayoluylaTasinabilir => OzelDeger < 5;

        public override decimal EkHizmetUcretiHesapla() => 2200m + (decimal)OzelDeger * 300m;

        public override void Dogrula()
        {
            base.Dogrula();
            if (OzelTur != OzelDegerTuru.TehlikeSinifi_ADR)
                throw new LojistikKuralHatasi("Tehlikeli madde için Özel Değer olarak 'TehlikeSinifi_ADR' seçilmelidir.");
            if (OzelDeger < 1 || OzelDeger > 9)
                throw new LojistikKuralHatasi("ADR tehlike sınıfı 1 ile 9 arasında olmalıdır.");
        }
    }

    public class SimulasyonSonucu : IRaporlanabilir
    {
        private decimal _navlunUcreti;
        private decimal _gumrukVergisi;
        private decimal _sigortaUcreti;
        private decimal _ekHizmetUcreti;
        private int _tahminiGun;

        public string ModAdi { get; set; }

        public decimal NavlunUcreti
        {
            get { return _navlunUcreti; }
            set { _navlunUcreti = NegatifOlamaz(value, "NavlunUcreti"); }
        }

        public decimal GumrukVergisi
        {
            get { return _gumrukVergisi; }
            set { _gumrukVergisi = NegatifOlamaz(value, "GumrukVergisi"); }
        }

        public decimal SigortaUcreti
        {
            get { return _sigortaUcreti; }
            set { _sigortaUcreti = NegatifOlamaz(value, "SigortaUcreti"); }
        }

        public decimal EkHizmetUcreti
        {
            get { return _ekHizmetUcreti; }
            set { _ekHizmetUcreti = NegatifOlamaz(value, "EkHizmetUcreti"); }
        }

        public decimal ToplamMaliyet => NavlunUcreti + GumrukVergisi + SigortaUcreti + EkHizmetUcreti;

        public int TahminiGun
        {
            get { return _tahminiGun; }
            set
            {
                if (value <= 0) throw new LojistikKuralHatasi("Tahmini gün 0'dan büyük olmalıdır.");
                _tahminiGun = value;
            }
        }

        public string Aciklama { get; set; }

        private static decimal NegatifOlamaz(decimal deger, string alan)
        {
            if (deger < 0) throw new LojistikKuralHatasi($"{alan} negatif olamaz.");
            return deger;
        }

        public string RaporSatiriGetir()
        {
            return $"{ModAdi} | Toplam: {ToplamMaliyet:N2} TL | Süre: {TahminiGun} Gün";
        }
    }

    public abstract class TasimaModu : IHesaplanabilir
    {
        private decimal _kmBirimUcreti;
        private decimal _kgBirimUcreti;

        public string ModAdi { get; protected set; }

        protected decimal KmBirimUcreti
        {
            get { return _kmBirimUcreti; }
            set
            {
                if (value <= 0) throw new LojistikKuralHatasi("Km birim ücreti 0'dan büyük olmalıdır.");
                _kmBirimUcreti = value;
            }
        }

        protected decimal KgBirimUcreti
        {
            get { return _kgBirimUcreti; }
            set
            {
                if (value <= 0) throw new LojistikKuralHatasi("Kg birim ücreti 0'dan büyük olmalıdır.");
                _kgBirimUcreti = value;
            }
        }

        public abstract SimulasyonSonucu Hesapla(Gonderi g);

        protected decimal GumrukOraniGetir(UrunKategorisi kategori)
        {
            switch (kategori)
            {
                case UrunKategorisi.Tekstil: return 0.12m;
                case UrunKategorisi.Elektronik: return 0.20m;
                case UrunKategorisi.Gida: return 0.08m;
                case UrunKategorisi.Kimyasal: return 0.18m;
                case UrunKategorisi.Otomotiv: return 0.15m;
                default: return 0.10m;
            }
        }

        protected decimal IncotermGumrukCarpani(Incoterms incoterm)
        {
            switch (incoterm)
            {
                case Incoterms.EXW: return 0.0m;
                case Incoterms.FOB: return 0.25m;
                case Incoterms.CIF: return 0.50m;
                case Incoterms.DDP: return 1.0m;
                default: return 1.0m;
            }
        }
    }

    public class KarayoluModu : TasimaModu
    {
        public KarayoluModu()
        {
            ModAdi = "Karayolu (TIR)";
            KmBirimUcreti = 14.5m;
            KgBirimUcreti = 3.2m;
        }

        public override SimulasyonSonucu Hesapla(Gonderi g)
        {
            decimal navlun = ((decimal)g.MesafeKm * KmBirimUcreti) + ((decimal)g.UcretlendirilenAgirlik * KgBirimUcreti);
            decimal gumruk = g.MalBedeliTL * GumrukOraniGetir(g.Kategori) * IncotermGumrukCarpani(g.Incoterm);
            decimal sigorta = g.MalBedeliTL * 0.008m * g.SigortaKatsayisi;
            decimal ek = g.EkHizmetUcretiHesapla();
            int gun = Math.Max(1, (int)Math.Ceiling(g.MesafeKm / 650.0));

            return new SimulasyonSonucu
            {
                ModAdi = ModAdi,
                NavlunUcreti = Math.Round(navlun, 2),
                GumrukVergisi = Math.Round(gumruk, 2),
                SigortaUcreti = Math.Round(sigorta, 2),
                EkHizmetUcreti = Math.Round(ek, 2),
                TahminiGun = gun,
                Aciklama = "Kapıdan kapıya esnek teslimat."
            };
        }
    }

    public class DenizyoluModu : TasimaModu
    {
        public DenizyoluModu()
        {
            ModAdi = "Denizyolu (Konteyner)";
            KmBirimUcreti = 4.2m;
            KgBirimUcreti = 1.1m;
        }

        public override SimulasyonSonucu Hesapla(Gonderi g)
        {
            if (g.MesafeKm < 200)
                throw new LojistikKuralHatasi("Denizyolu taşımacılığı 200 km altı mesafelerde uygun değildir.");

            decimal navlun = ((decimal)g.MesafeKm * KmBirimUcreti) + ((decimal)g.UcretlendirilenAgirlik * KgBirimUcreti) + 2500m;
            decimal gumruk = g.MalBedeliTL * GumrukOraniGetir(g.Kategori) * IncotermGumrukCarpani(g.Incoterm);
            decimal sigorta = g.MalBedeliTL * 0.012m * g.SigortaKatsayisi;
            decimal ek = g.EkHizmetUcretiHesapla();
            int gun = Math.Max(4, (int)Math.Ceiling(g.MesafeKm / 350.0) + 3);

            return new SimulasyonSonucu
            {
                ModAdi = ModAdi,
                NavlunUcreti = Math.Round(navlun, 2),
                GumrukVergisi = Math.Round(gumruk, 2),
                SigortaUcreti = Math.Round(sigorta, 2),
                EkHizmetUcreti = Math.Round(ek, 2),
                TahminiGun = gun,
                Aciklama = "Yüksek tonaj ve uzun mesafede en ekonomik."
            };
        }
    }

    public class HavayoluModu : TasimaModu
    {
        public HavayoluModu()
        {
            ModAdi = "Havayolu (Kargo Uçağı)";
            KmBirimUcreti = 38.0m;
            KgBirimUcreti = 16.5m;
        }

        public override SimulasyonSonucu Hesapla(Gonderi g)
        {
            if (!g.HavayoluylaTasinabilir)
                throw new LojistikKuralHatasi("Yüksek ADR sınıflı tehlikeli maddeler havayolu ile taşınamaz.");

            decimal navlun = ((decimal)g.MesafeKm * KmBirimUcreti) + ((decimal)g.UcretlendirilenAgirlik * KgBirimUcreti);
            decimal gumruk = g.MalBedeliTL * GumrukOraniGetir(g.Kategori) * IncotermGumrukCarpani(g.Incoterm);
            decimal sigorta = g.MalBedeliTL * 0.005m * g.SigortaKatsayisi;
            decimal ek = g.EkHizmetUcretiHesapla();
            int gun = Math.Max(1, (int)Math.Ceiling(g.MesafeKm / 4000.0));

            return new SimulasyonSonucu
            {
                ModAdi = ModAdi,
                NavlunUcreti = Math.Round(navlun, 2),
                GumrukVergisi = Math.Round(gumruk, 2),
                SigortaUcreti = Math.Round(sigorta, 2),
                EkHizmetUcreti = Math.Round(ek, 2),
                TahminiGun = gun,
                Aciklama = "Acil ve yüksek değerli yükler için en hızlı çözüm."
            };
        }
    }

    public class DemiryoluModu : TasimaModu
    {
        public DemiryoluModu()
        {
            ModAdi = "Demiryolu (Vagon)";
            KmBirimUcreti = 7.8m;
            KgBirimUcreti = 2.0m;
        }

        public override SimulasyonSonucu Hesapla(Gonderi g)
        {
            decimal navlun = ((decimal)g.MesafeKm * KmBirimUcreti) + ((decimal)g.UcretlendirilenAgirlik * KgBirimUcreti) + 900m;
            decimal gumruk = g.MalBedeliTL * GumrukOraniGetir(g.Kategori) * IncotermGumrukCarpani(g.Incoterm);
            decimal sigorta = g.MalBedeliTL * 0.007m * g.SigortaKatsayisi;
            decimal ek = g.EkHizmetUcretiHesapla();
            int gun = Math.Max(2, (int)Math.Ceiling(g.MesafeKm / 500.0) + 1);

            return new SimulasyonSonucu
            {
                ModAdi = ModAdi,
                NavlunUcreti = Math.Round(navlun, 2),
                GumrukVergisi = Math.Round(gumruk, 2),
                SigortaUcreti = Math.Round(sigorta, 2),
                EkHizmetUcreti = Math.Round(ek, 2),
                TahminiGun = gun,
                Aciklama = "Dengeli maliyet ve düşük karbon ayak izi."
            };
        }
    }

    public class LojistikYoneticisi
    {
        private readonly List<TasimaModu> _modlar;
        private readonly List<Gonderi> _kayitliHavuz;
        private readonly Dictionary<GonderiTipi, Func<Gonderi>> _gonderiUreticileri;

        public IReadOnlyList<Gonderi> KayitliHavuz => _kayitliHavuz.AsReadOnly();

        public LojistikYoneticisi()
        {
            _modlar = new List<TasimaModu>
            {
                new KarayoluModu(),
                new DenizyoluModu(),
                new HavayoluModu(),
                new DemiryoluModu()
            };
            _kayitliHavuz = new List<Gonderi>();
            _gonderiUreticileri = new Dictionary<GonderiTipi, Func<Gonderi>>
            {
                { GonderiTipi.StandartKargo, () => new StandartGonderi() },
                { GonderiTipi.TehlikeliMadde, () => new TehlikeliMaddeGonderisi() },
                { GonderiTipi.SogukZincir, () => new SogukZincirGonderisi() },
                { GonderiTipi.KirilabilirEsya, () => new KirilabilirGonderi() }
            };
        }

        public Gonderi GonderiOlustur(GonderiTipi tip)
        {
            return _gonderiUreticileri[tip]();
        }

        public void HavuzaEkle(Gonderi g)
        {
            if (g == null) throw new LojistikKuralHatasi("Havuza boş gönderi eklenemez.");
            g.Dogrula();
            _kayitliHavuz.Add(g);
        }

        public SimulasyonSonucu EnEkonomikMod(List<SimulasyonSonucu> sonuclar)
        {
            return sonuclar.OrderBy(x => x.ToplamMaliyet).First();
        }

        public SimulasyonSonucu EnHizliMod(List<SimulasyonSonucu> sonuclar)
        {
            return sonuclar.OrderBy(x => x.TahminiGun).First();
        }

        public (List<SimulasyonSonucu> sonuclar, List<string> uyarilar) TumModlariKarsilastir(Gonderi g)
        {
            g.Dogrula();
            var sonuclar = new List<SimulasyonSonucu>();
            var uyarilar = new List<string>();

            foreach (var mod in _modlar)
            {
                try
                {
                    sonuclar.Add(mod.Hesapla(g));
                }
                catch (LojistikKuralHatasi ex)
                {
                    uyarilar.Add($"[{mod.ModAdi}] {ex.Message}");
                }
            }

            return (sonuclar, uyarilar);
        }
    }
}