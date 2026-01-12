using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.Clientes
{
    public class ClientesDAL : ConexionesBase, IDisposable
    {
        #region Variables y Propiedades
        internal SqlCommand comando;
        #endregion

        public ClientesDAL(string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        public DataTable ObtenerClientes(int Id_BusinessUnit)
        {
            DataTable dt = new DataTable();
            if (!Conectar())
            {
                Console.Error.WriteLine("Error de Conexión");
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "GetClientsById_BusinessUnit";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Id_BusinessUnit", SqlDbType.Int).Value = Id_BusinessUnit;
                };

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("GetClients: " + ex.Message);
            }

            return dt;

        }
    }
}
