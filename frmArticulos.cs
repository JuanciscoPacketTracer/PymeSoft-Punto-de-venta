using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using PymeSoftJuan.UI;
using PymeSoftJuan.UI.Controls;

namespace PymeSoftJuan
{
    public partial class frmArticulos : UiPage
    {
        public string ingreso;

        private enum Modo { Ver, Nuevo, Editar }

        private Modo _modo = Modo.Ver;
        private string _clave;
        private bool _cargando;
        private DataTable _tabla;
        private UiBadge badgeModo;

        public frmArticulos(string login)
        {
            InitializeComponent();
            ingreso = login;
            SetHeader("Artículos", "Administra precios, existencias y proveedores del catálogo.");

            badgeModo = new UiBadge();
            badgeModo.Size = new Size(88, 28);
            badgeModo.Margin = new Padding(0, 8, 0, 0);
            badgeModo.Text = "CONSULTA";
            HeaderActions.Controls.Add(badgeModo);

            ActualizarEstado();
        }

        private void frmArticulos_Load(object sender, EventArgs e)
        {
            CargarProveedores();
            CargarGrid();
            ActualizarEstado();
        }

        private void CargarProveedores()
        {
            _cargando = true;
            DataTable proveedores = new miclase().Desplegar(
                "SELECT NombProv FROM proveedores ORDER BY NombProv");

            cbproveedor.Items.Clear();
            cbFiltro.Items.Clear();
            cbFiltro.Items.Add("Todos los proveedores");
            if (proveedores != null)
            {
                foreach (DataRow fila in proveedores.Rows)
                {
                    string nombre = fila["NombProv"].ToString();
                    cbproveedor.Items.Add(nombre);
                    cbFiltro.Items.Add(nombre);
                }
            }
            cbFiltro.SelectedIndex = 0;
            _cargando = false;
        }

        private void CargarGrid()
        {
            _cargando = true;
            _tabla = new miclase().Desplegar(
                "SELECT CodiArti as Código, DescArti as Descripción, PrecCompArti as Compra, " +
                "PrecVentArti as Venta, ExisArti as Existencia, StocMinArti as Min, " +
                "StocMaxArti as Max, NombProv as Proveedor " +
                "FROM articulos, proveedores WHERE proveedores_IdProv=IdProv ORDER BY DescArti");
            dgarticulos.DataSource = _tabla;
            Ui.EstilizarGrid(dgarticulos);

            if (dgarticulos.Columns.Contains("Código"))
                dgarticulos.Columns["Código"].FillWeight = 60;
            if (dgarticulos.Columns.Contains("Descripción"))
                dgarticulos.Columns["Descripción"].FillWeight = 150;
            if (dgarticulos.Columns.Contains("Compra"))
            {
                dgarticulos.Columns["Compra"].FillWeight = 65;
                dgarticulos.Columns["Compra"].DefaultCellStyle.Format = "C2";
            }
            if (dgarticulos.Columns.Contains("Venta"))
            {
                dgarticulos.Columns["Venta"].FillWeight = 65;
                dgarticulos.Columns["Venta"].DefaultCellStyle.Format = "C2";
            }
            if (dgarticulos.Columns.Contains("Existencia"))
                dgarticulos.Columns["Existencia"].FillWeight = 70;
            if (dgarticulos.Columns.Contains("Min"))
                dgarticulos.Columns["Min"].FillWeight = 55;
            if (dgarticulos.Columns.Contains("Max"))
                dgarticulos.Columns["Max"].FillWeight = 55;
            if (dgarticulos.Columns.Contains("Proveedor"))
                dgarticulos.Columns["Proveedor"].FillWeight = 110;

            dgarticulos.ClearSelection();
            AplicarFiltro();
            dgarticulos.ClearSelection();
            _cargando = false;
        }

        private void AplicarFiltro()
        {
            if (_tabla == null) return;

            string filtro = string.Empty;
            if (cbFiltro.SelectedIndex > 0)
                filtro = "Proveedor = '" + cbFiltro.Text.Replace("'", "''") + "'";

            string texto = (txtbuscar.Text ?? string.Empty).Trim().Replace("'", "''");
            if (texto.Length > 0)
            {
                string busqueda = "(Convert([Código], 'System.String') LIKE '%" + texto + "%' OR " +
                                  "Convert([Descripción], 'System.String') LIKE '%" + texto + "%' OR " +
                                  "Convert([Proveedor], 'System.String') LIKE '%" + texto + "%')";
                filtro = filtro.Length > 0 ? filtro + " AND " + busqueda : busqueda;
            }

            _tabla.DefaultView.RowFilter = filtro;
            lblGridTitulo.Text = "Artículos registrados · " + _tabla.DefaultView.Count;

            if (_modo == Modo.Ver)
            {
                _clave = null;
                Limpiar();
                dgarticulos.ClearSelection();
                ActualizarEstado();
            }
        }

        private void dgarticulos_SelectionChanged(object sender, EventArgs e)
        {
            if (_cargando || _modo != Modo.Ver)
                return;
            if (dgarticulos.CurrentRow == null || dgarticulos.CurrentRow.Index < 0)
                return;

            DataGridViewRow fila = dgarticulos.CurrentRow;
            _clave = Convert.ToString(fila.Cells[0].Value);
            txtcodigo.Text = _clave;
            txtdescripcion.Text = Convert.ToString(fila.Cells[1].Value);
            txtpcompra.Text = Convert.ToString(fila.Cells[2].Value);
            txtpventa.Text = Convert.ToString(fila.Cells[3].Value);
            txtexistencia.Text = Convert.ToString(fila.Cells[4].Value);
            txtminimo.Text = Convert.ToString(fila.Cells[5].Value);
            txtmaximo.Text = Convert.ToString(fila.Cells[6].Value);
            cbproveedor.Text = Convert.ToString(fila.Cells[7].Value);
            lblError.Visible = false;
            ActualizarEstado();
        }

        private void dgarticulos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgarticulos.Columns[e.ColumnIndex].Name != "Existencia") return;

            DataGridViewRow fila = dgarticulos.Rows[e.RowIndex];
            int existencia;
            int minimo;
            if (!int.TryParse(Convert.ToString(fila.Cells["Existencia"].Value), out existencia)) return;
            if (!int.TryParse(Convert.ToString(fila.Cells["Min"].Value), out minimo)) return;

            if (existencia <= minimo)
            {
                e.CellStyle.BackColor = Theme.Peligro;
                e.CellStyle.ForeColor = Theme.PeligroTexto;
                e.CellStyle.SelectionBackColor = Theme.PeligroHover;
                e.CellStyle.SelectionForeColor = Theme.PeligroTexto;
            }
        }

        private void ActualizarEstado()
        {
            bool editando = _modo != Modo.Ver;

            txtcodigo.Enabled = _modo == Modo.Nuevo;
            txtdescripcion.Enabled = editando;
            txtpcompra.Enabled = editando;
            txtpventa.Enabled = editando;
            txtexistencia.Enabled = editando;
            txtminimo.Enabled = editando;
            txtmaximo.Enabled = editando;
            cbproveedor.Enabled = editando;
            txtbuscar.Enabled = !editando;
            cbFiltro.Enabled = !editando;
            dgarticulos.Enabled = !editando;

            btnNuevo.Enabled = !editando;
            btnGuardar.Enabled = editando;
            btnCancelar.Enabled = editando;
            btnEditar.Enabled = !editando && !string.IsNullOrEmpty(_clave);
            btnEliminar.Enabled = !editando && !string.IsNullOrEmpty(_clave);

            if (badgeModo != null)
            {
                badgeModo.Text = _modo == Modo.Nuevo ? "NUEVO" : (_modo == Modo.Editar ? "EDITANDO" : "CONSULTA");
                badgeModo.TextColor = _modo == Modo.Ver ? Theme.AzulTexto : Theme.AmarilloTexto;
                badgeModo.FillColor = _modo == Modo.Ver ? Theme.SuperficieAzul : Theme.SuperficieAmarilla;
            }
        }

        private void Limpiar()
        {
            txtcodigo.Clear();
            txtdescripcion.Clear();
            txtpcompra.Clear();
            txtpventa.Clear();
            txtexistencia.Clear();
            txtminimo.Clear();
            txtmaximo.Clear();
            cbproveedor.Text = string.Empty;
            lblError.Visible = false;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            _modo = Modo.Nuevo;
            _clave = null;
            Limpiar();
            dgarticulos.ClearSelection();
            ActualizarEstado();
            txtcodigo.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_clave)) return;
            _modo = Modo.Editar;
            ActualizarEstado();
            txtdescripcion.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            _modo = Modo.Ver;
            _clave = null;
            Limpiar();
            dgarticulos.ClearSelection();
            ActualizarEstado();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Validar())
                return;

            decimal compra;
            decimal venta;
            int existencia;
            int minimo;
            int maximo;
            if (!decimal.TryParse(txtpcompra.Text, out compra) ||
                !decimal.TryParse(txtpventa.Text, out venta) ||
                !int.TryParse(txtexistencia.Text, out existencia) ||
                !int.TryParse(txtminimo.Text, out minimo) ||
                !int.TryParse(txtmaximo.Text, out maximo))
            {
                MostrarError("Revisa los valores numéricos del artículo.");
                return;
            }

            if (minimo >= maximo)
            {
                MostrarError("El stock mínimo debe ser menor que el máximo.");
                txtminimo.Focus();
                return;
            }

            string codigo = txtcodigo.Text.Trim().Replace("'", "''");
            string descripcion = txtdescripcion.Text.Trim().Replace("'", "''");
            string proveedor = cbproveedor.Text.Trim().Replace("'", "''");
            miclase datos = new miclase();

            DataTable proveedorTabla = datos.Desplegar(
                "SELECT IdProv FROM proveedores WHERE NombProv='" + proveedor + "'");
            if (proveedorTabla == null || proveedorTabla.Rows.Count == 0)
            {
                MostrarError("Selecciona un proveedor válido.");
                cbproveedor.Focus();
                return;
            }
            string idProveedor = proveedorTabla.Rows[0]["IdProv"].ToString();

            if (_modo == Modo.Nuevo)
            {
                DataTable existente = datos.Desplegar(
                    "SELECT CodiArti FROM articulos WHERE CodiArti='" + codigo + "'");
                if (existente != null && existente.Rows.Count > 0)
                {
                    MostrarError("Ya existe un artículo con ese código.");
                    txtcodigo.Focus();
                    return;
                }

                datos.Ejecutar(
                    "INSERT INTO articulos VALUES('" + codigo + "','" + descripcion + "','" +
                    compra.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + "','" +
                    venta.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + "','" +
                    existencia + "','" + minimo + "','" + maximo + "','" + idProveedor + "')");
                _clave = codigo;
            }
            else
            {
                datos.Ejecutar(
                    "UPDATE articulos SET DescArti='" + descripcion +
                    "', PrecCompArti='" + compra.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) +
                    "', PrecVentArti='" + venta.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) +
                    "', ExisArti='" + existencia + "', StocMinArti='" + minimo +
                    "', StocMaxArti='" + maximo + "', proveedores_IdProv='" + idProveedor +
                    "' WHERE CodiArti='" + codigo + "'");
            }

            _modo = Modo.Ver;
            CargarGrid();
            SeleccionarPorClave(_clave);
            ActualizarEstado();
            MessageBox.Show(this, "El artículo se guardó correctamente.", "Artículos",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool Validar()
        {
            if (string.IsNullOrWhiteSpace(txtcodigo.Text) ||
                string.IsNullOrWhiteSpace(txtdescripcion.Text) ||
                string.IsNullOrWhiteSpace(txtpcompra.Text) ||
                string.IsNullOrWhiteSpace(txtpventa.Text) ||
                string.IsNullOrWhiteSpace(txtexistencia.Text) ||
                string.IsNullOrWhiteSpace(txtminimo.Text) ||
                string.IsNullOrWhiteSpace(txtmaximo.Text) ||
                string.IsNullOrWhiteSpace(cbproveedor.Text))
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
            if (string.IsNullOrEmpty(_clave)) return;

            DataTable usado = new miclase().Desplegar(
                "SELECT COUNT(*) FROM contenidoticket WHERE articulos_CodiArti='" + _clave.Replace("'", "''") + "'");
            if (usado != null && Convert.ToInt32(usado.Rows[0][0]) > 0)
            {
                MessageBox.Show(this,
                    "No se puede eliminar el artículo porque tiene ventas asociadas.",
                    "Artículo en uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(this,
                "¿Eliminar permanentemente el artículo " + txtdescripcion.Text + "?",
                "Eliminar artículo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (respuesta != DialogResult.Yes)
                return;

            new miclase().Ejecutar(
                "DELETE FROM articulos WHERE CodiArti='" + _clave.Replace("'", "''") + "'");
            _clave = null;
            Limpiar();
            CargarGrid();
            ActualizarEstado();
            MessageBox.Show(this, "El artículo se eliminó correctamente.", "Artículos",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SeleccionarPorClave(string clave)
        {
            if (string.IsNullOrEmpty(clave)) return;
            _cargando = true;
            foreach (DataGridViewRow fila in dgarticulos.Rows)
            {
                if (Convert.ToString(fila.Cells[0].Value) == clave)
                {
                    dgarticulos.CurrentCell = fila.Cells[0];
                    fila.Selected = true;
                    break;
                }
            }
            _cargando = false;
        }

        private void txtbuscar_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void cbFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            AplicarFiltro();
        }

        private void txtcodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                txtdescripcion.Focus();
                e.Handled = true;
            }
        }

        private void txtdescripcion_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                txtpcompra.Focus();
                e.Handled = true;
            }
        }

        private void txtpcompra_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloNumerosPD(e);
            if (e.KeyChar == 13)
            {
                txtpventa.Focus();
                e.Handled = true;
            }
        }

        private void txtpventa_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloNumerosPD(e);
            if (e.KeyChar == 13)
            {
                txtexistencia.Focus();
                e.Handled = true;
            }
        }

        private void txtexistencia_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloNumeros(e);
            if (e.KeyChar == 13)
            {
                txtminimo.Focus();
                e.Handled = true;
            }
        }

        private void txtminimo_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloNumeros(e);
            if (e.KeyChar == 13)
            {
                txtmaximo.Focus();
                e.Handled = true;
            }
        }

        private void txtmaximo_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloNumeros(e);
            if (e.KeyChar == 13)
            {
                cbproveedor.Focus();
                e.Handled = true;
            }
        }

        private void cbproveedor_KeyPress(object sender, KeyPressEventArgs e)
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

        private void frmArticulos_FormClosing(object sender, FormClosingEventArgs e)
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
