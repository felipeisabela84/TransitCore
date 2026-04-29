using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TRANSITCORE.DAL;
using TRANSITCORE.MODELS;

namespace TRANSITCORE.BLLN
{
    public class DriverService
    {

            private DriverRepository repo = new DriverRepository();

            public List<Driver> ObtenerConductores() => repo.ObtenerConductores();
            public Driver ObtenerConductorPorId(int id)
            {
                return repo.ObtenerConductorPorId(id);
            } 
            public List<Driver> ObtenerConductoresPorEstado(string estado)
            {
                return repo.ObtenerConductoresPorEstado(estado);
            }
            public void CrearConductor(Driver d) => repo.CrearConductor(d);
            public void ActualizarConductor(Driver d) => repo.ActualizarConductor(d);
            public void EliminarConductor(int id) => repo.EliminarConductor(id);
        }
    
}
