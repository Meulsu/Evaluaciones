using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.Actividades
{
    public class ActividadesDAL : ConexionesBase,IDisposable
    {
        public string Conexion { get; set; }
        public string Error { get; set; }

        internal SqlCommand comando;

        public ActividadesDAL(string conexion) : base(conexion)
        {
            Conexion = conexion;
        }

        public string ActividadesCRUD(int Action, int ActividadId, int ObjetivoId, int EvaluacionesId, string PeriodoId, string Descripcion, int NumEmpleado, Nullable<int> Calificacion, string Comentarios, string Observaciones, int GrupoId, int AutoEval, int IdTipoRevision)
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
                    comando.CommandText = "Sp_ActividadesGuardarBorrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Action;
                    if (ActividadId == 0)
                        comando.Parameters.Add("@ActividadesId", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@ActividadesId", SqlDbType.Int).Value = ActividadId;

                    if (ObjetivoId == 0)
                        comando.Parameters.Add("@ObjetivoId", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@ObjetivoId", SqlDbType.Int).Value = ObjetivoId;

                    if (EvaluacionesId == 0)
                        comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionesId;

                    if (PeriodoId == "")
                        comando.Parameters.Add("@PeriodoId", SqlDbType.NVarChar).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@PeriodoId", SqlDbType.NVarChar).Value = PeriodoId;


                    if (Descripcion == "")
                        comando.Parameters.Add("@Descripcion", SqlDbType.NVarChar).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@Descripcion", SqlDbType.NVarChar).Value = Descripcion;

                    if (NumEmpleado == 0)
                        comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumEmpleado;

                    if (Calificacion == 0 || Calificacion == null)
                        comando.Parameters.Add("@Calificacion", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@Calificacion", SqlDbType.Int).Value = Calificacion;

                    if (Comentarios == "")
                        comando.Parameters.Add("@Comentarios", SqlDbType.NVarChar).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@Comentarios", SqlDbType.NVarChar).Value = Comentarios;

                    if (Observaciones == "")
                        comando.Parameters.Add("@Observaciones", SqlDbType.NVarChar).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@Observaciones", SqlDbType.NVarChar).Value = Observaciones;

                    if (GrupoId == 0)
                        comando.Parameters.Add("@GrupoId", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@GrupoId", SqlDbType.Int).Value = GrupoId;
                    if (AutoEval == 0)
                        comando.Parameters.Add("@AutoEval", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@AutoEval", SqlDbType.Int).Value = AutoEval;
                    comando.Parameters.Add("@IdRevision", SqlDbType.Int).Value = IdTipoRevision; 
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

                Console.Error.WriteLine("Sp_ActividadesGuardarBorrar: " + ex.Message);
                return Result;
            }
        }

        public DataTable ObtenerActividades(int ActividadId, int ObjetivoId, int PeriodoId, int GrupoId)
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
                    comando.CommandText = "Sp_ObtenerActividades";
                    comando.CommandType = CommandType.StoredProcedure;

                    if (ActividadId == 0)
                        comando.Parameters.Add("@ActividadId", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@ActividadId", SqlDbType.Int).Value = ActividadId;

                    if (ObjetivoId == 0)
                        comando.Parameters.Add("@ObjetivoId", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@ObjetivoId", SqlDbType.Int).Value = ObjetivoId;
                    if (PeriodoId == 0)
                        comando.Parameters.Add("@PeriodoId", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@PeriodoId", SqlDbType.Int).Value = PeriodoId;

                    if (GrupoId == 0)
                        comando.Parameters.Add("@GrupoId", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@GrupoId", SqlDbType.Int).Value = GrupoId;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerActividades:" + ex.Message);
            }
            return dt;
        }

        public string CalificaActividades(int Action, int EvaluacionId, int NumEmpleado)
        {

            string Result = string.Empty;

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");

            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "Sp_CalificaActividadesGuardarBorrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Action;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumEmpleado;

                    //comando.ExecuteNonQuery();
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

                Console.Error.WriteLine("Sp_CalificaActividadesGuardarBorrar: " + ex.Message);
                return Result;
            }

        }

    }
}
