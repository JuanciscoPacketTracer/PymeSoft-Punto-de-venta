using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using PymeSoft.UI;
using PymeSoft.UI.Controls;

namespace PymeSoft
{
    public partial class frmVentas : UiPage
    {
        public string ingreso;
        /// <summary>
        /// Solo para pruebas automatizadas: evita imprimir y mostrar el mensaje final.
        /// </summary>
        public static bool ModoPrueba = false;

        private sealed class ArticuloItem
        {
            public int PresentacionId;
            public string Codigo;
            public string Descripcion;
            public decimal Precio;
            public decimal Costo;
            public decimal Stock;
            public decimal Minimo;

            public override string ToString()
            {
                return Codigo + " · " + Descripcion;
            }
        }

        private sealed class ClienteItem
        {
            public int Id;
            public string Nombre;
            public string Telefono;

            public override string ToString()
            {
                return Nombre;
            }
        }

        private DataTable _carrito;
        private UiBadge badgeFolio;
        private Label lblFechaHora;
        private string _folio = string.Empty;
        private decimal _articuloStock;
        private decimal _articuloMinimo;
        private int _articuloPresentacionId;
        private string _articuloCodigo;
        private string _articuloDescripcion;
        private ArticuloItem _articuloItem;
        private decimal _articuloPrecio;
        private decimal _articuloCosto;
        private decimal _subtotal;
        private decimal _iva;
        private decimal _total;
        private decimal _pago;
        private bool _cargandoCliente;
        private bool _cargandoArticulos;

        public frmVentas(string login)
        {
            InitializeComponent();
            ingreso = login;
            SetHeader("Ventas", "Registra una venta, cobra en efectivo o carga el saldo a crédito.");

            lblFechaHora = Ui.Texto(string.Empty, Theme.Pequena, Theme.TextoSecundario);
            lblFechaHora.Margin = new Padding(0, 8, 12, 0);
            HeaderActions.Controls.Add(lblFechaHora);

            badgeFolio = new UiBadge();
            badgeFolio.Size = new Size(104, 28);
            badgeFolio.Margin = new Padding(0, 8, 0, 0);
            badgeFolio.Text = "FOLIO 0";
            badgeFolio.FillColor = Theme.SuperficieAmarilla;
            badgeFolio.TextColor = Theme.AmarilloTexto;
            HeaderActions.Controls.Add(badgeFolio);

            PrepararCarrito();
            ActualizarEstado();
        }

        private void PrepararCarrito()
        {
            _carrito = new DataTable();
            _carrito.Columns.Add("PresentacionId", typeof(int));
            _carrito.Columns.Add("Código", typeof(string));
            _carrito.Columns.Add("Descripción", typeof(string));
            _carrito.Columns.Add("Cantidad", typeof(decimal));
            _carrito.Columns.Add("Precio", typeof(decimal));
            _carrito.Columns.Add("Costo", typeof(decimal));
            _carrito.Columns.Add("Total", typeof(decimal));

            dgCarrito.DataSource = _carrito;
            Ui.EstilizarGrid(dgCarrito);
            if (dgCarrito.Columns.Contains("PresentacionId"))
                dgCarrito.Columns["PresentacionId"].Visible = false;
            if (dgCarrito.Columns.Contains("Costo"))
                dgCarrito.Columns["Costo"].Visible = false;
            if (dgCarrito.Columns.Contains("Código"))
                dgCarrito.Columns["Código"].FillWeight = 60;
            if (dgCarrito.Columns.Contains("Descripción"))
                dgCarrito.Columns["Descripción"].FillWeight = 150;
            if (dgCarrito.Columns.Contains("Cantidad"))
            {
                dgCarrito.Columns["Cantidad"].FillWeight = 60;
                dgCarrito.Columns["Cantidad"].DefaultCellStyle.Format = "N3";
                dgCarrito.Columns["Cantidad"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgCarrito.Columns.Contains("Precio"))
            {
                dgCarrito.Columns["Precio"].FillWeight = 75;
                dgCarrito.Columns["Precio"].DefaultCellStyle.Format = "C2";
                dgCarrito.Columns["Precio"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgCarrito.Columns.Contains("Total"))
            {
                dgCarrito.Columns["Total"].FillWeight = 75;
                dgCarrito.Columns["Total"].DefaultCellStyle.Format = "C2";
                dgCarrito.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void frmVentas_Load(object sender, EventArgs e)
        {
            CargarArticulos();
            CargarClientes();
            NuevaVenta();
        }

        private void CargarClientes()
        {
            _cargandoCliente = true;
            cbCliente.Items.Clear();

            DataTable clientes = new miclase().Desplegar(
                "SELECT id, nombre, telefono FROM clientes WHERE activo=1 ORDER BY id");
            if (clientes != null)
            {
                foreach (DataRow fila in clientes.Rows)
                {
                    ClienteItem item = new ClienteItem();
                    item.Id = Convert.ToInt32(fila["id"]);
                    item.Nombre = fila["nombre"].ToString();
                    item.Telefono = fila["telefono"].ToString();
                    cbCliente.Items.Add(item);
                }
            }

            if (cbCliente.Items.Count > 0)
                cbCliente.SelectedIndex = 0;
            _cargandoCliente = false;
            ActualizarCliente();
        }

        private void cbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cargandoCliente) return;
            ActualizarCliente();
        }

        private void ActualizarCliente()
        {
            ClienteItem cliente = cbCliente.SelectedItem as ClienteItem;
            txtTelefono.Text = cliente == null ? string.Empty : cliente.Telefono;
            Recalcular();
        }

        private bool EsPublicoGeneral()
        {
            ClienteItem cliente = cbCliente.SelectedItem as ClienteItem;
            return cliente == null || cliente.Id == 1;
        }

        private void NuevaVenta()
        {
            _carrito.Rows.Clear();
            txtPago.Clear();
            checkIVA.Checked = false;
            checkIVA.Enabled = false;
            txtPago.Enabled = false;
            txtCodigo.Clear();
            _cargandoArticulos = true;
            cbDescripcion.SelectedIndex = -1;
            _cargandoArticulos = false;
            txtPrecio.Clear();
            txtCantidad.Text = "1";
            _articuloCodigo = null;
            _articuloDescripcion = null;
            _articuloItem = null;
            _articuloPrecio = 0m;
            _articuloCosto = 0m;
            _articuloStock = 0m;
            _articuloMinimo = 0m;
            _articuloPresentacionId = 0;
            _subtotal = 0m;
            _iva = 0m;
            _total = 0m;
            _pago = 0m;

            int siguiente = miclase.FolioSiguiente("id", "ventas");
            _folio = "V-" + siguiente.ToString("D6");
            badgeFolio.Text = "FOLIO " + _folio;
            lblFechaHora.Text = DateTime.Now.ToString("dd/MM/yy · HH:mm");
            lblAyudaCaptura.ForeColor = Theme.TextoTenue;
            lblAyudaCaptura.Text = "Escribe el código o selecciona un artículo de la lista. Después indica la cantidad y agrega.";

            dgCarrito.ClearSelection();
            ActualizarEstado();
            txtCodigo.Focus();
        }

        private void CargarArticulos()
        {
            _cargandoArticulos = true;
            cbDescripcion.Items.Clear();

            DataTable articulos = new miclase().Desplegar(
                "SELECT pr.id, pr.sku, CONCAT(p.nombre, ' · ', pr.nombre) AS descripcion, " +
                "pr.precio_venta, pr.precio_compra, pr.stock, pr.stock_min " +
                "FROM presentaciones pr JOIN productos p ON p.id = pr.producto_id " +
                "WHERE pr.activo=1 ORDER BY p.nombre, pr.nombre");

            if (articulos != null)
            {
                foreach (DataRow fila in articulos.Rows)
                {
                    ArticuloItem item = new ArticuloItem();
                    item.PresentacionId = Convert.ToInt32(fila["id"]);
                    item.Codigo = fila["sku"].ToString();
                    item.Descripcion = fila["descripcion"].ToString();
                    item.Precio = Convert.ToDecimal(fila["precio_venta"]);
                    item.Costo = Convert.ToDecimal(fila["precio_compra"]);
                    item.Stock = Convert.ToDecimal(fila["stock"]);
                    item.Minimo = Convert.ToDecimal(fila["stock_min"]);
                    cbDescripcion.Items.Add(item);
                }
            }

            cbDescripcion.SelectedIndex = -1;
            _cargandoArticulos = false;
        }

        private ArticuloItem BuscarItem(string codigo)
        {
            foreach (object objeto in cbDescripcion.Items)
            {
                ArticuloItem item = objeto as ArticuloItem;
                if (item != null && string.Equals(item.Codigo, codigo,
                    StringComparison.OrdinalIgnoreCase))
                    return item;
            }
            return null;
        }

        private bool SeleccionarArticulo(ArticuloItem item)
        {
            if (item == null)
                return false;

            _articuloItem = item;
            _articuloPresentacionId = item.PresentacionId;
            _articuloCodigo = item.Codigo;
            _articuloDescripcion = item.Descripcion;
            _articuloPrecio = item.Precio;
            _articuloCosto = item.Costo;
            _articuloStock = item.Stock;
            _articuloMinimo = item.Minimo;

            txtCodigo.Text = item.Codigo;
            txtPrecio.Text = Ui.Moneda(item.Precio);
            txtCantidad.Text = "1";

            if (item.Stock <= 0)
            {
                MostrarMensaje("El artículo no tiene existencia disponible.", true);
                return false;
            }

            MostrarMensaje("Artículo seleccionado. Indica la cantidad y presiona Agregar.", false);
            txtCantidad.Focus();
            txtCantidad.SelectAll();
            return true;
        }

        private void cbDescripcion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cargandoArticulos) return;
            SeleccionarArticulo(cbDescripcion.SelectedItem as ArticuloItem);
        }

        private bool BuscarProducto()
        {
            string codigo = txtCodigo.Text.Trim();
            if (codigo.Length == 0)
            {
                MostrarMensaje("Escribe el código o selecciona un artículo de la lista.", true);
                txtCodigo.Focus();
                return false;
            }

            ArticuloItem item = BuscarItem(codigo);
            if (item == null)
            {
                DataTable articulo = new miclase().Desplegar(
                    "SELECT pr.id, pr.sku, CONCAT(p.nombre, ' · ', pr.nombre) AS descripcion, " +
                    "pr.precio_venta, pr.precio_compra, pr.stock, pr.stock_min " +
                    "FROM presentaciones pr JOIN productos p ON p.id = pr.producto_id " +
                    "WHERE pr.sku='" + codigo.Replace("'", "''") + "' AND pr.activo=1");

                if (articulo == null || articulo.Rows.Count == 0)
                {
                    MostrarMensaje("No existe un artículo con el código " + codigo + ".", true);
                    txtCodigo.SelectAll();
                    return false;
                }

                DataRow fila = articulo.Rows[0];
                item = new ArticuloItem();
                item.PresentacionId = Convert.ToInt32(fila["id"]);
                item.Codigo = fila["sku"].ToString();
                item.Descripcion = fila["descripcion"].ToString();
                item.Precio = Convert.ToDecimal(fila["precio_venta"]);
                item.Costo = Convert.ToDecimal(fila["precio_compra"]);
                item.Stock = Convert.ToDecimal(fila["stock"]);
                item.Minimo = Convert.ToDecimal(fila["stock_min"]);

                _cargandoArticulos = true;
                cbDescripcion.Items.Add(item);
                cbDescripcion.SelectedItem = item;
                _cargandoArticulos = false;
            }
            else
            {
                _cargandoArticulos = true;
                cbDescripcion.SelectedItem = item;
                _cargandoArticulos = false;
            }

            return SeleccionarArticulo(item);
        }

        private void AgregarProducto()
        {
            if (_articuloCodigo == null || txtCodigo.Text.Trim() != _articuloCodigo)
            {
                if (!BuscarProducto())
                    return;
            }

            decimal cantidad;
            if (!decimal.TryParse(txtCantidad.Text, NumberStyles.Number,
                CultureInfo.CurrentCulture, out cantidad) || cantidad <= 0)
            {
                MostrarMensaje("La cantidad debe ser un número mayor a cero.", true);
                txtCantidad.Focus();
                txtCantidad.SelectAll();
                return;
            }

            if (cantidad > _articuloStock)
            {
                MostrarMensaje("Solo hay " + _articuloStock.ToString("0.###") + " disponibles.", true);
                txtCantidad.Focus();
                txtCantidad.SelectAll();
                return;
            }

            DataRow existente = null;
            foreach (DataRow fila in _carrito.Rows)
            {
                if (Convert.ToString(fila["Código"]) == _articuloCodigo)
                {
                    existente = fila;
                    break;
                }
            }

            if (existente != null)
            {
                decimal acumulada = Convert.ToDecimal(existente["Cantidad"]) + cantidad;
                if (acumulada > _articuloStock)
                {
                    MostrarMensaje("La cantidad en el carrito supera la existencia disponible.", true);
                    return;
                }
                existente["Cantidad"] = acumulada;
                existente["Total"] = acumulada * _articuloPrecio;
            }
            else
            {
                DataRow nueva = _carrito.NewRow();
                nueva["PresentacionId"] = _articuloPresentacionId;
                nueva["Código"] = _articuloCodigo;
                nueva["Descripción"] = _articuloDescripcion;
                nueva["Cantidad"] = cantidad;
                nueva["Precio"] = _articuloPrecio;
                nueva["Costo"] = _articuloCosto;
                nueva["Total"] = cantidad * _articuloPrecio;
                _carrito.Rows.Add(nueva);
            }

            if (_articuloStock - cantidad <= _articuloMinimo)
                MostrarMensaje("Quedarán " + (_articuloStock - cantidad).ToString("0.###") +
                    " unidades; el mínimo es " + _articuloMinimo.ToString("0.###") + ".", true);
            else
                MostrarMensaje("Artículo agregado al carrito.", false);

            if (_articuloItem != null)
                _articuloItem.Stock = Math.Max(0m, _articuloItem.Stock - cantidad);

            _articuloCodigo = null;
            _articuloDescripcion = null;
            _articuloItem = null;
            _articuloPrecio = 0m;
            _articuloCosto = 0m;
            _articuloStock = 0m;
            _articuloMinimo = 0m;
            _articuloPresentacionId = 0;
            txtCodigo.Clear();
            _cargandoArticulos = true;
            cbDescripcion.SelectedIndex = -1;
            _cargandoArticulos = false;
            txtPrecio.Clear();
            txtCantidad.Text = "1";
            dgCarrito.ClearSelection();
            Recalcular();
            txtCodigo.Focus();
        }

        private void ActualizarEstado()
        {
            Recalcular();
        }

        private void Recalcular()
        {
            _subtotal = 0m;
            foreach (DataRow fila in _carrito.Rows)
                _subtotal += Convert.ToDecimal(fila["Total"]);

            _iva = checkIVA.Checked ? _subtotal * 0.16m : 0m;
            _total = _subtotal + _iva;
            _pago = LeerMonto(txtPago.Text);

            lblSubtotalValor.Text = Ui.Moneda(_subtotal);
            lblIvaValor.Text = Ui.Moneda(_iva);
            lblTotalValor.Text = Ui.Moneda(_total);

            bool hay = _carrito.Rows.Count > 0;
            lblCarrito.Text = "Carrito · " + _carrito.Rows.Count +
                (_carrito.Rows.Count == 1 ? " artículo" : " artículos");
            btnQuitar.Enabled = hay && dgCarrito.CurrentRow != null;
            btnCancelarVenta.Enabled = hay;
            txtPago.Enabled = hay;
            checkIVA.Enabled = hay;

            if (!hay)
            {
                _pago = 0m;
                lblCambio.Text = "Cambio";
                lblCambioValor.Text = "—";
                lblCambioValor.ForeColor = Theme.TextoTenue;
                lblCreditoInfo.Visible = false;
                btnCobrar.Enabled = false;
                btnCredito.Enabled = false;
                return;
            }

            if (_pago >= _total)
            {
                lblCambio.Text = "Cambio";
                lblCambioValor.Text = Ui.Moneda(_pago - _total);
                lblCambioValor.ForeColor = Theme.ExitoTexto;
            }
            else
            {
                lblCambio.Text = "Falta";
                lblCambioValor.Text = Ui.Moneda(_total - _pago);
                lblCambioValor.ForeColor = Theme.PeligroTexto;
            }

            bool publico = EsPublicoGeneral();
            btnCobrar.Enabled = _pago >= _total;
            btnCredito.Enabled = !publico && _pago < _total;
            lblCreditoInfo.Visible = !publico && _pago < _total;
        }

        private static decimal LeerMonto(string texto)
        {
            decimal monto;
            if (decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out monto))
                return monto;
            return 0m;
        }

        private void MostrarMensaje(string mensaje, bool advertencia)
        {
            lblAyudaCaptura.Text = mensaje;
            lblAyudaCaptura.ForeColor = advertencia ? Theme.PeligroTexto : Theme.TextoSecundario;
        }

        private void txtCodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                BuscarProducto();
                e.Handled = true;
            }
        }

        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloNumerosPD(e);
            if (e.KeyChar == 13)
            {
                AgregarProducto();
                e.Handled = true;
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            AgregarProducto();
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgCarrito.CurrentRow == null) return;

            DataRowView vista = dgCarrito.CurrentRow.DataBoundItem as DataRowView;
            if (vista != null)
                _carrito.Rows.Remove(vista.Row);
            else if (dgCarrito.CurrentRow.Index >= 0 && dgCarrito.CurrentRow.Index < _carrito.Rows.Count)
                _carrito.Rows.RemoveAt(dgCarrito.CurrentRow.Index);

            Recalcular();
            txtCodigo.Focus();
        }

        private void dgCarrito_Paint(object sender, PaintEventArgs e)
        {
            if (_carrito == null || _carrito.Rows.Count > 0)
                return;

            string titulo = "El carrito está vacío";
            string subtitulo = "Agrega un artículo para comenzar la venta.";
            Size tamTitulo = TextRenderer.MeasureText(titulo, Theme.CuerpoBold);
            Size tamSub = TextRenderer.MeasureText(subtitulo, Theme.Cuerpo);
            int centroX = dgCarrito.ClientSize.Width / 2;
            int y = dgCarrito.ClientSize.Height / 2 - (tamTitulo.Height + tamSub.Height + 6) / 2;

            TextRenderer.DrawText(e.Graphics, titulo, Theme.CuerpoBold,
                new Point(centroX - tamTitulo.Width / 2, y), Theme.TextoSecundario);
            TextRenderer.DrawText(e.Graphics, subtitulo, Theme.Cuerpo,
                new Point(centroX - tamSub.Width / 2, y + tamTitulo.Height + 6), Theme.TextoTenue);
        }

        private void dgCarrito_SelectionChanged(object sender, EventArgs e)
        {
            btnQuitar.Enabled = _carrito.Rows.Count > 0 && dgCarrito.CurrentRow != null;
        }

        private void checkIVA_CheckedChanged(object sender, EventArgs e)
        {
            Recalcular();
        }

        private void txtPago_TextChanged(object sender, EventArgs e)
        {
            Recalcular();
        }

        private void txtPago_KeyPress(object sender, KeyPressEventArgs e)
        {
            miclase.SoloNumerosPD(e);
            if (e.KeyChar == 13 && btnCobrar.Enabled)
            {
                btnCobrar.PerformClick();
                e.Handled = true;
            }
        }

        private void btnCobrar_Click(object sender, EventArgs e)
        {
            if (_carrito.Rows.Count == 0) return;
            if (_pago < _total)
            {
                MostrarMensaje("El pago debe cubrir el total de la venta.", true);
                txtPago.Focus();
                return;
            }
            RegistrarVenta(false);
        }

        private void btnCredito_Click(object sender, EventArgs e)
        {
            if (_carrito.Rows.Count == 0) return;
            if (EsPublicoGeneral())
            {
                MostrarMensaje("El público general no puede comprar a crédito.", true);
                return;
            }
            if (_pago >= _total)
            {
                RegistrarVenta(false);
                return;
            }

            decimal saldo = _total - _pago;
            if (ModoPrueba)
            {
                RegistrarVenta(true);
                return;
            }

            DialogResult respuesta = MessageBox.Show(this,
                "Se cargarán " + Ui.Moneda(saldo) + " a la cuenta del cliente. ¿Continuar?",
                "Venta a crédito", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
                RegistrarVenta(true);
        }

        private void btnCancelarVenta_Click(object sender, EventArgs e)
        {
            if (_carrito.Rows.Count == 0) return;
            DialogResult respuesta = MessageBox.Show(this,
                "¿Cancelar la venta actual y vaciar el carrito?",
                "Cancelar venta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
                NuevaVenta();
        }

        private void RegistrarVenta(bool credito)
        {
            ClienteItem cliente = cbCliente.SelectedItem as ClienteItem;
            if (cliente == null)
            {
                MostrarMensaje("Selecciona un cliente para la venta.", true);
                return;
            }

            decimal cambio = credito ? 0m : _pago - _total;
            decimal saldo = credito ? _total - _pago : 0m;
            string folioFinal = string.Empty;

            using (MySqlConnection conexion = new MySqlConnection(miclase.conexion))
            {
                conexion.Open();
                using (MySqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        int estado = credito ? 2 : 1;
                        int ventaId;
                        using (MySqlCommand comando = new MySqlCommand(
                            "INSERT INTO ventas (folio, cliente_id, usuario_id, fecha_hora, subtotal, iva, total, estado_id, metodo_pago_id, notas) " +
                            "VALUES(NULL, @cliente, @usuario, NOW(), @subtotal, @iva, @total, @estado, 1, NULL)",
                            conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@cliente", cliente.Id);
                            comando.Parameters.AddWithValue("@usuario", Convert.ToInt32(ingreso));
                            comando.Parameters.AddWithValue("@subtotal", _subtotal);
                            comando.Parameters.AddWithValue("@iva", _iva);
                            comando.Parameters.AddWithValue("@total", _total);
                            comando.Parameters.AddWithValue("@estado", estado);
                            comando.ExecuteNonQuery();
                        }

                        using (MySqlCommand comando = new MySqlCommand(
                            "SELECT LAST_INSERT_ID()", conexion, transaccion))
                        {
                            ventaId = Convert.ToInt32(comando.ExecuteScalar());
                        }

                        folioFinal = "V-" + ventaId.ToString("D6");
                        using (MySqlCommand comando = new MySqlCommand(
                            "UPDATE ventas SET folio=@folio WHERE id=@id", conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@folio", folioFinal);
                            comando.Parameters.AddWithValue("@id", ventaId);
                            comando.ExecuteNonQuery();
                        }

                        foreach (DataRow fila in _carrito.Rows)
                        {
                            int presentacionId = Convert.ToInt32(fila["PresentacionId"]);
                            decimal cantidad = Convert.ToDecimal(fila["Cantidad"]);
                            decimal precio = Convert.ToDecimal(fila["Precio"]);
                            decimal costo = Convert.ToDecimal(fila["Costo"]);
                            decimal totalLinea = Convert.ToDecimal(fila["Total"]);
                            string descripcion = Convert.ToString(fila["Descripción"]);
                            decimal stockAnterior;
                            decimal stockNuevo;

                            using (MySqlCommand comando = new MySqlCommand(
                                "SELECT stock FROM presentaciones WHERE id=@id FOR UPDATE", conexion, transaccion))
                            {
                                comando.Parameters.AddWithValue("@id", presentacionId);
                                stockAnterior = Convert.ToDecimal(comando.ExecuteScalar());
                            }

                            if (stockAnterior < cantidad)
                                throw new InvalidOperationException("No hay existencia suficiente de " + descripcion + ".");

                            stockNuevo = stockAnterior - cantidad;
                            using (MySqlCommand comando = new MySqlCommand(
                                "UPDATE presentaciones SET stock=@stock WHERE id=@id", conexion, transaccion))
                            {
                                comando.Parameters.AddWithValue("@stock", stockNuevo);
                                comando.Parameters.AddWithValue("@id", presentacionId);
                                comando.ExecuteNonQuery();
                            }

                            using (MySqlCommand comando = new MySqlCommand(
                                "INSERT INTO venta_detalles (venta_id, presentacion_id, descripcion, cantidad, " +
                                "precio_unitario, costo_unitario, descuento, subtotal) " +
                                "VALUES(@venta, @presentacion, @descripcion, @cantidad, @precio, @costo, 0, @subtotal)",
                                conexion, transaccion))
                            {
                                comando.Parameters.AddWithValue("@venta", ventaId);
                                comando.Parameters.AddWithValue("@presentacion", presentacionId);
                                comando.Parameters.AddWithValue("@descripcion", descripcion);
                                comando.Parameters.AddWithValue("@cantidad", cantidad);
                                comando.Parameters.AddWithValue("@precio", precio);
                                comando.Parameters.AddWithValue("@costo", costo);
                                comando.Parameters.AddWithValue("@subtotal", totalLinea);
                                comando.ExecuteNonQuery();
                            }

                            using (MySqlCommand comando = new MySqlCommand(
                                "INSERT INTO movimientos_inventario (presentacion_id, tipo_id, cantidad, stock_anterior, " +
                                "stock_nuevo, motivo, referencia, usuario_id) " +
                                "VALUES(@presentacion, 4, @cantidad, @anterior, @nuevo, 'Venta', @folio, @usuario)",
                                conexion, transaccion))
                            {
                                comando.Parameters.AddWithValue("@presentacion", presentacionId);
                                comando.Parameters.AddWithValue("@cantidad", cantidad);
                                comando.Parameters.AddWithValue("@anterior", stockAnterior);
                                comando.Parameters.AddWithValue("@nuevo", stockNuevo);
                                comando.Parameters.AddWithValue("@folio", folioFinal);
                                comando.Parameters.AddWithValue("@usuario", Convert.ToInt32(ingreso));
                                comando.ExecuteNonQuery();
                            }
                        }

                        if (_pago > 0)
                        {
                            using (MySqlCommand comando = new MySqlCommand(
                                "INSERT INTO pagos_venta (venta_id, metodo_pago_id, monto, referencia, fecha_hora, usuario_id) " +
                                "VALUES(@venta, 1, @monto, NULL, NOW(), @usuario)", conexion, transaccion))
                            {
                                comando.Parameters.AddWithValue("@venta", ventaId);
                                comando.Parameters.AddWithValue("@monto", _pago);
                                comando.Parameters.AddWithValue("@usuario", Convert.ToInt32(ingreso));
                                comando.ExecuteNonQuery();
                            }
                        }

                        if (credito && saldo > 0)
                        {
                            using (MySqlCommand comando = new MySqlCommand(
                                "INSERT INTO cuentas_por_cobrar (cliente_id, venta_id, monto_original, saldo, " +
                                "fecha_vencimiento, estado_id) VALUES(@cliente, @venta, @total, @saldo, NULL, 1)",
                                conexion, transaccion))
                            {
                                comando.Parameters.AddWithValue("@cliente", cliente.Id);
                                comando.Parameters.AddWithValue("@venta", ventaId);
                                comando.Parameters.AddWithValue("@total", _total);
                                comando.Parameters.AddWithValue("@saldo", saldo);
                                comando.ExecuteNonQuery();
                            }
                        }

                        transaccion.Commit();
                        _folio = folioFinal;
                    }
                    catch (Exception ex)
                    {
                        transaccion.Rollback();
                        CargarArticulos();
                        if (!ModoPrueba)
                        {
                            MessageBox.Show(this, "No se pudo registrar la venta.\n" + ex.Message,
                                "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        return;
                    }
                }
            }

            if (!ModoPrueba)
            {
                ImprimirTicket(credito, saldo);
                MessageBox.Show(this, "La venta " + _folio + " se registró correctamente.", "Ventas",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            NuevaVenta();        }

        private void ImprimirTicket(bool credito, decimal saldo)
        {
            try
            {
                miclase datos = new miclase();
                DataTable usuario = datos.Desplegar(
                    "SELECT nombre_completo FROM usuarios WHERE id='" + ingreso + "'");
                string atendido = (usuario != null && usuario.Rows.Count > 0)
                    ? usuario.Rows[0]["nombre_completo"].ToString()
                    : "Usuario";

                ClsTicket ticket = new ClsTicket();
                ticket.HeaderImage = Ui.Logo();
                ticket.FontName = "Lucida Console";
                ticket.FontSize = 10;
                ticket.MaxChar = 35;
                ticket.MaxCharDescription = 20;

                ticket.AddHeaderLine(AppConfig.NombreProducto + " · Punto de venta");
                ticket.AddHeaderLine("Miguel Alemán #123");
                ticket.AddHeaderLine("Tel: 6734532934");
                ticket.AddHeaderLine("Fecha: " + DateTime.Now.ToString("dd/MM/yyyy"));
                ticket.AddHeaderLine("Hora: " + DateTime.Now.ToString("HH:mm"));
                ticket.AddHeaderLine(new string('=', 35));
                ticket.AddHeaderLine("Ticket: " + _folio);
                ticket.AddHeaderLine("Atendido por: " + atendido);
                ticket.AddHeaderLine(new string('=', 35));
                ticket.AddHeaderLine("Cliente: " + cbCliente.Text);
                ticket.AddHeaderLine(new string('=', 35));

                foreach (DataRow fila in _carrito.Rows)
                {
                    ticket.AddItem(Convert.ToDecimal(fila["Cantidad"]).ToString("0.###"),
                        Convert.ToString(fila["Descripción"]),
                        Ui.Moneda(Convert.ToDecimal(fila["Total"])));
                }

                if (checkIVA.Checked)
                {
                    ticket.AddTotal("Subtotal: ", Ui.Moneda(_subtotal));
                    ticket.AddTotal("IVA: ", Ui.Moneda(_iva));
                }
                ticket.AddTotal("Total: ", Ui.Moneda(_total));

                if (credito)
                {
                    ticket.AddTotal("Abono: ", Ui.Moneda(_pago));
                    ticket.AddTotal("Deuda: ", Ui.Moneda(saldo));
                }
                else
                {
                    ticket.AddTotal("Pago: ", Ui.Moneda(_pago));
                    ticket.AddTotal("Cambio: ", Ui.Moneda(_pago - _total));
                }

                ticket.AddFooterLine(new string('=', 35));
                ticket.AddFooterLine("¡Gracias por su compra!");
                if (EsPublicoGeneral())
                    ticket.AddFooterLine("Conviértete en cliente para pagar a crédito.");
                ticket.AddFooterLine("Visítanos nuevamente.");

                string documentos = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                if (string.IsNullOrWhiteSpace(documentos))
                    documentos = Application.StartupPath;
                string carpeta = Path.Combine(documentos, "PymeSoft", "Tickets");
                Directory.CreateDirectory(carpeta);

                string nombreArchivo = "Ticket_" + _folio.Replace("-", string.Empty) +
                    "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";
                string archivo = Path.Combine(carpeta, nombreArchivo);
                ticket.GuardarPdf(archivo);

                if (!Navegador.AbrirPdf(archivo))
                {
                    MessageBox.Show(this, "El ticket se guardó en:\n" + archivo +
                        "\n\nNo se pudo abrir el navegador automáticamente.",
                        "Ticket PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "La venta se guardó, pero no se pudo generar el ticket PDF.\n" + ex.Message,
                    "Ticket PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                if (_carrito.Rows.Count > 0)
                {
                    btnCancelarVenta.PerformClick();
                    e.Handled = true;
                }
                else
                {
                    Close();
                }
            }
            base.OnKeyDown(e);
        }

        private void frmVentas_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.ApplicationExitCall)
                return;

            if (_carrito.Rows.Count > 0)
            {
                DialogResult respuesta = MessageBox.Show(this,
                    "Hay una venta sin cobrar. ¿Deseas salir y descartarla?",
                    "Venta sin cobrar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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
