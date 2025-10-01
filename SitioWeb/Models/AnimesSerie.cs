using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SitioWeb.Models
{
    public class AnimesSerie
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string PortadaUrl { get; set; }
        public string TrailerUrl { get; set; }
    }
}
