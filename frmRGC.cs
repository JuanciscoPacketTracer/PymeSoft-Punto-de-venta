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
    public partial class frmRGC : Form
    {
        public string ingreso;
        public frmRGC(string login)
        {
            InitializeComponent();
        ingreso = login;
        }

        private void frmRGC_Load(object sender, EventArgs e)
        {

        }
    }
}
