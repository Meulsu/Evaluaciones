using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.Intercambios
{
    public class IntercambiosDAL: ConexionesBase, IDisposable
    {
        #region Variables y Propiedades
        internal SqlCommand comando;
        #endregion

        #region Constructor
        public IntercambiosDAL(string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        #endregion


        public DataTable ObtenerIntercambios()
        {
            DataTable dt = new DataTable();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de Conexión.");
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "SP_CatalogoIntercambiosObtener";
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

                Console.Error.WriteLine("SP_CatalogoIntercambiosObtener: " + ex.Message);
            }

            return dt;

        }

        public bool IntercambiosCRUD(int Accion, int idIntercambio, string Descripcion, bool idEstatus, int idAliado, int idEjecutuivo,int idTipoIntercambio, string UserId)
        {

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de Conexión");
                return false;
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "SP_CatalogoIntercambiosGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Accion;
                    comando.Parameters.Add("@idIntercambio", SqlDbType.SmallInt, 50).Value = idIntercambio;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 300).Value = Descripcion;
                    comando.Parameters.Add("@idEstatus", SqlDbType.Bit).Value = idEstatus;
                    comando.Parameters.Add("@idAliado", SqlDbType.Int).Value = idAliado;
                    comando.Parameters.Add("@idEjecutivo", SqlDbType.Int).Value = idEjecutuivo;
                    comando.Parameters.Add("@idTipoIntercambio", SqlDbType.Int).Value = idTipoIntercambio;
                    comando.Parameters.Add("@UserId", SqlDbType.VarChar, 30).Value = UserId;
                    comando.ExecuteNonQuery();
                }

                return true;
            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("SP_CatalogoIntercambiosGuardar_Borrar: " + ex.Message);
                return false;
            }

        }


    }
}
