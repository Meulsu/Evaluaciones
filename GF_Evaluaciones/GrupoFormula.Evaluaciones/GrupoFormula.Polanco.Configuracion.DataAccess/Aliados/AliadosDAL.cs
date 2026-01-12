using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.Aliados
{
    public class AliadosDAL : ConexionesBase, IDisposable
    {
        #region Variables y Propiedades
        internal SqlCommand comando;
        #endregion

        public AliadosDAL(string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        public DataTable ObtenerAliados()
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
                    comando.CommandText = "SP_CatalogoAliadosObtener";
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

                Console.Error.WriteLine("SP_CatalogoAliadosObtener: " + ex.Message);
            }

            return dt;
        }

        public bool AliadosCRUD(int Accion, int idAliado, string NombreAliado, int idTipoAliado, string ContactoNombre, string ContactoTelefono, bool idEstatus, string UserId)
        {
            if (!Conectar())
            {
                Console.Error.WriteLine("Error de Conexión");
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "SP_CatalogoAliadosGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Accion;
                    comando.Parameters.Add("@idAliado", SqlDbType.Int).Value = idAliado;
                    comando.Parameters.Add("@NombreAliado", SqlDbType.VarChar, 200).Value = NombreAliado;
                    comando.Parameters.Add("@idTipoAliado", SqlDbType.Int).Value = idTipoAliado;
                    comando.Parameters.Add("@ContactoNombre", SqlDbType.VarChar, 200).Value = ContactoNombre;
                    comando.Parameters.Add("@ContactoTelefono", SqlDbType.VarChar, 100).Value = ContactoTelefono;
                    comando.Parameters.Add("@idEstatus", SqlDbType.Bit).Value = idEstatus;
                    comando.Parameters.Add("@UserId", SqlDbType.VarChar, 30).Value = UserId;
                    comando.ExecuteNonQuery();                
                }

                return true;
            }
            catch (SqlException ex )
            {
                Console.Error.WriteLine("SP_CatalogoAliadosGuardar_Borrar: " + ex.Message);
                return false;
            }

        }

    }
}
