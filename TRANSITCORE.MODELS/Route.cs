using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRANSITCORE.MODELS
{
    public class Route
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Origen { get; set; }
        public string Destino { get; set; }
        public double Distancia { get; set; }
        public string Horario { get; set; }
        public int Duracion { get; set; }
        public string Estado { get; set; }
    }
}
