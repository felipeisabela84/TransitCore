using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TRANSITCORE.BLL;
using TRANSITCORE.BLLN;
using TRANSITCORE.MODELS;

namespace TRANSITCORE
{
    public partial class ControlPanel : Form
    {
        public ControlPanel()
        {
            InitializeComponent();
        }
        private BusService busService = new BusService();
        private int busSeleccionadoId = 0;

        private RouteService routeService = new RouteService();
        private int rutaSeleccionadaId = 0;
        
        private DriverService driverService = new DriverService();
        private int driverSeleccionadoId = 0;

        private UserService userService = new UserService();
        private int selectedUserId = 0;
        private void ControlPanel_Load(object sender, EventArgs e)
        {
            cmbBusStatus.Items.AddRange(new string[] { "Disponible", "En Ruta", "Mantenimiento" });
            cmbHorarios.Items.AddRange(new string[] {
                "06:00 AM - 10:00 AM",
                "10:00 AM - 02:00 PM",
                "02:00 PM - 06:00 PM",
                "06:00 PM - 10:00 PM"
            });
            cmbRouteStatus.Items.AddRange(new string[] { "Activa", "Inactiva" });
            cmbLicense.Items.AddRange(new string[] { "C3", "C4" });
            cmbDriverStatus.Items.AddRange(new string[] { "Activo", "VAC", "Inactivo", "LM" } );
            cmbRol.Items.AddRange(new string[] { "Admin", "User" });
            CargarBuses();
            CargarRutas();
            CargarDrivers();
            CargarUsuarios();

        }
     private void btnBus_Click(object sender, EventArgs e)
        {
            MostrarPanel(panelAutobuses);
        }

        private void btnRoute_Click(object sender, EventArgs e)
        {
            MostrarPanel(PanelRoute);
        }

        private void MostrarPanel(Panel panelMostrar)
        {
            panelAutobuses.Visible = false;
            PanelRoute.Visible = false;
            PanelConductores.Visible = false;
            panelMostrar.BringToFront(); 
            panelMostrar.Visible = true;
        }

        private void btnDrivers_Click(object sender, EventArgs e)
        {
            MostrarPanel(PanelConductores);
        }

        private void btnAssignment_Click(object sender, EventArgs e)
        {
             UserForm userForm = new UserForm();
             userForm.ShowDialog();
        }

        #region Bus
   
        private void CargarBuses()
        {
            dgvAutobuses.DataSource = busService.ObtenerBuses();
        }

      
        private void btnCancel_Click(object sender, EventArgs e)
        {
            LimpiarBus();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidarBus()) return;

            Bus bus = new Bus()
            {
                Marca = txtBrand.Text,
                Modelo = txtModel.Text,
                Placa = txtNPlate.Text,
                Anio = dtpAnioBus.Value.Year,
                Color = txtColor.Text,
                Estado = cmbBusStatus.Text
            };

            busService.CrearBus(bus);

            MessageBox.Show("Autobús agregado");

            CargarBuses();
            LimpiarBus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (busSeleccionadoId == 0)
            {
                MessageBox.Show("Seleccione un autobús");
                return;
            }

            if (!ValidarBus()) return;

            Bus bus = new Bus()
            {
                Id = busSeleccionadoId,
                Marca = txtBrand.Text,
                Modelo = txtModel.Text,
                Placa = txtNPlate.Text,
                Anio = dtpAnioBus.Value.Year,
                Color = txtColor.Text,
                Estado = cmbBusStatus.Text
            };

            busService.ActualizarBus(bus);

            MessageBox.Show("Autobús actualizado");

            CargarBuses();
            LimpiarBus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (busSeleccionadoId == 0)
            {
                MessageBox.Show("Seleccione un autobús");
                return;
            }

            var confirm = MessageBox.Show("¿Eliminar autobús?", "Confirmar", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                busService.EliminarBus(busSeleccionadoId);

                MessageBox.Show("Autobús eliminado");

                CargarBuses();
                LimpiarBus();
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            Bus bus = new Bus();

            bus.Marca = txtBrand.Text;
            bus.Modelo = txtModel.Text;
            bus.Placa = txtNPlate.Text;
            bus.Anio = int.Parse(dtpAnioBus.Text);
            bus.Color = txtColor.Text;
            bus.Estado = cmbBusStatus.Text;

            BusService service = new BusService();
            service.CrearBus(bus);

            MessageBox.Show("Guardado");

            CargarBuses();
        }

        private void LimpiarBus()
        { 
          txtNPlate.Clear();
            txtBrand.Clear();
            txtModel.Clear();
            txtColor.Clear();
            cmbBusStatus.SelectedIndex = -1;
            dtpAnioBus.Value = DateTime.Now;
        }
        private bool ValidarBus()
        {
            if (string.IsNullOrWhiteSpace(txtBrand.Text))
            {
                MessageBox.Show("Ingrese la marca");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("Ingrese el modelo");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNPlate.Text))
            {
                MessageBox.Show("Ingrese la placa");
                return false;
            }

            if (cmbBusStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el estado");
                return false;
            }

            return true;
        }

        private void BuscarBus()
        {
            string valor = txtSearchBus.Text.Trim();

            if (string.IsNullOrEmpty(valor))
            {
                CargarBuses();
                return;
            }

  
            if (int.TryParse(valor, out int id))
            {
                var bus = busService.ObtenerPorId(id);

                if (bus != null)
                {
                    dgvAutobuses.DataSource = new List<Bus> { bus };
                }
                else
                {
                    MessageBox.Show("No encontrado");
                }
            }
            else
            {
              
                dgvAutobuses.DataSource = busService.ObtenerPorEstado(valor);
            }
        }

        private void dgvAutobuses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var fila = dgvAutobuses.Rows[e.RowIndex];

            busSeleccionadoId = Convert.ToInt32(fila.Cells["Id"].Value);

            txtBrand.Text = fila.Cells["Marca"].Value?.ToString();
            txtModel.Text = fila.Cells["Modelo"].Value?.ToString();
            txtNPlate.Text = fila.Cells["Placa"].Value?.ToString();
            txtColor.Text = fila.Cells["Color"].Value?.ToString();
            cmbBusStatus.Text = fila.Cells["Estado"].Value?.ToString();

            dtpAnioBus.Value = new DateTime(
                Convert.ToInt32(fila.Cells["Anio"].Value), 1, 1);
        }
        private void txtSearchBus_TextChanged(object sender, EventArgs e)
        {
            BuscarBus();
        }
        #endregion

        #region Routes

        private void CargarRutas()
        {
            dgvRoute.DataSource = routeService.ObtenerRutas();
        }

        private void btnAddRoute_Click(object sender, EventArgs e)
        {
            Route r = new Route()
            {
                Nombre = txtRoute.Text,
                Origen = txtOrigin.Text,
                Destino = txtDestiny.Text,
                Distancia = double.Parse(txtDistance.Text.Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture),
                Duracion = int.Parse(txtDurationRoute.Text),
                Horario = cmbHorarios.Text,
                Estado = cmbRouteStatus.Text
            };

            routeService.CrearRuta(r);
            CargarRutas();
        }

        private void btnEditRoute_Click(object sender, EventArgs e)
        {
            Route r = new Route()
            {
                Id = rutaSeleccionadaId,
                Nombre = txtRoute.Text,
                Origen = txtOrigin.Text,
                Destino = txtDestiny.Text,
                Distancia = double.Parse(txtDistance.Text.Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture),
                Duracion = int.Parse(txtDurationRoute.Text),
                Horario = cmbHorarios.Text,
                Estado = cmbRouteStatus.Text
            };

            routeService.ActualizarRuta(r);
            CargarRutas();
        }

        private void btnDeleteRoute_Click(object sender, EventArgs e)
        {
            if (rutaSeleccionadaId == 0)
            {
                MessageBox.Show("Seleccione una Ruta");
                return;
            }

            var confirm = MessageBox.Show("¿Desea eliminar esta Ruta?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                routeService.EliminarRuta(rutaSeleccionadaId);
                MessageBox.Show("Ruta eliminado");
                CargarRutas();
                LimpiarRuta();
            }

        }

        private void txtSearchRoute_TextChanged(object sender, EventArgs e)
        {
            BuscarRuta();
        }

        private void btnSaveRoute_Click(object sender, EventArgs e)
        {
            if (!ValidarRuta()) return;

            Route r = new Route()
            {
                Id = rutaSeleccionadaId,
                Nombre = txtRoute.Text,
                Origen = txtOrigin.Text,
                Destino = txtDestiny.Text,
                Distancia = double.Parse(txtDistance.Text.Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture),
                Duracion = int.Parse(txtDurationRoute.Text),
                Horario = cmbHorarios.Text,
                Estado = cmbRouteStatus.Text
            };

            if (rutaSeleccionadaId == 0)
            {
                routeService.CrearRuta(r);
                MessageBox.Show("Ruta creada");
            }
            else
            {
                routeService.ActualizarRuta(r);
                MessageBox.Show("Ruta actualizada");
            }

            CargarRutas();
            LimpiarRuta();
        }

        private void btnCancelRoute_Click(object sender, EventArgs e)
        {
            LimpiarRuta();
            rutaSeleccionadaId = 0;
        }

        private void dgvRoute_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var fila = dgvRoute.Rows[e.RowIndex];

            rutaSeleccionadaId = Convert.ToInt32(fila.Cells["Id"].Value);

            txtRoute.Text = fila.Cells["Nombre"].Value.ToString();
            txtOrigin.Text = fila.Cells["Origen"].Value.ToString();
            txtDestiny.Text = fila.Cells["Destino"].Value.ToString();
            txtDistance.Text = fila.Cells["Distancia"].Value.ToString();
            txtDurationRoute.Text = fila.Cells["Duracion"].Value.ToString();
            cmbHorarios.Text = fila.Cells["Horario"].Value.ToString();
            cmbRouteStatus.Text = fila.Cells["Estado"].Value.ToString();
        }

        private void BuscarRuta()
        {
            string valor = txtSearchRoute.Text.Trim();

            if (string.IsNullOrEmpty(valor))
            {
                CargarRutas();
                return;
            }

            if (int.TryParse(valor, out int id))
            {
                var ruta = routeService.ObtenerRutaPorId(id);

                if (ruta != null)
                    dgvRoute.DataSource = new List<Route> { ruta };
                else
                    dgvRoute.DataSource = null;
            }
            else
            {
                dgvRoute.DataSource = routeService.ObtenerRutaPorEstado(valor);
            }
        }

        private void LimpiarRuta()
        {
            txtRoute.Clear();
            txtOrigin.Clear();
            txtDestiny.Clear();
            txtDistance.Clear();
            txtDurationRoute.Clear();
            cmbHorarios.SelectedIndex = -1;
            cmbRouteStatus.SelectedIndex = -1;

            txtRoute.Focus();
        }

        private bool ValidarRuta()
        {
            if (string.IsNullOrWhiteSpace(txtRoute.Text))
            {
                MessageBox.Show("Ingrese nombre");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtOrigin.Text))
            {
                MessageBox.Show("Ingrese origen");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDestiny.Text))
            {
                MessageBox.Show("Ingrese destino");
                return false;
            }

            if (!double.TryParse(txtDistance.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out _))
            {
                MessageBox.Show("Distancia inválida");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbHorarios.Text))
            {
                MessageBox.Show("Ingrese Horario");
                return false;
            }

            if (cmbRouteStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione estado");
                return false;
            }

            return true;
        }
        #endregion

        #region Drivers

        private void CargarDrivers()
        {
            dgvDrivers.DataSource = driverService.ObtenerConductores();
        }

        private void btnAddDriver_Click(object sender, EventArgs e)
        {
            if (!ValidarDriver()) return;

            Driver d = new Driver()
            {
                Nombre = txtNameDriver.Text,
                Apellido = txtLastNDriver.Text,
                LicenciaNumero = txtLicenseNum.Text,
                LicenciaClase = cmbLicense.Text,
                Experiencia = int.Parse(txtExperience.Text),
                Cedula = txtCedula.Text,
                FechaVencimiento = dtpLicense.Value,
                Estado = cmbDriverStatus.Text
            };

            driverService.CrearConductor(d);
            CargarDrivers();
            LimpiarDriver();
        }

        private void btnEditDriver_Click(object sender, EventArgs e)
        {

            if (driverSeleccionadoId == 0) return;
            if (!ValidarDriver()) return;

            Driver d = new Driver()
            {
                Id = driverSeleccionadoId,
                Nombre = txtNameDriver.Text,
                Apellido = txtLastNDriver.Text,
                LicenciaNumero = txtLicenseNum.Text,
                LicenciaClase = cmbLicense.Text,
                Cedula = txtCedula.Text,
                FechaVencimiento = dtpLicense.Value,
                Experiencia = int.Parse(txtExperience.Text),
                Estado = cmbDriverStatus.Text
            };

            driverService.ActualizarConductor(d);
            CargarDrivers();
            LimpiarDriver();
        }

        private void btnDeleteDriver_Click(object sender, EventArgs e)
        {
            if (driverSeleccionadoId == 0)
            {
                MessageBox.Show("Seleccione un conductor");
                return;
            }

            var confirm = MessageBox.Show("¿Desea eliminar este conductor?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                driverService.EliminarConductor(driverSeleccionadoId);
                MessageBox.Show("Conductor eliminado");
                CargarDrivers();
                LimpiarDriver();
            }
        }
        

        private void dgvDrivers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var fila = dgvDrivers.Rows[e.RowIndex];

            driverSeleccionadoId = Convert.ToInt32(fila.Cells["Id"].Value);

            txtNameDriver.Text = fila.Cells["Nombre"].Value.ToString();
            txtLastNDriver.Text = fila.Cells["Apellido"].Value.ToString();
            txtLicenseNum.Text = fila.Cells["LicenciaNumero"].Value.ToString();
            cmbLicense.Text = fila.Cells["LicenciaClase"].Value.ToString();
            txtCedula.Text = fila.Cells["Cedula"].Value.ToString();
            dtpLicense.Value = Convert.ToDateTime(fila.Cells["FechaVencimiento"].Value);
            txtExperience.Text = fila.Cells["Experiencia"].Value.ToString();
            cmbDriverStatus.Text = fila.Cells["Estado"].Value.ToString();
        }

        private void txtSearchDriver_TextChanged(object sender, EventArgs e)
        {
            BuscarDriver();
        }

        private void BuscarDriver()
        {
            string valor = txtSearchDriver.Text.Trim();

            if (string.IsNullOrEmpty(valor))
            {
                CargarDrivers();
                return;
            }

            if (int.TryParse(valor, out int id))
            {
                var driver = driverService.ObtenerConductorPorId(id);

                if (driver != null)
                    dgvDrivers.DataSource = new List<Driver> { driver };
                else
                    dgvDrivers.DataSource = null;
            }
            else
            {
                dgvDrivers.DataSource = driverService.ObtenerConductoresPorEstado(valor);
            }
        }

        private void LimpiarDriver()
        {
            txtNameDriver.Clear();
            txtLastNDriver.Clear();
            txtLicenseNum.Clear();
            txtExperience.Clear();
            cmbLicense.SelectedIndex = -1;
            cmbDriverStatus.SelectedIndex = -1;
            driverSeleccionadoId = 0;
        }
        private bool ValidarCedula(string cedula)
        {
            if (cedula.Length != 11 || !cedula.All(char.IsDigit))
                return false;

            int[] pesos = { 1, 2, 1, 2, 1, 2, 1, 2, 1, 2 };
            int suma = 0;

            for (int i = 0; i < 10; i++)
            {
                int num = (cedula[i] - '0') * pesos[i];
                if (num > 9) num = num / 10 + num % 10;
                suma += num;
            }

            int digito = (10 - (suma % 10)) % 10;

            return digito == (cedula[10] - '0');
        }

        private bool ValidarDriver()
        {
            if (string.IsNullOrWhiteSpace(txtNameDriver.Text))
            {
                MessageBox.Show("Ingrese el nombre");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLastNDriver.Text))
            {
                MessageBox.Show("Ingrese el apellido");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLicenseNum.Text))
            {
                MessageBox.Show("Ingrese el número de licencia");
                return false;
            }

            if (!int.TryParse(txtExperience.Text, out _))
            {
                MessageBox.Show("Experiencia inválida");
                return false;
            }

            if (cmbLicense.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione la clase de licencia");
                return false;
            }

            if (dtpLicense.Value < DateTime.Now)
            {
                MessageBox.Show("La licencia está vencida");
                return false;
            }

            if (!ValidarCedula(txtCedula.Text))
            {
                MessageBox.Show("Cédula inválida");
                return false;
            }

            if (cmbDriverStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el estado");
                return false;
            }

            return true;
        }

        #endregion

        #region Users

        private void CargarUsuarios()
        {
            dgvUsers.DataSource = userService.ListarUsuarios();
        }
        private void btnSaveUser_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnCancelUser_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserN.Text) ||
          string.IsNullOrWhiteSpace(txtUserPass.Text) ||
          cmbRol.SelectedIndex == -1)
            {
                MessageBox.Show("Complete los campos");
                return;
            }

            userService.AgregarUsuario(new User
            {
                Username = txtUserN.Text,
                Password = txtUserPass.Text,
                Rol = cmbRol.Text
            });

            CargarUsuarios();
            LimpiarCampos();
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0)
            {
                MessageBox.Show("Seleccione un usuario");
                return;
            }

            userService.EditarUsuario(new User
            {
                Id = selectedUserId,
                Username = txtUserN.Text,
                Password = txtUserPass.Text,
                Rol = cmbRol.Text
            });

            CargarUsuarios();
            LimpiarCampos();
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0)
            {
                MessageBox.Show("Seleccione un usuario");
                return;
            }

            userService.EliminarUsuario(selectedUserId);

            CargarUsuarios();
            LimpiarCampos();
        }
        private void txtSearchUser_TextChanged(object sender, EventArgs e)
        {
            dgvUsers.DataSource = userService.BuscarUsuarios(txtSearchUser.Text);
        }

        private void btnControlPanel_Click(object sender, EventArgs e)
        {
            MostrarPanel(pnAdmin);
        }

        private void LimpiarCampos()
        {
            selectedUserId = 0;

            txtUserN.Clear();
            txtUserPass.Clear();
            cmbRol.SelectedIndex = -1;
        }
   
        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
            {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];

                selectedUserId = Convert.ToInt32(row.Cells["Id"].Value);
                txtUserN.Text = row.Cells["Username"].Value.ToString();
                txtUserPass.Text = row.Cells["Password"].Value.ToString();
                cmbRol.Text = row.Cells["Rol"].Value.ToString();
            }
        }

    }

        #endregion
}


