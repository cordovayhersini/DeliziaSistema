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
    public class NProducto
    {
        conexion objConexion = new conexion();
        public DataTable MostrarProducto()
        {
            DataTable tabla = new DataTable();
            try
            {
                tabla = objConexion.ejecutarConsulta("Select * from Producto ");
                return tabla;
            }
            catch (Exception ex)
            {
                tabla = null;
                ex.ToString();
            }
            return tabla;

        }
       
        public void InsertarProducto()
        {
            objConexion.ejecutarConsulta("insert into Producto(Cod_Pr,Producto,Precio,Cantidad,Subtotal)" + "values ('" + Cod_Pr + "' , '" + Producto + "' , '" + Precio + "', '" + Cantidad + "' ,, '" + Subtotal + "')");
        }


        private int _cod_Pr;

        public int Cod_Pr
        {
            get { return _cod_Pr; }
            set { _cod_Pr = value; }
        }
        private string _producto;

        public string Producto
        {
            get { return _producto; }
            set { _producto = value; }
        }

        private float _precio;

        public float Precio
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
        private float _subtotal;

        public float Subtotal
        {
            get { return _subtotal; }
            set { _subtotal = value; }
        }


        public void ModificarProducto(int Cod_Pr)
        {
            objConexion.ejecutarConsulta("update Producto set Cod_Pr= '" + Cod_Pr + "' , Producto ='" + Producto + "',Precio ='" + Precio + "' , Cantidad ='" + Cantidad + "' , SubTotal ='" + Subtotal + "' ");
        }
        public void EliminarProducto(int Id_cajero)
        {
            objConexion.ejecutarConsulta("delete Cajero where Cod_Pr=" + Cod_Pr + " ");
        }

    }
}
