namespace BeaconDK.Models
{
    public class Odunc
    {
        public int Id { get; set; }
        public int KitapId { get; set; }
        public Kitap? Kitap { get; set; }
        public string KullaniciAdi { get; set; } = string.Empty;
        public DateTime OduncTarihi { get; set; }
        public DateTime? IadeTarihi { get; set; }
        public bool Iade { get; set; } = false;
    }
}