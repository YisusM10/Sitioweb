using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SitioWeb.Models
{
    public class Abuelos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string FotoUrl { get; set; }
        public int IdInformacionPersonal { get; set; }
    }
}
