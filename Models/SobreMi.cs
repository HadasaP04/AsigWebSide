using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsigWebSide.Models
{
    public class SobreMi
    {
        public int PersonaID { get; set; }
        public string Nombre { get; set; } = "";
        public string Apellido { get; set; } = "";
        public DateTime FechaNacimiento { get; set; }
        public string DescripcionPerfil { get; set; } = ""; 
        public string ImagenPrinURL { get; set; } = ""; 
        public string ImagenSecURL { get; set; } = ""; 
    }

    public class LineaTiempo
    {
        public int EventoID { get; set; }
        public string Fecha { get; set; } = "";
        public string Titulo { get; set; } = "";
        public string Descripcion { get; set; } = "";
    }

    public class SocialLink
    {
        public int SocialID { get; set; }
        public string Plataforma { get; set; } = "";
        public string Url { get; set; } = "";
        public string IconoUrl { get; set; } = "";
    }

    public class Familia
    {
        public int FamiliarID { get; set; }
        public int PersonaID { get; set; }
        public string Nombre { get; set; } = "";
        public string Apellido { get; set; } = "";
        public string Relacion { get; set; } = "";
        public string ImagenMiniatura { get; set; } = "";
        public string DescripcionFam { get; set; } = "";
    }
}
