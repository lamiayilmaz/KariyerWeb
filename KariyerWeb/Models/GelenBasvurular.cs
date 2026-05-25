using System.Security.Cryptography.X509Certificates;
namespace KariyerWeb.Models
{
    public class GelenBasvurular
    {
       public int GelenBaşvurularID { get; set; }
       public int IlanFKID { get; set; }
       public int BasvuruFKID { get; set; }

    }
}
