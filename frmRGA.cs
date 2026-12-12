using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace PymeSoftJuan
{
    public partial class frmRGA : Form
    {
        public string ingreso;
        public frmRGA(string login)
        {
            InitializeComponent();
            ingreso = login;
        }

        private void frmRGA_Load(object sender, EventArgs e)
        {

        }

        private void frmRGA_FormClosing(object sender, FormClosingEventArgs e)
        {
            frmMenu fm = new frmMenu(ingreso);
            fm.Show();
        }
    }
}
