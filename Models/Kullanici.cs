namespace IsaretDili.Models
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = "";
        public string Eposta { get; set; } = "";
        public string SifreHash { get; set; } = "";
        public DateTime KayitTarihi { get; set; } = DateTime.Now;

    }
}