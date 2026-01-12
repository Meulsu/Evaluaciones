using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.UnidadDeNegocio
{
    public class UnidadDeNegocioDAL : ConexionesBase, IDisposable
    {
        internal SqlCommand comando;
        public UnidadDeNegocioDAL(string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        public DataTable UnidadListado()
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
                    comando.CommandText = "dbo.Sp_GFGetBusiness_Unit";
                    comando.CommandType = CommandType.StoredProcedure;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);

                }

            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }

    }
}
