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
   public  class NCajero
    {
           conexion objConexion = new conexion();
           public DataTable MostrarCajero()
           {
               DataTable tabla = new DataTable();
               try
               {
                   tabla = objConexion.ejecutarConsulta("Select * from Cajero ");
                   return tabla;
               }
               catch (Exception ex)
               {
                   tabla = null;
                   ex.ToString();
               }
               return tabla;

           }
           public DataTable Login(string usuario, string password)
           {
               DataTable tabla = new DataTable();
               try
               {
                   tabla = objConexion.ejecutarConsulta("select * from Cajero where Nombrecaj = '"+usuario+"' and Id_cajero = '"+password+"'  ");
                   return tabla;
               }
               catch (Exception ex)
               {
                   tabla = null;
                   ex.ToString();
               }
               return tabla;
           }



           public void InsertarCajero()
           {
               objConexion.ejecutarConsulta("insert into Cajero(Id_cajero,Nombrecaj,Apellidocaj)" + "values ('" + Id_cajero + "' , '" + Nombrecaj + "' , '" + Apellidocaj + "')");
           }
           private int _id_cajero;

           public int Id_cajero
           {
               get { return _id_cajero; }
               set { _id_cajero = value; }
           }

           private string _nombrecaj;

           public string Nombrecaj
           {
               get { return _nombrecaj; }
               set { _nombrecaj = value; }
           }
           private string _apellidocaj;

           public string Apellidocaj
           {
               get { return _apellidocaj; }
               set { _apellidocaj = value; }
           }



           public void ModificarCajero(int Id_cajero)
           {
               objConexion.ejecutarConsulta("update Cajero set Nombrecaj = '" + Nombrecaj + "' , Apellidocaj ='" + Apellidocaj + "'  where Id_cajero ='" + Id_cajero + "' ");
           }
           public void EliminarCajero(int Id_cajero)
           {
               objConexion.ejecutarConsulta("delete Cajero where Id_cajero=" + Id_cajero + " ");
           }


       

    }
}
