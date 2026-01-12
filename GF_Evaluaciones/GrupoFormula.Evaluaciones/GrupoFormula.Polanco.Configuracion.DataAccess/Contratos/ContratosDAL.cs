using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.Contratos
{
    public class ContratosDAL: ConexionesBase,IDisposable
    {
        #region Variables y Propiedades
        internal SqlCommand comando;
        #endregion
        public ContratosDAL(string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        public DataTable ObtenerContratos()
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
                    comando.CommandText = "SP_CatalogoContratosObtener";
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

                Console.Error.WriteLine("SP_CatalogoContratosObtener: " + ex.Message);
            }

            return dt;
        }

        public bool ContratosCRUD(int Accion, int idContrato, string NombreContrato, int idIntercambio, int idEjecutivo, DateTime FechaInicio, DateTime FechaFin,decimal Monto, bool idEstatus ,string UserId)
        {
            if (!Conectar())
            {
                Console.Error.WriteLine("Error de Conexión");
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "SP_CatalogoContratosGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Accion;
                    comando.Parameters.Add("@idContrato", SqlDbType.Int).Value = idContrato;
                    comando.Parameters.Add("@NombreContrato", SqlDbType.VarChar, 200).Value = NombreContrato;
                    comando.Parameters.Add("@idIntercambio", SqlDbType.Int).Value = idIntercambio;
                    comando.Parameters.Add("@idEjecutivo", SqlDbType.Int).Value = idEjecutivo;
                    comando.Parameters.Add("@FechaInicio", SqlDbType.Date).Value = FechaInicio;
                    comando.Parameters.Add("@FechaFin", SqlDbType.Date).Value = FechaFin;
                    comando.Parameters.Add("@Monto", SqlDbType.Decimal).Value = Monto;
                    comando.Parameters.Add("@idEstatus", SqlDbType.Bit).Value = idEstatus;
                    comando.Parameters.Add("@UserId", SqlDbType.VarChar, 30).Value = UserId;
                    comando.ExecuteNonQuery();
                }

                return true;
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine("SP_CatalogoContratosGuardar_Borrar: " + ex.Message);
                return false;
            }

        }

    }
}
