namespace test01.Models
{
    public class Teklif
    {
        public int Id { get; set; }
        public int IhaleId { get; set; }
        public string KullaniciAd { get; set; } = string.Empty;
        public decimal TeklifTutari { get; set; }
        public string Durum { get; set; } = "Bekliyor";
        public DateTime Tarih { get; set; } = DateTime.Now;


    }
}
