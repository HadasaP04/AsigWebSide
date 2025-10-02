using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsigWebSide.Models
{
    public class SerieAnime
    {
        public int SerieID { get; set; }
        public string Nombre { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public string CaratulaUrl { get; set; } = "";
        public string TrailerYouTubeUrl { get; set; } = "";
    }
}
