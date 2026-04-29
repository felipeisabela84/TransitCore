using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRANSITCORE.MODELS1
{
    public class Assignation
    {
        public int Id { get; set; }
        public string Placa { get; set; }
        public string Conductor { get; set; }
        public string Ruta { get; set; }
        public string Usuario { get; set; }
        public DateTime FechaAsignacion { get; set; }
    }
}
