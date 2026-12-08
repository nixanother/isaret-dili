namespace IsaretDili.Models
{
    public class Kelime
    {
        public int Id {get; set;}
        public string Ad { get; set; } = "";
        public string Video {get;set;} = "";
        public int KategoriId { get; set; }
        public Kategori? Kategori { get; set; }

    }
}