using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace test01.Models
{
    [Table("Kullanicilar")]
    public class kullanici
    {
        [Key]
        [Column("Id")]
        public int kullaniciID { get; set; }
        public string kullaniciAd { get; set; }
        public string sifre { get; set; }
        public string Role { get; set; } = "User";
    }
}
