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
using System.Data.Sql;
using System.Data.SqlClient;
using CapaNegocio;


namespace CapaPresentacion
{
    public partial class Ventas : Form
    {
        public Ventas()
        {
            InitializeComponent();
            // Configurar el ScrollBar
            hScrollBar1.Minimum = 0;
            hScrollBar1.Maximum = panel3.Width - this.Width; // Ajusta según el ancho del contenido.
            hScrollBar1.SmallChange = 2;
           hScrollBar1.LargeChange = 2;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
 
            MenuPrincipal es = new MenuPrincipal();
            es.Show();
            this.Hide();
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

        private void Ventas_Load(object sender, EventArgs e)
        {
            MostrarVentas();
        }
        private void MostrarVentas()
        {
            NVentascs objFac = new NVentascs();
            dgvVentas.DataSource = objFac.MostrarVentas();
        }

        private void dgvVentas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
            NVentascs objVenta = new NVentascs();
        private bool Editar = false;


        private void btnAlfredoCanela_Click(object sender, EventArgs e)
        {
                  //Produc es = new Produc();
           // es.Show();
            //this.Hide();
            
         /*
                try
                {
            objCliente.Ci_cliente = int.Parse(txtCiCliente.Text);
            objCliente.Cod_cliente = int.Parse(txtCodCliente.Text);
            objCliente.Nombre = txtNomCliente.Text;
            objCliente.Apellido = txtApeCliente.Text;
                }
                   catch
                    {

                   }
              */
           // add.InsertCommand
            
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (dgvVentas.SelectedRows.Count > 0)
            {
                txtN.Text = dgvVentas.CurrentRow.Cells["Numero"].Value.ToString();
                if (MessageBox.Show("Desea eliminar el registro ? ", "ELIMINAR", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    objVenta.EliminarVenta(Convert.ToInt32(txtN.Text));


                    MostrarVentas();
                    MessageBox.Show("Se elimno correctamente el resgistro ");
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila por favor ");
            }
        }

        private void txtN_TextChanged(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void hScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {
            panel3.Left = -hScrollBar1.Value;
        }
    }
}
