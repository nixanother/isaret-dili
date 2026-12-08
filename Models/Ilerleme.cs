namespace IsaretDili.Models
{
    public class Ilerleme
    {
        public int Id {get; set;}
        public int KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }
        public int KelimeId { get; set; }
        public Kelime? Kelime { get; set; }
        public int DogruSayisi {get; set;}
        public int YanlisSayisi {get; set;}
        public DateTime SonGuncellemeTarihi {get; set;} = DateTime.Now;

        

    }
}