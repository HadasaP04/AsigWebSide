using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsigWebSide.Models
{
    public class Youtuber
    {
        public int YoutuberID { get; set; }
        public string NombreCanal { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public string UrlCanal { get; set; } = "";
        public string LogoUrl { get; set; } = "";
        public string LogoLocal { get; set; } = "";
    }
}
