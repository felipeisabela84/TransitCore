using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using TRANSITCORE.MODELS;
using TRANSITCORE.MODELS1;

namespace TRANSITCORE.DAL
{
    public class AssignationRepository
    {
        private ConexionDB conexion = new ConexionDB();

        public List<Driver> GetConductoresDisponibles()
        {
            List<Driver> lista = new List<Driver>();

            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_ConductoresDisponibles", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Driver
                    {
                        Id = (int)reader["Id"],
                        Nombre = reader["Nombre"].ToString()
                    });
                }
            }

            return lista;
        }

        public List<Bus> GetBusesDisponibles()
        {
            List<Bus> lista = new List<Bus>();

            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_BusesDisponibles", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Bus
                    {
                        Id = (int)reader["Id"],
                        Placa = reader["Placa"].ToString()
                    });
                }
            }

            return lista;
        }

        public List<Route> GetRutasDisponibles()
        {
            List<Route> lista = new List<Route>();

            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_RutasDisponibles", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Route
                    {
                        Id = (int)reader["Id"],
                        Nombre = reader["Nombre"].ToString()
                    });
                }
            }

            return lista;
        }

        public void CrearAsignacion(int busId, int conductorId, int rutaId, int usuarioId)
        {
            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarAsignacion", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AutobusId", busId);
                cmd.Parameters.AddWithValue("@ConductorId", conductorId);
                cmd.Parameters.AddWithValue("@RutaId", rutaId);
                cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Assignation> ObtenerAsignaciones()
        {
            List<Assignation> lista = new List<Assignation>();

            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_ObtenerAsignaciones", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Assignation
                    {
                        Id = (int)reader["Id"],
                        Placa = reader["Placa"].ToString(),
                        Conductor = reader["Conductor"].ToString(),
                        Ruta = reader["Ruta"].ToString(),
                        Usuario = reader["Usuario"].ToString(),
                        FechaAsignacion = Convert.ToDateTime(reader["FechaAsignacion"])
                    });
                }
            }

            return lista;
        }

        public void FinalizarAsignacion(int id)
        {
            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_FinalizarAsignacion", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}