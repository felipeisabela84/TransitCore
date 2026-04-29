using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using TRANSITCORE.MODELS;

namespace TRANSITCORE.DAL
{
    public class UserRepository
    {
        private readonly ConexionDB conexion = new ConexionDB();

   
        public User Login(string username, string password)
        {
            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_Login", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new User
                    {
                        Id = (int)reader["Id"],
                        Username = reader["Username"].ToString(),
                        Rol = reader["Rol"].ToString()
                    };
                }

                return null;
            }
        }

   
        public List<User> ListarUsuarios()
        {
            List<User> lista = new List<User>();

            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_ListarUsuarios", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new User
                    {
                        Id = (int)reader["Id"],
                        Username = reader["Username"].ToString(),
                        Password = reader["Password"].ToString(),
                        Rol = reader["Rol"].ToString()
                    });
                }
            }

            return lista;
        }

   
        public void AgregarUsuario(User user)
        {
            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_AgregarUsuario", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Username", user.Username);
                cmd.Parameters.AddWithValue("@Password", user.Password);
                cmd.Parameters.AddWithValue("@Rol", user.Rol);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EditarUsuario(User user)
        {
            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_EditarUsuario", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", user.Id);
                cmd.Parameters.AddWithValue("@Username", user.Username);
                cmd.Parameters.AddWithValue("@Password", user.Password);
                cmd.Parameters.AddWithValue("@Rol", user.Rol);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

 
        public void EliminarUsuario(int id)
        {
            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarUsuario", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

   
        public List<User> BuscarUsuarios(string filtro)
        {
            List<User> lista = new List<User>();

            using (SqlConnection con = conexion.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_BuscarUsuarios", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Filtro", filtro);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new User
                    {
                        Id = (int)reader["Id"],
                        Username = reader["Username"].ToString(),
                        Password = reader["Password"].ToString(),
                        Rol = reader["Rol"].ToString()
                    });
                }
            }

            return lista;
        }
    }
}