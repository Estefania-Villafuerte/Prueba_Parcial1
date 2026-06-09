using System.Data;
using System.Data.SqlClient;

namespace SistemaBiblioteca
{
    class Conexion
    {
        SqlConnection cn = new SqlConnection(
            @"Server=.\SQLEXPRESS;Database=InventarioLibreria;Integrated Security=True");

        public SqlConnection Abrir()
        {
            if (cn.State == ConnectionState.Closed)
                cn.Open();

            return cn;
        }

        public void Cerrar()
        {
            if (cn.State == ConnectionState.Open)
                cn.Close();
        }
    }
}