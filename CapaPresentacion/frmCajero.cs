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
    public partial class frmCajero : Form
    {
        public frmCajero()
        {
            InitializeComponent();
        }

        private void frmCajero_Load(object sender, EventArgs e)
        {
            MostrarCajero();
            btnGuardar.Enabled = false;
        }
        private void MostrarCajero()
        {
            NCajero objFac = new NCajero();
            dgvCajero.DataSource = objFac.MostrarCajero();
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
            MenuPrincipal es = new MenuPrincipal();
            es.Show();
            this.Hide();
        }

        NCajero objCliente = new NCajero();
        private bool Editar = false;

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Editar = false;
            Limpiar();
            txtIdCajero.Focus();
            btnModificarCajero.Enabled = false;
            btnNuevo.Enabled = false;
            btnGuardar.Enabled = true;
        }
        private void Limpiar()
        {
            txtIdCajero.Clear();
            txtNomCajero.Clear();
            txtApeCajero.Clear();

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Editar == false)
            {
                try
                {
                    objCliente.Id_cajero = int.Parse(txtIdCajero.Text);
                    objCliente.Nombrecaj = txtNomCajero.Text;
                    objCliente.Apellidocaj = txtApeCajero.Text;





                    objCliente.InsertarCajero();

                    MessageBox.Show("Se inserto correctamente ");
                    btnModificarCajero.Enabled = true;
                    btnNuevo.Enabled = true;
                    btnGuardar.Enabled = false;
                    Limpiar();
                    MostrarCajero();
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
                        objCliente.Id_cajero = int.Parse(txtIdCajero.Text);
                        objCliente.Nombrecaj = txtNomCajero.Text;
                        objCliente.Apellidocaj = txtApeCajero.Text;

                        //objFactura.ModificarFactura(int.Parse(txtIdCajeroFactura.Text));
                        // objFactura.Id_cajero = int.Parse(txtIdCajeroFactura.Text);
                        objCliente.ModificarCajero(int.Parse(txtIdCajero.Text));


                        MessageBox.Show("Se modifico correctamente");
                        MostrarCajero();
                        Limpiar();
                        Editar = false;
                        btnModificarCajero.Enabled = true;
                        btnNuevo.Enabled = true;
                        btnGuardar.Enabled = false;

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se pudo modificar los datos por : " + ex.ToString());
                    }
                }
                 
            



        }

        private void btnModificarCajero_Click(object sender, EventArgs e)
        {
            if (dgvCajero.SelectedRows.Count > 0)
            {
                Editar = true;
                btnNuevo.Enabled = false;
                btnGuardar.Enabled = true;
                btnModificarCajero.Enabled = false;

                txtIdCajero.Text = dgvCajero.CurrentRow.Cells["Id_cajero"].Value.ToString();
                txtNomCajero.Text = dgvCajero.CurrentRow.Cells["Nombrecaj"].Value.ToString();
                txtApeCajero.Text = dgvCajero.CurrentRow.Cells["Apellidocaj"].Value.ToString();






            }
            else
            {
                MessageBox.Show("Seleccione una fila por favor");
            }
        }

        private void btnEliminarCajero_Click(object sender, EventArgs e)
        {
            if (dgvCajero.SelectedRows.Count > 0)
            {
                txtIdCajero.Text = dgvCajero.CurrentRow.Cells["Id_cajero"].Value.ToString();
                if (MessageBox.Show("Desea eliminar el registro ? ", "ELIMINAR", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    objCliente.EliminarCajero(Convert.ToInt32(txtIdCajero.Text));
                    Limpiar();
                    MostrarCajero();
                    MessageBox.Show("Se elimno correctamente el resgistro ");
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila por favor ");
            }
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
    }
}
