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
    public partial class Produc : Form
    {
        public Produc()
        {
            InitializeComponent();
        }
        NVentascs objVenta = new NVentascs();
        private bool Editar = false;

   
        private void btnCancelar_Click(object sender, EventArgs e)
        {
           this.Hide();
     
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (Editar == false)
            {
                try
                {
                    objVenta.Cantidad = int.Parse(txtUnid.Text);
                    objVenta.Producto = "Alfredo Canela";
                    objVenta.Precio = 1;
                    objVenta.SubTotal = 1;
                    int j = 0;
                    objVenta.InsertarVenta();
                    /*
                    objVenta.Numero = j+1;
                    j = objVenta.Numero;
                    objVenta.Precio = 1.00;
                    int xd;
                    xd = int.Parse(txtUnid.Text) *  1;
                    objVenta.SubTotal = xd;

                    */



                    objVenta.InsertarVenta();

                    MessageBox.Show("Se inserto correctamente ");

                    objVenta.MostrarVentas();

                    Limpiar();
                    Produc lala = new Produc();
                    this.Hide();
                   // Ventas ven = new Ventas();
                    //ven.Hide();
                    Ventas vv = new Ventas();
                    vv.Show();
                  
                  

                   

                }
                catch (Exception ex)
                {
                    MessageBox.Show("NO SE PUDO INSERTAR LOS DATOS " + ex.ToString());
                }
                
            }
                                    
        }
        private void Limpiar()
        {
            txtUnid.Clear();
        }

        private void txtUnid_TextChanged(object sender, EventArgs e)
        {

        }
        //private void MostrarVentas()
        //{
            //NVentascs objFac = new NVentascs();
          //  dgvVentas.DataSource = objFac.MostrarVentas();
        //}

        
    }
}