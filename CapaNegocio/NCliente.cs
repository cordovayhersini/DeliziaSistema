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
    public class NCliente
    {
        conexion objConexion = new conexion();
        public DataTable MostrarCliente()
        {
            DataTable tabla = new DataTable();
            try
            {
                tabla = objConexion.ejecutarConsulta("Select * from Cliente ");
                return tabla;
            }
            catch (Exception ex)
            {
                tabla = null;
                ex.ToString();
            }
            return tabla;

        }
         public void InsertarCliente()
         {
         objConexion.ejecutarConsulta("insert into Cliente(ci_cliente,nombre,apellido,cod_cliente)" + "values ('" + Ci_cliente + "' , '" + Nombre + "' , '" + Apellido + "' , '" + Cod_cliente + "')");
         }
         private string _Nombre;

         public string Nombre
         {
             get { return _Nombre; }
             set { _Nombre = value; }
         }
         private int _ci_cliente;

         public int Ci_cliente
         {
             get { return _ci_cliente; }
             set { _ci_cliente = value; }
         }
         private string _apellido;

         public string Apellido
         {
             get { return _apellido; }
             set { _apellido = value; }
         }
         private int _cod_cliente;

         public int Cod_cliente
         {
             get { return _cod_cliente; }
             set { _cod_cliente = value; }
         }

       

         public void ModificarCliente(int Ci_cliente)
         {
             objConexion.ejecutarConsulta("update Cliente set nombre = '" + Nombre + "' , apellido ='" + Apellido + "', ci_cliente = '" + Ci_cliente +  "'  where ci_cliente ='" + Ci_cliente + "' ");
         }
         public void EliminarCliente(int Ci_cliente)
         {
             objConexion.ejecutarConsulta("delete Cliente where ci_cliente=" + Ci_cliente + " ");
         }


    }
}
