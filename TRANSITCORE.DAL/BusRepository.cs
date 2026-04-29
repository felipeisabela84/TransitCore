using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using TRANSITCORE.MODELS;

namespace TRANSITCORE.DAL
{

    public class BusRepository
    {
        private readonly ConexionDB conexion = new ConexionDB();


        public void Insertar(Bus bus)
        {
            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarAutobus", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Marca", bus.Marca);
                cmd.Parameters.AddWithValue("@Modelo", bus.Modelo);
                cmd.Parameters.AddWithValue("@Placa", bus.Placa);
                cmd.Parameters.AddWithValue("@Anio", bus.Anio);
                cmd.Parameters.AddWithValue("@Color", bus.Color);
                cmd.Parameters.AddWithValue("@Estado", bus.Estado);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Bus> ObtenerTodos()
        {
            List<Bus> lista = new List<Bus>();

            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_ObtenerAutobuses", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Bus
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Marca = reader["Marca"].ToString(),
                        Modelo = reader["Modelo"].ToString(),
                        Placa = reader["Placa"].ToString(),
                        Anio = Convert.ToInt32(reader["Anio"]),
                        Color = reader["Color"].ToString(),
                        Estado = reader["Estado"].ToString()
                    });
                }
            }

            return lista;
        }


        public void Actualizar(Bus bus)
        {
            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_ActualizarAutobus", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", bus.Id);
                cmd.Parameters.AddWithValue("@Marca", bus.Marca);
                cmd.Parameters.AddWithValue("@Modelo", bus.Modelo);
                cmd.Parameters.AddWithValue("@Placa", bus.Placa);
                cmd.Parameters.AddWithValue("@Anio", bus.Anio);
                cmd.Parameters.AddWithValue("@Color", bus.Color);
                cmd.Parameters.AddWithValue("@Estado", bus.Estado);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public void Eliminar(int id)
        {
            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarAutobus", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public Bus ObtenerPorId(int id)
        {
            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_BuscarAutobusPorId", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Bus
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Marca = reader["Marca"].ToString(),
                        Modelo = reader["Modelo"].ToString(),
                        Placa = reader["Placa"].ToString(),
                        Anio = Convert.ToInt32(reader["Anio"]),
                        Color = reader["Color"].ToString(),
                        Estado = reader["Estado"].ToString()
                    };
                }

                return null;
            }
        }
        public List<Bus> ObtenerPorEstado(string estado)
        {
            List<Bus> lista = new List<Bus>();

            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_BuscarAutobusPorEstado", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Estado", estado);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Bus
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Marca = reader["Marca"].ToString(),
                        Modelo = reader["Modelo"].ToString(),
                        Placa = reader["Placa"].ToString(),
                        Anio = Convert.ToInt32(reader["Anio"]),
                        Color = reader["Color"].ToString(),
                        Estado = reader["Estado"].ToString()
                    });
                }
            }

            return lista;
        }
    }
}

