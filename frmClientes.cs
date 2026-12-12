using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using PymeSoftJuan.UI;
using PymeSoftJuan.UI.Controls;

namespace PymeSoftJuan
{
    public partial class frmClientes : UiPage
    {
        public string ingreso;

        private enum Modo { Ver, Nuevo, Editar }

        private Modo _modo = Modo.Ver;
        private int _id;
        private bool _cargando;
        private UiBadge badgeModo;

        public frmClientes(string login)
        {
            InitializeComponent();
            ingreso = login;
            SetHeader("Clientes", "Consulta, crea y actualiza la información de tus clientes.");

            badgeModo = new UiBadge();
            badgeModo.Size = new Size(88, 28);
            badgeModo.Margin = new Padding(0, 8, 0, 0);
            badgeModo.Text = "CONSULTA";
            HeaderActions.Controls.Add(badgeModo);
            ActualizarEstado();
        }

        private void frmClientes_Load(object sender, EventArgs e)
        {
            CargarGrid();
            ActualizarEstado();
        }

        private void CargarGrid()
        {
            _cargando = true;
            miclase datos = new miclase();
            dgclientes.DataSource = datos.Desplegar(
                "SELECT IdClie as ID, RFCClie as RFC, NombClie as Nombre, DireClie as Dirección, " +
                "TeleClie as Teléfono, EmaiClie as Email FROM clientes ORDER BY NombClie");
            Ui.EstilizarGrid(dgclientes);
            if (dgclientes.Columns.Contains("Dirección"))
                dgclientes.Columns["Dirección"].Visible = false;
            if (dgclientes.Columns.Contains("ID"))
                dgclientes.Columns["ID"].FillWeight = 30;
            if (dgclientes.Columns.Contains("RFC"))
                dgclientes.Columns["RFC"].FillWeight = 70;
            if (dgclientes.Columns.Contains("Nombre"))
                dgclientes.Columns["Nombre"].FillWeight = 140;
            if (dgclientes.Columns.Contains("Teléfono"))
                dgclientes.Columns["Teléfono"].FillWeight = 80;
            if (dgclientes.Columns.Contains("Email"))
                dgclientes.Columns["Email"].FillWeight = 140;

            dgclientes.ClearSelection();
            _cargando = false;
            lblGridTitulo.Text = "Clientes registrados · " + dgclientes.Rows.Count;
        }

        private void dgclientes_SelectionChanged(object sender, EventArgs e)
        {
            if (_cargando || _modo != Modo.Ver)
                return;
            if (dgclientes.CurrentRow == null || dgclientes.CurrentRow.Index < 0)
                return;

            DataGridViewRow fila = dgclientes.CurrentRow;
            _id = Convert.ToInt32(fila.Cells[0].Value);
            txtrfc.Text = Convert.ToString(fila.Cells[1].Value);
            txtnombre.Text = Convert.ToString(fila.Cells[2].Value);
            txtdireccion.Text = Convert.ToString(fila.Cells[3].Value);
            txttelefono.Text = Convert.ToString(fila.Cells[4].Value);
            txtemail.Text = Convert.ToString(fila.Cells[5].Value);
            lblError.Visible = false;
            ActualizarEstado();
        }

        private void ActualizarEstado()
        {
            bool editando = _modo != Modo.Ver;

            txtrfc.Enabled = editando;
            txtnombre.Enabled = editando;
            txtdireccion.Enabled = editando;
            txttelefono.Enabled = editando;
            txtemail.Enabled = editando;
            txtbuscar.Enabled = !editando;
            dgclientes.Enabled = !editando;

            btnNuevo.Enabled = !editando;
            btnGuardar.Enabled = editando;
            btnCancelar.Enabled = editando;
            btnEditar.Enabled = !editando && _id > 0;
            btnEliminar.Enabled = !editando && _id > 0;

            if (badgeModo != null)
            {
                badgeModo.Text = _modo == Modo.Nuevo ? "NUEVO" : (_modo == Modo.Editar ? "EDITANDO" : "CONSULTA");
                badgeModo.TextColor = _modo == Modo.Ver ? Theme.AzulTexto : Theme.AmarilloTexto;
                badgeModo.FillColor = _modo == Modo.Ver ? Theme.SuperficieAzul : Theme.SuperficieAmarilla;
            }
        }

        private void Limpiar()
        {
            txtrfc.Clear();
            txtnombre.Clear();
            txtdireccion.Clear();
            txttelefono.Clear();
            txtemail.Clear();
            lblError.Visible = false;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            _modo = Modo.Nuevo;
            _id = 0;
            Limpiar();
            dgclientes.ClearSelection();
            ActualizarEstado();
            txtrfc.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_id == 0) return;
            _modo = Modo.Editar;
            ActualizarEstado();
            txtrfc.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            _modo = Modo.Ver;
            _id = 0;
            Limpiar();
            dgclientes.ClearSelection();
            ActualizarEstado();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Validar())
                return;

            miclase datos = new miclase();
            string rfc = txtrfc.Text.Trim().Replace("'", "''");
            string nombre = txtnombre.Text.Trim().Replace("'", "''");
            string direccion = txtdireccion.Text.Trim().Replace("'", "''");
            string telefono = txttelefono.Text.Trim().Replace("'", "''");
            string email = txtemail.Text.Trim().Replace("'", "''");

            if (_modo == Modo.Nuevo)
            {
                DataTable existente = datos.Desplegar(
                    "SELECT IdClie FROM clientes WHERE RFCClie='" + rfc + "'");
                if (existente != null && existente.Rows.Count > 0)
                {
                    MostrarError("Ya existe un cliente con ese RFC.");
                    txtrfc.Focus();
                    return;
                }

                List<string> campos = new List<string>
                {
                    "IdClie", "RFCClie", "NombClie", "DireClie", "TeleClie", "EmaiClie"
                };
                List<string> valores = new List<string>
                {
                    string.Empty, rfc, nombre, direccion, telefono, email
                };
                _id = datos.ListaListaGuardar("clientes", campos, valores);
            }
            else
            {
                datos.Ejecutar(
                    "UPDATE clientes SET RFCClie='" + rfc + "', NombClie='" + nombre +
                    "', DireClie='" + direccion + "', TeleClie='" + telefono +
                    "', EmaiClie='" + email + "' WHERE IdClie='" + _id + "'");
            }

            _modo = Modo.Ver;
            CargarGrid();
            SeleccionarPorId(_id);
            ActualizarEstado();
            MessageBox.Show(this, "El cliente se guardó correctamente.", "Clientes",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool Validar()
        {
            if (string.IsNullOrWhiteSpace(txtrfc.Text) ||
                string.IsNullOrWhiteSpace(txtnombre.Text) ||
                string.IsNullOrWhiteSpace(txtdireccion.Text) ||
                string.IsNullOrWhiteSpace(txttelefono.Text) ||
                string.IsNullOrWhiteSpace(txtemail.Text))
            {
                MostrarError("Completa todos los campos antes de guardar.");
                return false;
            }
            return true;
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_id == 0) return;

            DataTable cliente = new miclase().Desplegar(
                "SELECT NombClie FROM clientes WHERE IdClie='" + _id + "'");
            string nombre = (cliente != null && cliente.Rows.Count > 0)
                ? cliente.Rows[0]["NombClie"].ToString()
                : "este cliente";

            DialogResult respuesta = MessageBox.Show(this,
                "¿Eliminar permanentemente a " + nombre + "?",
                "Eliminar cliente", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (respuesta != DialogResult.Yes)
                return;

            new miclase().Ejecutar("DELETE FROM clientes WHERE IdClie='" + _id + "'");
            _id = 0;
            Limpiar();
            CargarGrid();
            ActualizarEstado();
            MessageBox.Show(this, "El cliente se eliminó correctamente.", "Clientes",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SeleccionarPorId(int id)
        {
            _cargando = true;
            foreach (DataGridViewRow fila in dgclientes.Rows)
            {
                if (Convert.ToInt32(fila.Cells[0].Value) == id)
                {
                    dgclientes.CurrentCell = fila.Cells[0];
                    fila.Selected = true;
                    break;
                }
            }
            _cargando = false;
        }

        private void txtbuscar_TextChanged(object sender, EventArgs e)
        {
            Ui.FiltrarGrid(dgclientes, txtbuscar.Text);
            lblGridTitulo.Text = "Clientes registrados · " + dgclientes.Rows.Count;
        }

        private void txtrfc_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                txtnombre.Focus();
                e.Handled = true;
            }
        }

        private void txtnombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                txtdireccion.Focus();
                e.Handled = true;
            }
        }

        private void txtdireccion_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                txttelefono.Focus();
                e.Handled = true;
            }
        }

        private void txttelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloNumeros(e);
            if (e.KeyChar == 13)
            {
                txtemail.Focus();
                e.Handled = true;
            }
        }

        private void txtemail_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13 && btnGuardar.Enabled)
            {
                btnGuardar.PerformClick();
                e.Handled = true;
            }
        }

        private void btnCancelar_KeyPress(object sender, KeyPressEventArgs e)
        {
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S && btnGuardar.Enabled)
            {
                btnGuardar.PerformClick();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F2 && btnNuevo.Enabled)
            {
                btnNuevo.PerformClick();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                if (_modo != Modo.Ver)
                {
                    btnCancelar.PerformClick();
                    e.Handled = true;
                }
                else
                {
                    Close();
                }
            }
            base.OnKeyDown(e);
        }

        private void frmClientes_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.ApplicationExitCall)
                return;

            if (_modo != Modo.Ver)
            {
                DialogResult respuesta = MessageBox.Show(this,
                    "Hay cambios sin guardar. ¿Deseas salir de todos modos?",
                    "Cambios sin guardar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (respuesta != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
            }

            frmMenu menu = new frmMenu(ingreso);
            menu.Show();
        }
    }
}
