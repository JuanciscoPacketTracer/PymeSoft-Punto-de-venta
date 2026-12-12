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
    public partial class FrmConfig : Form
    {
        public string ingreso;
        public FrmConfig(string login)
        {
            InitializeComponent();
            ingreso = login;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void FrmConfig_Load(object sender, EventArgs e)
        {

        }
    }
}
