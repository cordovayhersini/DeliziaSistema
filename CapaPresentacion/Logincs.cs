using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//

using System.Data.SqlClient;
using CapaNegocio;
namespace CapaPresentacion
{
    public partial class Logincs : Form
    {
        public Logincs()
        {
            InitializeComponent();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            
            Logincs es = new Logincs();
            Close();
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

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Logincs es = new Logincs();
            Close();
            MenuPrincipal xd = new MenuPrincipal();
            xd.Close();
            Ventas vv = new Ventas();
            vv.Close();
            
        }


        NCajero objemp = new NCajero();
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            DataTable tablalogin = objemp.Login(this.txtUsuario.Text,this.txtContraseña.Text);
            ///evaluar si existe el usuario 
            if (tablalogin.Rows.Count > 0)
            {
                MenuPrincipal es = new MenuPrincipal();
                es.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Sin Acceso al sistema ","DeliziaJF",MessageBoxButtons.OK,MessageBoxIcon.Error);
                txtUsuario.Clear();
                txtContraseña.Clear();
                txtUsuario.Focus();
            }
        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
