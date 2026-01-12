using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.EvaluacionesPeriodo
{
    public class EvaluacionesPeriodoDAL : ConexionesBase,IDisposable
    {
        public string Conexion { get; set; }
        public string Error { get; set; }

        internal SqlCommand comando;

        public EvaluacionesPeriodoDAL(string conexion) : base(conexion)
        {
            Conexion = conexion;
        }

        public string EvaluacionesCRUD(int Action,int EvaluacionId, string Descripcion, DateTime FechaInicio, DateTime FechAFin, string UsuarioId, int MinOjetivos, int MaxObjetivos,
            int Tipo, int ClavePeriodo, int Eval1, int Eval2, int RH, int Actividades, int IdTipoRev)
        {
            string error = string.Empty;
            string Result = string.Empty;

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");

            }

            try
            {
                using (comando = CrearCommand())
                {
                    SqlParameter parameterOut = new SqlParameter();
                    comando.CommandText = "Sp_EvaluacionesGuardarBorrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Action;
                    if(EvaluacionId == 0)
                        comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;

                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = Descripcion;
                    comando.Parameters.Add("@FechaInicio", SqlDbType.DateTime).Value = FechaInicio;
                    comando.Parameters.Add("@FechaFin", SqlDbType.DateTime).Value = FechAFin;
                    comando.Parameters.Add("@UsuarioId", SqlDbType.VarChar).Value = UsuarioId;
                    comando.Parameters.Add("@MinObjetivos", SqlDbType.Int).Value = MinOjetivos;
                    comando.Parameters.Add("@MaxObjetivos", SqlDbType.Int).Value = MaxObjetivos;
                    comando.Parameters.Add("@Tipo", SqlDbType.Int).Value = Tipo;
                    comando.Parameters.Add("@ClavePeriodo", SqlDbType.Int).Value = ClavePeriodo;
                    if (Eval1 == 0)
                        comando.Parameters.Add("@Eval1", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@Eval1", SqlDbType.Int).Value = Eval1;

                    if (Eval2 == 0)
                        comando.Parameters.Add("@Eval2", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@Eval2", SqlDbType.Int).Value = Eval2;

                    if(RH == 0)
                        comando.Parameters.Add("@RH", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@RH", SqlDbType.Int).Value = RH;

                    comando.Parameters.Add("@Actividades", SqlDbType.Bit).Value = Actividades;
                    if (IdTipoRev == 0)
                        comando.Parameters.Add("@TipoRevision", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@TipoRevision", SqlDbType.Int).Value = IdTipoRev;
                }

                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        {

                            Result = dr["Result"].ToString();
                        }
                    };
                }
                return Result;
            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("Sp_EvaluacionesGuardarBorrar: " + ex.Message);
                return Result;
            }
        }

        public DataTable ObtenerEvaluacion(string strDescripcion, int iTipo, int iEvaluacion)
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
                    comando.CommandText = "Sp_ObtenerEvaluacion";
                    comando.CommandType = CommandType.StoredProcedure;
                    if(strDescripcion == "")
                        comando.Parameters.Add("@Descripcion", SqlDbType.NVarChar).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@Descripcion", SqlDbType.NVarChar).Value = strDescripcion;

                    if(iTipo ==0)
                        comando.Parameters.Add("@Tipo", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@Tipo", SqlDbType.Int).Value = iTipo;

                    if (iEvaluacion == 0)
                        comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = iEvaluacion;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerEvaluacionbyFecha:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerEvaluadores()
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
                    comando.CommandText = "Sp_ObtenerEvaluadores";
                    comando.CommandType = CommandType.StoredProcedure;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerEvaluadores:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerTemporalidad()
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
                    comando.CommandText = "Sp_ObtenerTemporalidad";
                    comando.CommandType = CommandType.StoredProcedure;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerTemporalidad:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerPeriodo()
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
                    comando.CommandText = "Sp_ObtenerPeriodo";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@ClavePeriodo", SqlDbType.Int).Value = 1;//Periodo para actividades Mensual
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerPeriodo:" + ex.Message);
            }
            return dt;
        }
    }
}
