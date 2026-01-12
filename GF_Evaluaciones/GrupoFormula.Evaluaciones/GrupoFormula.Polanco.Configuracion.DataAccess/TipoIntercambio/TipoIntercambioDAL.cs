using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.TipoIntercambio
{
    public class TipoIntercambioDAL : ConexionesBase, IDisposable
    {
        #region Variables y Propiedades
        internal SqlCommand comando;
        #endregion

        public TipoIntercambioDAL(string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;

        }

        public DataTable ObtenerTipoIntercambio()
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
                    comando.CommandText = "SP_CatalogoTipoIntercambiosObtener";
                    comando.CommandType = CommandType.StoredProcedure;
                };

                using (SqlDataAdapter adapter =  new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }


            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("SP_CatalogoTipoIntercambiosObtener: " + ex.Message);
            }

            return dt;
        }

        public bool TipoIntercambioCRUD(int Accion, int idTipoIntercambio, string Descripcion, bool idEstatus, string UserId)
        {
            if(!Conectar())
            {
                Console.Error.WriteLine("Error de Conexíón");
                return false;
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "SP_CatalogoTipoIntercambiosGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Accion;
                    comando.Parameters.Add("@idTipoIntercambio", SqlDbType.Int).Value = idTipoIntercambio;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 100).Value = Descripcion;
                    comando.Parameters.Add("@idEstatus", SqlDbType.Bit).Value = idEstatus;
                    comando.Parameters.Add("@UserId", SqlDbType.VarChar, 30).Value = UserId;
                    comando.ExecuteNonQuery();
                }
                return true;
            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("SP_CatalogoTipoIntercambiosObtener: " + ex.Message);
                return false;
            }
        }

    }
}
