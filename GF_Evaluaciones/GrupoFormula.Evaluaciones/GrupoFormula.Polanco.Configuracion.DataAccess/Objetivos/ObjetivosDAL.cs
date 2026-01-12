using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GrupoFormula.Polanco.Configuracion.DataAccess.Objetivos
{
    public class ObjetivosDAL : ConexionesBase, IDisposable
    {
        public string Conexion { get; set; }
        public string Error { get; set; }

        internal SqlCommand comando;

        public ObjetivosDAL(string conexion) : base(conexion)
        {
            Conexion = conexion;
        }

        public string ObtenerNombre(int NumeroEmpleado, int Año)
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
                    SqlParameter parameterOut = new SqlParameter();
                    comando.CommandText = "Sp_ObtenerNombreEmpleado";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@numEmpleado", SqlDbType.Int).Value = NumeroEmpleado;
                    comando.Parameters.Add("@Año", SqlDbType.Int).Value = Año;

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

                Console.Error.WriteLine("Sp_ObtenerNombreEmpleado: " + ex.Message);
                return Result;
            }


        }
        public DataTable ObtenerEvaluacion(int NumeroEmpleado, int Tipo)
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
                    comando.CommandText = "Sp_ObtenerEvaluacionbyFecha";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumeroEmpleado;
                    comando.Parameters.Add("@Tipo", SqlDbType.Int).Value = Tipo;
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
        public DataTable ObtenerEvaluacionJefe(int NumeroEmpleado)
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
                    comando.CommandText = "Sp_ObtenerEvaluacionJefes";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumeroEmpleado;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerEvaluacionJefes:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerObjetivo(int NumeroEmpleado, int EvaluacionId, int? IdPeriodo, int Bandera)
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
                    comando.CommandText = "Sp_ObtenerObjetivos";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumeroEmpleado;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                    if (IdPeriodo == 0)
                        comando.Parameters.Add("@IdPeriodo", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@IdPeriodo", SqlDbType.Int).Value = IdPeriodo;
                    comando.Parameters.Add("@Bandera", SqlDbType.Int).Value = Bandera;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerObjetivos:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerEmpleado(int NumEmpleado)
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
                    comando.CommandText = "Sp_ObtenerDatosEmpleados";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumEmpleado;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerDatosEmpleados:" + ex.Message);
            }
            return dt;
        }
        public DataTable ObtenerListaColaboradores(int NumEmpleado, int EvaluacionId)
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
                    comando.CommandText = "Sp_ObtenerListaColaboradores";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumEmpleado;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerListaColaboradores:" + ex.Message);
            }
            return dt;
        }

        public string ObjetivosCRUD(int Action, int ObjetoId, int EvalucionId, string Descripcion, string Como, string Medicion, int Peso, int Calificacion, int CalificacionJefe, string Comentarios, int NumEmpleado, string Comentarios_Jefe, int Bandera, int EstatusMed, int NumEvaluador, int ValBandera, int IdPeriodo, string TipoObj, string FechaCumpl, int TipoCal, int ActualizadoPor, string MiJusti)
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
                    comando.CommandText = "Sp_ObjetivosGuardarBorrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Action;
                    comando.Parameters.Add("@ObjetoId", SqlDbType.Int).Value = ObjetoId;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvalucionId;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = Descripcion;
                    comando.Parameters.Add("@Como", SqlDbType.VarChar).Value = Como;
                    comando.Parameters.Add("@Medicion", SqlDbType.VarChar).Value = Medicion;
                    comando.Parameters.Add("@Peso", SqlDbType.Int).Value = Peso;
                    if (Calificacion == 0)
                        comando.Parameters.Add("@Calificacion", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@Calificacion", SqlDbType.Int).Value = Calificacion;
                    if (CalificacionJefe == 0)
                        comando.Parameters.Add("@Calificacion_Jefe", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@Calificacion_Jefe", SqlDbType.Int).Value = CalificacionJefe;
                    comando.Parameters.Add("@Comentarios", SqlDbType.VarChar).Value = Comentarios;
                    comando.Parameters.Add("@Comentarios_Jefe", SqlDbType.VarChar).Value = Comentarios_Jefe;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumEmpleado;
                    comando.Parameters.Add("@Bandera", SqlDbType.Int).Value = Bandera;
                    comando.Parameters.Add("@EstatusMed", SqlDbType.Int).Value = EstatusMed;
                    comando.Parameters.Add("@NumEvaluador", SqlDbType.Int).Value = NumEvaluador;
                    comando.Parameters.Add("@ValBandera", SqlDbType.Int).Value = ValBandera;
                    comando.Parameters.Add("@IdPeriodo", SqlDbType.Int).Value = IdPeriodo;
                    comando.Parameters.Add("@TipoObj", SqlDbType.VarChar).Value = TipoObj;
                    comando.Parameters.Add("@FechaCumpl", SqlDbType.DateTime).Value = FechaCumpl;
                    comando.Parameters.Add("@TipoCal", SqlDbType.Int).Value = TipoCal;
                    if (ActualizadoPor == 0)
                        comando.Parameters.Add("@Actualizado", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@Actualizado", SqlDbType.Int).Value = ActualizadoPor;
                    comando.Parameters.Add("@MiJustificacion", SqlDbType.VarChar).Value = MiJusti;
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

                Console.Error.WriteLine("Sp_ObjetivosGuardarBorrar: " + ex.Message);
                return Result;
            }

        }

        public string UpdateListadoColb(int Action, int NumEmpleado, int EvaluacionId, string Comentarios_Jefe, Nullable<decimal> CalJefe, Nullable<int> idPeriodo, Nullable<decimal> Bono)
        {
            string Result = string.Empty;

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de Conexión");

            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "Sp_ActualizarColaboradoresEstatus";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Action;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumEmpleado;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                    comando.Parameters.Add("@Comentarios_Jefe", SqlDbType.VarChar).Value = Comentarios_Jefe;
                    comando.Parameters.Add("@CalJefe", SqlDbType.Decimal).Value = CalJefe;
                    comando.Parameters.Add("@idPeriodo", SqlDbType.Int).Value = idPeriodo;
                    comando.Parameters.Add("@Bono", SqlDbType.Decimal).Value = Bono;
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

                Console.Error.WriteLine("Sp_ActualizarColaboradoresEstatus: " + ex.Message);
                return Result;
            }

        }

        public DataTable ObtenerEvaluadores_Jefes(int NumEmpleado)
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
                    comando.CommandText = "Sp_ObtenerEvaluadores_Jefes";
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumEmpleado;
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
                Console.Error.WriteLine("Sp_ObtenerEvaluadores_Jefes:" + ex.Message);
            }
            return dt;
        }


        public DataTable ObtieneSubObjetivosPeriodo(int NumEmpleado, int EvaluacionId)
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
                    comando.CommandText = "Sp_ObtenerPeriodoObjetivos";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumEmpleado;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerPeriodoObjetivos:" + ex.Message);
            }
            return dt;
        }

        public string ObtenerBloqueoCalob(string NumEmpleado, int EvaluacionId)
        {
            string Bloqueo = string.Empty;

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");

            }

            try
            {
                using (comando = CrearCommand())
                {
                    SqlParameter parameterOut = new SqlParameter();
                    comando.CommandText = "sp_ObtenerBloqueoColab";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.VarChar).Value = NumEmpleado;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                }

                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        {

                            Bloqueo = dr["Bloqueo"].ToString();

                        }

                    };
                }

                return Bloqueo;

            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("Sp_ObjetivosGuardarBorrar: " + ex.Message);
                return Bloqueo;
            }


        }

        public DataTable ObtenerTooltip()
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
                    comando.CommandText = "Sp_Obtener_AyudaToltip";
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
                Console.Error.WriteLine("Sp_Obtener_AyudaToltip:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerTipoRevision()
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
                    comando.CommandText = "Sp_Obtener_TipoRevision";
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
                Console.Error.WriteLine("Sp_Obtener_TipoRevision:" + ex.Message);
            }
            return dt;
        }


        public string MandarMensajeCancel(int NumEmpleado, int EvaluacionId, string Observaciones)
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
                    SqlParameter parameterOut = new SqlParameter();
                    comando.CommandText = "Sp_MensajeRechazo_Objetivo";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumEmpleado;
                    comando.Parameters.Add("@IdEvaluacion", SqlDbType.Int).Value = EvaluacionId;
                    comando.Parameters.Add("@ComentariosRechazo", SqlDbType.VarChar).Value = Observaciones;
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

                Console.Error.WriteLine("Sp_MensajeRechazo_Objetivo: " + ex.Message);
                return Result;
            }


        }


        public string MandarMensaAutoEval(int NumEmpleado, int EvaluacionId)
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
                    SqlParameter parameterOut = new SqlParameter();
                    comando.CommandText = "Sp_MensajeAutoEvalFinalizado";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumEmpleado;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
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

                Console.Error.WriteLine("Sp_MensajeAutoEvalFinalizado: " + ex.Message);
                return Result;
            }


        }



        public string AutorizadoEmpleados(int EvaluacionId, string Id_Empleados)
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
                    comando.CommandText = "Sp_AutorizarEmpleados";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                    comando.Parameters.Add("@Id_Empleados", SqlDbType.VarChar).Value = Id_Empleados;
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

                Console.Error.WriteLine("SP_InsertMedicionEmpleados: " + ex.Message);
                return Result;
            }

        }

        public DataTable ObtenerReporte(int EvaluacionId, int Tipo, int PeriodoId)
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
                    comando.CommandText = "Sp_ObtenerReporte";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Evaluacionid", SqlDbType.Int).Value = EvaluacionId;
                    comando.Parameters.Add("@Tipo", SqlDbType.Int).Value = Tipo;
                    if (PeriodoId == 0)
                    {
                        comando.Parameters.Add("@PeriodoId", SqlDbType.Int).Value = DBNull.Value;
                    }
                    else
                    {
                        comando.Parameters.Add("@PeriodoId", SqlDbType.Int).Value = PeriodoId;
                    }
                    comando.CommandTimeout = 120;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerReporte:" + ex.Message);
            }
            return dt;
        }

        public string AddUpdCalificacionRango(int EvaluacionId, int NumJefe, int Numempleado, decimal Promedio, decimal PromedioComp, string Rango, decimal PromedioObj, int Idcomportamiento, List<ComportamientoResEval> lstresp, List<ObjetivosResEval> lstrespObj)
        {
            string Result = string.Empty;

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de Conexión");

            }
            try
            {
                using (comando = CrearCommand())
                {
                    DataTable dt = new DataTable();
                    DataTable dtObj = new DataTable();
                    dt = GetItemsAsDataTableCuest(lstresp);
                    dtObj = GetItemsAsDataTableObjEval(lstrespObj);

                    comando.CommandText = "Sp_InsertarupdRangoCalificacionEval";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                    comando.Parameters.Add("@NumJefe", SqlDbType.Int).Value = NumJefe;
                    comando.Parameters.Add("@Numempleado", SqlDbType.Int).Value = Numempleado;
                    comando.Parameters.Add("@Promedio", SqlDbType.Decimal).Value = Promedio;
                    comando.Parameters.Add("@Rango", SqlDbType.VarChar).Value = Rango;
                    if (PromedioComp == 0)
                    {
                        comando.Parameters.Add("@PromComp", SqlDbType.Decimal).Value = DBNull.Value;
                    }
                    else
                    {
                        comando.Parameters.Add("@PromComp", SqlDbType.Decimal).Value = PromedioComp;
                    }
                    if (PromedioObj == 0)
                    {
                        comando.Parameters.Add("@PromObj", SqlDbType.Decimal).Value = DBNull.Value;
                    }
                    else
                    {
                        comando.Parameters.Add("@PromObj", SqlDbType.Decimal).Value = PromedioObj;
                    }
                  
                    comando.Parameters.Add("@IdComportamiento", SqlDbType.Int).Value = Idcomportamiento;                   
                    comando.Parameters.Add("@ItemRespuestaComportamientoEval", SqlDbType.Structured).Value = dt;
                    comando.Parameters.Add("@ItemRespuestaObjetivosEval", SqlDbType.Structured).Value = dtObj;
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

                Console.Error.WriteLine("Sp_InsertarupdRangoCalificacionEval: " + ex.Message);
                return Result;
            }

        }


        public DataTable ObtenerColabRango(string Rango, int EvaluacionId, int NumJefe)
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
                    comando.CommandText = "Sp_ObtenerRangoCalificacion";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Rango", SqlDbType.VarChar).Value = Rango;
                    //comando.Parameters.Add("@Numempleado", SqlDbType.Int).Value = NumEmpleado;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                    comando.Parameters.Add("@NumJefe", SqlDbType.Int).Value = NumJefe;

                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerRangoCalificacion:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerCuestionarioEvalJefe(int IdComportamiento)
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
                    comando.CommandText = "SP_ObtenerPreguntasEvalComportamiento";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@IdComportamiento", SqlDbType.Int).Value = IdComportamiento;

                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("SP_ObtenerPreguntasEvalComportamiento:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerCuestionarioEvalJefe_2(int NumEmpleado, int EvaluacionId)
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
                    comando.CommandText = "SP_ObtenerPreguntasEvalComportamiento_2";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumEmpleado;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;


                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("SP_ObtenerPreguntasEvalComportamiento:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerRespuestaComportamiento(int NumEmpleado, int IdEval, int IdComportamiento)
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
                    comando.CommandText = "Sp_ObtenerRespuestaComportamientoEval";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumEmpleado;
                    comando.Parameters.Add("@IdEval", SqlDbType.Int).Value = IdEval;
                    comando.Parameters.Add("@IdComportamiento", SqlDbType.Int).Value = IdComportamiento;

                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerRespuestaComportamientoEval:" + ex.Message);
            }
            return dt;
        }

        private DataTable GetItemsAsDataTableCuest(List<ComportamientoResEval> lista)
        {
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(ComportamientoResEval));


            DataTable table = new DataTable();
            foreach (PropertyDescriptor prop in properties)
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            foreach (ComportamientoResEval item in lista)
            {
                DataRow row = table.NewRow();
                foreach (PropertyDescriptor prop in properties)
                {
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }
            return table;
        }

        private DataTable GetItemsAsDataTableObjEval(List<ObjetivosResEval> lista)
        {
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(ObjetivosResEval));


            DataTable table = new DataTable();
            foreach (PropertyDescriptor prop in properties)
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            foreach (ObjetivosResEval item in lista)
            {
                DataRow row = table.NewRow();
                foreach (PropertyDescriptor prop in properties)
                {
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }
            return table;
        }

        public string GuardarEvalNuevo(int NumEmpleado, int ObjetivoId, int Calif, string Comentarios)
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
                    SqlParameter parameterOut = new SqlParameter();
                    comando.CommandText = "GuardarEditarEvalObjt_Nv";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumEmpleado;
                    comando.Parameters.Add("@ObjetivoId", SqlDbType.Int).Value = ObjetivoId;
                    comando.Parameters.Add("@CalifJefe", SqlDbType.Int).Value = Calif;
                    comando.Parameters.Add("@ComentariosJefe", SqlDbType.VarChar).Value = Comentarios;
                  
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

                Console.Error.WriteLine("GuardarEditarEvalObjt_Nv: " + ex.Message);
                return Result;
            }

        }

        public DataTable ObtenerInfoTrimestralCompetencia(int NumeroEmpleado, int EvaluacionId, int? IdPeriodo)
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
                    comando.CommandText = "Sp_ObtenerInfoTrimestralCompetencia";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumeroEmpleado;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                    if (IdPeriodo == 0)
                        comando.Parameters.Add("@IdPeriodo", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@IdPeriodo", SqlDbType.Int).Value = IdPeriodo;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerInfoTrimestralCompetencia:" + ex.Message);
            }
            return dt;
        }

        public string UpdateListadoColbTrimestralPm(int NumEmpleado, int EvaluacionId, Nullable<decimal> CalJefe, Nullable<int> idPeriodo, Nullable<decimal> Bono, int Puntualidad, int Asistencia, int Desempeño,  int Herramientas)
        {
            string Result = string.Empty;

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de Conexión");

            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "Sp_ActualizarColaborador_TrimestralPm";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumEmpleado;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                    comando.Parameters.Add("@CalJefe", SqlDbType.Decimal).Value = CalJefe;
                    comando.Parameters.Add("@idPeriodo", SqlDbType.Int).Value = idPeriodo;
                    comando.Parameters.Add("@Bono", SqlDbType.Decimal).Value = Bono;
                    comando.Parameters.Add("@Puntualidad", SqlDbType.Int).Value = Puntualidad;
                    comando.Parameters.Add("@Asistencia", SqlDbType.Int).Value = Asistencia;
                    comando.Parameters.Add("@Desempeño", SqlDbType.Int).Value = Desempeño;
                    comando.Parameters.Add("@Herramientas", SqlDbType.Int).Value = Herramientas;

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

                Console.Error.WriteLine("Sp_ActualizarColaboradoresEstatus: " + ex.Message);
                return Result;
            }

        }

        public DataTable ObtenerMensualPresupuesto(int NumeroEmpleado, int EvaluacionId, int? IdPeriodo)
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
                    comando.CommandText = "Sp_ObtenerMensualPresupuesto";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumeroEmpleado;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                    if (IdPeriodo == 0)
                        comando.Parameters.Add("@IdPeriodo", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@IdPeriodo", SqlDbType.Int).Value = IdPeriodo;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerMensualPresupuesto:" + ex.Message);
            }
            return dt;
        }


        #region DNC

        public DataTable ObtenerPuestosJefe(int NumeroEmpleadoAlta,int EstatusDNC)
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
                    comando.CommandText = "Sp_ObtenerPuesto";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@EmpleadoJefe", SqlDbType.Int).Value = NumeroEmpleadoAlta;
                    comando.Parameters.Add("@EstatusDNC", SqlDbType.Int).Value = EstatusDNC;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerPuesto:" + ex.Message);
            }
            return dt;
        }
        public DataTable ObtenerCompetenciaTenica_DNC()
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
                    comando.CommandText = "Sp_ObtenerCompetenciaTecnica_DNC";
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
                Console.Error.WriteLine("Sp_ObtenerCompetenciaTecnica_DNC:" + ex.Message);
            }
            return dt;
        }
        public DataTable ObtenerHabilidadTecnica_DNC()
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
                    comando.CommandText = "Sp_ObtenerHabilidadTecnica_DNC";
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
                Console.Error.WriteLine("Sp_ObtenerHabilidadTecnica_DNC:" + ex.Message);
            }
            return dt;
        }
        public DataTable ObtenerDesarrollosInternos_DNC()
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
                    comando.CommandText = "Sp_ObtenerDesarrollosInternos_DNC";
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
                Console.Error.WriteLine("Sp_ObtenerDesarrollosInternos_DNC:" + ex.Message);
            }
            return dt;
        }
        public DataTable ObtenerAreaConocimiento_DNC()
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
                    comando.CommandText = "Sp_AreaConocimiento_DNC";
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
                Console.Error.WriteLine("Sp_AreaConocimiento_DNC:" + ex.Message);
            }
            return dt;
        }
        public DataTable ObtenerHabilidadConocimiento_DNC()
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
                    comando.CommandText = "Sp_HabilidadConocimiento_DNC";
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
                Console.Error.WriteLine("Sp_HabilidadConocimiento_DNC:" + ex.Message);
            }
            return dt;
        }
        public DataTable ObtenerCompetenciaBlanda_DNC()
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
                    comando.CommandText = "Sp_CompetenciaBlanda_DNC";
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
                Console.Error.WriteLine("Sp_CompetenciaBlanda_DNC:" + ex.Message);
            }
            return dt;
        }
        public DataTable ObtenerComportamientoBlanda_DNC()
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
                    comando.CommandText = "Sp_ComportamientoBlanda_DNC";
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
                Console.Error.WriteLine("Sp_ComportamientoBlanda_DNC:" + ex.Message);
            }
            return dt;
        }
        public DataTable ObtenerConsecuenciaIdentificada_DNC()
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
                    comando.CommandText = "Sp_ConsecuenciaIdentificada";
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
                Console.Error.WriteLine("Sp_ConsecuenciaIdentificada:" + ex.Message);
            }
            return dt;
        }
        public DataTable ObtenerNivelDominioActual()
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
                    comando.CommandText = "Sp_NivelDominioActual";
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
                Console.Error.WriteLine("Sp_NivelDominioActual:" + ex.Message);
            }
            return dt;
        }
        public DataTable ObtenernNivelDominioEsperado()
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
                    comando.CommandText = "Sp_NivelDominioEsperado";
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
                Console.Error.WriteLine("Sp_NivelDominioEsperado:" + ex.Message);
            }
            return dt;
        }
        public DataTable ObtenerNivelImportancia()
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
                    comando.CommandText = "Sp_NivelImportancia";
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
                Console.Error.WriteLine("Sp_NivelImportancia:" + ex.Message);
            }
            return dt;
        }
        public DataTable ObtenerNivelUrgencia()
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
                    comando.CommandText = "Sp_NivelUrgencia";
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
                Console.Error.WriteLine("Sp_NivelUrgencia:" + ex.Message);
            }
            return dt;
        }
       
        public DataTable ObtenerConocimientosTecnicos_DNC(string ClavePuesto, int NumEmpleado)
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
                    comando.CommandText = "ObtenerConocimientosTecnicos_DNC";
                    comando.CommandType = CommandType.StoredProcedure;
                    if(ClavePuesto=="")
                        comando.Parameters.Add("@ClavePuesto", SqlDbType.VarChar).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@ClavePuesto", SqlDbType.VarChar).Value = ClavePuesto;
                    if(NumEmpleado==0)
                        comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = DBNull.Value;
                    else 
                        comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumEmpleado;


                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("ObtenerConocimientosTecnicos_DNC:" + ex.Message);
            }
            return dt;
        }
        public string AddConocimientoTecnico(int NomEmpleadoAlta, string ClavePuesto, int TieneConoc, List<ConocimientosTecnicos_DNC_Table> lstcomport)
        {
            string Result = string.Empty;

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de Conexión");

            }
            try
            {
                using (comando = CrearCommand())
                {
                    DataTable dt = new DataTable();
                    dt = GetItemsAsDataTableConocimientosTec(lstcomport);

                    comando.CommandText = "Sp_InsertarConocimientosTecnicos_DNC";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleadoAlta", SqlDbType.Int).Value = NomEmpleadoAlta;
                    comando.Parameters.Add("@ClavePuesto", SqlDbType.VarChar).Value = ClavePuesto;
                    comando.Parameters.Add("@TieneConoc", SqlDbType.Int).Value = TieneConoc;                    

                    comando.Parameters.Add("@ItemAddConocimientosTecnicos_DNC", SqlDbType.Structured).Value = dt;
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

                Console.Error.WriteLine("Sp_InsertarupdRangoCalificacionEval: " + ex.Message);
                return Result;
            }

        }
        private DataTable GetItemsAsDataTableConocimientosTec(List<ConocimientosTecnicos_DNC_Table> lista)
        {
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(ConocimientosTecnicos_DNC_Table));


            DataTable table = new DataTable();
            foreach (PropertyDescriptor prop in properties)
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            foreach (ConocimientosTecnicos_DNC_Table item in lista)
            {
                DataRow row = table.NewRow();
                foreach (PropertyDescriptor prop in properties)
                {
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }
            return table;
        }

        public string CRUDConocimientoTecnico(int Action, int IdConocmientoTecnico, int NomEmpleadoAlta, int NumJefe, string ClavePuesto, int TieneConoc, int IdCompetencia,int IdHabilidad, string OtroHabilidad, int IdNivelDominioActual,int IdNivelDominioEsperado,string DetallesAdic, int IdNivelImportancia, int IdNivelUrgencia,string Puesto,int BanderaDirec)
        {
            string Result = string.Empty;

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de Conexión");

            }
            try
            {
                using (comando = CrearCommand())
                {
                   
                    comando.CommandText = "Sp_CrudConocimientosTecnicos_DNC";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Action;
                    comando.Parameters.Add("@IdConocmientoTecnico", SqlDbType.Int).Value = IdConocmientoTecnico;
                    comando.Parameters.Add("@NumEmpleadoAlta", SqlDbType.Int).Value = NomEmpleadoAlta;
                    comando.Parameters.Add("@NumJefe", SqlDbType.Int).Value = NumJefe;
                    comando.Parameters.Add("@ClavePuesto", SqlDbType.VarChar).Value = ClavePuesto;
                    comando.Parameters.Add("@TieneConoc", SqlDbType.Int).Value = TieneConoc;
                    comando.Parameters.Add("@IdCompetencia", SqlDbType.Int).Value = IdCompetencia;
                    comando.Parameters.Add("@IdHabilidad", SqlDbType.Int).Value = IdHabilidad;
                    comando.Parameters.Add("@OtroHabilidad", SqlDbType.VarChar).Value = OtroHabilidad;
                    comando.Parameters.Add("@IdNivelDominioActual", SqlDbType.Int).Value = IdNivelDominioActual;
                    comando.Parameters.Add("@IdNivelDominioEsperado", SqlDbType.Int).Value = IdNivelDominioEsperado;
                    comando.Parameters.Add("@DetallesAdic", SqlDbType.VarChar).Value = DetallesAdic;
                    comando.Parameters.Add("@IdNivelImportancia", SqlDbType.Int).Value = IdNivelImportancia;
                    comando.Parameters.Add("@IdNivelUrgencia", SqlDbType.Int).Value = IdNivelUrgencia;
                    comando.Parameters.Add("@Puesto", SqlDbType.VarChar).Value = Puesto;
                    comando.Parameters.Add("@BanderaDirec", SqlDbType.Int).Value = BanderaDirec;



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

                Console.Error.WriteLine("Sp_CrudConocimientosTecnicos_DNC: " + ex.Message);
                return Result;
            }

        }
        public string CRUDConocimientoEspecializado(int Action, int IdConocmientoEspecializado, int NomEmpleadoAlta, int NumJefe, string ClavePuesto, int TieneConoc, int IdAreaConoc, int IdHabilidad, string OtroHabilidad,int IdNivelDominioActual, int IdNivelDominioEsperado, string DetallesAdic, int IdNivelImportancia, int IdNivelUrgencia,string Puesto,int BanderaDirec)
        {
            string Result = string.Empty;

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de Conexión");

            }
            try
            {
                using (comando = CrearCommand())
                {

                    comando.CommandText = "Sp_CrudConocimientosEspecializados_DNC";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Action;
                    comando.Parameters.Add("@IdConocmientoEspecializado", SqlDbType.Int).Value = IdConocmientoEspecializado;
                    comando.Parameters.Add("@NumEmpleadoAlta", SqlDbType.Int).Value = NomEmpleadoAlta;
                    comando.Parameters.Add("@NumJefe", SqlDbType.Int).Value = NumJefe;
                    comando.Parameters.Add("@ClavePuesto", SqlDbType.VarChar).Value = ClavePuesto;
                    comando.Parameters.Add("@TieneConoc", SqlDbType.Int).Value = TieneConoc;
                    comando.Parameters.Add("@IdAreaConoc", SqlDbType.Int).Value = IdAreaConoc;
                    comando.Parameters.Add("@IdHabilidad", SqlDbType.Int).Value = IdHabilidad;
                    comando.Parameters.Add("@OtroHabilidad", SqlDbType.VarChar).Value = OtroHabilidad;
                    comando.Parameters.Add("@IdNivelDominioActual", SqlDbType.Int).Value = IdNivelDominioActual;
                    comando.Parameters.Add("@IdNivelDominioEsperado", SqlDbType.Int).Value = IdNivelDominioEsperado;
                    comando.Parameters.Add("@DetallesAdic", SqlDbType.VarChar).Value = DetallesAdic;
                    comando.Parameters.Add("@IdNivelImportancia", SqlDbType.Int).Value = IdNivelImportancia;
                    comando.Parameters.Add("@IdNivelUrgencia", SqlDbType.Int).Value = IdNivelUrgencia;
                    comando.Parameters.Add("@Puesto", SqlDbType.VarChar).Value = Puesto;
                    comando.Parameters.Add("@BanderaDirec", SqlDbType.Int).Value = BanderaDirec;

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

                Console.Error.WriteLine("Sp_CrudConocimientosEspecializados_DNC: " + ex.Message);
                return Result;
            }

        }
        public string CRUDConocimientoBlando(int Action, int IdConocmientoBlandos, int NomEmpleadoAlta, int NumJefe ,string ClavePuesto, int TieneConoc, int IdCompetenciaBlanda, int IdComportamientoBlando,string OtroComportamientoBlando, int IdNivelDominioActual, int IdNivelDominioEsperado, string DetallesAdic, int IdNivelImportancia, int IdNivelUrgencia,int IdConsecuencia,string Puesto, int BanderaDirec)
        {
            string Result = string.Empty;

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de Conexión");

            }
            try
            {
                using (comando = CrearCommand())
                {

                    comando.CommandText = "Sp_CrudConocimientosBlandos_DNC";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Action;
                    comando.Parameters.Add("@IdConocmientoBlandos", SqlDbType.Int).Value = IdConocmientoBlandos;
                    comando.Parameters.Add("@NumEmpleadoAlta", SqlDbType.Int).Value = NomEmpleadoAlta;
                    comando.Parameters.Add("@NumJefe", SqlDbType.Int).Value = NumJefe;
                    comando.Parameters.Add("@ClavePuesto", SqlDbType.VarChar).Value = ClavePuesto;
                    comando.Parameters.Add("@TieneConoc", SqlDbType.Int).Value = TieneConoc;
                    comando.Parameters.Add("@IdCompetenciaBlanda", SqlDbType.Int).Value = IdCompetenciaBlanda;
                    comando.Parameters.Add("@IdComportamientoBlando", SqlDbType.Int).Value = IdComportamientoBlando;
                    comando.Parameters.Add("@OtroComportamientoBlando", SqlDbType.VarChar).Value = OtroComportamientoBlando;
                    comando.Parameters.Add("@IdNivelDominioActual", SqlDbType.Int).Value = IdNivelDominioActual;
                    comando.Parameters.Add("@IdNivelDominioEsperado", SqlDbType.Int).Value = IdNivelDominioEsperado;
                    comando.Parameters.Add("@DetallesAdic", SqlDbType.VarChar).Value = DetallesAdic;
                    comando.Parameters.Add("@IdNivelImportancia", SqlDbType.Int).Value = IdNivelImportancia;
                    comando.Parameters.Add("@IdNivelUrgencia", SqlDbType.Int).Value = IdNivelUrgencia;
                    comando.Parameters.Add("@IdConsecuencia", SqlDbType.Int).Value = IdConsecuencia;
                    comando.Parameters.Add("@Puesto", SqlDbType.VarChar).Value = Puesto;
                    comando.Parameters.Add("@BanderaDirec", SqlDbType.Int).Value = BanderaDirec;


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

                Console.Error.WriteLine("Sp_CrudConocimientosBlandos_DNC: " + ex.Message);
                return Result;
            }

        }

        public DataTable ObtenerConocimientosEspecializados_DNC(string ClavePuesto, int NumEmpleado)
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
                    comando.CommandText = "ObtenerConocimientosEspecializados_DNC";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@ClavePuesto", SqlDbType.VarChar).Value = ClavePuesto;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumEmpleado;

                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("ObtenerConocimientosEspecializados_DNC:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerConocimientosBlandos_DNC(string ClavePuesto, int NumEmpleado)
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
                    comando.CommandText = "ObtenerConocimientosBlandos_DNC";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@ClavePuesto", SqlDbType.VarChar).Value = ClavePuesto;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumEmpleado;

                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("ObtenerConocimientosBlandos_DNC:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerListadoEspecializacion(int NumEmpleado,int EstatusDNC)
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
                    comando.CommandText = "Sp_ObtenerInfolistaEspecializados";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@EmpleadoJefe", SqlDbType.Int).Value = NumEmpleado;
                    comando.Parameters.Add("@EstatusDNC", SqlDbType.Int).Value = EstatusDNC;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerInfolistaEspecializados:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerConteoAvancePuestos(int tipo,int NumEmpleadoAlta)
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
                    comando.CommandText = "ObtenerConteoAvancePuestos";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Tipo", SqlDbType.Int).Value = tipo;
                    comando.Parameters.Add("@NumEmpleadoAlta", SqlDbType.Int).Value = NumEmpleadoAlta;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerInfolistaEspecializados:" + ex.Message);
            }
            return dt;
        }

        public string TerminarEspecialista(int NumEmpleadoAlta,int TipoDNC)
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
                    SqlParameter parameterOut = new SqlParameter();
                    comando.CommandText = "TerminarEspecialista";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEpleadoAlta", SqlDbType.Int).Value = NumEmpleadoAlta;
                    comando.Parameters.Add("@TipoDNC", SqlDbType.Int).Value = TipoDNC;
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

                Console.Error.WriteLine("TerminarEspecialista: " + ex.Message);
                return Result;
            }


        }

        public DataTable ObtenerSeguimientoEstatus(int NumEmpleadoAlta)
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
                    comando.CommandText = "Sp_ObtenerSeguimientoSolcitudDNC";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleadoAlta", SqlDbType.Int).Value = NumEmpleadoAlta;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerSeguimientoSolcitudDNC:" + ex.Message);
            }
            return dt;
        }

        public string AddUpdateSeguimientoSolDNC(int NumEmpleadoAlta,int IdEstatus)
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
                    SqlParameter parameterOut = new SqlParameter();
                    comando.CommandText = "Sp_AddUpdateSeguimientoSolDNC";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleadoAlta", SqlDbType.Int).Value = NumEmpleadoAlta;
                    comando.Parameters.Add("@IdEstatus", SqlDbType.Int).Value = IdEstatus;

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

                Console.Error.WriteLine("Sp_AddUpdateSeguimientoSolDNC: " + ex.Message);
                return Result;
            }


        }

        public DataTable ObtenerProgramacionFormacion(int NumEmpleadoAlta)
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
                    comando.CommandText = "Sp_ObtenerProgramaFormacion_DNC";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleadoAlta", SqlDbType.Int).Value = NumEmpleadoAlta;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerProgramaFormacion_DNC:" + ex.Message);
            }
            return dt;
        }

        public string AddUpdateProgramaFormacion_DNC(int Action,int IdPrograma,int NuEmpleadoAlta,int idEmpleado, string NombreCompleto, string EspecialistaDetalle)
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
                    SqlParameter parameterOut = new SqlParameter();
                    comando.CommandText = "Sp_AddUpdateProgramaFormacion_DNC";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Action;
                    comando.Parameters.Add("@IdPrograma", SqlDbType.Int).Value = IdPrograma;
                    comando.Parameters.Add("@NumEmpleadoAlta", SqlDbType.Int).Value = NuEmpleadoAlta;
                    comando.Parameters.Add("@Empleado", SqlDbType.Int).Value = idEmpleado;
                    comando.Parameters.Add("@Nombre_Completo", SqlDbType.VarChar).Value = NombreCompleto;
                    comando.Parameters.Add("@EspecialistaDetalle", SqlDbType.VarChar).Value = EspecialistaDetalle;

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

                Console.Error.WriteLine("Sp_AddUpdateProgramaFormacion_DNC: " + ex.Message);
                return Result;
            }


        }

        public DataTable ObtenerListatotalconocTenicos(int NumJefe, string ClavePuesto)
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
                    comando.CommandText = "SP_ObtenerListatotalconocTenicos";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumJefe", SqlDbType.Int).Value = NumJefe;
                    if(ClavePuesto =="")
                        comando.Parameters.Add("@ClavePuesto", SqlDbType.VarChar).Value = DBNull.Value;
                    else
                    comando.Parameters.Add("@ClavePuesto", SqlDbType.VarChar).Value = ClavePuesto;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("SP_ObtenerListatotalconocTenicos:" + ex.Message);
            }
            return dt;
        }

        public string AutRecConocTecnicos_Direc(int Action, int IdConocmientoTecnico,int IdCompetencia, int IdHabilidad, string OtroHabilidad, int IdNivelDominioActual, int IdNivelDominioEsperado, int IdNivelImportancia, int IdNivelUrgencia,string DetallesAdic)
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
                    SqlParameter parameterOut = new SqlParameter();
                    comando.CommandText = "Sp_AutRecConocTecnicos_Direc";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Action;
                    comando.Parameters.Add("@IdConocmientoTecnico ", SqlDbType.Int).Value = IdConocmientoTecnico;
                    if (IdCompetencia == 0)

                        comando.Parameters.Add("@IdCompetencia", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@IdCompetencia", SqlDbType.Int).Value = IdCompetencia;
                    if (IdHabilidad == 0)

                        comando.Parameters.Add("@IdHabilidad", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@IdHabilidad", SqlDbType.Int).Value = IdHabilidad;
                    if (OtroHabilidad == "")

                        comando.Parameters.Add("@OtroHabilidad", SqlDbType.VarChar).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@OtroHabilidad", SqlDbType.VarChar).Value = OtroHabilidad;
                    if (IdNivelDominioActual == 0)

                        comando.Parameters.Add("@IdNivelDominioActual", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@IdNivelDominioActual", SqlDbType.Int).Value = IdNivelDominioActual;
                    if (IdNivelDominioEsperado == 0)
                        comando.Parameters.Add("@IdNivelDominioEsperado", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@IdNivelDominioEsperado", SqlDbType.Int).Value = IdNivelDominioEsperado;
                    if (IdNivelImportancia == 0)
                        comando.Parameters.Add("@IdNivelImportancia", SqlDbType.Int).Value = IdNivelImportancia;
                    else
                        comando.Parameters.Add("@IdNivelImportancia", SqlDbType.Int).Value = IdNivelImportancia;
                    if (IdNivelUrgencia == 0)
                        comando.Parameters.Add("@IdNivelUrgencia", SqlDbType.Int).Value = IdNivelUrgencia;
                    else
                        comando.Parameters.Add("@IdNivelUrgencia", SqlDbType.Int).Value = IdNivelUrgencia;
                    if (DetallesAdic == "")
                        comando.Parameters.Add("@DetallesAdic", SqlDbType.VarChar).Value = DetallesAdic;
                    else
                        comando.Parameters.Add("@DetallesAdic", SqlDbType.VarChar).Value = DetallesAdic;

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

                Console.Error.WriteLine("Sp_AutRecConocTecnicos_Direc: " + ex.Message);
                return Result;
            }


        }

        public string AutRecConocEspecializacion_Direc(int Action, int IdConocmientoEspecializado,int IdAreaConoc,int IdHabilidad,string OtroHabilidad, int IdNivelDominioActual, int IdNivelDominioEsperado, int IdNivelImportancia, int IdNivelUrgencia,string DetallesAdic)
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
                    SqlParameter parameterOut = new SqlParameter();
                    comando.CommandText = "Sp_AutRecConocEspecializacion_Direc";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Action;
                    comando.Parameters.Add("@IdConocmientoEspecializado", SqlDbType.Int).Value = IdConocmientoEspecializado;
                    if (IdAreaConoc == 0)

                        comando.Parameters.Add("@IdAreaConoc", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@IdAreaConoc", SqlDbType.Int).Value = IdAreaConoc;
                    if (IdHabilidad == 0)

                        comando.Parameters.Add("@IdHabilidad", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@IdHabilidad", SqlDbType.Int).Value = IdHabilidad;
                    if (OtroHabilidad == "")

                        comando.Parameters.Add("@OtroHabilidad", SqlDbType.VarChar).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@OtroHabilidad", SqlDbType.VarChar).Value = OtroHabilidad;
                    if (IdNivelDominioActual == 0)

                        comando.Parameters.Add("@IdNivelDominioActual", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@IdNivelDominioActual", SqlDbType.Int).Value = IdNivelDominioActual;
                    if (IdNivelDominioEsperado == 0)
                        comando.Parameters.Add("@IdNivelDominioEsperado", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@IdNivelDominioEsperado", SqlDbType.Int).Value = IdNivelDominioEsperado;
                    if (IdNivelImportancia == 0)
                        comando.Parameters.Add("@IdNivelImportancia", SqlDbType.Int).Value = IdNivelImportancia;
                    else
                        comando.Parameters.Add("@IdNivelImportancia", SqlDbType.Int).Value = IdNivelImportancia;
                    if (IdNivelUrgencia == 0)
                        comando.Parameters.Add("@IdNivelUrgencia", SqlDbType.Int).Value = IdNivelUrgencia;
                    else
                        comando.Parameters.Add("@IdNivelUrgencia", SqlDbType.Int).Value = IdNivelUrgencia;
                    if (DetallesAdic == "")
                        comando.Parameters.Add("@DetallesAdic", SqlDbType.VarChar).Value = DetallesAdic;
                    else
                        comando.Parameters.Add("@DetallesAdic", SqlDbType.VarChar).Value = DetallesAdic;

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

                Console.Error.WriteLine("Sp_AutRecConocEspecializacion_Direc: " + ex.Message);
                return Result;
            }


        }

        public string AutRecConocBlandos_Direc(int Action, int IdConocmientoBlandos,int IdCompetenciaBlanda,int IdComportamientoBlando,string OtroComportamientoBlando, int IdNivelDominioActual, int IdNivelDominioEsperado, int IdNivelImportancia, int IdNivelUrgencia, int IdConsecuencia,string DetallesAdic)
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
                    SqlParameter parameterOut = new SqlParameter();
                    comando.CommandText = "Sp_AutRecConocBlandos_Direc";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Action;
                    comando.Parameters.Add("@IdConocmientoBlandos ", SqlDbType.Int).Value = IdConocmientoBlandos;
                    if (IdCompetenciaBlanda == 0)

                        comando.Parameters.Add("@IdCompetenciaBlanda", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@IdCompetenciaBlanda", SqlDbType.Int).Value = IdCompetenciaBlanda;
                    if (IdComportamientoBlando == 0)

                        comando.Parameters.Add("@IdComportamientoBlando", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@IdComportamientoBlando", SqlDbType.Int).Value = IdComportamientoBlando;
                    if (OtroComportamientoBlando == "")

                        comando.Parameters.Add("@OtroComportamientoBlando", SqlDbType.VarChar).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@OtroComportamientoBlando", SqlDbType.VarChar).Value = OtroComportamientoBlando;
                    if (IdNivelDominioActual == 0)

                        comando.Parameters.Add("@IdNivelDominioActual", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@IdNivelDominioActual", SqlDbType.Int).Value = IdNivelDominioActual;
                    if (IdNivelDominioEsperado == 0)
                        comando.Parameters.Add("@IdNivelDominioEsperado", SqlDbType.Int).Value = DBNull.Value;
                    else
                        comando.Parameters.Add("@IdNivelDominioEsperado", SqlDbType.Int).Value = IdNivelDominioEsperado;
                    if (IdNivelImportancia == 0)
                        comando.Parameters.Add("@IdNivelImportancia", SqlDbType.Int).Value = IdNivelImportancia;
                    else
                        comando.Parameters.Add("@IdNivelImportancia", SqlDbType.Int).Value = IdNivelImportancia;
                    if (IdNivelUrgencia == 0)
                        comando.Parameters.Add("@IdNivelUrgencia", SqlDbType.Int).Value = IdNivelUrgencia;
                    else
                        comando.Parameters.Add("@IdNivelUrgencia", SqlDbType.Int).Value = IdNivelUrgencia;

                    if (IdConsecuencia == 0)
                        comando.Parameters.Add("@IdConsecuencia", SqlDbType.Int).Value = IdConsecuencia;
                    else
                        comando.Parameters.Add("@IdConsecuencia", SqlDbType.Int).Value = IdConsecuencia;
                    if (DetallesAdic == "")
                        comando.Parameters.Add("@DetallesAdic", SqlDbType.VarChar).Value = DetallesAdic;
                    else
                        comando.Parameters.Add("@DetallesAdic", SqlDbType.VarChar).Value = DetallesAdic;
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

                Console.Error.WriteLine("Sp_AutRecConocBlandos_Direc: " + ex.Message);
                return Result;
            }


        }


        public DataTable ObtenerListaPuestosDirector(int NumEmpleadoDir)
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
                    comando.CommandText = "Sp_ObtenerListaPuestosDirector";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumpleadoDir ", SqlDbType.Int).Value = NumEmpleadoDir;
                                   }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerListaPuestosDirector:" + ex.Message);
            }
            return dt;
        }

        public DataTable InfoGraficaPuestos(int NumEmpleadoDir)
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
                    comando.CommandText = "Sp_InfoGraficaPuestos";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleadoDir ", SqlDbType.Int).Value = NumEmpleadoDir;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_InfoGraficaPuestos:" + ex.Message);
            }
            return dt;
        }

        public string MandarRecordatorioDNC(int NumEmpleado)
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
                    SqlParameter parameterOut = new SqlParameter();
                    comando.CommandText = "Sp_MandarRecordatorioDNC";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumEmpleado;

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

                Console.Error.WriteLine("Sp_MandarRecordatorioDNC: " + ex.Message);
                return Result;
            }


        }

        public string AprobarTodasNecesidades_Direc(string ClavePuesto)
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
                    SqlParameter parameterOut = new SqlParameter();
                    comando.CommandText = "Sp_AprobarTodasNecesidades_Direc";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@ClavePuesto", SqlDbType.VarChar).Value = ClavePuesto;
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

                Console.Error.WriteLine("Sp_AddUpdateProgramaFormacion_DNC: " + ex.Message);
                return Result;
            }


        }

        public string NotificacionLiderDNC(int TipoNecesidad,int NumEmpleadoAlta,int Id,string Comentarios)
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
                    SqlParameter parameterOut = new SqlParameter();
                    comando.CommandText = "NotificacionLiderDNC";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@TipoNecesidad", SqlDbType.Int).Value = TipoNecesidad;
                    comando.Parameters.Add("@NumEmpleadoAlta", SqlDbType.Int).Value = NumEmpleadoAlta;
                    comando.Parameters.Add("@Id", SqlDbType.Int).Value = Id;
                    comando.Parameters.Add("@Comentarios", SqlDbType.VarChar).Value = Comentarios;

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

                Console.Error.WriteLine("Sp_MandarRecordatorioDNC: " + ex.Message);
                return Result;
            }


        }


        #endregion


        #region MedicionSupervisor
        public DataTable ObtenerObjetivoMedicion(int EvaluacionId)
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
                    comando.CommandText = "Sp_ObtenerObjetivos_Medicion";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerObjetivos_Medicion:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerMedicionEmpleados(int EvaluacionId, string Id_Area, string Id_Depto)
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
                    comando.CommandText = "Sp_ObtenerMedicion_Empleados";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                    comando.Parameters.Add("@Id_Area", SqlDbType.VarChar).Value = Id_Area;
                    comando.Parameters.Add("@Id_Depto", SqlDbType.VarChar).Value = Id_Depto;
                    //comando.Parameters.Add("@IdPeriodo", SqlDbType.Int).Value = IdPeriodo;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerMedicion_Empleados:" + ex.Message);
            }
            return dt;
        }

        public string ObjetivosMedicionCRUD(int Action, int ObjetivoMedId, int EvaluacionId, string Descripcion, string Como, string Medicion, int Peso, int NumSupervisor, string TipoEval, int TipoCal, string TipoObj, string FechaCumpl)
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
                    comando.CommandText = "Sp_ObjetivosMedicionGuardarBorrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Action;
                    comando.Parameters.Add("@ObjetivoMedId", SqlDbType.SmallInt, 50).Value = ObjetivoMedId;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = Descripcion;
                    comando.Parameters.Add("@Como", SqlDbType.VarChar).Value = Como;
                    comando.Parameters.Add("@Medicion", SqlDbType.VarChar).Value = Medicion;
                    comando.Parameters.Add("@Peso", SqlDbType.Int).Value = Peso;
                    comando.Parameters.Add("@NumSupervisor", SqlDbType.Int).Value = NumSupervisor;
                    comando.Parameters.Add("@TipoEval", SqlDbType.VarChar).Value = TipoEval;
                    comando.Parameters.Add("@TipoCal", SqlDbType.VarChar).Value = TipoCal;
                    comando.Parameters.Add("@TipoObj", SqlDbType.VarChar).Value = TipoObj;
                    comando.Parameters.Add("@FechaCumpl", SqlDbType.DateTime).Value = FechaCumpl;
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

                Console.Error.WriteLine("Sp_ObjetivosMedicionGuardarBorrar: " + ex.Message);
                return Result;
            }

        }


        public DataTable ObtenerEvaluadorCalificar()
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
                    comando.CommandText = "Sp_ObtenerEvaluadorCalificar";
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
                Console.Error.WriteLine("Sp_ObtenerSupervisor:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerTodosColaboradores(string idArea, string idDepto, int EvaluacionId)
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
                    comando.CommandText = "Sp_ObtenerListaTodosColaboradores";
                    comando.Parameters.Add("@idArea", SqlDbType.VarChar).Value = idArea;
                    comando.Parameters.Add("@idDepto", SqlDbType.VarChar).Value = idDepto;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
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
                Console.Error.WriteLine("Sp_ObtenerListaColaboradores:" + ex.Message);
            }
            return dt;
        }
        public DataTable ObtenerTodosColaboradoresEval(int EvaluacionId, string NumEmpleado)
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
                    comando.CommandText = "Sp_ObtenerListColaboradoresEvaluacionDet";
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                    if (NumEmpleado == "null")
                        comando.Parameters.Add("@NumEmpleado", SqlDbType.VarChar).Value = "";
                    else
                        comando.Parameters.Add("@NumEmpleado", SqlDbType.VarChar).Value = NumEmpleado;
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
                Console.Error.WriteLine("Sp_ObtenerListColaboradoresEvaluacionDet:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerArea(int Tipo)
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
                    comando.CommandText = "Sp_ObtenerArea";
                    comando.Parameters.Add("@Tipo", SqlDbType.VarChar).Value = Tipo;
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
                Console.Error.WriteLine("Sp_ObtenerArea:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObteneListaNodeseada()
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
                    comando.CommandText = "Sp_Obtener_ListaNoDeseada";
                    //comando.Parameters.Add("@Tipo", SqlDbType.VarChar).Value = Tipo;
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
                Console.Error.WriteLine("Sp_Obtener_ListaNoDeseada:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerDepto()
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
                    comando.CommandText = "Sp_ObtenerDepartamento";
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
                Console.Error.WriteLine("Sp_ObtenerDepartamento:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerPeriodo(int EvaluacionId, int Estatus, int NumEmpleado)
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
                    comando.CommandText = "Sp_ObtnenerPeriodo";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                    comando.Parameters.Add("@Estatus", SqlDbType.Int).Value = Estatus;
                    comando.Parameters.Add("@EmpleadoId", SqlDbType.Int).Value = NumEmpleado;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtnenerPeriodo:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerPeriodoTotal(int EvaluacionId)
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
                    comando.CommandText = "Sp_ObtenerPeriodoTotal";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtenerPeriodoTotal:" + ex.Message);
            }
            return dt;
        }


        public DataTable ObtenerEstatusObjetivos(int Opcion)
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
                    comando.CommandText = "ObtenerEstatusEvaluacion";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Opcion", SqlDbType.Int).Value = Opcion;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("ObtenerEstatusEvaluacion:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerColaboradorEva()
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
                    comando.CommandText = "ObtenerTodosColaboradoresEva";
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
                Console.Error.WriteLine("ObtenerTodosColaboradoresEva:" + ex.Message);
            }
            return dt;
        }

        public DataTable ObtenerPeriodoSubActividades(int EvaluacionId, int ObjetivoId)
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
                    comando.CommandText = "Sp_ObtnenerPeriodo_SubActividades";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                    comando.Parameters.Add("@ObjetivoId", SqlDbType.Int).Value = ObjetivoId;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sp_ObtnenerPeriodo:" + ex.Message);
            }
            return dt;
        }

        public string InsertEmpledosMed(int EvaluacionId, string Id_Empleados)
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
                    comando.CommandText = "SP_InsertMedicionEmpleados";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                    comando.Parameters.Add("@Id_Empleados", SqlDbType.VarChar).Value = Id_Empleados;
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

                Console.Error.WriteLine("SP_InsertMedicionEmpleados: " + ex.Message);
                return Result;
            }

        }

        public string InsertEmpledosEv(int EvaluacionId, string Id_Empleados)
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
                    comando.CommandText = "Sp_InsertEvaluacionDetalle";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                    comando.Parameters.Add("@Id_Empleados", SqlDbType.VarChar).Value = Id_Empleados;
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

                Console.Error.WriteLine("SP_InsertMedicionEmpleados: " + ex.Message);
                return Result;
            }

        }

        public string InsertObjetivosMed(int EvaluacionId)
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
                    comando.CommandText = "Sp_GenerarObjetivosbyMedicion";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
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

                Console.Error.WriteLine("Sp_GenerarObjetivosbyMedicion: " + ex.Message);
                return Result;
            }

        }


        public string ActualizarEstatus(int Tipo, int NumEmpleado, int EstatusId, int EvaluacionId, int PeriodoId, int NumeroEmpleadoAct)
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
                    comando.CommandText = "Sp_ActualizarEstatusEva";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Tipo", SqlDbType.Int).Value = Tipo;
                    if (NumEmpleado == 0)
                    {
                        comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = DBNull.Value;
                    }
                    else
                    {
                        comando.Parameters.Add("@NumEmpleado", SqlDbType.Int).Value = NumEmpleado;

                    }
                    comando.Parameters.Add("@EstatusId", SqlDbType.Int).Value = EstatusId;
                    comando.Parameters.Add("@EvaluacionId", SqlDbType.Int).Value = EvaluacionId;
                    comando.Parameters.Add("@PeriodoId", SqlDbType.Int).Value = PeriodoId;
                    comando.Parameters.Add("@NumeroEmpleadoAct", SqlDbType.Int).Value = NumeroEmpleadoAct;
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

                Console.Error.WriteLine("Sp_ActualizarEstatusEva: " + ex.Message);
                return Result;
            }

        }

        public DataTable ObtenerTipoObjetivo()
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
                    comando.CommandText = "Sp_ObtenerTipoObjetivos";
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
                Console.Error.WriteLine("Sp_ObtenerTipoObjetivos:" + ex.Message);
            }
            return dt;
        }




        #endregion


    }
}
