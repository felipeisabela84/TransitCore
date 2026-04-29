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
using static System.Collections.Specialized.BitVector32;
using TRANSITCORE;
using TRANSITCORE.BLLN;


namespace TRANSITCORE
{
    public partial class UserForm : Form
    {
        public UserForm()
        {
            InitializeComponent();
        }
        private AssignationService asignacionService = new AssignationService();
        private int asignacionSeleccionadaId = 0;

        private void User_Load(object sender, EventArgs e)
        {
            CargarCombos();
            CargarAsignaciones();
        }
        private void CargarAsignaciones()
        {
            dgvAssignation.DataSource = asignacionService.ObtenerAsignaciones();
        }

        private void btnAssignation_Click(object sender, EventArgs e)
        {
            if (cmbDriver.SelectedIndex == -1 ||
        cmbBus.SelectedIndex == -1 ||
        cmbRoute.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione todos los campos");
                return;
            }

            asignacionService.CrearAsignacion(
                (int)cmbBus.SelectedValue,
                (int)cmbDriver.SelectedValue,
                (int)cmbRoute.SelectedValue,
                Sesion.UsuarioId
            );

            MessageBox.Show("Asignación creada");

            CargarAsignaciones();
            CargarCombos();
        }

        private void CargarCombos()
        {
            cmbDriver.DataSource = asignacionService.GetConductoresDisponibles();
            cmbDriver.DisplayMember = "Nombre";
            cmbDriver.ValueMember = "Id";

            cmbBus.DataSource = asignacionService.GetBusesDisponibles();
            cmbBus.DisplayMember = "Placa";
            cmbBus.ValueMember = "Id";

            cmbRoute.DataSource = asignacionService.GetRutasDisponibles();
            cmbRoute.DisplayMember = "Nombre";
            cmbRoute.ValueMember = "Id";
        }

        private void dgvAssignation_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var fila = dgvAssignation.Rows[e.RowIndex];

            asignacionSeleccionadaId = Convert.ToInt32(fila.Cells["Id"].Value);
        }

        private void btnFinalization_Click(object sender, EventArgs e)
        {
            if (asignacionSeleccionadaId == 0)
            {
                MessageBox.Show("Seleccione una asignación");
                return;
            }

            var confirm = MessageBox.Show("¿Finalizar asignación?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                asignacionService.FinalizarAsignacion(asignacionSeleccionadaId);

                MessageBox.Show("Asignación finalizada");

                CargarAsignaciones();
                CargarCombos();
            }
        }
    }
}
