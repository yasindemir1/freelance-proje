namespace test01.Models
{
    public class Ihale
    {
            public int ID { get; set; }
            public string BASLİK { get; set; } = string.Empty;
            public string ACİKLAMA { get; set; } = string.Empty;
            public DateTime SONTEKLİFTARİHİ { get; set; }
            public string DURUM { get; set; } = "Acik";
            public DateTime OLUSTURMATARİHİ { get; set; } = DateTime.Now;
            public DateTime? GUNCELLEMETARİHİ { get; set; }
            public bool SİLİNDİMİ { get; set; } = false;
            public decimal BUTCE { get; set; }
    }
}

