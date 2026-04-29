using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRANSITCORE.MODELS
{
    public class Driver
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string LicenciaNumero { get; set; }
        public string LicenciaClase { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public string Cedula { get; set; }
        public int Experiencia { get; set; }
        public string Estado { get; set; }
    }
}
