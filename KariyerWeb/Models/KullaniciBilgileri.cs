using System.Security.Cryptography.X509Certificates;
namespace KariyerWeb.Models
{
    public class KullaniciBilgileri
    {
        public int KullaniciID {  get; set; }
        public string KullaniciIsim {  get; set; }
        public int KullaniciSifre { get; set; }
        public string KullaniciYetki { get; set; }
    }
}
