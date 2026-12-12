using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using PymeSoftJuan.UI;
using PymeSoftJuan.UI.Controls;

namespace PymeSoftJuan
{
    public partial class frmVentas : UiPage
    {
        public string ingreso;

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
        private int _folio;
        private int _articuloStock;
        private int _articuloMinimo;
        private string _articuloCodigo;
        private string _articuloDescripcion;
        private decimal _articuloPrecio;
        private decimal _subtotal;
        private decimal _iva;
        private decimal _total;
        private decimal _pago;
        private bool _cargandoCliente;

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
            _carrito.Columns.Add("Código", typeof(string));
            _carrito.Columns.Add("Descripción", typeof(string));
            _carrito.Columns.Add("Cantidad", typeof(int));
            _carrito.Columns.Add("Precio", typeof(decimal));
            _carrito.Columns.Add("Total", typeof(decimal));

            dgCarrito.DataSource = _carrito;
            Ui.EstilizarGrid(dgCarrito);
            if (dgCarrito.Columns.Contains("Código"))
                dgCarrito.Columns["Código"].FillWeight = 60;
            if (dgCarrito.Columns.Contains("Descripción"))
                dgCarrito.Columns["Descripción"].FillWeight = 150;
            if (dgCarrito.Columns.Contains("Cantidad"))
            {
                dgCarrito.Columns["Cantidad"].FillWeight = 55;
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
            CargarClientes();
            NuevaVenta();
        }

        private void CargarClientes()
        {
            _cargandoCliente = true;
            cbCliente.Items.Clear();

            DataTable clientes = new miclase().Desplegar(
                "SELECT IdClie, NombClie, TeleClie FROM clientes ORDER BY IdClie");
            if (clientes != null)
            {
                foreach (DataRow fila in clientes.Rows)
                {
                    ClienteItem item = new ClienteItem();
                    item.Id = Convert.ToInt32(fila["IdClie"]);
                    item.Nombre = fila["NombClie"].ToString();
                    item.Telefono = fila["TeleClie"].ToString();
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
            txtDescripcion.Clear();
            txtPrecio.Clear();
            txtCantidad.Text = "1";
            _articuloCodigo = null;
            _articuloDescripcion = null;
            _articuloPrecio = 0m;
            _articuloStock = 0;
            _articuloMinimo = 0;
            _subtotal = 0m;
            _iva = 0m;
            _total = 0m;
            _pago = 0m;

            _folio = miclase.FolioSiguiente("IdEncaTick", "encabezadoticket");
            badgeFolio.Text = "FOLIO " + _folio;
            lblFechaHora.Text = DateTime.Now.ToString("dd/MM/yy · HH:mm");
            lblAyudaCaptura.ForeColor = Theme.TextoTenue;
            lblAyudaCaptura.Text = "Captura el código y presiona Enter para buscar. Después indica la cantidad y agrega.";

            dgCarrito.ClearSelection();
            ActualizarEstado();
            txtCodigo.Focus();
        }

        private bool BuscarProducto()
        {
            string codigo = txtCodigo.Text.Trim();
            if (codigo.Length == 0)
            {
                MostrarMensaje("Escribe el código de un artículo.", true);
                txtCodigo.Focus();
                return false;
            }

            DataTable articulo = new miclase().Desplegar(
                "SELECT DescArti, PrecVentArti, ExisArti, StocMinArti FROM articulos WHERE CodiArti='" +
                codigo.Replace("'", "''") + "'");

            if (articulo == null || articulo.Rows.Count == 0)
            {
                MostrarMensaje("No existe un artículo con el código " + codigo + ".", true);
                txtCodigo.SelectAll();
                return false;
            }

            DataRow fila = articulo.Rows[0];
            _articuloCodigo = codigo;
            _articuloDescripcion = fila["DescArti"].ToString();
            _articuloPrecio = Convert.ToDecimal(fila["PrecVentArti"]);
            _articuloStock = Convert.ToInt32(fila["ExisArti"]);
            _articuloMinimo = Convert.ToInt32(fila["StocMinArti"]);

            if (_articuloStock <= 0)
            {
                MostrarMensaje("El artículo no tiene existencia disponible.", true);
                txtDescripcion.Text = _articuloDescripcion;
                txtPrecio.Text = Ui.Moneda(_articuloPrecio);
                return false;
            }

            txtDescripcion.Text = _articuloDescripcion;
            txtPrecio.Text = Ui.Moneda(_articuloPrecio);
            txtCantidad.Text = "1";
            MostrarMensaje("Artículo encontrado. Indica la cantidad y presiona Agregar.", false);
            txtCantidad.Focus();
            txtCantidad.SelectAll();
            return true;
        }

        private void AgregarProducto()
        {
            if (_articuloCodigo == null || txtCodigo.Text.Trim() != _articuloCodigo)
            {
                if (!BuscarProducto())
                    return;
            }

            int cantidad;
            if (!int.TryParse(txtCantidad.Text, out cantidad) || cantidad <= 0)
            {
                MostrarMensaje("La cantidad debe ser un número mayor a cero.", true);
                txtCantidad.Focus();
                txtCantidad.SelectAll();
                return;
            }

            if (cantidad > _articuloStock)
            {
                MostrarMensaje("Solo hay " + _articuloStock + " unidades disponibles.", true);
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
                int acumulada = Convert.ToInt32(existente["Cantidad"]) + cantidad;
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
                nueva["Código"] = _articuloCodigo;
                nueva["Descripción"] = _articuloDescripcion;
                nueva["Cantidad"] = cantidad;
                nueva["Precio"] = _articuloPrecio;
                nueva["Total"] = cantidad * _articuloPrecio;
                _carrito.Rows.Add(nueva);
            }

            if (_articuloStock - cantidad <= _articuloMinimo)
                MostrarMensaje("Quedarán " + (_articuloStock - cantidad) + " unidades; el mínimo es " + _articuloMinimo + ".", true);
            else
                MostrarMensaje("Artículo agregado al carrito.", false);

            _articuloCodigo = null;
            _articuloDescripcion = null;
            _articuloPrecio = 0m;
            _articuloStock = 0;
            _articuloMinimo = 0;
            txtCodigo.Clear();
            txtDescripcion.Clear();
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
            miclase.SoloNumeros(e);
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

            string fecha = DateTime.Now.ToString("dd/MM/yy");
            string hora = DateTime.Now.ToString("HH:mm");
            decimal cambio = credito ? 0m : _pago - _total;
            decimal saldo = credito ? _total - _pago : 0m;
            miclase datos = new miclase();

            datos.Ejecutar(
                "INSERT INTO encabezadoticket VALUES('" + _folio + "','" +
                _total.ToString("0.00", CultureInfo.InvariantCulture) + "','" +
                _pago.ToString("0.00", CultureInfo.InvariantCulture) + "','" +
                cambio.ToString("0.00", CultureInfo.InvariantCulture) + "','" +
                fecha + "','" + hora + "','" + cliente.Id + "','" + ingreso + "')");

            foreach (DataRow fila in _carrito.Rows)
            {
                int contenido = miclase.FolioSiguiente("IdContTick", "contenidoticket");
                string codigo = Convert.ToString(fila["Código"]).Replace("'", "''");
                int cantidad = Convert.ToInt32(fila["Cantidad"]);
                decimal totalLinea = Convert.ToDecimal(fila["Total"]);

                datos.Ejecutar(
                    "INSERT INTO contenidoticket VALUES('" + contenido + "','" + cantidad + "','" +
                    totalLinea.ToString("0.00", CultureInfo.InvariantCulture) + "','" +
                    codigo + "','" + _folio + "')");

                datos.Ejecutar(
                    "UPDATE articulos SET ExisArti=ExisArti-" + cantidad +
                    " WHERE CodiArti='" + codigo + "'");
            }

            if (credito && saldo > 0)
            {
                DataTable deuda = datos.Desplegar(
                    "SELECT CanDeu FROM deudas WHERE clientes_IdClie='" + cliente.Id + "'");
                if (deuda != null && deuda.Rows.Count > 0)
                {
                    decimal actual = Convert.ToDecimal(deuda.Rows[0]["CanDeu"]);
                    datos.Ejecutar(
                        "UPDATE deudas SET CanDeu='" +
                        (actual + saldo).ToString("0.00", CultureInfo.InvariantCulture) +
                        "' WHERE clientes_IdClie='" + cliente.Id + "'");
                }
                else
                {
                    datos.Ejecutar(
                        "INSERT INTO deudas VALUES('" +
                        saldo.ToString("0.00", CultureInfo.InvariantCulture) + "','" + cliente.Id + "')");
                }
            }

            ImprimirTicket(credito, saldo);
            MessageBox.Show(this, "La venta se registró correctamente.", "Ventas",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            NuevaVenta();
        }

        private void ImprimirTicket(bool credito, decimal saldo)
        {
            try
            {
                miclase datos = new miclase();
                DataTable usuario = datos.Desplegar(
                    "SELECT NombUsua FROM usuarios WHERE IdUsu='" + ingreso + "'");
                string atendido = (usuario != null && usuario.Rows.Count > 0)
                    ? usuario.Rows[0]["NombUsua"].ToString()
                    : "Usuario";

                ClsTicket ticket = new ClsTicket();
                ticket.HeaderImage = Ui.Logo();
                ticket.FontName = "Lucida Console";
                ticket.FontSize = 10;
                ticket.MaxChar = 35;
                ticket.MaxCharDescription = 20;

                ticket.AddHeaderLine("PymeSoft · Punto de venta");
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
                    ticket.AddItem(Convert.ToString(fila["Cantidad"]),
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

                string impresora = "Microsoft Print to PDF";
                if (ticket.PrinterExists(impresora))
                    ticket.PrintTicket(impresora);
                else
                    MessageBox.Show(this, "No se encontró la impresora " + impresora + ".",
                        "Impresión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "La venta se guardó, pero no se pudo imprimir el ticket.\n" + ex.Message,
                    "Impresión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
