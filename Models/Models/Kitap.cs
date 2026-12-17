namespace BeaconDK.Models
{
    public class Kitap
    {
        public int Id { get; set; }
        public string Baslik { get; set; } = string.Empty;
        public string Yazar { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int YayinYili { get; set; }
        public int StokAdedi { get; set; }
        public string Kategori { get; set; } = string.Empty;
    }
}