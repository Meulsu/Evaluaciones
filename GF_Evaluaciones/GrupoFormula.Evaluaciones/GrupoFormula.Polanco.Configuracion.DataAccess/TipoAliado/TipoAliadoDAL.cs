using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.TipoAliado
{
    public class TipoAliadoDAL : ConexionesBase, IDisposable
    {
        #region Variables y Propiedades
        internal SqlCommand comando;
        #endregion

        #region Constructor
        public TipoAliadoDAL( string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;

        }
        #endregion

        public DataTable ObtenerTipoAliado()
        {
            DataTable dt = new DataTable();
            if(!Conectar())
            {
                Console.Error.WriteLine("Error de Conexión");
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "SP_CatalogoTiposAliadoObtener";
                    comando.CommandType = CommandType.StoredProcedure;
                };

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("SP_CatalogoEjecutivosObtenerTiposAliado: " + ex.Message);
            }

            return dt;

        }
        
        public bool TipoAliadoCRUD(int Accion,int idTipoAliado,string Descripcion,bool idEstatus,string UserId)
        {

            if(!Conectar())
            {
                Console.Error.WriteLine("Error de Conexión");
                return false;
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "SP_CatalogoTiposAliadoGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Accion;
                    comando.Parameters.Add("@idTipoAliado", SqlDbType.SmallInt, 50).Value = idTipoAliado;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 100).Value = Descripcion;
                    comando.Parameters.Add("@idEstatus", SqlDbType.Bit).Value = idEstatus;
                    comando.Parameters.Add("@UserId", SqlDbType.VarChar, 30).Value = UserId;
                    comando.ExecuteNonQuery();
                }

                return true;
            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("SP_CatalogoTiposAliadoGuardar_Borrar: " + ex.Message);
                return false;
            }

        }

    }
}
