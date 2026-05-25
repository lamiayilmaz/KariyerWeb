using System.Security.Cryptography.X509Certificates;
namespace KariyerWeb.Models
{
    public class KullaniciBasvuru
    {
        public int BasvuruID { get; set; }
        public int IlanFKID { get; set; }
        public int KullaniciFKID {  get; set; }
        public DateTime BasvuruTarihi { get; set; }
    }
}
