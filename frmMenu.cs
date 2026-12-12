using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using desarrollofacil;
namespace PymeSoftJuan
{
    public partial class frmMenu : Form
    {
        public string ingreso;
        public frmMenu(string login)
        {
            InitializeComponent();
            ingreso = login;
        }
        string[] cn = {"127.0.0.1","root","rootroot","bdpymes"};
        private void catalogosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmClientes fc = new frmClientes(ingreso);
            fc.Show();
            this.Hide();
        }

        private void proveedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmProveedores fc = new frmProveedores(ingreso);
            fc.Show();
            this.Hide();
        }

        private void artículosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmArticulos fc = new frmArticulos(ingreso);
            fc.Show();
            this.Hide();
        }

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUsuarios fc = new frmUsuarios(ingreso);
            fc.Show();
            this.Hide();
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {
            miclase c = new miclase();
            DataTable dt = c.Desplegar("SELECT RolUsua from usuarios where IdUsu= '" + ingreso + "'");
            if (dt.Rows[0]["RolUsua"].ToString() == "OPERADOR")
            {
                usuariosToolStripMenuItem.Visible = false;
                clientesToolStripMenuItem.Visible = false;
                proveedoresToolStripMenuItem.Visible = false;
                artículosToolStripMenuItem.Visible = false;
            }
            else
                if (dt.Rows[0]["RolUsua"].ToString() == "SUPERVISOR")
                {
                    usuariosToolStripMenuItem.Visible = false;
                }
        }

        private void ventasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmVentas fv = new frmVentas(ingreso);
            fv.Show();
            this.Hide();
        }

        private void pagosOAbonosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
                    }

        private void reportesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void calculadoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("Calc.exe");
               
            }
             catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ConfiguraciónStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmConfig fcc = new FrmConfig(ingreso);
            fcc.Show();
            this.Hide();
        }

        private void respaldarBaseDeDatosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RespaldarBD();
        }
        public void RespaldarBD()
        {
            try
            {
                DateTime Time = DateTime.Now;
                int year = Time.Year; int month = Time.Month;int day = Time.Day;
                int hour = Time.Hour;int minute = Time.Minute;int second = Time.Second;int millisecond = Time.Millisecond;          
                string server = ClsServidor.servidor;
                string uid = ClsServidor.usuarioid;
                string password = ClsServidor.claveid;
                string database = ClsServidor.nombrebd;
                if (!Directory.Exists("Barcodes"))
                    System.IO.Directory.CreateDirectory("Barcodes");
                string path;
                if (!Directory.Exists("Respaldos"))
                    System.IO.Directory.CreateDirectory("Respaldos");
                path = "Respaldos\\Respaldo_" + year + "-" + month + "-" + day +
            "-" + hour + "-" + minute + "-" + second + "-" + millisecond + ".sql";
                StreamWriter file = new StreamWriter(path);
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = "mysqldump";
                psi.RedirectStandardInput = false;
                psi.RedirectStandardOutput = true;
                // corrección opcion1: anteponer (--no-defaults)
                // corrección opcion2:agregar en la seccion  [client] del my.ini la linea: (# no-beep)
                psi.Arguments = string.Format(@" --no-defaults -u{0} -p{1} -h{2} {3}", uid, password, server, database);
                psi.UseShellExecute = false;
                Process process = Process.Start(psi);
                string output;
                output = process.StandardOutput.ReadToEnd();
                file.WriteLine(output);
                process.WaitForExit();
                file.Close();
                process.Close();
                MessageBox.Show("Respaldo generado en:\n" + path, "Respaldo Realizado con exito", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al hacer el Respaldo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void reporteGeneralDeArtículosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bd.CreaDataSet(cn, "SELECT * from articulos", "rga.xml");
            frmRGA RGA = new frmRGA(ingreso);
            RGA.Show();
            this.Hide();
        }

        private void reporteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bd.CreaDataSet(cn, "SELECT * from clientes", "rgc.xml");
            frmRGC RGC = new frmRGC(ingreso);
            RGC.Show();
            this.Hide();
        }

    }
}
