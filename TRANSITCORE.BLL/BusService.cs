using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TRANSITCORE.DAL;
using TRANSITCORE.MODELS;

namespace TRANSITCORE.BLL
{
        public class BusService
        {
            private readonly BusRepository repo = new BusRepository();

            public void CrearBus(Bus bus)
            {
                repo.Insertar(bus);
            }

            public List<Bus> ObtenerBuses()
            {
                return repo.ObtenerTodos();
            }

            public void ActualizarBus(Bus bus)
            {
                repo.Actualizar(bus);
            }

            public void EliminarBus(int id)
            {
                repo.Eliminar(id);
            }
            public Bus ObtenerPorId(int id)
            {
                return repo.ObtenerPorId(id);
            }

            public List<Bus> ObtenerPorEstado(string estado)
            {
                return repo.ObtenerPorEstado(estado);
        }
    }
    
}
