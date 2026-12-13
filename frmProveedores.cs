using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using PymeSoft.UI;
using PymeSoft.UI.Controls;

namespace PymeSoft
{
    public partial class frmProveedores : UiPage
    {
        public string ingreso;

        private enum Modo { Ver, Nuevo, Editar }

        private Modo _modo = Modo.Ver;
        private int _id;
        private bool _cargando;
        private UiBadge badgeModo;

        public frmProveedores(string login)
        {
            InitializeComponent();
            ingreso = login;
            SetHeader("Proveedores", "Consulta, crea y actualiza la información de tus proveedores.");

            badgeModo = new UiBadge();
            badgeModo.Size = new Size(88, 28);
            badgeModo.Margin = new Padding(0, 8, 0, 0);
            badgeModo.Text = "CONSULTA";
            HeaderActions.Controls.Add(badgeModo);
            ActualizarEstado();
        }

        private void frmProveedores_Load(object sender, EventArgs e)
        {
            CargarGrid();
            ActualizarEstado();
        }

        private void CargarGrid()
        {
            _cargando = true;
            miclase datos = new miclase();
            dgproveedores.DataSource = datos.Desplegar(
                "SELECT id AS ID, rfc AS RFC, nombre AS Nombre, direccion AS Dirección, " +
                "telefono AS Teléfono, email AS Email FROM proveedores WHERE activo=1 ORDER BY nombre");
            Ui.EstilizarGrid(dgproveedores);
            if (dgproveedores.Columns.Contains("Dirección"))
                dgproveedores.Columns["Dirección"].Visible = false;
            if (dgproveedores.Columns.Contains("ID"))
                dgproveedores.Columns["ID"].FillWeight = 30;
            if (dgproveedores.Columns.Contains("RFC"))
                dgproveedores.Columns["RFC"].FillWeight = 70;
            if (dgproveedores.Columns.Contains("Nombre"))
                dgproveedores.Columns["Nombre"].FillWeight = 140;
            if (dgproveedores.Columns.Contains("Teléfono"))
                dgproveedores.Columns["Teléfono"].FillWeight = 80;
            if (dgproveedores.Columns.Contains("Email"))
                dgproveedores.Columns["Email"].FillWeight = 140;

            dgproveedores.ClearSelection();
            _cargando = false;
            lblGridTitulo.Text = "Proveedores registrados · " + dgproveedores.Rows.Count;
        }

        private void dgproveedores_SelectionChanged(object sender, EventArgs e)
        {
            if (_cargando || _modo != Modo.Ver)
                return;
            if (dgproveedores.CurrentRow == null || dgproveedores.CurrentRow.Index < 0)
                return;

            DataGridViewRow fila = dgproveedores.CurrentRow;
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
            dgproveedores.Enabled = !editando;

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
            dgproveedores.ClearSelection();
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
            dgproveedores.ClearSelection();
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
                    "SELECT id FROM proveedores WHERE rfc='" + rfc + "' AND activo=1");
                if (existente != null && existente.Rows.Count > 0)
                {
                    MostrarError("Ya existe un proveedor con ese RFC.");
                    txtrfc.Focus();
                    return;
                }

                _id = datos.Insertar(
                    "INSERT INTO proveedores (codigo, rfc, nombre, contacto, direccion, telefono, email, activo) " +
                    "VALUES(NULL,'" + rfc + "','" + nombre + "',NULL,'" + direccion +
                    "','" + telefono + "','" + email + "',1)");
                if (_id == 0)
                {
                    MostrarError("No se pudo guardar el proveedor. Revisa la conexión o los datos.");
                    return;
                }
            }
            else
            {
                datos.Ejecutar(
                    "UPDATE proveedores SET rfc='" + rfc + "', nombre='" + nombre +
                    "', direccion='" + direccion + "', telefono='" + telefono +
                    "', email='" + email + "' WHERE id='" + _id + "'");
            }

            _modo = Modo.Ver;
            CargarGrid();
            SeleccionarPorId(_id);
            ActualizarEstado();
            MessageBox.Show(this, "El proveedor se guardó correctamente.", "Proveedores",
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

            DataTable proveedor = new miclase().Desplegar(
                "SELECT nombre FROM proveedores WHERE id='" + _id + "'");
            string nombre = (proveedor != null && proveedor.Rows.Count > 0)
                ? proveedor.Rows[0]["nombre"].ToString()
                : "este proveedor";

            DataTable usado = new miclase().Desplegar(
                "SELECT COUNT(*) FROM producto_proveedores WHERE proveedor_id='" + _id + "'");
            if (usado != null && Convert.ToInt32(usado.Rows[0][0]) > 0)
            {
                MessageBox.Show(this,
                    "No se puede desactivar el proveedor porque tiene productos asociados.",
                    "Proveedor en uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(this,
                "¿Desactivar al proveedor " + nombre + "?",
                "Desactivar proveedor", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (respuesta != DialogResult.Yes)
                return;

            new miclase().Ejecutar("UPDATE proveedores SET activo=0 WHERE id='" + _id + "'");
            _id = 0;
            Limpiar();
            CargarGrid();
            ActualizarEstado();
            MessageBox.Show(this, "El proveedor se desactivó correctamente.", "Proveedores",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SeleccionarPorId(int id)
        {
            _cargando = true;
            foreach (DataGridViewRow fila in dgproveedores.Rows)
            {
                if (Convert.ToInt32(fila.Cells[0].Value) == id)
                {
                    dgproveedores.CurrentCell = fila.Cells[0];
                    fila.Selected = true;
                    break;
                }
            }
            _cargando = false;
        }

        private void txtbuscar_TextChanged(object sender, EventArgs e)
        {
            Ui.FiltrarGrid(dgproveedores, txtbuscar.Text);
            lblGridTitulo.Text = "Proveedores registrados · " + dgproveedores.Rows.Count;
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

        private void frmProveedores_FormClosing(object sender, FormClosingEventArgs e)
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
