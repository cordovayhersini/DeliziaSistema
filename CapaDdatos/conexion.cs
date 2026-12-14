using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace CapaDdatos
{
    public class conexion
    {
        public SqlConnection Conexion = new SqlConnection();
        public static string Cadena()
        {
            return "Data Source = LAPTOP-7ASO310S\\SQLEXPRESS; Initial Catalog = FacturasYherson; Integrated Security = True";
        }
        public void Conectar()
        {
            if (Conexion.State == ConnectionState.Closed)
            {
                Conexion.ConnectionString = Cadena();
            }
            Conexion.Open();
        }
        public void Desconectar()
        {
            if (Conexion.State == ConnectionState.Open)
            {
                Conexion.Close();
            }

        }
        public DataTable ejecutarConsulta(string consulta)
        {
            DataTable dt = new DataTable();
            try
            {
                Conectar();
                SqlDataAdapter da = new SqlDataAdapter(consulta, Conexion);
                da.Fill(dt);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            Desconectar();
            return dt;
        }


    }
}
