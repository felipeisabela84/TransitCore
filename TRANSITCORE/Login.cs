using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TRANSITCORE.BLL;
using TRANSITCORE.BLLN;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace TRANSITCORE
{
    public partial class Login1 : Form
    {
        public Login1()
        {
            InitializeComponent();
        }

         private UserService userService = new UserService();

        private void MostrarPanel(Panel panelMostrar)
        {
            pnLogin2.Visible = true;
            pnLoginAdmin.Visible = false;
            pnUserLogin.Visible = false;
            panelMostrar.BringToFront();
            panelMostrar.Visible = true;
        }

        private void btnAdminLog_Click(object sender, EventArgs e)
        {
            MostrarPanel(pnLoginAdmin); 
             btnBack.Visible = true;
        }

        private void Login_Load(object sender, EventArgs e)
        {
            
        }

        private void btnUserLog_Click(object sender, EventArgs e)
        {
            MostrarPanel(pnUserLogin);
            btnBack.Visible =true;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MostrarPanel(pnLogin2);

            btnBack.Visible = false;
        }

        private void btnLoginUser_Click(object sender, EventArgs e)
        {
            ProcesarLogin(txtUserUser.Text, txtUserPass.Text);
        }
         private void btnLoginAdmin_Click(object sender, EventArgs e)
        {
            ProcesarLogin(txtAdminUser.Text, txtAdmPass.Text);
        }

        private void ProcesarLogin(string username, string password)
        {
            var user = userService.Login(username, password);

            if (user == null)
            {
                MessageBox.Show("Credenciales incorrectas");
                return;
            }

            if (user != null)
            {
                Sesion.UsuarioId = user.Id;
                Sesion.Username = user.Username;
                Sesion.Rol = user.Rol;
 
            }

            if (user.Rol == "Admin")
            {
                new ControlPanel().Show();
            }
            else
            {
                new UserForm().Show();
            }

            this.Hide();
        }

        private void txtUserPass_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ProcesarLogin(txtUserUser.Text, txtUserPass.Text);
            }
        }

        private void txtAdmPass_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                ProcesarLogin(txtAdminUser.Text, txtAdmPass.Text);
            }
        }
    }
}
