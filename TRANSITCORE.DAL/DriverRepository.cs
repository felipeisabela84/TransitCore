using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using TRANSITCORE.MODELS;

namespace TRANSITCORE.DAL
{
    public class DriverRepository
    {

            private ConexionDB conexion = new ConexionDB();

            public List<Driver> ObtenerConductores()
            {
                List<Driver> lista = new List<Driver>();

                using (SqlConnection con = conexion.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_ObtenerConductores", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        lista.Add(new Driver
                        {
                            Id = (int)reader["Id"],
                            Nombre = reader["Nombre"].ToString(),
                            Apellido = reader["Apellido"].ToString(),
                            LicenciaNumero = reader["LicenciaNumero"].ToString(),
                            LicenciaClase = reader["LicenciaClase"].ToString(),
                            FechaVencimiento = Convert.ToDateTime(reader["FechaVencimiento"]),
                            Cedula = reader["Cedula"].ToString(),
                            Experiencia = (int)reader["Experiencia"],
                            Estado = reader["Estado"].ToString()
                        });
                    }
                }

                return lista;
            }
        public Driver ObtenerConductorPorId(int id)
        {
            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_BuscarConductorPorId", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Driver
                    {
                        Id = (int)reader["Id"],
                        Nombre = reader["Nombre"].ToString(),
                        Apellido = reader["Apellido"].ToString(),
                        LicenciaNumero = reader["LicenciaNumero"].ToString(),
                        LicenciaClase = reader["LicenciaClase"].ToString(),
                        FechaVencimiento = Convert.ToDateTime(reader["FechaVencimiento"]),
                        Cedula = reader["Cedula"].ToString(),
                        Experiencia = (int)reader["Experiencia"],
                        Estado = reader["Estado"].ToString()
                    };
                }

                return null;
            }
        }

        public List<Driver> ObtenerConductoresPorEstado(string estado)
        {
            List<Driver> lista = new List<Driver>();

            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_BuscarConductorPorEstado", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Estado", estado);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Driver
                    {
                        Id = (int)reader["Id"],
                        Nombre = reader["Nombre"].ToString(),
                        Apellido = reader["Apellido"].ToString(),
                        LicenciaNumero = reader["LicenciaNumero"].ToString(),
                        LicenciaClase = reader["LicenciaClase"].ToString(),
                        FechaVencimiento = Convert.ToDateTime(reader["FechaVencimiento"]),
                        Cedula = reader["Cedula"].ToString(),
                        Experiencia = (int)reader["Experiencia"],
                        Estado = reader["Estado"].ToString()
                    });
                }
            }

            return lista;
        }
        public void CrearConductor(Driver d)
            {
                using (SqlConnection con = conexion.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_InsertarConductor", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Nombre", d.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", d.Apellido);
                    cmd.Parameters.AddWithValue("@LicenciaNumero", d.LicenciaNumero);
                    cmd.Parameters.AddWithValue("@LicenciaClase", d.LicenciaClase);
                    cmd.Parameters.AddWithValue("@FechaVencimientoLicencia", d.FechaVencimiento);
                    cmd.Parameters.AddWithValue("@Cedula", d.Cedula);
                    cmd.Parameters.AddWithValue("@Experiencia", d.Experiencia);
                    cmd.Parameters.AddWithValue("@Estado", d.Estado);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            public void ActualizarConductor(Driver d)
            {
                using (SqlConnection con = conexion.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_ActualizarConductor", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Id", d.Id);
                    cmd.Parameters.AddWithValue("@Nombre", d.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", d.Apellido);
                    cmd.Parameters.AddWithValue("@LicenciaNumero", d.LicenciaNumero);
                    cmd.Parameters.AddWithValue("@LicenciaClase", d.LicenciaClase);
                    cmd.Parameters.AddWithValue("@Cedula", d.Cedula);
                    cmd.Parameters.AddWithValue("@FechaVencimientoLicencia", d.FechaVencimiento);
                    cmd.Parameters.AddWithValue("@Experiencia", d.Experiencia);
                    cmd.Parameters.AddWithValue("@Estado", d.Estado);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            public void EliminarConductor(int id)
            {
                using (SqlConnection con = conexion.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_EliminarConductor", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Id", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        
    }
}
