using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.Ejecutivos
{
    public class EjecutivosDAL: ConexionesBase,IDisposable
    {
        #region Variables y Propiedades
        internal SqlCommand comando;
        #endregion

        #region Constructor
        public EjecutivosDAL(string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;

        }
        #endregion

        public DataTable ObtenerEjecutivos()
        {
            DataTable dt = new DataTable();

             if(!Conectar())
            {
                Console.Error.WriteLine("Error de Conexión");
            }

            try
            {
                using (comando= CrearCommand())
                {
                    comando.CommandText = "SP_CatalogoEjecutivosObtener";
                    comando.CommandType = CommandType.StoredProcedure;
                };

                using (SqlDataAdapter adapter= new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (SqlException ex )
            {
                Console.Error.WriteLine("SP_CatalogoEjecutivosObtener: " + ex.Message);
            }

            return dt;
        }

        public bool EjecutivosCRUD(int Accion,int idEjecutivo, string NombreEjecutivo, bool idEstatus, string UserId)
        {
            string error = string.Empty;
            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
                return false;
            }
            try
            {

                using (comando = CrearCommand())
                {
                    SqlParameter parameterOut = new SqlParameter();
                    comando.CommandText = "SP_CatalogoEjecutivosGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Accion;
                    comando.Parameters.Add("@idEjecutivo", SqlDbType.SmallInt, 50).Value = idEjecutivo;
                    comando.Parameters.Add("@NombreEjecutivo", SqlDbType.VarChar, 200).Value = NombreEjecutivo;
                    comando.Parameters.Add("@idEstatus", SqlDbType.Bit).Value = idEstatus;
                    comando.Parameters.Add("@UserId", SqlDbType.VarChar, 30).Value = UserId;
                    comando.ExecuteNonQuery();
                }

                return true;

            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("SP_CatalogoEjecutivosGuardar_Borrar: " + ex.Message);
                return false;

            }

        }

    }
}
