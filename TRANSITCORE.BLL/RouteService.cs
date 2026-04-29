using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TRANSITCORE.DAL;
using TRANSITCORE.MODELS;

namespace TRANSITCORE.BLL
{
  
    public class RouteService
    {
        private RouteRepository repo = new RouteRepository();

        public List<Route> ObtenerRutas() => repo.ObtenerRutas();
        public void CrearRuta(Route r) => repo.CrearRuta(r);
        public void ActualizarRuta(Route r) => repo.ActualizarRuta(r);
        public void EliminarRuta(int id) => repo.EliminarRuta(id);
        public Route ObtenerRutaPorId(int id)
        {
            return repo.ObtenerRutaPorId(id);
        }

        public List<Route> ObtenerRutaPorEstado(string estado)
        {
            return repo.ObtenerRutaPorEstado(estado);
        }
    }
}
