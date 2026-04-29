using System.Collections.Generic;
using TRANSITCORE.DAL;
using TRANSITCORE.MODELS;

namespace TRANSITCORE.BLL
{
    public class UserService
    {
        private readonly UserRepository repo = new UserRepository();

        public User Login(string username, string password)
        {
            return repo.Login(username, password);
        }


        public List<User> ListarUsuarios()
        {
            return repo.ListarUsuarios();
        }

  
        public void AgregarUsuario(User user)
        {
            repo.AgregarUsuario(user);
        }

        public void EditarUsuario(User user)
        {
            repo.EditarUsuario(user);
        }

 
        public void EliminarUsuario(int id)
        {
            repo.EliminarUsuario(id);
        }

     
        public List<User> BuscarUsuarios(string filtro)
        {
            return repo.BuscarUsuarios(filtro);
        }
    }
}