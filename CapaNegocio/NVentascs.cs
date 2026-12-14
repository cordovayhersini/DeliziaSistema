using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//
using System.Data;
using System.Data.SqlClient;
using CapaDdatos;


namespace CapaNegocio
{
    public class NVentascs
    {
        conexion objConexion = new conexion();
        public DataTable MostrarVentas()
        {
            DataTable tabla = new DataTable();
            try
            {
                tabla = objConexion.ejecutarConsulta("Select * from Venta");
                return tabla;
            }
            catch (Exception ex)
            {
                tabla = null;
                ex.ToString();
            }
            return tabla;

        }
        public void InsertarVenta()
        {
            objConexion.ejecutarConsulta("insert into Venta(Numero,Producto,Precio,Cantidad,SubTotal)" + "values ('" + Numero + "' , '" + Producto + "' , '" + Precio + "' , '" +Cantidad+"' , '"+SubTotal+"')");
        }
        private int _numero;

        public int Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }
        private string _producto;

        public string Producto
        {
            get { return _producto; }
            set { _producto = value; }
        }
        private double _precio;

public double Precio
{
  get { return _precio; }
  set { _precio = value; }
}

        
        private int _cantidad;

        public int Cantidad
        {
            get { return _cantidad; }
            set { _cantidad = value; }
        }
        private double _subTotal;

        public double SubTotal
        {
            get { return _subTotal; }
            set { _subTotal = value; }
        }

     
        
        public void EliminarVenta(int Numero)
        {
            objConexion.ejecutarConsulta("delete Venta where Numero=" + Numero + " ");
        }

    }
}
