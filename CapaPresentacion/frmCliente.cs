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
//
using System.Data.Sql;
using System.Data.SqlClient;
using CapaNegocio;


namespace CapaPresentacion
{
    public partial class frmCliente : Form
    {
        public frmCliente()
        {
            InitializeComponent();
        }

        private void frmCliente_Load(object sender, EventArgs e)
        {
            MostrarCliente();
            btnGuardar.Enabled = false;
        }
        private void MostrarCliente()
        {
            NCliente objFac = new NCliente();
            dgvCliente.DataSource = objFac.MostrarCliente();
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
        NCliente objCliente = new NCliente();
        private bool Editar = false;

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Editar = false;
            Limpiar();
            txtCiCliente.Focus();
            btnModificarCliente.Enabled = false;
            btnNuevo.Enabled = false;
            btnGuardar.Enabled = true;
        }
        private void Limpiar()
        {
            txtCiCliente.Clear();
            txtCodCliente.Clear();
            txtNomCliente.Clear();
            txtApeCliente.Clear();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Editar == false)
            {
                try
                {
                    objCliente.Ci_cliente = int.Parse(txtCiCliente.Text);
                    objCliente.Cod_cliente = int.Parse(txtCodCliente.Text);
                    objCliente.Nombre = txtNomCliente.Text;
                    objCliente.Apellido = txtApeCliente.Text;
                   



                    objCliente.InsertarCliente();

                    MessageBox.Show("Se inserto correctamente ");
                    btnModificarCliente.Enabled = true;
                    btnNuevo.Enabled = true;
                    btnGuardar.Enabled = false;
                    Limpiar();
                    MostrarCliente();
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
                    objCliente.Cod_cliente = int.Parse(txtCodCliente.Text);
                    objCliente.Nombre = txtNomCliente.Text;
                    objCliente.Apellido = txtApeCliente.Text;
                   
                    //objFactura.ModificarFactura(int.Parse(txtIdCajeroFactura.Text));
                   // objFactura.Id_cajero = int.Parse(txtIdCajeroFactura.Text);
                    objCliente.ModificarCliente(int.Parse(txtCiCliente.Text));


                    MessageBox.Show("Se modifico correctamente");
                    MostrarCliente();
                    Limpiar();
                    Editar = false;
                    btnModificarCliente.Enabled = true;
                    btnNuevo.Enabled = true;
                    btnGuardar.Enabled = false;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo modificar los datos por : " + ex.ToString());
                }
            }
        }

        private void btnModificarCliente_Click(object sender, EventArgs e)
        {
            if (dgvCliente.SelectedRows.Count > 0)
            {
                Editar = true;
                btnNuevo.Enabled = false;
                btnGuardar.Enabled = true;
                btnModificarCliente.Enabled = false;

                txtCodCliente.Text = dgvCliente.CurrentRow.Cells["cod_cliente"].Value.ToString();
                txtNomCliente.Text = dgvCliente.CurrentRow.Cells["nombre"].Value.ToString();
                txtApeCliente.Text = dgvCliente.CurrentRow.Cells["apellido"].Value.ToString();
                txtCiCliente.Text = dgvCliente.CurrentRow.Cells["ci_cliente"].Value.ToString();
              





            }
            else
            {
                MessageBox.Show("Seleccione una fila por favor");
            }
        }

        private void btnEliminarCliente_Click(object sender, EventArgs e)
        {
            if (dgvCliente.SelectedRows.Count > 0)
            {
                txtCiCliente.Text = dgvCliente.CurrentRow.Cells["ci_cliente"].Value.ToString();
                if (MessageBox.Show("Desea eliminar el registro ? ", "ELIMINAR", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    objCliente.EliminarCliente(Convert.ToInt32(txtCiCliente.Text));
                    Limpiar();
                    MostrarCliente();
                    MessageBox.Show("Se elimno correctamente el resgistro ");
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila por favor ");
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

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

        private void btnvolver_Click(object sender, EventArgs e)
        {
            MenuPrincipal es = new MenuPrincipal();
            es.Show();
            this.Hide();
        }

        private void dgvCliente_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnInsertarCliente_Click(object sender, EventArgs e)
        {

        }

        private void dgvCliente_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
