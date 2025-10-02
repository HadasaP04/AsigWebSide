using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsigWebSide.Models
{
    public class Pasatiempo
    {
        public int PasatiempoID { get; set; }
        public string Nombre { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public List<string> Imagenes { get; set; } = new List<string>();
    }

    public class PasatiempoImagen
    {
        public int ImagenID { get; set; }
        public int PasatiempoID { get; set; }
        public string UrlImagen { get; set; } = "";
    }
}
