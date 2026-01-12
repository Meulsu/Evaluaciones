using GrupoFormula.Evaluaciones.Areas.Evaluaciones.Models;
using GrupoFormula.Polanco.Configuracion.BusinessLogic.Objetivos;
using GrupoFormula.Polanco.Configuracion.DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using SystemWebHttpContext = System.Web.HttpContext;

namespace GrupoFormula.Evaluaciones.Services
{

    public class UIObjetivos
    {

        string cadenaConexion = SystemWebHttpContext.Current.Session["ConexioEval"].ToString();

        public List<EvaluacionUIModel> ObtenerEvaluacion(int NumeroEmpleado, int Tipo)
        {
            List<EvaluacionUIModel> lstEvaluacion = new List<EvaluacionUIModel>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerEvaluacion(NumeroEmpleado, Tipo);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstEvaluacion.Add(new EvaluacionUIModel

                        {
                            EvaluacionId = int.Parse(dt.Rows[i]["EvaluacionId"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                            FechaInicio = DateTime.Parse(dt.Rows[i]["FechaInicio"].ToString()),
                            FechaFin = DateTime.Parse(dt.Rows[i]["FechaFin"].ToString()),
                            MinObjetivos = int.Parse(dt.Rows[i]["MinObjetivos"].ToString()),
                            MaxObjetivos = int.Parse(dt.Rows[i]["MaxObjetivos"].ToString()),
                            iClavePeriodo = int.Parse(dt.Rows[i]["iClavePeriodo"].ToString()),
                            iEval1 = int.Parse(dt.Rows[i]["Eval1"].ToString()),
                            iEval2 = int.Parse(dt.Rows[i]["Eval2"].ToString()),
                            iRH = int.Parse(dt.Rows[i]["RH"].ToString()),
                            NombreTipoEval1 = dt.Rows[i]["NombreTipoEval1"].ToString(),
                            Evaluador1 = dt.Rows[i]["Evaluador1"].ToString(),
                            NombreTipoEval2 = dt.Rows[i]["NombreTipoEval2"].ToString(),
                            Evaluador2 = dt.Rows[i]["Evaluador2"].ToString(),
                            RecursosHumanos = dt.Rows[i]["RecursosHumanos"].ToString(),
                            NombreRH = dt.Rows[i]["NombreRH"].ToString(),
                            Actividades = bool.Parse(dt.Rows[i]["Actividades"].ToString()),
                            Estatus = int.Parse(dt.Rows[i]["Estatus"].ToString()),


                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstEvaluacion;
        }

        public List<EvaluacionUIModel> ObtenerEvaluacionJefe(int NumeroEmpleado)
        {
            List<EvaluacionUIModel> lstEvaluacion = new List<EvaluacionUIModel>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerEvaluacionJefe(NumeroEmpleado);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstEvaluacion.Add(new EvaluacionUIModel

                        {
                            EvaluacionId = int.Parse(dt.Rows[i]["EvaluacionId"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                            EstatusEval= int.Parse(dt.Rows[i]["EstatusEval"].ToString()),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstEvaluacion;
        }

        public List<ObjetivosUIModel> ObtenerObjetivos(int NumeroEmpleado, int EvaluacionId, Nullable<int> IdPeriodo, int Bandera)
        {
            List<ObjetivosUIModel> lstObjetivos = new List<ObjetivosUIModel>();
            List<SubActividadesUIModel> lstActv_cont = new List<SubActividadesUIModel>();
            List<ActividadesUIModel> lstActividadesCont = new List<ActividadesUIModel>();

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerObjetivo(NumeroEmpleado, EvaluacionId, IdPeriodo, Bandera);

                    for (int i = 0;  i < dt.Rows.Count; i++)
                     {
                        lstObjetivos.Add(new ObjetivosUIModel

                        {
                            ObjetivoId = int.Parse(dt.Rows[i]["ObjetivoId"].ToString()),
                            EvaluacionId = int.Parse(dt.Rows[i]["EvaluacionId"].ToString()),
                            Area = dt.Rows[i]["Area"].ToString(),
                            Departamento = dt.Rows[i]["Departamento"].ToString(),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                            Estatus = dt.Rows[i]["Estatus"].ToString(),
                            Como = dt.Rows[i]["Como"].ToString(),
                            Medicion = dt.Rows[i]["Medicion"].ToString(),
                            Peso = int.Parse(dt.Rows[i]["Peso"].ToString()),
                            CalificacionPropia = int.Parse(dt.Rows[i]["Calificacion"].ToString()),
                            CalificacionJefe = dt.Rows[i]["Calificacion_Jefe"].ToString() == "0" ? "" : dt.Rows[i]["Calificacion_Jefe"].ToString(),
                            FechaCalificacion = DateTime.Parse(dt.Rows[i]["FechaCalificacion"].ToString()),
                            NumeroEmpleado = int.Parse(dt.Rows[i]["NumeroEmpleado"].ToString()),
                            NumeroEmpleadoJefe = int.Parse(dt.Rows[i]["NumeroEmpleadoJefe"].ToString()),
                            Comentarios = dt.Rows[i]["Comentarios"].ToString(),
                            ComentariosJefe = dt.Rows[i]["ComentariosJefe"].ToString(),
                            ComentariosGenerales = dt.Rows[i]["ComentariosGenerales"].ToString(),
                            NombreEmpleado = dt.Rows[i]["Nombre"].ToString(),
                            RowNum = int.Parse(dt.Rows[i]["RowNum"].ToString()),
                            NumEvaluador = int.Parse(dt.Rows[i]["NumEvaluador"].ToString()),
                            Tipo = int.Parse(dt.Rows[i]["Tipo"].ToString()),
                            Actividades = int.Parse(dt.Rows[i]["Actividades"].ToString()),
                            EstatusId = int.Parse(dt.Rows[i]["EstatusId"].ToString()),
                            IdPeriodo = int.Parse(dt.Rows[i]["IdPeriodo"].ToString()),
                            TipoCalif = int.Parse(dt.Rows[i]["TipoCalif"].ToString()),
                            Compensacion = decimal.Parse(dt.Rows[i]["Compensacion_Variable"].ToString()),
                            Bono = decimal.Parse(dt.Rows[i]["Bono"].ToString()),
                            IdTipoObjetivo = dt.Rows[i]["IdTipoObjetivo"].ToString(),
                            FechaCumplimiento = DateTime.Parse(dt.Rows[i]["FechaCumplimiento"].ToString()),
                            IdTipoRevision = int.Parse(dt.Rows[i]["IdTipoRevision"].ToString()),
                            iClavePeriodo = int.Parse(dt.Rows[i]["iClavePeriodo"].ToString()),
                            MisJustificaciones = dt.Rows[i]["Justificacion"].ToString(),
                            SubActividadesCont = lstActv_cont,
                            ActividadesCont = lstActividadesCont,
                            NombreJefe = dt.Rows[i]["NombreJefe"].ToString(),
                            NombreCorto = dt.Rows[i]["NombreCorto"].ToString(),
                            EstatusPeriodo = dt.Rows[i]["EstatusPeriodo"].ToString(),
                            PromedioObjetivo = decimal.Parse(dt.Rows[i]["PromObjetivo"].ToString()),
                            PromedioComp = decimal.Parse(dt.Rows[i]["PromedioComp"].ToString()),
                            Rango = dt.Rows[i]["Rango"].ToString(),
                            ComentariosJefeFeed= dt.Rows[i]["ComentariosJefeFeed"].ToString(),


                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstObjetivos;
        }

        public List<EvaluacionDetalleUIModel> ObtenerEmpleado(int NumEmpleado)
         {
            List<EvaluacionDetalleUIModel> lstEmpleado = new List<EvaluacionDetalleUIModel>();

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerEmpleado(NumEmpleado);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstEmpleado.Add(new EvaluacionDetalleUIModel

                        {
                            NumeroEmpleado = dt.Rows[i]["NumEmpleado"].ToString(),
                            NombreEmpleado = dt.Rows[i]["Nombre"].ToString(),
                            Puesto = dt.Rows[i]["puesto"].ToString(),
                            NumeroEmpleadoJefe = dt.Rows[i]["NumEmpleado_Jefe"].ToString(),
                            Area = dt.Rows[i]["Area"].ToString(),
                            Departamento = dt.Rows[i]["Departamento"].ToString(),
                            NombreJefe = dt.Rows[i]["NombreJefe"].ToString(),
                            Compania = dt.Rows[i]["Compania"].ToString(),
                            EvaluacionId = int.Parse(dt.Rows[i]["EvaluacionId"].ToString()),
                            Boton = dt.Rows[i]["Boton"].ToString(),
                            Tipo = int.Parse(dt.Rows[i]["Tipo"].ToString()),
                            Actividades = int.Parse(dt.Rows[i]["Actividades"].ToString()),
                            TipoCalif = int.Parse(dt.Rows[i]["TipoCalif"].ToString()),
                            EstatusEva = int.Parse(dt.Rows[i]["Estatus"].ToString()),
                            IdTipoRevision = int.Parse(dt.Rows[i]["IdTipoRevision"].ToString()),
                            FechaInicio = dt.Rows[i]["FechaInicio"].ToString(),
                            FechaFin = dt.Rows[i]["FechaFin"].ToString(),
                            ComentariosRechazo = dt.Rows[i]["ComentariosRechazo"].ToString(),
                            MinObjetivos = int.Parse(dt.Rows[i]["MinObjetivos"].ToString()),
                            Promedio =decimal.Parse(dt.Rows[i]["Promedio"].ToString()),
                            PromedioComp = decimal.Parse(dt.Rows[i]["PromedioComp"].ToString()),
                            PromedioObj = decimal.Parse(dt.Rows[i]["PromObjetivo"].ToString()),
                            Competencia = dt.Rows[i]["Competencia"].ToString(),
                            Row= int.Parse(dt.Rows[i]["Row"].ToString()),
                            Autorizado = int.Parse(dt.Rows[i]["Autorizado"].ToString()),
                            Autoevaluacion = int.Parse(dt.Rows[i]["Autoevaluacion"].ToString()),
                            TipoDNC = int.Parse(dt.Rows[i]["TipoDNC"].ToString()),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return lstEmpleado;
        }

        public List<EvaluacionDetalleUIModel> ObtenerListaColaboradores(int NumEmpleado, int EvaluacionId)
        {
            List<EvaluacionDetalleUIModel> lstEmpleado = new List<EvaluacionDetalleUIModel>();
            List<SubObjetivosPeriodoUIModel> lstObjetivosPeriodoCont = new List<SubObjetivosPeriodoUIModel>();
            List<ObjetivosUIModel> lstObjetivosEvalCont = new List<ObjetivosUIModel>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerListaColaboradores(NumEmpleado, EvaluacionId);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstEmpleado.Add(new EvaluacionDetalleUIModel

                        {
                            NumeroEmpleado = dt.Rows[i]["NumeroEmpleado"].ToString(),
                            NombreEmpleado = dt.Rows[i]["Nombre"].ToString(),
                            EstatusId = int.Parse(dt.Rows[i]["Estatus"].ToString()),
                            Estatus = dt.Rows[i]["Descripcion"].ToString(),
                            EvaluacionId = int.Parse(dt.Rows[i]["EvaluacionId"].ToString()),
                            DescripcionEv = dt.Rows[i]["DescripcionEv"].ToString(),
                            Tipo = int.Parse(dt.Rows[i]["Tipo"].ToString()),
                            SubObjetivoPeriodoCont = lstObjetivosPeriodoCont,
                            SubObjetivoEvaluarCont = lstObjetivosEvalCont,
                            TipoRevision = dt.Rows[i]["TipoRevision"].ToString(),
                            Autorizado = int.Parse(dt.Rows[i]["Autorizado"].ToString()),
                            IdComportamientoEval = int.Parse(dt.Rows[i]["IdComportamientoEval"].ToString()),
                            NombreCorto = dt.Rows[i]["NombreCorto"].ToString(),
                            NombreJefe = dt.Rows[i]["NombreJefe"].ToString(),
                            NumeroEmpleadoJefe = dt.Rows[i]["NumeroEmpleadoJefe"].ToString(),
                            Promedio = decimal.Parse(dt.Rows[i]["Promedio"].ToString()),
                            PromedioComp = decimal.Parse(dt.Rows[i]["PromedioComp"].ToString()),
                            PromedioObj = decimal.Parse(dt.Rows[i]["PromedioObj"].ToString()),
                            Rango = dt.Rows[i]["Rango"].ToString(),
                            BloqueoCalif = int.Parse(logic.ObtenerBloqueoCalob(dt.Rows[i]["NumeroEmpleado"].ToString(), int.Parse(dt.Rows[i]["EvaluacionId"].ToString()))),
                            EstatusPeriodo = int.Parse(dt.Rows[i]["EstatusPeriodo"].ToString()),
                            Autoevaluacion = int.Parse(dt.Rows[i]["Autoevaluacion"].ToString()),
                           
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return lstEmpleado;
        }


        public string ObjetivosCRUD(int Action, int ObjetoId, int EvalucionId, string Descripcion, string Como, string Medicion, int Peso, int Calificacion, int CalificacionJefe, string Comentarios, int NumEmpleado, string Comentarios_Jefe, int Bandera, int EstatusMed, int NumEvaluador, int ValBandera, int IdPeriodo, string TipoObj, string FechaCumpl, int TipoCal, int ActualizadoPor, string MiJusti)
        {
            string Resultado = string.Empty;
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.ObjetivosCRUD(Action, ObjetoId, EvalucionId, Descripcion, Como, Medicion, Peso, Calificacion, CalificacionJefe, Comentarios, NumEmpleado, Comentarios_Jefe, Bandera, EstatusMed, NumEvaluador, ValBandera, IdPeriodo, TipoObj, FechaCumpl, TipoCal, ActualizadoPor, MiJusti);
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return Resultado;
        }

        public string UpdateListadoColb(int Action, int NumEmpleado, int EvaluacionId, string Comentarios_Jefe, Nullable<decimal> CalJefe, Nullable<int> idPeriodo, Nullable<decimal> Bono)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.UpdateListadoColb(Action, NumEmpleado, EvaluacionId, Comentarios_Jefe, CalJefe, idPeriodo, Bono);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;
        }

        public string ObtenerBloqueoCalob(string NumEmpleado, int EvaluacionId)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.ObtenerBloqueoCalob(NumEmpleado, EvaluacionId);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }


        public List<EvaluadoresUImodel> ObtenerEvaluadores_Jefes(int NumEmpleado)
        {
            List<EvaluadoresUImodel> lstEvaluadores = new List<EvaluadoresUImodel>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();

                    dt = logic.ObtenerEvaluadores_Jefes(NumEmpleado);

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


        public List<SubObjetivosPeriodoUIModel> ObtieneSubObjetivosPeriodo(int NumEmpleado, int EvaluacionId)
        {
            List<SubObjetivosPeriodoUIModel> lstObjetivosPeriodo = new List<SubObjetivosPeriodoUIModel>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();

                    dt = logic.ObtieneSubObjetivosPeriodo(NumEmpleado, EvaluacionId);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstObjetivosPeriodo.Add(new SubObjetivosPeriodoUIModel
                        {
                            IdEvalPeriodo = int.Parse(dt.Rows[i]["IdEvalPeriodo"].ToString()),
                            RowNum = int.Parse(dt.Rows[i]["RowNum"].ToString()),
                            IdEvaluacion = int.Parse(dt.Rows[i]["IdEvaluacion"].ToString()),
                            NumEmpleado = int.Parse(dt.Rows[i]["NumEmpleado"].ToString()),
                            idperiodo = int.Parse(dt.Rows[i]["idperiodo"].ToString()),
                            vDescripcion = dt.Rows[i]["vDescripcion"].ToString(),
                            CalfPeriodo = decimal.Parse(dt.Rows[i]["CalfPeriodo"].ToString()),
                            ComentPeriodo = dt.Rows[i]["ComentPeriodo"].ToString(),
                            Compensacion = decimal.Parse(dt.Rows[i]["Compensacion"].ToString()),
                            Bono = decimal.Parse(dt.Rows[i]["Bono"].ToString()),
                            Estatus = int.Parse(dt.Rows[i]["Estatus"].ToString()),
                            Tipo = int.Parse(dt.Rows[i]["Tipo"].ToString()),
                            IdTipoRevision = int.Parse(dt.Rows[i]["IdTipoRevision"].ToString()),
                            tipo_evaluacion = dt.Rows[i]["tipo_evaluacion"].ToString(),
                        });

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstObjetivosPeriodo;
        }

        public List<AyudaToltip> ObtenerTooltip()
        {
            List<AyudaToltip> lstAyuda = new List<AyudaToltip>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerTooltip();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstAyuda.Add(new AyudaToltip

                        {
                            IdToltip = int.Parse(dt.Rows[i]["IdToltip"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                        }

                       );

                    }
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return lstAyuda;
        }


        public List<TipoRevision> ObtenerTipoRevision()
        {
            List<TipoRevision> lstRevision = new List<TipoRevision>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerTipoRevision();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstRevision.Add(new TipoRevision

                        {
                            IdTipo = int.Parse(dt.Rows[i]["IdTipo"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                        }

                       );

                    }
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return lstRevision;
        }


        public string MandarMensajeCancel(int NumEmpleado, int EvaluacionId, string Observaciones)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.MandarMensajeCancel(NumEmpleado, EvaluacionId, Observaciones);
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;
        }

        public string ObtenerNombre(int NumEmpleado, int Año)
        {
            using (var logic = new ObjetivosBL(cadenaConexion))
            {
                return logic.ObtenerNombre(NumEmpleado, Año);
            }


        }

        public string MandarMensaAutoEval(int NumEmpleado,int EvaluacionId)
        {
            string Resultado = string.Empty;
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.MandarMensaAutoEval(NumEmpleado, EvaluacionId);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }

        public string AutorizadoEmpleados(int EvaluacionId, string Id_Empleados)
        {
            string Resultado = string.Empty;
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    Resultado = logic.AutorizadoEmpleados(EvaluacionId, Id_Empleados);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }

        public List<Reporte> ObtenerReporte(int EvaluacionId, int Tipo, int PeriodoId)
        {
            List<Reporte> lstReporte = new List<Reporte>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerReporte(EvaluacionId, Tipo, PeriodoId);


                    if (Tipo == 1)
                    {

                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            lstReporte.Add(new Reporte

                            {
                                NumEmpleado = int.Parse(dt.Rows[i]["NumEmpleado"].ToString()),
                                Nombre = dt.Rows[i]["Nombre"].ToString(),
                                Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                                Como = dt.Rows[i]["Como"].ToString(),
                                Medicion = dt.Rows[i]["Medicion"].ToString(),
                                Peso = int.Parse(dt.Rows[i]["Peso"].ToString()),
                                FechaCumplimiento = DateTime.Parse(dt.Rows[i]["FechaCumplimiento"].ToString()),
                                Autorizado = dt.Rows[i]["Autorizado"].ToString(),
                                AutoEvaluacion = int.Parse(dt.Rows[i]["AutoEvaluacion"].ToString()),
                                JustificacionEmpleado = dt.Rows[i]["JustificacionEmpleado"].ToString(),
                                Calificacion_Jefe = int.Parse(dt.Rows[i]["CalificacionJefe"].ToString()),
                                Comentarios_Jefe = dt.Rows[i]["ComentariosJefes"].ToString(),
                            }

                           );

                        }

                    }

                    if (Tipo == 2)
                    {

                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            lstReporte.Add(new Reporte

                            {
                                NumEmpleado = int.Parse(dt.Rows[i]["NumEmpleado"].ToString()),
                                Nombre = dt.Rows[i]["Nombre"].ToString(),
                                FechaAlta = DateTime.Parse(dt.Rows[i]["FechaAlta"].ToString()),
                                Justificacion = dt.Rows[i]["Justificacion"].ToString(),
                                Feedback = dt.Rows[i]["Comentario_Jefe"].ToString(),

                            }

                           );

                        }
                    }
                    if (Tipo == 3)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            lstReporte.Add(new Reporte

                            {
                                NumEmpleado = int.Parse(dt.Rows[i]["NumEmpleado"].ToString()),
                                Nombre = dt.Rows[i]["Nombre"].ToString(),
                                Promedio = decimal.Parse(dt.Rows[i]["Promedio"].ToString()),
                                Promedio_jefe = decimal.Parse(dt.Rows[i]["Promedio_Jefe"].ToString()),
                                Promedio_objetivo = decimal.Parse(dt.Rows[i]["PromObjetivo"].ToString()),
                                Promedio_competencia = decimal.Parse(dt.Rows[i]["PromComp"].ToString()),
                                Rango = dt.Rows[i]["Rango"].ToString(),
                            }

                           );

                        }
                    }

                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return lstReporte;
        }

        public string AddUpdCalificacionRango(int EvaluacionId, int NumJefe, int Numempleado, decimal Promedio, decimal PromedioComp, string Rango, decimal PromedioObj, int Idcomportamiento, List<ComportamientoResEval> lstresp, List<ObjetivosResEval> lstrespObj)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.AddUpdCalificacionRango(EvaluacionId, NumJefe, Numempleado, Promedio, PromedioComp,Rango,PromedioObj, Idcomportamiento, lstresp, lstrespObj);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;
        }

        public List<RangoCalif> ObtenerColabRango(string Rango, int EvaluacionId, int NumJefe)
        {
            List<RangoCalif> lstRangoCalif = new List<RangoCalif>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerColabRango(Rango, EvaluacionId, NumJefe);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstRangoCalif.Add(new RangoCalif

                        {
                            Promedio = decimal.Parse(dt.Rows[i]["Promedio"].ToString()),
                            Rango = dt.Rows[i]["Rango"].ToString()
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstRangoCalif;
        }

        public List<ComportamientoEvaluacion> ObtenerCuestionarioEvalJefe_2(int NumEmpleado, int EvaluacionId)
        {
            List<ComportamientoEvaluacion> lstCuestionario = new List<ComportamientoEvaluacion>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerCuestionarioEvalJefe_2(NumEmpleado,EvaluacionId);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstCuestionario.Add(new ComportamientoEvaluacion

                        {
                            IdComportamiento = int.Parse(dt.Rows[i]["IdComportamiento"].ToString()),
                            DescripcionComportamiento = dt.Rows[i]["DescripcionComportamiento"].ToString(),
                            Respuesta = int.Parse(dt.Rows[i]["Respuesta"].ToString()),
                        }

                       );

                    }
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return lstCuestionario;
        }

        public List<ComportamientoResEval> ObtenerRespuestaComportamiento(int NumEmpleado, int IdEval, int IdComportamiento)
        {
            List<ComportamientoResEval> lstRespuestaCompor = new List<ComportamientoResEval>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerRespuestaComportamiento(NumEmpleado, IdEval, IdComportamiento);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstRespuestaCompor.Add(new ComportamientoResEval

                        {
                            Respuesta = int.Parse(dt.Rows[i]["Respuesta"].ToString()),
                        }

                       );

                    }
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return lstRespuestaCompor;
        }

        


        #region MedicionSupervisor

        public List<ObjetivosMedicionUIModel> ObtenerObjetivoMedicion(int EvaluacionId)
        {
            List<ObjetivosMedicionUIModel> lstObjetivosMedicion = new List<ObjetivosMedicionUIModel>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerObjetivoMedicion(EvaluacionId);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstObjetivosMedicion.Add(new ObjetivosMedicionUIModel

                        {
                            ObjetivoMedId = int.Parse(dt.Rows[i]["ObjetivoMedId"].ToString()),
                            EvaluacionId = int.Parse(dt.Rows[i]["EvaluacionId"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                            Como = dt.Rows[i]["Como"].ToString(),
                            Medicion = dt.Rows[i]["Medicion"].ToString(),
                            Peso = int.Parse(dt.Rows[i]["Peso"].ToString()),
                            TipoEvaluador = dt.Rows[i]["TipoEvaluador"].ToString(),
                            NumeroSupervisor = int.Parse(dt.Rows[i]["NumSupervisor"].ToString()),
                            Eval = int.Parse(dt.Rows[i]["NumSupervisor"].ToString()),
                            RowNum = int.Parse(dt.Rows[i]["RowNum"].ToString()),
                            IdTipoObjetivo = dt.Rows[i]["IdTipoObjetivo"].ToString(),
                            FechaCumplimiento = DateTime.Parse(dt.Rows[i]["FechaCumplimiento"].ToString()),

                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstObjetivosMedicion;
        }

        public List<MedicionEmpleadosUIModel> ObtenerMedicionEmpleados(int EvaluacionId, string Id_Area, string Id_Depto)
        {
            List<MedicionEmpleadosUIModel> lstMedicionEmpl = new List<MedicionEmpleadosUIModel>();

            List<SubObjetivosPeriodoUIModel> lstObjetivosPeriodoCont = new List<SubObjetivosPeriodoUIModel>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerMedicionEmpleados(EvaluacionId, Id_Area, Id_Depto);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstMedicionEmpl.Add(new MedicionEmpleadosUIModel

                        {
                            MedEmpid = int.Parse(dt.Rows[i]["MedEmpid"].ToString()),
                            EvaluacionId = int.Parse(dt.Rows[i]["EvaluacionId"].ToString()),
                            NumEmpleado = int.Parse(dt.Rows[i]["NumeroEmpleado"].ToString()),
                            NombreEmpleado = dt.Rows[i]["Nombre"].ToString(),
                            IdPeriodo = int.Parse(dt.Rows[i]["IdPeriodo"].ToString()),
                            EstatusFinal = int.Parse(dt.Rows[i]["EstatusFinal"].ToString()),
                            SubObjetivoPeriodoCont = lstObjetivosPeriodoCont,
                            BloqueoCalif = int.Parse(logic.ObtenerBloqueoCalob(dt.Rows[i]["NumeroEmpleado"].ToString(), int.Parse(dt.Rows[i]["EvaluacionId"].ToString()))),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstMedicionEmpl;
        }

        public string ObjetivosMedicionCRUD(int Action, int ObjetivoMedId, int EvaluacionId, string Descripcion, string Como, string Medicion, int Peso, int NumSupervisor, string TipoEval, int TipoCal, string TipoObj, string FechaCumpl)
        {
            string Resultado = string.Empty;
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    Resultado = logic.ObjetivosMedicionCRUD(Action, ObjetivoMedId, EvaluacionId, Descripcion, Como, Medicion, Peso, NumSupervisor, TipoEval, TipoCal, TipoObj, FechaCumpl);
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }


        public List<SupervisorUImodel> ObtenerEvaluadorCalificar()
        {
            List<SupervisorUImodel> lstSupervisor = new List<SupervisorUImodel>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerEvaluadorCalificar();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstSupervisor.Add(new SupervisorUImodel

                        {
                            NumEmpleado = int.Parse(dt.Rows[i]["NumeroEmpleado"].ToString()),
                            NombreEmpleado = dt.Rows[i]["Nombre"].ToString(),

                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstSupervisor;
        }


        public List<EvaluacionDetalleUIModel> ObtenerTodosColaboradores(string idArea, string idDepto, int EvaluacionId)
        {
            List<EvaluacionDetalleUIModel> lstEmpleado = new List<EvaluacionDetalleUIModel>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerTodosColaboradores(idArea, idDepto, EvaluacionId);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstEmpleado.Add(new EvaluacionDetalleUIModel

                        {
                            NumeroEmpleado = dt.Rows[i]["NumeroEmpleado"].ToString(),
                            NombreEmpleado = dt.Rows[i]["Nombre"].ToString(),
                            Area = dt.Rows[i]["Area"].ToString(),
                            Departamento = dt.Rows[i]["Departamento"].ToString(),
                            EstatusId = int.Parse(dt.Rows[i]["Estatus"].ToString()),
                            Bloqueo = dt.Rows[i]["Bloqueado"].ToString()
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return lstEmpleado;
        }


        public List<EvaluacionDetalleUIModel> ObtenerTodosColaboradoresEval(int EvaluacionId, string NumEmpleado)
        {
            List<EvaluacionDetalleUIModel> lstEmpleado = new List<EvaluacionDetalleUIModel>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerTodosColaboradoresEval(EvaluacionId, NumEmpleado);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstEmpleado.Add(new EvaluacionDetalleUIModel

                        {
                            NumeroEmpleado = dt.Rows[i]["NumeroEmpleado"].ToString(),
                            NombreEmpleado = dt.Rows[i]["Nombre"].ToString(),
                            compania = int.Parse(dt.Rows[i]["compania"].ToString()),
                            Area = dt.Rows[i]["Area"].ToString(),
                            Departamento = dt.Rows[i]["Departamento"].ToString(),
                            EstatusId = int.Parse(dt.Rows[i]["Estatus"].ToString()),
                            Bloqueo = dt.Rows[i]["Bloqueado"].ToString(),
                            Agregado = dt.Rows[i]["Agregado"].ToString()
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return lstEmpleado;
        }

        public List<AreaUImodel> ObtenerArea(int Tipo)
        {
            List<AreaUImodel> lstArea = new List<AreaUImodel>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerArea(Tipo);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstArea.Add(new AreaUImodel

                        {
                            Id_Area = dt.Rows[i]["Id_Area"].ToString(),
                            Area = dt.Rows[i]["Area"].ToString(),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return lstArea;
        }
        public List<ListaNoDeseada> ObtenerListaNoDeseada()
        {
            List<ListaNoDeseada> lstArea = new List<ListaNoDeseada>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerListaNoDeseada();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstArea.Add(new ListaNoDeseada

                        {
                            NumeroEmpleado = int.Parse(dt.Rows[i]["NumeroEmpleado"].ToString()),
                            Nombre = dt.Rows[i]["Nombre"].ToString(),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return lstArea;
        }
        public List<DeptoUImodel> ObtenerDepto()
        {
            List<DeptoUImodel> lstDepto = new List<DeptoUImodel>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerDepto();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstDepto.Add(new DeptoUImodel

                        {
                            Id_Depto = dt.Rows[i]["Id_Depto"].ToString(),
                            Departamento = dt.Rows[i]["Departamento"].ToString(),
                            Id_Area = dt.Rows[i]["Id_Area"].ToString()
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return lstDepto;
        }

        public List<PeriodoUImodel> ObtenerPeriodo(int EvaluacionId, int Estatus, int NumEmpleado)
        {
            List<PeriodoUImodel> lstPeriodo = new List<PeriodoUImodel>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerPeriodo(EvaluacionId, Estatus, NumEmpleado);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstPeriodo.Add(new PeriodoUImodel

                        {
                            idPeriodo = int.Parse(dt.Rows[i]["idPeriodo"].ToString()),
                            Descripcion = dt.Rows[i]["vDescripcion"].ToString(),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return lstPeriodo;
        }


        public List<PeriodoUImodel> ObtenerPeriodoTotal(int EvaluacionId)
        {
            List<PeriodoUImodel> lstPeriodo = new List<PeriodoUImodel>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerPeriodoTotal(EvaluacionId);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstPeriodo.Add(new PeriodoUImodel

                        {
                            idPeriodo = int.Parse(dt.Rows[i]["idPeriodo"].ToString()),
                            Descripcion = dt.Rows[i]["vDescripcion"].ToString(),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return lstPeriodo;
        }


        public List<EstatusObjetivos> ObtenerEstatusObjetivos(int Opcion)
        {
            List<EstatusObjetivos> lstEstatus = new List<EstatusObjetivos>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerEstatusObjetivos(Opcion);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstEstatus.Add(new EstatusObjetivos

                        {
                            EstatusId = int.Parse(dt.Rows[i]["EstatusId"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return lstEstatus;
        }

        public List<ColaboradoresEva> ObtenerColaboradorEva()
        {
            List<ColaboradoresEva> lstColab = new List<ColaboradoresEva>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerColaboradorEva();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstColab.Add(new ColaboradoresEva

                        {
                            NumeroEmpleado = int.Parse(dt.Rows[i]["NumeroEmpleado"].ToString()),
                            Nombre = dt.Rows[i]["Nombre"].ToString(),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return lstColab;
        }





        public List<PeriodoUImodel> ObtenerPeriodoSubActividades(int EvaluacionId, int ObjetivoId)
        {
            List<PeriodoUImodel> lstPeriodo = new List<PeriodoUImodel>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerPeriodoSubActividades(EvaluacionId, ObjetivoId);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstPeriodo.Add(new PeriodoUImodel

                        {
                            idPeriodo = int.Parse(dt.Rows[i]["idPeriodo"].ToString()),
                            Descripcion = dt.Rows[i]["vDescripcion"].ToString(),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return lstPeriodo;
        }


        public string InsertEmpledosMed(int EvaluacionId, string Id_Empleados)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    Resultado = logic.InsertEmpledosMed(EvaluacionId, Id_Empleados);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }
        public string InsertEmpledosEv(int EvaluacionId, string Id_Empleados)
        {
            string Resultado = string.Empty;

            try
            {

                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    Resultado = logic.InsertEmpledosEv(EvaluacionId, Id_Empleados);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }

        public string InsertObjetivosMed(int EvaluacionId)
        {
            string Resultado = string.Empty;

            try
            {

                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    Resultado = logic.InsertObjetivosMed(EvaluacionId);
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }

        public string ActualizarEstatus(int Tipo, int NumEmpleado, int EstatusId, int EvaluacionId, int PeriodoId, int NumeroEmpleadoAct)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    Resultado = logic.ActualizarEstatus(Tipo, NumEmpleado, EstatusId, EvaluacionId, PeriodoId, NumeroEmpleadoAct);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }



        public List<TipoObjetivoUImodel> ObtenerTipoObjetivo()
        {
            List<TipoObjetivoUImodel> lstTipoObjetivo = new List<TipoObjetivoUImodel>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerTipoObjetivo();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstTipoObjetivo.Add(new TipoObjetivoUImodel

                        {
                            IdTipoObjetivo = int.Parse(dt.Rows[i]["IdTipoObjetivo"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                            MaxObjetivos = int.Parse(dt.Rows[i]["MaxObjetivos"].ToString())
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return lstTipoObjetivo;
        }

        public string GuardarEvalNuevo(int NumEmpleado, int ObjetivoId, int Calif, string Comentarios)
        {
            string Resultado = string.Empty;
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.GuardarEvalNuevo(NumEmpleado, ObjetivoId, Calif, Comentarios);
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return Resultado;
        }

        public List<InfoTrimestralComp> ObtenerInfoTrimestralCompetencia(int NumeroEmpleado, int EvaluacionId, Nullable<int> IdPeriodo)
        {
            List<InfoTrimestralComp> lstObjetivosTrim = new List<InfoTrimestralComp>();

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerInfoTrimestralCompetencia(NumeroEmpleado, EvaluacionId, IdPeriodo);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstObjetivosTrim.Add(new InfoTrimestralComp
                        {

                            Nombre = dt.Rows[i]["Nombre"].ToString(),
                            EvaluacionId = int.Parse(dt.Rows[i]["EvaluacionId"].ToString()),
                            NumeroEmpleadoJefe = int.Parse(dt.Rows[i]["NumeroEmpleadoJefe"].ToString()),
                            Evaluacion = dt.Rows[i]["Evaluacion"].ToString(),
                            Bono = int.Parse(dt.Rows[i]["Bono"].ToString()),
                            Compensacion = decimal.Parse(dt.Rows[i]["Compensacion_Variable"].ToString()),
                            Puntualidad = int.Parse(dt.Rows[i]["Puntualidad"].ToString()),
                            Asistencia = int.Parse(dt.Rows[i]["Asistencia"].ToString()),
                            Desempeño = int.Parse(dt.Rows[i]["Desempeño"].ToString()),
                            Herramientas = int.Parse(dt.Rows[i]["Herramientas"].ToString()),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstObjetivosTrim;
        }

        public string UpdateListadoColbTrimestralPm(int NumEmpleado, int EvaluacionId,Nullable<decimal> CalJefe, Nullable<int> idPeriodo, Nullable<decimal> Bono, int Puntualidad, int Asistencia, int Desempeño, int Herramientas)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.UpdateListadoColbTrimestralPm( NumEmpleado, EvaluacionId, CalJefe, idPeriodo, Bono,Puntualidad,Asistencia,Desempeño,Herramientas);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;
        }

        public List<InfoMensualPresupuesto> ObtenerMensualPresupuesto(int NumeroEmpleado, int EvaluacionId, Nullable<int> IdPeriodo)
        {
            List<InfoMensualPresupuesto> lstPresmensual = new List<InfoMensualPresupuesto>();

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerMensualPresupuesto(NumeroEmpleado, EvaluacionId, IdPeriodo);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstPresmensual.Add(new InfoMensualPresupuesto
                        {

                            NumEmpleado = int.Parse(dt.Rows[i]["NumEmpleado"].ToString()),
                            NumeroEmpleadoJefe = int.Parse(dt.Rows[i]["NumEmpleadoJefe"].ToString()),
                            Presupuesto = decimal.Parse(dt.Rows[i]["Presupuesto"].ToString()),
                            PresupuestoCapital = decimal.Parse(dt.Rows[i]["PresupuestoCapital"].ToString()),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstPresmensual;
        }
        #endregion

        #region DNC

        public List<PuestosJefe> ObtenerPuestosJefe(int NumeroEmpleadoAlta,int EstatusDNC)
        {
            List<PuestosJefe> lstPuesto = new List<PuestosJefe>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerPuestosJefe(NumeroEmpleadoAlta,EstatusDNC);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstPuesto.Add(new PuestosJefe
                        {
                            clave_puesto = dt.Rows[i]["clave_puesto"].ToString(),
                            puesto = dt.Rows[i]["puesto"].ToString(),
                            Conteo = int.Parse(dt.Rows[i]["Conteo"].ToString()),
                            Revision = int.Parse(dt.Rows[i]["Revision"].ToString()),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstPuesto;
        }
        public List<CompetenciaTecnica_DNC> ObtenerCompetenciaTenica_DNC()
        {
            List<CompetenciaTecnica_DNC> lstCompetenciaBlanda = new List<CompetenciaTecnica_DNC>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerCompetenciaTenica_DNC();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstCompetenciaBlanda.Add(new CompetenciaTecnica_DNC
                        {
                            IdCompetenciaTecnica =int.Parse(dt.Rows[i]["IdCompetencia"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstCompetenciaBlanda;
        }
        public List<HabilidadTecnica_DNC> ObtenerHabilidadTecnica_DNC()
        {
            List<HabilidadTecnica_DNC> lstHabilidadTenica = new List<HabilidadTecnica_DNC>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerHabilidadTecnica_DNC();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstHabilidadTenica.Add(new HabilidadTecnica_DNC
                        {
                            IdHabildiad = int.Parse(dt.Rows[i]["IdHabildiad"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                            IdCompetenciaTecnica =int.Parse(dt.Rows[i]["IdCompetencia"].ToString()),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstHabilidadTenica;
        }
        public List<DesarrollosInternos_DNC> ObtenerDesarrollosInternos_DNC()
        {
            List<DesarrollosInternos_DNC> lstDesarrollosInternos = new List<DesarrollosInternos_DNC>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerDesarrollosInternos_DNC();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstDesarrollosInternos.Add(new DesarrollosInternos_DNC
                        {
                            IdDesarrollo = int.Parse(dt.Rows[i]["IdDesarrollo"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstDesarrollosInternos;
        }
        public List<AreaConocimiento_DNC> ObtenerAreaConocimiento_DNC()
        {
            List<AreaConocimiento_DNC> lstAreaConoc = new List<AreaConocimiento_DNC>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerAreaConocimiento_DNC();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstAreaConoc.Add(new AreaConocimiento_DNC
                        {
                            IdAreaConoc = int.Parse(dt.Rows[i]["IdAreaConoc"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstAreaConoc;
        }
        public List<HabilidadConocimiento_DNC> ObtenerHabilidadConocimiento_DNC()
        {
            List<HabilidadConocimiento_DNC> lstHabilidadConoc = new List<HabilidadConocimiento_DNC>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerHabilidadConocimiento_DNC();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstHabilidadConoc.Add(new HabilidadConocimiento_DNC
                        {
                            IdHabilidad = int.Parse(dt.Rows[i]["IdHabilidad"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                            IdAreaConoc = int.Parse(dt.Rows[i]["IdAreaConoc"].ToString()),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstHabilidadConoc;
        }
        public List<CompetenciaBlanda_DNC> ObtenerCompetenciaBlanda_DNC()
        {
            List<CompetenciaBlanda_DNC> lstCompetenciaBlanda = new List<CompetenciaBlanda_DNC>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerCompetenciaBlanda_DNC();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstCompetenciaBlanda.Add(new CompetenciaBlanda_DNC
                        {
                            IdCompetenciaBlanda = int.Parse(dt.Rows[i]["IdCompetencia"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstCompetenciaBlanda;
        }
        public List<ComportamientoBlanda_DNC> ObtenerComportamientoBlanda_DNC()
        {
            List<ComportamientoBlanda_DNC> lstComportamientoBlanda = new List<ComportamientoBlanda_DNC>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerComportamientoBlanda_DNC();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstComportamientoBlanda.Add(new ComportamientoBlanda_DNC
                        {
                            IdComportamiento =int.Parse(dt.Rows[i]["IdComportamiento"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                            IdCompetencia = int.Parse(dt.Rows[i]["IdCompetencia"].ToString()),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstComportamientoBlanda;
        }
        public List<ConsecuenciaIdentificada_DNC> ObtenerConsecuenciaIdentificada_DNC()
        {
            List<ConsecuenciaIdentificada_DNC> lstConsecuenciaIdentificada = new List<ConsecuenciaIdentificada_DNC>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerConsecuenciaIdentificada_DNC();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstConsecuenciaIdentificada.Add(new ConsecuenciaIdentificada_DNC
                        {
                            IdConsecuencia = int.Parse(dt.Rows[i]["IdConsecuencia"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                            Tooltip = dt.Rows[i]["Tooltip"].ToString(),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstConsecuenciaIdentificada;
        }
        public List<NivelDominioActual> ObtenerNivelDominioActual()
        {
            List<NivelDominioActual> lstNivelDominioActual = new List<NivelDominioActual>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerNivelDominioActual();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstNivelDominioActual.Add(new NivelDominioActual
                        {
                            IdNivelActual = int.Parse(dt.Rows[i]["IdNivelActual"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstNivelDominioActual;
        }
        public List<NivelDominioEsperado> ObtenerNivelDominioEsperado()
        {
            List<NivelDominioEsperado> lstNivelDominioEsperado = new List<NivelDominioEsperado>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenernNivelDominioEsperado();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstNivelDominioEsperado.Add(new NivelDominioEsperado
                        {
                            IdNivelEsperado = int.Parse(dt.Rows[i]["IdNivelEsperado"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstNivelDominioEsperado;
        }
        public List<NivelImportancia> ObtenerNivelImportancia()
        {
            List<NivelImportancia> lstNivelImportancia = new List<NivelImportancia>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerNivelImportancia();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstNivelImportancia.Add(new NivelImportancia
                        {
                            IdNivelImportancia = int.Parse(dt.Rows[i]["IdNivelImportancia"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstNivelImportancia;
        }
        public List<NivelUrgencia> ObtenerNivelUrgencia()
        {
            List<NivelUrgencia> lstNivelUrgencia = new List<NivelUrgencia>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerNivelUrgencia();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstNivelUrgencia.Add(new NivelUrgencia
                        {
                            IdNivelUrgencia = int.Parse(dt.Rows[i]["IdNivelUrgencia"].ToString()),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstNivelUrgencia;
        }
        public List<ConocimientosTecnicos_DNC> ObtenerConocimientosTecnicos_DNC(string ClavePuesto, int NumEmpleado)
        {
            List<ConocimientosTecnicos_DNC> lstConocimientosTc = new List<ConocimientosTecnicos_DNC>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerConocimientosTecnicos_DNC(ClavePuesto,NumEmpleado);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstConocimientosTc.Add(new ConocimientosTecnicos_DNC
                        {
                            IdConocmientoTecnico = int.Parse(dt.Rows[i]["IdConocmientoTecnico"].ToString()),
                            NumEmpleadoAlta = int.Parse(dt.Rows[i]["NumEmpleadoAlta"].ToString()),
                            NombreResponsable= dt.Rows[i]["NombreResponsable"].ToString(),
                            ClavePuesto = dt.Rows[i]["ClavePuesto"].ToString(),
                            Puesto = dt.Rows[i]["Puesto"].ToString(),
                            TieneConoc = int.Parse(dt.Rows[i]["TieneConoc"].ToString()),
                            IdCompetencia = int.Parse(dt.Rows[i]["IdCompetencia"].ToString()),
                            CompetenciaTecnica = dt.Rows[i]["CompetenciaTecnica"].ToString(),
                            IdHabilidad = int.Parse(dt.Rows[i]["IdHabilidad"].ToString()),
                            HabilidadTecnica = dt.Rows[i]["HabilidadTecnica"].ToString(),
                            OtroHabilidad = dt.Rows[i]["OtroHabilidad"].ToString(),
                            IdNivelDominioActual =  int.Parse(dt.Rows[i]["IdNivelDominioActual"].ToString()),
                            NivelDominioActual = dt.Rows[i]["NivelDominioActual"].ToString(),
                            IdNivelDominioEsperado = int.Parse(dt.Rows[i]["IdNivelDominioEsperado"].ToString()),
                            NivelDominioEsperado = dt.Rows[i]["NivelDominioEsperado"].ToString(),
                            DetallesAdic = dt.Rows[i]["DetallesAdic"].ToString(),
                            IdNivelImportancia = int.Parse(dt.Rows[i]["IdNivelImportancia"].ToString()),
                            NivelImportancia = dt.Rows[i]["NivelImportancia"].ToString(),
                            IdNivelUrgencia = int.Parse(dt.Rows[i]["IdNivelUrgencia"].ToString()),
                            NivelUrgencia = dt.Rows[i]["NivelUrgencia"].ToString(),
                            Autorizado = int.Parse(dt.Rows[i]["Autorizado"].ToString()),
                            Rechazado = int.Parse(dt.Rows[i]["Rechazado"].ToString()),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstConocimientosTc;
        }
        public string AddConocimientoTecnico(int NomEmpleadoAlta, string ClavePuesto, int TieneConoc, List<ConocimientosTecnicos_DNC_Table> lstresp)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.AddConocimientoTecnico(NomEmpleadoAlta,ClavePuesto,TieneConoc,lstresp);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;
        }
        public string CRUDConocimientoTecnico(int Action, int IdConocmientoTecnico, int NomEmpleadoAlta, int NumJefe, string ClavePuesto, int TieneConoc, int IdCompetencia, int IdHabilidad, string OtroHabilidad, int IdNivelDominioActual, int IdNivelDominioEsperado, string DetallesAdic, int IdNivelImportancia, int IdNivelUrgencia,string Puesto,int BanderaDirec)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.CRUDConocimientoTecnico(Action,IdConocmientoTecnico,NomEmpleadoAlta,NumJefe, ClavePuesto, TieneConoc,IdCompetencia,IdHabilidad,OtroHabilidad,IdNivelDominioActual,IdNivelDominioEsperado,DetallesAdic,IdNivelImportancia,IdNivelUrgencia,Puesto,BanderaDirec);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;
        }
        public string CRUDConocimientoEspecializado(int Action, int IdConocmientoEspecializado, int NomEmpleadoAlta, int NumJefe, string ClavePuesto, int TieneConoc, int IdAreaConoc, int IdHabilidad, string OtroHabilidad, int IdNivelDominioActual, int IdNivelDominioEsperado, string DetallesAdic, int IdNivelImportancia, int IdNivelUrgencia,string Puesto,int BanderaDirec)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.CRUDConocimientoEspecializado(Action,IdConocmientoEspecializado,NomEmpleadoAlta, NumJefe,ClavePuesto, TieneConoc, IdAreaConoc,IdHabilidad,OtroHabilidad,IdNivelDominioActual,IdNivelDominioEsperado,DetallesAdic,IdNivelImportancia,IdNivelUrgencia,Puesto,BanderaDirec);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;
        }
        public string CRUDConocimientoBlando(int Action, int IdConocmientoBlandos, int NomEmpleadoAlta, int NumJefe, string ClavePuesto, int TieneConoc, int IdCompetenciaBlanda, int IdComportamientoBlando, string OtroComportamientoBlando, int IdNivelDominioActual, int IdNivelDominioEsperado, string DetallesAdic, int IdNivelImportancia, int IdNivelUrgencia, int IdConsecuencia,string Puesto, int BanderaDirec)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.CRUDConocimientoBlando(Action,IdConocmientoBlandos,NomEmpleadoAlta,NumJefe, ClavePuesto, TieneConoc,IdCompetenciaBlanda,IdComportamientoBlando, OtroComportamientoBlando, IdNivelDominioActual, IdNivelDominioEsperado,DetallesAdic,IdNivelImportancia,IdNivelUrgencia,IdConsecuencia,Puesto,BanderaDirec);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;
        }

        public List<ConocimientosEspecializados_DNC> ObtenerConocimientosEspecializados_DNC(string ClavePuesto, int NumEmpleado)
        {
            List<ConocimientosEspecializados_DNC> lstConocimientosEspecTc = new List<ConocimientosEspecializados_DNC>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerConocimientosEspecializados_DNC(ClavePuesto, NumEmpleado);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstConocimientosEspecTc.Add(new ConocimientosEspecializados_DNC
                        {
                            IdConocmientoEspecializado = int.Parse(dt.Rows[i]["IdConocmientoEspecializado"].ToString()),
                            NumEmpleadoAlta = int.Parse(dt.Rows[i]["NumEmpleadoAlta"].ToString()),
                            ClavePuesto = dt.Rows[i]["ClavePuesto"].ToString(),
                            TieneConoc = int.Parse(dt.Rows[i]["TieneConoc"].ToString()),
                            IdAreaCon = int.Parse(dt.Rows[i]["IdAreaCon"].ToString()),
                            AreaConocimiento = dt.Rows[i]["AreaConocimiento"].ToString(),
                            IdHabilidad = int.Parse(dt.Rows[i]["IdHabilidad"].ToString()),
                            HabilidadTecnica = dt.Rows[i]["HabilidadTecnica"].ToString(),
                            OtroHabilidad = dt.Rows[i]["OtroHabilidad"].ToString(),
                            IdNivelDominioActual = int.Parse(dt.Rows[i]["IdNivelDominioActual"].ToString()),
                            NivelDominioActual = dt.Rows[i]["NivelDominioActual"].ToString(),
                            IdNivelDominioEsperado = int.Parse(dt.Rows[i]["IdNivelDominioEsperado"].ToString()),
                            NivelDominioEsperado = dt.Rows[i]["NivelDominioEsperado"].ToString(),
                            DetallesAdic = dt.Rows[i]["DetallesAdic"].ToString(),
                            IdNivelImportancia = int.Parse(dt.Rows[i]["IdNivelImportancia"].ToString()),
                            NivelImportancia = dt.Rows[i]["NivelImportancia"].ToString(),
                            IdNivelUrgencia = int.Parse(dt.Rows[i]["IdNivelUrgencia"].ToString()),
                            NivelUrgencia = dt.Rows[i]["NivelUrgencia"].ToString(),
                            Autorizado = int.Parse(dt.Rows[i]["Autorizado"].ToString()),
                            Rechazado = int.Parse(dt.Rows[i]["Rechazado"].ToString()),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstConocimientosEspecTc;
        }
        public List<ConocimientosBlandos_DNC> ObtenerConocimientosBlandos_DNC(string ClavePuesto, int NumEmpleado)
        {
            List<ConocimientosBlandos_DNC> lstConociientosBlandos = new List<ConocimientosBlandos_DNC>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerConocimientosBlandos_DNC(ClavePuesto, NumEmpleado);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstConociientosBlandos.Add(new ConocimientosBlandos_DNC
                        {
                            IdConocmientoBlandos = int.Parse(dt.Rows[i]["IdConocmientoBlandos"].ToString()),
                            NumEmpleadoAlta = int.Parse(dt.Rows[i]["NumEmpleadoAlta"].ToString()),
                            ClavePuesto = dt.Rows[i]["ClavePuesto"].ToString(),
                            TieneConoc = int.Parse(dt.Rows[i]["TieneConoc"].ToString()),
                            IdCompetenciaBlanda = int.Parse(dt.Rows[i]["IdCompetenciaBlanda"].ToString()),
                            CompetenciaBlanda = dt.Rows[i]["CompetenciaBlanda"].ToString(),
                            IdComportamientoBlanda = int.Parse(dt.Rows[i]["IdComportamientoBlanda"].ToString()),
                            ComportamientoBlanda = dt.Rows[i]["ComportamientoBlanda"].ToString(),
                            OtroComportamientoBlando = dt.Rows[i]["OtroComportamientoBlando"].ToString(),
                            IdNivelDominioActual = int.Parse(dt.Rows[i]["IdNivelDominioActual"].ToString()),
                            NivelDominioActual = dt.Rows[i]["NivelDominioActual"].ToString(),
                            IdNivelDominioEsperado = int.Parse(dt.Rows[i]["IdNivelDominioEsperado"].ToString()),
                            NivelDominioEsperado = dt.Rows[i]["NivelDominioEsperado"].ToString(),
                            DetallesAdic = dt.Rows[i]["DetallesAdic"].ToString(),
                            IdNivelImportancia = int.Parse(dt.Rows[i]["IdNivelImportancia"].ToString()),
                            NivelImportancia = dt.Rows[i]["NivelImportancia"].ToString(),
                            IdNivelUrgencia = int.Parse(dt.Rows[i]["IdNivelUrgencia"].ToString()),
                            NivelUrgencia = dt.Rows[i]["NivelUrgencia"].ToString(),
                            IdConsecuencia = int.Parse(dt.Rows[i]["IdConsecuencia"].ToString()),
                            Consecuencia = dt.Rows[i]["Consecuencia"].ToString(),
                            Autorizado = int.Parse(dt.Rows[i]["Autorizado"].ToString()),
                            Rechazado = int.Parse(dt.Rows[i]["Rechazado"].ToString()),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstConociientosBlandos;
        }
        public List<ListadoEspeializacion> ObtenerListadoEspecializacion(int NumEmpleado,int EstatusDNC)
        {
            List<ListadoEspeializacion> lstListado = new List<ListadoEspeializacion>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerListadoEspecializacion(NumEmpleado,EstatusDNC);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstListado.Add(new ListadoEspeializacion
                        {
                            clave_puesto = dt.Rows[i]["clave_puesto"].ToString(),
                            Empleado =int.Parse(dt.Rows[i]["Empleado"].ToString()),
                            Nombre = dt.Rows[i]["Nombre"].ToString(),
                            Puesto = dt.Rows[i]["Puesto"].ToString(),
                            Sede = dt.Rows[i]["Sede"].ToString(),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstListado;
        }
        public List<ConteoAvancePuestos> ObtenerConteoAvancePuestos(int tipo, int NumEmpleadoAlta)
        {
            List<ConteoAvancePuestos> lstListado = new List<ConteoAvancePuestos>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerConteoAvancePuestos(tipo,NumEmpleadoAlta);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstListado.Add(new ConteoAvancePuestos
                        {
                            clave_puesto = dt.Rows[i]["ClavePuesto"].ToString(),
                            
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstListado;
        }
        public string TerminarEspecialista(int NumEmpleadoAlta,int TipoDNC)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.TerminarEspecialista(NumEmpleadoAlta,TipoDNC);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;
        }
        public List<SeguimientoEstatus> ObtenerSeguimientoEstatus(int NumEmpleadoAlta)
        {
            List<SeguimientoEstatus> lstNivelUrgencia = new List<SeguimientoEstatus>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerSeguimientoEstatus(NumEmpleadoAlta);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstNivelUrgencia.Add(new SeguimientoEstatus
                        {
                            IdEstatus = int.Parse(dt.Rows[i]["IdEstatus"].ToString()),
                            Estatus = dt.Rows[i]["Estatus"].ToString(),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstNivelUrgencia;
        }

        public string AddUpdateSeguimientoSolDNC(int NumEmpleadoAlta, int IdEstatus)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.AddUpdateSeguimientoSolDNC(NumEmpleadoAlta,IdEstatus);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;
        }

        public List<ProgramacionFormacionDNC> ObtenerProgramacionFormacion(int NumEmpleadoAlta)
        {
            List<ProgramacionFormacionDNC> lstProgramacion = new List<ProgramacionFormacionDNC>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerProgramacionFormacion(NumEmpleadoAlta);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstProgramacion.Add(new ProgramacionFormacionDNC
                        {
                            IdPrograma= int.Parse(dt.Rows[i]["IdPrograma"].ToString()),
                            NumEmpleadoAlta = int.Parse(dt.Rows[i]["NumEmpleadoAlta"].ToString()),
                            Empleado = int.Parse(dt.Rows[i]["NumEmpleado"].ToString()),
                            Clave_puesto= dt.Rows[i]["ClavePuesto"].ToString(),
                            puesto= dt.Rows[i]["puesto"].ToString(),
                            Nombre_Completo = dt.Rows[i]["Nombre_Completo"].ToString(),
                            EspecialistaDetalle = dt.Rows[i]["EspecialistaDetalle"].ToString(),
                            Autorizado = int.Parse(dt.Rows[i]["Autorizar"].ToString()),
                            Rechazado = int.Parse(dt.Rows[i]["Rechazo"].ToString()),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstProgramacion;
        }

        public string AddUpdateProgramaFormacion_DNC(int Action, int IdPrograma,int NuEmpleadoAlta, int idEmpleado, string NombreCompleto, string EspecialistaDetalle)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.AddUpdateProgramaFormacion_DNC(Action, IdPrograma, NuEmpleadoAlta, idEmpleado, NombreCompleto,EspecialistaDetalle);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;
        }

        public List<ListotalEmpleadoConcTecnico> ObtenerListatotalconocTenicos(int Numjefe, string ClavePuesto)
            {
            List<ListotalEmpleadoConcTecnico> lstLista = new List<ListotalEmpleadoConcTecnico>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerListatotalconocTenicos(Numjefe,ClavePuesto);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstLista.Add(new ListotalEmpleadoConcTecnico
                        {
                            IdHabilidad = int.Parse(dt.Rows[i]["IdHabilidad"].ToString()),
                            Habilidad = dt.Rows[i]["Habilidad"].ToString(),
                            IdNivelUrgencia = int.Parse(dt.Rows[i]["IdNivelUrgencia"].ToString()),
                            NivelUrgencia = dt.Rows[i]["NivelUrgencia"].ToString(),
                            IdCompetencia = int.Parse(dt.Rows[i]["IdCompetencia"].ToString()),
                            Competencia = dt.Rows[i]["Competencia"].ToString(),
                            IdNivelDominioActual = int.Parse(dt.Rows[i]["IdNivelDominioActual"].ToString()),
                            IdNivelDominioEsperado = int.Parse(dt.Rows[i]["IdNivelDominioEsperado"].ToString()),
                            ClavePuesto = dt.Rows[i]["ClavePuesto"].ToString(),
                            Puestos = dt.Rows[i]["Puestos"].ToString(),
                            IdConocimientos = dt.Rows[i]["IdConocimientos"].ToString(),
                            Autorizado = int.Parse(dt.Rows[i]["Autorizado"].ToString()),
                            Rechazado = int.Parse(dt.Rows[i]["Rechazado"].ToString()),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstLista;
        }


        public string AutRecConocTecnicos_Direc(int Action, int IdConocmientoTecnico, int IdCompetencia, int IdHabilidad, string OtroHabilidad, int IdNivelDominioActual, int IdNivelDominioEsperado, int IdNivelImportancia, int IdNivelUrgencia,string DetallesAdic)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.AutRecConocTecnicos_Direc(Action, IdConocmientoTecnico, IdCompetencia, IdHabilidad, OtroHabilidad, IdNivelDominioActual, IdNivelDominioEsperado, IdNivelImportancia, IdNivelUrgencia,DetallesAdic);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;
        }

        public string AutRecConocEspecializacion_Direc(int Action, int IdConocmientoEspecializado, int IdAreaConoc, int IdHabilidad, string OtroHabilidad, int IdNivelDominioActual, int IdNivelDominioEsperado, int IdNivelImportancia, int IdNivelUrgencia,string DetallesAdic)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.AutRecConocEspecializacion_Direc(Action, IdConocmientoEspecializado, IdAreaConoc,IdHabilidad,OtroHabilidad,IdNivelDominioActual, IdNivelDominioEsperado, IdNivelImportancia, IdNivelUrgencia, DetallesAdic);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;
        }
        public string AutRecConocBlandos_Direc(int Action, int IdConocmientoBlandos, int IdCompetenciaBlanda, int IdComportamientoBlando, string OtroComportamientoBlando, int IdNivelDominioActual, int IdNivelDominioEsperado, int IdNivelImportancia, int IdNivelUrgencia, int IdConsecuencia,string DetallesAdic)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.AutRecConocBlandos_Direc(Action, IdConocmientoBlandos, IdCompetenciaBlanda,IdComportamientoBlando,OtroComportamientoBlando,IdNivelDominioActual, IdNivelDominioEsperado, IdNivelImportancia, IdNivelUrgencia, IdConsecuencia,DetallesAdic);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;
        }

        public List<ListaPuestosDirector> ObtenerListaPuestosDirector(int NumEmpleadoDir)
        {
            List<ListaPuestosDirector> lstProgramacion = new List<ListaPuestosDirector>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.ObtenerListaPuestosDirector(NumEmpleadoDir);
                    List<PuestosJefe> lstPuestosJefe = new List<PuestosJefe>();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstProgramacion.Add(new ListaPuestosDirector
                        {
              
                            clave_puesto = dt.Rows[i]["clave_puesto"].ToString(),
                            puesto = dt.Rows[i]["puesto"].ToString(),
                            nombre_completo = dt.Rows[i]["nombre_completo"].ToString(),
                            empleado= int.Parse(dt.Rows[i]["empleado"].ToString()),
                            Estatus = int.Parse(dt.Rows[i]["Estatus"].ToString()),
                            Revision = int.Parse(dt.Rows[i]["Revision"].ToString())
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstProgramacion;
        }

        public List<ListaGraficaDirector> InfoGraficaPuestos(int NumEmpleadoDir)
        {
            List<ListaGraficaDirector> lstGrafica = new List<ListaGraficaDirector>();
            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();
                    dt = logic.InfoGraficaPuestos(NumEmpleadoDir);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstGrafica.Add(new ListaGraficaDirector
                        {

                            clave_puesto = dt.Rows[i]["Clave_Puesto"].ToString(),
                            puesto = dt.Rows[i]["Puesto"].ToString(),
                            empleado = int.Parse(dt.Rows[i]["Empleado"].ToString()),
                            TotalPuestos = int.Parse(dt.Rows[i]["TotalPuestos"].ToString()),
                            TotalHechos = int.Parse(dt.Rows[i]["TotalHechos"].ToString()),
                        }

                       );

                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstGrafica;
        }

        public string MandarRecordatorioDNC(int NumEmpleado)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.MandarRecordatorioDNC(NumEmpleado);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;
        }

        public string AprobarTodasNecesidades_Direc(string ClavePuesto)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.AprobarTodasNecesidades_Direc(ClavePuesto);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;
        }

        public string NotificacionLiderDNC(int TipoNecesidad, int NumEmpleadoAlta, int Id, string Comentarios)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosBL(cadenaConexion))
                {
                    return Resultado = logic.NotificacionLiderDNC(TipoNecesidad,NumEmpleadoAlta,Id,Comentarios);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;
        }


        #endregion
    }
}