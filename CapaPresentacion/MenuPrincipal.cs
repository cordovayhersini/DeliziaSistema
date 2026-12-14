using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void btnMaximizar_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
                WindowState = FormWindowState.Maximized;
            else if (WindowState == FormWindowState.Maximized)
                WindowState = FormWindowState.Normal;
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
                WindowState = FormWindowState.Minimized;
            else if (WindowState == FormWindowState.Maximized)
                WindowState = FormWindowState.Minimized;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
  
            Logincs es = new Logincs();
            es.Show();
            this.Hide();
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
          
            Ventas es = new Ventas();
            es.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Factura esx = new Factura();
            esx.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmCliente esx = new frmCliente();
            esx.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Logincs es = new Logincs();
            es.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmCajero es = new frmCajero();
            es.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnfacturascon_Click(object sender, EventArgs e)
        {
            frmCajero es = new frmCajero();
            es.Show();
            this.Hide();
        }

        private void btnvolver_Click(object sender, EventArgs e)
        {
            Logincs es = new Logincs();
            es.Show();
            this.Hide();
        }

        private void btnclientescon_Click(object sender, EventArgs e)
        {
            Ventas es = new Ventas();
            es.Show();
            this.Hide();
        }
    }
}
