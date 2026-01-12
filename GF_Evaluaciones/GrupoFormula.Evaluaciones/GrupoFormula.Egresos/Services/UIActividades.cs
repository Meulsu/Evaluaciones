using GrupoFormula.Evaluaciones.Areas.Evaluaciones.Models;
using GrupoFormula.Polanco.Configuracion.BusinessLogic.Actividades;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using SystemWebHttpContext = System.Web.HttpContext;

namespace GrupoFormula.Evaluaciones.Services
{
    public class UIActividades
    {
        string cadenaConexion = SystemWebHttpContext.Current.Session["ConexioEval"].ToString();


        public string ActividadesCRUD(int Action, int ActividadId, int ObjetivoId , int EvaluacionId , string PeriodoId , string Descripcion ,int NumEmpleado, Nullable<int> Calificacion, string Comentarios, string Observaciones, int GrupoId, int AutoEval,int IdTipoRevision)
        {
            using (var logic = new ActividadesBL(cadenaConexion))
            {
                return logic.ActividadesCRUD(Action, ActividadId, ObjetivoId, EvaluacionId, PeriodoId, Descripcion,NumEmpleado, Calificacion, Comentarios, Observaciones, GrupoId, AutoEval,IdTipoRevision);
            }

        }

        public List<ActividadesUIModel> ObtieneActividades(int ActividadId, int ObjetivoId , int PeriodoId, int GrupoId)
        {
            List<ActividadesUIModel> lstActividades = new List<ActividadesUIModel>();
            try
            {
                using (var logic = new ActividadesBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();

                    dt = logic.ObtenerActividades(ActividadId, ObjetivoId, PeriodoId, GrupoId);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstActividades.Add(new ActividadesUIModel
                        {
                            ObjetivoId = int.Parse(dt.Rows[i]["ObjetivoId"].ToString()),
                            ActividadId = int.Parse(dt.Rows[i]["ActividadeId"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                            PeriodoDesc = dt.Rows[i]["PeriodoDesc"].ToString(),
                            Comentarios = dt.Rows[i]["Comentarios"].ToString(),
                            Observaciones = dt.Rows[i]["Observaciones"].ToString(),
                            RowNum = int.Parse(dt.Rows[i]["RowNum"].ToString()),
                            Calificacion= int.Parse(dt.Rows[i]["Calificacion"].ToString()),
                            AutoEval = int.Parse(dt.Rows[i]["AutoEval"].ToString()),
                            idPeriodo = int.Parse(dt.Rows[i]["idPeriodo"].ToString()),
                            EvaluacionId = int.Parse(dt.Rows[i]["EvaluacionId"].ToString()),
                            Estatus = int.Parse(dt.Rows[i]["Estatus"].ToString()),

                        });
                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstActividades;
        }


        public List<SubActividadesUIModel> ObtieneSubActividades(int ActividadId, int ObjetivoId, int PeriodoId, int GrupoId)
        {
            List<SubActividadesUIModel> lstSubActividades = new List<SubActividadesUIModel>(); 
            string strVar = "";
            try
            {
                using (var logic = new ActividadesBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();

                    dt = logic.ObtenerActividades(ActividadId, ObjetivoId, PeriodoId, GrupoId);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstSubActividades.Add(new SubActividadesUIModel
                        {
                            ObjetivoId = int.Parse(dt.Rows[i]["ObjetivoId"].ToString()),
                            RowNum = int.Parse(dt.Rows[i]["RowNum"].ToString()),
                            EvaluacionId = int.Parse(dt.Rows[i]["EvaluacionId"].ToString()),
                            ActividadId = int.Parse(dt.Rows[i]["ActividadeId"].ToString()),
                            NumeroEmpleado = int.Parse(dt.Rows[i]["NumeroEmpleado"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                            PeriodoDesc = dt.Rows[i]["PeriodoDesc"].ToString(),
                            Calificacion = int.Parse(dt.Rows[i]["Calificacion"].ToString()),
                            Comentarios = dt.Rows[i]["Comentarios"].ToString(),
                            Observaciones = dt.Rows[i]["Observaciones"].ToString(),
                            PeriodoId = int.Parse(dt.Rows[i]["idPeriodo"].ToString()),
                            idPeriodo = int.Parse(dt.Rows[i]["idPeriodo"].ToString()),
                            IdGrupo = int.Parse(dt.Rows[i]["IdGrupo"].ToString()),
                            EstatusId = int.Parse(dt.Rows[i]["Estatus"].ToString()),
                            Avance = int.Parse(dt.Rows[i]["Avance"].ToString()),
                            AutoEval = int.Parse(dt.Rows[i]["AutoEval"].ToString()),
                     

                    });
                       
                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
      

            return lstSubActividades;
        }

        public string CalificaActividadesCRUD(int Action, int EvaluacionId, int NumEmpleado)
        {
            using (var logic = new ActividadesBL(cadenaConexion))
            {
                return logic.CalificaActividades(Action, EvaluacionId, NumEmpleado);
            }

        }
    }
}