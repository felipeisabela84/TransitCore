using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TRANSITCORE.DAL;
using TRANSITCORE.MODELS;
using TRANSITCORE.MODELS1;

namespace TRANSITCORE.BLL
{
    public class AssignationService
    {
        private AssignationRepository repo = new AssignationRepository();

        public List<Driver> GetConductoresDisponibles() => repo.GetConductoresDisponibles();
        public List<Bus> GetBusesDisponibles() => repo.GetBusesDisponibles();
        public List<Route> GetRutasDisponibles() => repo.GetRutasDisponibles();

        public void CrearAsignacion(int bus, int driver, int ruta, int usuario)
            => repo.CrearAsignacion(bus, driver, ruta, usuario);

        public List<Assignation> ObtenerAsignaciones()
            => repo.ObtenerAsignaciones();

        public void FinalizarAsignacion(int id)
            => repo.FinalizarAsignacion(id);
    }
}
