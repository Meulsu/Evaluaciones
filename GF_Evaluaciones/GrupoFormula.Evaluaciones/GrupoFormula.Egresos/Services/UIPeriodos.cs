using GrupoFormula.Evaluaciones.Areas.Evaluaciones.Models;
using GrupoFormula.Polanco.Configuracion.BusinessLogic.EvaluacionesPeriodo;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using SystemWebHttpContext = System.Web.HttpContext;

namespace GrupoFormula.Evaluaciones.Services
{
    public class UIPeriodos
    {
        string cadenaConexion = SystemWebHttpContext.Current.Session["ConexioEval"].ToString();
        public List<TipoUIModel> ObtieneTipo()
        {
            List<TipoUIModel> lstTipo = new List<TipoUIModel>();
            TipoUIModel objTipo;

            objTipo = new TipoUIModel();
            objTipo.TipoId = 1;
            objTipo.Descripcion = "Objetivo";

            lstTipo.Add(objTipo);

            objTipo = new TipoUIModel();
            objTipo.TipoId = 2;
            objTipo.Descripcion = "Medicion";
            lstTipo.Add(objTipo);

            return lstTipo;
        }

        public List<EvaluadoresUImodel> ObtieneEvaluadores()
        {
            List<EvaluadoresUImodel> lstEvaluadores = new List<EvaluadoresUImodel>();
            try
            {
                using (var logic = new EvaluacionesPeriodoBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();

                    dt = logic.ObtenerEvaluadores();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstEvaluadores.Add(new EvaluadoresUImodel

                        {
                            EvaluadorID = int.Parse(dt.Rows[i]["NumeroEmpleado"].ToString()),
                            NombreEvaluador = dt.Rows[i]["Nombre"].ToString()
                        });
                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstEvaluadores;
        }

        public List<TemporalidadUImodel> ObtieneTemporalidad()
        {
            List<TemporalidadUImodel> lstTemporalidad = new List<TemporalidadUImodel>();
            try
            {
                using (var logic = new EvaluacionesPeriodoBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();

                    dt = logic.ObtenerTemporalidad();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstTemporalidad.Add(new TemporalidadUImodel

                        {
                            ClavePeriodo = int.Parse(dt.Rows[i]["iClavePeriodo"].ToString()),
                            DescripcionClave = dt.Rows[i]["vDescripcionClave"].ToString()
                        });
                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstTemporalidad;
        }

        public List<EvaluacionUIModel> ObtenerEvaluaciones(string strDescripcion, int iTipo, int iEvaluacion)
        {
            List<EvaluacionUIModel> lstEvaluaciones = new List<EvaluacionUIModel>();
            try
            {
                using (var logic = new EvaluacionesPeriodoBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerEvaluaciones(strDescripcion, iTipo, iEvaluacion);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstEvaluaciones.Add(new EvaluacionUIModel
                        {
                            EvaluacionId = int.Parse(dt.Rows[i]["EvaluacionId"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                            FechaInicio = Convert.ToDateTime(dt.Rows[i]["FechaInicio"]),
                            FechaFin = Convert.ToDateTime(dt.Rows[i]["FechaFin"].ToString()),
                            FechaAlta = Convert.ToDateTime(dt.Rows[i]["FechaAlta"].ToString()),
                            MinObjetivos = int.Parse(dt.Rows[i]["MinObjetivos"].ToString()),
                            MaxObjetivos = int.Parse(dt.Rows[i]["MaxObjetivos"].ToString()),
                            TipoDesc = dt.Rows[i]["TipoDesc"].ToString(),
                            Tipo =int.Parse(dt.Rows[i]["Tipo"].ToString()),
                            iClavePeriodo = int.Parse(dt.Rows[i]["iClavePeriodo"].ToString()),
                            Temporal = dt.Rows[i]["Temporal"].ToString(),
                            Evaluador1 = dt.Rows[i]["Eval1"].ToString(),
                            Evaluador2 = dt.Rows[i]["Eval2"].ToString(),
                            RecursosHumanos = dt.Rows[i]["RH"].ToString(),
                            Actividades = Convert.ToBoolean(dt.Rows[i]["Actividades"].ToString()),
                            IdTipo = int.Parse(dt.Rows[i]["IdTipoRevision"].ToString())
                        }
                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return lstEvaluaciones;
        }

        public string EvaluacionesCRUD(int Action,int EvaluacionId, string Descripcion, DateTime FechaInicio , DateTime FechaFin ,string UsuarioId, int MinObjetivos, int MaxObjetivos, int Tipo,
            int ClavePeriodo, int Eval1, int Eval2, int RH, int Actividades, int IdTipoRev)
        {
            using (var logic = new EvaluacionesPeriodoBL(cadenaConexion))
            {
                 return logic.EvaluacionesCRUD(Action, EvaluacionId, Descripcion, FechaInicio, FechaFin, UsuarioId, MinObjetivos, MaxObjetivos, Tipo, ClavePeriodo, Eval1, Eval2, RH,Actividades,IdTipoRev);
            }

        }

        public List<PeriodoUImodel> ObtienePeriodo()
        {
            List<PeriodoUImodel> lstPeriodo = new List<PeriodoUImodel>();
            try
            {
                using (var logic = new EvaluacionesPeriodoBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();

                    dt = logic.ObtenerPeriodo();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstPeriodo.Add(new PeriodoUImodel
                        {
                            idPeriodo = int.Parse(dt.Rows[i]["idPeriodo"].ToString()),
                            Descripcion = dt.Rows[i]["vDescripcion"].ToString()
                        });
                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstPeriodo;
        }
    }
}