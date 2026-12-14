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
    public partial class Factura : Form
    {
        public Factura()
        {
            InitializeComponent();
        }

        private void dgvFacturas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Factura_Load(object sender, EventArgs e)
        {
            MostrarFactura();
            btnGuardar.Enabled = false;
        }
        private void MostrarFactura()
        {
            NFacturas objFac = new NFacturas();
            dgvFacturas.DataSource = objFac.MostrarFactura();
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
                WindowState = FormWindowState.Minimized;
            else if (WindowState == FormWindowState.Maximized)
                WindowState = FormWindowState.Minimized;
        }

        private void btnMaximizar_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
                WindowState = FormWindowState.Maximized;
            else if (WindowState == FormWindowState.Maximized)
                WindowState = FormWindowState.Normal;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            MenuPrincipal es = new MenuPrincipal();
            es.Show();
            this.Hide();
        }
        //instanciamos un nuevo objeto
        NFacturas objFactura = new NFacturas();
        private bool Editar = false;

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Editar = false;
            Limpiar();
            txtNumFactura.Focus();
            btnModificarFactura.Enabled = false;
            btnNuevo.Enabled = false;
            btnGuardar.Enabled = true;
        }
        private void Limpiar() 
        {
            txtNumFactura.Clear();
            txtCantidadFactura.Clear();
            txtDescripcionFactura.Clear();
            txtPrecioFactura.Clear();
            txtTotalFactura.Clear();
            txtCiClienteFactura.Clear();
           
            txtIdCajeroFactura.Clear();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Editar == false)
            {
                try
                {
                    objFactura.Num_factura = int.Parse(txtNumFactura.Text);
                    objFactura.Cantidad = int.Parse(txtCantidadFactura.Text);
                    objFactura.Descripcion = txtDescripcionFactura.Text;
                    objFactura.Precio = int.Parse(txtPrecioFactura.Text);
                    objFactura.Total = int.Parse(txtTotalFactura.Text);
                    objFactura.Ci_cliente = int.Parse(txtCiClienteFactura.Text);
                  
                    objFactura.Id_cajero =int.Parse ( txtIdCajeroFactura.Text);



                    objFactura.InsertarFactura();

                    MessageBox.Show("Se inserto correctamente ");
                    btnModificarFactura.Enabled = true;
                    btnNuevo.Enabled = true;
                    btnGuardar.Enabled = false;
                    Limpiar();
                    MostrarFactura();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("NO SE PUDO INSERTAR LOS DATOS " + ex.ToString());
                }
            }
            //MODIFICAR
            if (Editar == true)
            {
                try
                {
                   // objFactura.Num_factura = int.Parse(txtNumFactura.Text);

                    objFactura.Cantidad = int.Parse(txtCantidadFactura.Text);
                    objFactura.Descripcion = txtDescripcionFactura.Text;
                    objFactura.Precio = int.Parse(txtPrecioFactura.Text);
                    objFactura.Total = int.Parse(txtTotalFactura.Text);
                    objFactura.Ci_cliente = int.Parse(txtCiClienteFactura.Text);
                    //objFactura.ModificarFactura(int.Parse(txtIdCajeroFactura.Text));
                    objFactura.Id_cajero = int.Parse(txtIdCajeroFactura.Text);
                    objFactura.ModificarFactura(int.Parse(txtNumFactura.Text));


                    MessageBox.Show("Se modifico correctamente");
                    MostrarFactura();
                    Limpiar();
                    Editar = false;
                    btnModificarFactura.Enabled = true;
                    btnNuevo.Enabled = true;
                    btnGuardar.Enabled = false;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo modificar los datos por : " + ex.ToString());
                }
            }
        }

        private void btnModificarFactura_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.SelectedRows.Count > 0)
            {
                Editar = true;
                btnNuevo.Enabled = false;
                btnGuardar.Enabled = true;
                btnModificarFactura.Enabled = false;

                txtCantidadFactura.Text = dgvFacturas.CurrentRow.Cells["cantidad"].Value.ToString();
                txtDescripcionFactura.Text = dgvFacturas.CurrentRow.Cells["descripcion"].Value.ToString();
                txtPrecioFactura.Text = dgvFacturas.CurrentRow.Cells["precio"].Value.ToString();
                txtTotalFactura.Text = dgvFacturas.CurrentRow.Cells["total"].Value.ToString();
                txtCiClienteFactura.Text = dgvFacturas.CurrentRow.Cells["ci_cliente"].Value.ToString();
                txtIdCajeroFactura.Text = dgvFacturas.CurrentRow.Cells["id_cajero"].Value.ToString();
                txtNumFactura.Text = dgvFacturas.CurrentRow.Cells["num_factura"].Value.ToString();





            }
            else
            {
                MessageBox.Show("Seleccione una fila por favor");
            }
        }

        private void btnEliminarFactura_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.SelectedRows.Count > 0)
            {
                txtNumFactura.Text = dgvFacturas.CurrentRow.Cells["num_factura"].Value.ToString();
                if (MessageBox.Show("Desea eliminar el registro ? ", "ELIMINAR", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    objFactura.EliminarFactura(Convert.ToInt32(txtNumFactura.Text));
                    Limpiar();
                    MostrarFactura();
                    MessageBox.Show("Se elimno correctamente el resgistro ");
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila por favor ");
            }
        }

        private void btnvolver_Click(object sender, EventArgs e)
        {
            MenuPrincipal es = new MenuPrincipal();
            es.Show();
            this.Hide();
        }

        private void btnclientescon_Click(object sender, EventArgs e)
        {
            frmCliente es = new frmCliente();
            es.Show();
            this.Hide();
        }

        private void btnfacturascon_Click(object sender, EventArgs e)
        {
            Factura es = new Factura();
            es.Show();
            this.Hide();
        }

        private void btnproductoscon_Click(object sender, EventArgs e)
        {
            frmCajero es = new frmCajero();
            es.Show();
            this.Hide();
        }
       
    }
}
