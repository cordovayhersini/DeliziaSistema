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
  public  class NFacturas
    {
      conexion objConexion = new conexion();
      public DataTable MostrarFactura()
      {
          DataTable tabla = new DataTable();
          try
          {
              tabla = objConexion.ejecutarConsulta("Select * from Factura ");
              return tabla;
          }
          catch (Exception ex)
          {
              tabla = null;
              ex.ToString();
          }
          return tabla;
      
      }

      private int _Num_factura;

      public int Num_factura
      {
          get { return _Num_factura; }
          set { _Num_factura = value; }
      }
      private int _cantidad;

      public int Cantidad
      {
          get { return _cantidad; }
          set { _cantidad = value; }
      }
      private string _descripcion;

      public string Descripcion
      {
          get { return _descripcion; }
          set { _descripcion = value; }
      }

      private int _Precio;

      public int Precio
      {
          get { return _Precio; }
          set { _Precio = value; }
      }

      private int _total;

      public int Total
      {
          get { return _total; }
          set { _total = value; }
      }

      private int _ci_cliente;

      public int Ci_cliente
      {
          get { return _ci_cliente; }
          set { _ci_cliente = value; }
      }

      private int _id_cajero;

      public int Id_cajero
      {
          get { return _id_cajero; }
          set { _id_cajero = value; }
      }
      //METODO INSERTAR PRODUCTO 
      public void InsertarFactura()
      {
         objConexion.ejecutarConsulta("insert into Factura(num_factura,cantidad,descripcion,precio,total,ci_cliente,id_cajero)" 
              +  "values ('" + Num_factura + "', '" + Cantidad + "' , + '" + Descripcion + "', '" + Precio + "' , '"  + Total + "','" + Ci_cliente + "' , '" + Id_cajero + "')");
      }
    //  public void InsertarCajero()
     // {
      //    objConexion.ejecutarConsulta("insert into Cajero(Id_cajero,Nombrecaj,Apellidocaj)" + "values ('" + Id_cajero + "' , '" + Nombrecaj + "' , '" + Apellidocaj + "')");
      //}

      //METODO MODIFICAr FACTURA
      public void ModificarFactura(int Num_factura)
      {
          objConexion.ejecutarConsulta("update Factura set cantidad = '" + Cantidad + "' , descripcion ='" + Descripcion + "', precio = '" + Precio + "' , total = '" + Total + "', ci_cliente = '" + Ci_cliente + "',id_cajero = '" + Id_cajero + "'  where num_factura ='" + Num_factura + "' ");
      }

      //metodo eliminar venta
      public void EliminarFactura(int Num_factura)
      {
          objConexion.ejecutarConsulta("delete Factura where num_factura=" + Num_factura + " ");
      }

    }
}
