using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using TRANSITCORE.MODELS;

namespace TRANSITCORE.DAL
{
    public class RouteRepository
    {
        private ConexionDB conexion = new ConexionDB();

        public List<Route> ObtenerRutas()
        {
            List<Route> lista = new List<Route>();

            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_ObtenerRutas", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Route
                    {
                        Id = (int)reader["Id"],
                        Nombre = reader["Nombre"].ToString(),
                        Origen = reader["Origen"].ToString(),
                        Destino = reader["Destino"].ToString(),
                        Distancia = Convert.ToDouble(reader["Distancia"]),
                        Duracion = Convert.ToInt32(reader["Duracion"]),
                        Horario = reader["Horario"].ToString(),
                        Estado = reader["Estado"].ToString()
                    });
                }
            }

            return lista;
        }

        public void CrearRuta(Route ruta)
        {
            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarRuta", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombre", ruta.Nombre);
                cmd.Parameters.AddWithValue("@Origen", ruta.Origen);
                cmd.Parameters.AddWithValue("@Destino", ruta.Destino);
                cmd.Parameters.AddWithValue("@Distancia", ruta.Distancia);
                cmd.Parameters.AddWithValue("@Duracion", ruta.Duracion);
                cmd.Parameters.AddWithValue("@Horario", ruta.Horario);
                cmd.Parameters.AddWithValue("@Estado", ruta.Estado);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ActualizarRuta(Route ruta)
        {
            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_ActualizarRuta", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", ruta.Id);
                cmd.Parameters.AddWithValue("@Nombre", ruta.Nombre);
                cmd.Parameters.AddWithValue("@Origen", ruta.Origen);
                cmd.Parameters.AddWithValue("@Destino", ruta.Destino);
                cmd.Parameters.AddWithValue("@Distancia", ruta.Distancia);
                cmd.Parameters.AddWithValue("@Duracion", ruta.Duracion);
                cmd.Parameters.AddWithValue("@Horario", ruta.Horario);
                cmd.Parameters.AddWithValue("@Estado", ruta.Estado);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarRuta(int id)
        {
            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarRuta", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public Route ObtenerRutaPorId(int id)
        {
            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_BuscarRutaPorId", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Route
                    {
                        Id = (int)reader["Id"],
                        Nombre = reader["Nombre"].ToString(),
                        Origen = reader["Origen"].ToString(),
                        Destino = reader["Destino"].ToString(),
                        Distancia = Convert.ToDouble(reader["Distancia"]),
                        Duracion = Convert.ToInt32(reader["Duracion"]),
                        Horario = reader["Horario"].ToString(),
                        Estado = reader["Estado"].ToString()
                    };
                }

                return null;
            }
        }

        public List<Route> ObtenerRutaPorEstado(string estado)
        {
            List<Route> lista = new List<Route>();

            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_BuscarRutaPorEstado", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Estado", estado);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Route
                    {
                        Id = (int)reader["Id"],
                        Nombre = reader["Nombre"].ToString(),
                        Origen = reader["Origen"].ToString(),
                        Destino = reader["Destino"].ToString(),
                        Distancia = Convert.ToDouble(reader["Distancia"]),
                        Duracion = Convert.ToInt32(reader["Duracion"]),
                        Horario = reader["Horario"].ToString(),
                        Estado = reader["Estado"].ToString()
                    });
                }
            }

            return lista;
        }
    }
}