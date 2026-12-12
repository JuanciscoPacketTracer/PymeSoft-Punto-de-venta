using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using PymeSoftJuan.UI;
using PymeSoftJuan.UI.Controls;

namespace PymeSoftJuan
{
    public partial class frmUsuarios : UiPage
    {
        public string ingreso;

        private enum Modo { Ver, Nuevo, Editar }

        private Modo _modo = Modo.Ver;
        private int _id;
        private bool _cargando;
        private UiBadge badgeModo;

        public frmUsuarios(string login)
        {
            InitializeComponent();
            ingreso = login;
            SetHeader("Usuarios", "Administra quién puede entrar y qué puede hacer en el sistema.");

            badgeModo = new UiBadge();
            badgeModo.Size = new Size(88, 28);
            badgeModo.Margin = new Padding(0, 8, 0, 0);
            badgeModo.Text = "CONSULTA";
            HeaderActions.Controls.Add(badgeModo);

            ActualizarEstado();
        }

        private void frmUsuarios_Load(object sender, EventArgs e)
        {
            CargarGrid();
            ActualizarEstado();
        }

        private void CargarGrid()
        {
            _cargando = true;
            miclase datos = new miclase();
            dgusuarios.DataSource = datos.Desplegar(
                "SELECT IdUsu as ID, NombUsua as Nombre, RolUsua as Rol FROM usuarios ORDER BY NombUsua");
            Ui.EstilizarGrid(dgusuarios);
            if (dgusuarios.Columns.Contains("ID"))
                dgusuarios.Columns["ID"].FillWeight = 30;
            if (dgusuarios.Columns.Contains("Nombre"))
                dgusuarios.Columns["Nombre"].FillWeight = 140;
            if (dgusuarios.Columns.Contains("Rol"))
                dgusuarios.Columns["Rol"].FillWeight = 120;

            dgusuarios.ClearSelection();
            _cargando = false;
            lblGridTitulo.Text = "Usuarios registrados · " + dgusuarios.Rows.Count;
        }

        private void dgusuarios_SelectionChanged(object sender, EventArgs e)
        {
            if (_cargando || _modo != Modo.Ver)
                return;
            if (dgusuarios.CurrentRow == null || dgusuarios.CurrentRow.Index < 0)
                return;

            DataGridViewRow fila = dgusuarios.CurrentRow;
            _id = Convert.ToInt32(fila.Cells[0].Value);
            txtusuario.Text = Convert.ToString(fila.Cells[1].Value);
            string rol = Convert.ToString(fila.Cells[2].Value);
            if (cbrol.Items.Contains(rol))
                cbrol.SelectedItem = rol;

            DataTable clave = new miclase().Desplegar(
                "SELECT ClavUsua FROM usuarios WHERE IdUsu='" + _id + "'");
            txtclave.Text = (clave != null && clave.Rows.Count > 0)
                ? clave.Rows[0]["ClavUsua"].ToString()
                : string.Empty;

            lblError.Visible = false;
            ActualizarEstado();
        }

        private void dgusuarios_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgusuarios.Columns[e.ColumnIndex].Name != "Rol") return;

            string rol = Convert.ToString(e.Value);
            if (rol == "ADMINISTRADOR")
            {
                e.CellStyle.BackColor = Theme.SuperficieAzul;
                e.CellStyle.ForeColor = Theme.AzulTexto;
            }
            else if (rol == "SUPERVISOR")
            {
                e.CellStyle.BackColor = Theme.SuperficieAmarilla;
                e.CellStyle.ForeColor = Theme.AmarilloTexto;
            }
        }

        private void ActualizarEstado()
        {
            bool editando = _modo != Modo.Ver;

            txtusuario.Enabled = editando;
            txtclave.Enabled = editando;
            cbrol.Enabled = editando;
            txtbuscar.Enabled = !editando;
            dgusuarios.Enabled = !editando;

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
            txtusuario.Clear();
            txtclave.Clear();
            cbrol.SelectedIndex = 2;
            lblError.Visible = false;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            _modo = Modo.Nuevo;
            _id = 0;
            Limpiar();
            dgusuarios.ClearSelection();
            ActualizarEstado();
            txtusuario.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_id == 0) return;
            _modo = Modo.Editar;
            ActualizarEstado();
            txtusuario.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            _modo = Modo.Ver;
            _id = 0;
            Limpiar();
            dgusuarios.ClearSelection();
            ActualizarEstado();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Validar())
                return;

            string usuario = txtusuario.Text.Trim().Replace("'", "''");
            string clave = txtclave.Text.Replace("'", "''");
            string rol = Convert.ToString(cbrol.SelectedItem);
            miclase datos = new miclase();

            DataTable duplicado = datos.Desplegar(
                "SELECT IdUsu FROM usuarios WHERE NombUsua='" + usuario +
                "' AND IdUsu<>'" + _id + "'");
            if (duplicado != null && duplicado.Rows.Count > 0)
            {
                MostrarError("Ya existe un usuario con ese nombre.");
                txtusuario.Focus();
                return;
            }

            if (_modo == Modo.Nuevo)
            {
                datos.Ejecutar(
                    "INSERT INTO usuarios VALUES(NULL,'" + usuario + "','" + clave + "','" + rol + "')");
                DataTable nuevo = datos.Desplegar(
                    "SELECT IdUsu FROM usuarios WHERE NombUsua='" + usuario + "'");
                if (nuevo != null && nuevo.Rows.Count > 0)
                    _id = Convert.ToInt32(nuevo.Rows[0]["IdUsu"]);
            }
            else
            {
                datos.Ejecutar(
                    "UPDATE usuarios SET NombUsua='" + usuario + "', ClavUsua='" + clave +
                    "', RolUsua='" + rol + "' WHERE IdUsu='" + _id + "'");
            }

            _modo = Modo.Ver;
            CargarGrid();
            SeleccionarPorId(_id);
            ActualizarEstado();
            MessageBox.Show(this, "El usuario se guardó correctamente.", "Usuarios",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool Validar()
        {
            if (string.IsNullOrWhiteSpace(txtusuario.Text) ||
                string.IsNullOrWhiteSpace(txtclave.Text) ||
                cbrol.SelectedIndex < 0)
            {
                MostrarError("Completa usuario, contraseña y rol antes de guardar.");
                return false;
            }

            if (txtclave.Text.Length < 4)
            {
                MostrarError("La contraseña debe tener al menos 4 caracteres.");
                txtclave.Focus();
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

            if (Convert.ToInt32(_id) == Convert.ToInt32(ingreso))
            {
                MessageBox.Show(this, "No puedes eliminar el usuario con el que estás trabajando.",
                    "Usuario en uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable usuario = new miclase().Desplegar(
                "SELECT NombUsua, RolUsua FROM usuarios WHERE IdUsu='" + _id + "'");
            if (usuario == null || usuario.Rows.Count == 0)
                return;

            string nombre = usuario.Rows[0]["NombUsua"].ToString();
            string rol = usuario.Rows[0]["RolUsua"].ToString();
            if (rol == "ADMINISTRADOR")
            {
                DataTable admins = new miclase().Desplegar(
                    "SELECT COUNT(*) FROM usuarios WHERE RolUsua='ADMINISTRADOR'");
                if (admins != null && Convert.ToInt32(admins.Rows[0][0]) <= 1)
                {
                    MessageBox.Show(this, "No puedes eliminar al último administrador.",
                        "Administrador requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            DialogResult respuesta = MessageBox.Show(this,
                "¿Eliminar permanentemente al usuario " + nombre + "?",
                "Eliminar usuario", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (respuesta != DialogResult.Yes)
                return;

            new miclase().Ejecutar("DELETE FROM usuarios WHERE IdUsu='" + _id + "'");
            _id = 0;
            Limpiar();
            CargarGrid();
            ActualizarEstado();
            MessageBox.Show(this, "El usuario se eliminó correctamente.", "Usuarios",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SeleccionarPorId(int id)
        {
            _cargando = true;
            foreach (DataGridViewRow fila in dgusuarios.Rows)
            {
                if (Convert.ToInt32(fila.Cells[0].Value) == id)
                {
                    dgusuarios.CurrentCell = fila.Cells[0];
                    fila.Selected = true;
                    break;
                }
            }
            _cargando = false;
        }

        private void txtbuscar_TextChanged(object sender, EventArgs e)
        {
            Ui.FiltrarGrid(dgusuarios, txtbuscar.Text);
            lblGridTitulo.Text = "Usuarios registrados · " + dgusuarios.Rows.Count;
        }

        private void txtusuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                txtclave.Focus();
                e.Handled = true;
            }
        }

        private void txtclave_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                cbrol.Focus();
                e.Handled = true;
            }
        }

        private void cbrol_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13 && btnGuardar.Enabled)
            {
                btnGuardar.PerformClick();
                e.Handled = true;
            }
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

        private void frmUsuarios_FormClosing(object sender, FormClosingEventArgs e)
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
