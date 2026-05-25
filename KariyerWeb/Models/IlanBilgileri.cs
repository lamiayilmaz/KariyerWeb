using System.Security.Cryptography.X509Certificates;
namespace KariyerWeb.Models
{
    public class IlanBilgileri
    {
        public int IlanID { get; set; }
        public int KullaniciFKID { get; set; }
        public string IlanBaslik { get; set; }
        public string IlanAciklama { get; set; }
        public string IlanYer { get; set; }
        public string IlanOzellik { get; set; }
        public string IlanPozisyon { get; set; }
        public string IlanSektor { get; set; }
        public string IlanDepartman { get; set; }
        public string IlanSehir { get; set; }
        public string IlanIlce { get; set; }

    }
}
