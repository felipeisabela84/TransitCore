using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRANSITCORE.MODELS
{
    public class Assignment
    {
            public int Id { get; set; }
            public int AutobusId { get; set; }
            public int ConductorId { get; set; }
            public int RutaId { get; set; }
            public DateTime FechaAsignacion { get; set; }
    }
}
