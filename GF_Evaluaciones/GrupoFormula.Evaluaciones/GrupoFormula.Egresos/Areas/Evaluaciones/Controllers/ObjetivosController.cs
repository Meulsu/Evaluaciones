using GrupoFormula.Evaluaciones.Areas.Evaluaciones.Models;
using GrupoFormula.Evaluaciones.Services;
using GrupoFormula.Polanco.Configuracion.DataAccess;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace GrupoFormula.Evaluaciones.Areas.Evaluaciones.Controllers
{
    public class ObjetivosController : Controller
    {
        public class DeleteFileAttribute : ActionFilterAttribute
        {
            public override void OnResultExecuted(ResultExecutedContext filterContext)
            {
                filterContext.HttpContext.Response.Flush();

                //convert the current filter context to file and get the file path
                //  string filePath = (filterContext.Result as FilePathResult).FileName;

                //delete the file after download
                //  System.IO.File.Delete(filePath);
            }
        }
        public static class RenderHelper
        {
            public static string PartialView(Controller controller, string viewName, object model)
            {
                controller.ViewData.Model = model;

                using (var sw = new StringWriter())
                {
                    ViewEngineResult viewResult = ViewEngines.Engines.FindPartialView(controller.ControllerContext, viewName);
                    ViewContext viewContext = new ViewContext(controller.ControllerContext, viewResult.View, controller.ViewData, controller.TempData, sw);

                    viewResult.View.Render(viewContext, sw);
                    viewResult.ViewEngine.ReleaseView(controller.ControllerContext, viewResult.View);

                    return sw.GetStringBuilder().ToString();
                }
            }
        }


        public ActionResult Index(string Boton)
        {

            try
            {
                //Obtiene los valores del Empleado
                ViewBag.Mostrar = Boton;
                UIObjetivos obj = new UIObjetivos();
                int Tipo = 0;
                if (Session["NoEmp"].ToString() != null)
                {

                    int NumeroEmpleado = int.Parse(Session["NoEmp"].ToString());

                    EvaluacionDetalleUIModel Empleados = new EvaluacionDetalleUIModel();
                    List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
                    lstempleado = obj.ObtenerEmpleado(NumeroEmpleado);
                    foreach (var item in lstempleado)
                    {
                        Session["Boton"] = item.Boton;
                        Tipo = item.Tipo;
                    }

                    LlenaEvaluaciones(NumeroEmpleado, Tipo);

                    if (Boton == "2") //Cuando entra Claudia, Hector , Camila , Guillermo, ilse y dulce (mk) , Young talent,nuevos trimestrales
                    {
                        if (NumeroEmpleado == 1213 || NumeroEmpleado == 1297 || NumeroEmpleado == 1191 || NumeroEmpleado == 490 || NumeroEmpleado == 782 || NumeroEmpleado == 669 || NumeroEmpleado == 287 || NumeroEmpleado == 417 || NumeroEmpleado == 473 || NumeroEmpleado == 2741 || NumeroEmpleado == 2820 || NumeroEmpleado == 2722 || NumeroEmpleado == 2786 || NumeroEmpleado == 2724 || NumeroEmpleado == 3156 || NumeroEmpleado == 1318 || NumeroEmpleado == 829 || NumeroEmpleado == 3318 || NumeroEmpleado == 991 || NumeroEmpleado == 2991 || NumeroEmpleado == 601 || NumeroEmpleado == 1515 || NumeroEmpleado == 2741 || NumeroEmpleado == 884 || NumeroEmpleado == 459 || NumeroEmpleado == 949 || NumeroEmpleado == 1230 || NumeroEmpleado == 1530 || NumeroEmpleado == 171)
                        {
                            LlenaEvaluacionesJefe(NumeroEmpleado);
                        }
                    }

                    Empleados = lstempleado.FirstOrDefault();
                    if (lstempleado.Count > 0)
                    {

                        return View(Empleados);
                    }
                    else
                    {

                        //return RedirectToAction("Index", "Principal", new { Area = "Home" });
                        //return RedirectToAction("Index", "Login", new { Area = "" });
                        TempData["Error"] = "*Aún no ha sido asignado a un proceso de evaluación, favor de contactar a su ejecutivo de Capital Humano";
                        return RedirectToAction("Index", "Home", new { Area = "" });
                    }
                }
                else
                {
                    return RedirectToAction("Index", "Login", new { Area = "" });
                }

            }
            catch (Exception)
            {
                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });

            }

        }

        public PartialViewResult _List(int EvaluacionId, int NumEmpleado, Nullable<int> IdPeriodo)
        {
            ViewBag.NumeroEmpleado = NumEmpleado;
            ViewBag.EvaluacionId = EvaluacionId;
            ViewBag.IdPeriodo = IdPeriodo;
            UIObjetivos obj = new UIObjetivos();
            UIActividades servAct = new UIActividades();
            EvaluacionDetalleUIModel Empleados = new EvaluacionDetalleUIModel();
            List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
            List<SubActividadesUIModel> menu = new List<SubActividadesUIModel>();
            lstempleado = obj.ObtenerEmpleado(NumEmpleado).Where(x => x.EvaluacionId == EvaluacionId).ToList();
            decimal Promedio = 0;
            decimal PromedioComp = 0;
            foreach (var item in lstempleado)

            {
                //Obtengo las Actividades
                ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                ViewBag.EstatusEvaluacion = item.EstatusEva;
                ViewBag.IdTipoRevision = item.IdTipoRevision;
                ViewBag.AutoEva = item.TipoCalif;
                ViewBag.FechaIni = item.FechaInicio;
                ViewBag.FechaFin = item.FechaFin;
                ViewBag.Comentarios = item.ComentariosRechazo;
                ViewBag.Autorizado = item.Autorizado;
                ViewBag.MinObjetivos = item.MinObjetivos;
                Promedio = item.Promedio;
                PromedioComp = item.PromedioComp;
                ViewBag.Row = item.Row;
                ViewBag.Competencia = item.Competencia;
                ViewBag.Autoevaluacion = item.Autoevaluacion;
                ViewBag.PromedioObj = item.PromedioObj;
                ViewBag.PromedioComp = item.PromedioComp;
                ViewBag.TipoDNC = item.TipoDNC;
                ViewBag.IdComportamientoEval = item.IdComportamientoEval;
            }

            UIObjetivos servicio = new UIObjetivos();
            List<ObjetivosUIModel> lstObjetivos = new List<ObjetivosUIModel>();
            lstObjetivos = servicio.ObtenerObjetivos(NumEmpleado, EvaluacionId, IdPeriodo, 0).ToList();
            ViewBag.NumObjetivosTotal = lstObjetivos.Count();
            int valor_nuevo = 0;
            decimal valorpeso = 0;
            decimal valormultiplicado = 0;
            decimal Result = 0;
            decimal ResultJefe = 0;
            string valorsindecimal = "";
            foreach (var item in lstObjetivos)
            {

                //Obtiene la suma de los pesos 
                valor_nuevo = item.Peso + valor_nuevo;
                if (item.Peso <= 9)
                {
                    valorpeso = decimal.Parse("0.0" + item.Peso);
                }
                else
                {
                    valorpeso = decimal.Parse("0." + item.Peso);
                }
                //Obtiene el promedio de la calificacion de colaborador 
                if (item.TipoCalif == 1) // solo si el colaborador puede autoevaluarse
                {

                    valormultiplicado = item.CalificacionPropia * valorpeso;
                    Result += valormultiplicado;
                }
                //Obtiene el estatus del colaborador 
                ViewBag.Estatus = item.Estatus;
                //Obtiene el estatus por periodo para boton de finalizar justificaciones
                ViewBag.EstatusPeriodo = item.EstatusPeriodo;
                //Obtiene el promedio de la calificacion del jefe 
                if (item.CalificacionJefe != "")
                {

                    if(item.iClavePeriodo == 4) // son personas con evaluaciones semestrales (anuales)
                    {
                        ResultJefe = Promedio;

                    }
                    else
                    {
                        valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                        ResultJefe += valormultiplicado;
                    }

                }

                item.SubActividadesCont = servAct.ObtieneSubActividades(0, item.ObjetivoId, 0, 0);
                ViewBag.ClavePeriodo = item.iClavePeriodo;

            }

            if (Result != 0)
            {
                if (Result.ToString().Contains(".00"))
                {
                    valorsindecimal = Result.ToString("G0");
                    ViewBag.Calificacion = valorsindecimal;
                }
                else
                {
                    ViewBag.Calificacion = Result;
                }
            }


            //if (ResultJefe.ToString().Contains(".00"))
            //{
            //    valorsindecimal = ResultJefe.ToString("G0");
            //    ViewBag.CalJefe = valorsindecimal;
            //}
            //else
            //{
            ViewBag.CalJefe = ResultJefe;
            //}
            ViewBag.Suma = valor_nuevo;

            return PartialView("_List", lstObjetivos);

        }
        public PartialViewResult _ListColaboradores(int NumEmpleado, int EvaluacionId)

        {

            ViewBag.NumEmpleado = NumEmpleado;
            UIObjetivos servicio = new UIObjetivos();
            List<EvaluacionDetalleUIModel> lstColaboradores = new List<EvaluacionDetalleUIModel>();
            lstColaboradores = servicio.ObtenerListaColaboradores(NumEmpleado, EvaluacionId).ToList();
            foreach (var item in lstColaboradores)
            {
                if(item.IdComportamientoEval==6)
                {
                    ViewBag.Operativo = 1;
                }
            

            }

            return PartialView("_ListColaboradores", lstColaboradores);
        }

        public PartialViewResult _ObtenerColaboradores(int Tipo, int EvaluacionId, int NumEmpleado, Nullable<int> IdPeriodo, int ValBandera, Nullable<decimal> PromedioComp)
        {

            CargaPesos();
            //LlenaPeriodos();
            //LlenaPeriodosMed(EvaluacionId);
            ViewBag.EvaluacionId = EvaluacionId;
            ViewBag.NumEmpleado = NumEmpleado;
            ViewBag.IdPeriodo = IdPeriodo;
            ViewBag.ValBandera = ValBandera;
            ViewBag.PromedioComp = PromedioComp;
            ViewBag.Empleado = NumEmpleado;
            UIObjetivos servicio = new UIObjetivos();
            List<ObjetivosUIModel> lstObjetivos = new List<ObjetivosUIModel>();
            lstObjetivos = servicio.ObtenerObjetivos(NumEmpleado, EvaluacionId, IdPeriodo, ValBandera).ToList();//tambien preguntar si es de medicion*****
            LlenaEvaluaciones(NumEmpleado, Tipo);
            return PartialView("_ObtenerColaboradores", lstObjetivos);
        }

        public PartialViewResult _ObtenerColaboradoresCompetencias_tri(int Tipo, int EvaluacionId, int NumEmpleado, Nullable<int> IdPeriodo, int ValBandera, Nullable<decimal> PromedioComp)
        {

            CargaPesos();
            //LlenaPeriodos();
            //LlenaPeriodosMed(EvaluacionId);
            ViewBag.EvaluacionId = EvaluacionId;
            ViewBag.NumEmpleado = NumEmpleado;
            ViewBag.IdPeriodo = IdPeriodo;
            ViewBag.PromedioComp = PromedioComp;
            UIObjetivos servicio = new UIObjetivos();
            List<InfoTrimestralComp> lstObjetivosTrim = new List<InfoTrimestralComp>();
            lstObjetivosTrim = servicio.ObtenerInfoTrimestralCompetencia(NumEmpleado, EvaluacionId, IdPeriodo).ToList();
            LlenaEvaluaciones(NumEmpleado, Tipo);
            CargaPesos();
            return PartialView("_ObtenerColaboradoresCompetencias_tri", lstObjetivosTrim);
        }

        public PartialViewResult _CuestionarioJefesEval(int IdTipoComportamiento, int EvaluacionId, int NumEmpleado, string NombreCorto, string NombreJefe, decimal Promedio, int NumJefe)
        {

            ViewBag.EvaluacionId = EvaluacionId;
            ViewBag.NumEmpleado = NumEmpleado;
            ViewBag.IdComportamiento = IdTipoComportamiento;
            ViewBag.NombreCorto = NombreCorto;
            ViewBag.NombreJefe = NombreJefe;
            ViewBag.CalJefe = Promedio;


            UIObjetivos servicio = new UIObjetivos();
            List<ComportamientoEvaluacion> lstCoportamiento = new List<ComportamientoEvaluacion>();
            lstCoportamiento = servicio.ObtenerCuestionarioEvalJefe_2(NumEmpleado,EvaluacionId);


            ViewBag.EvaluacionId = EvaluacionId;
            ViewBag.NumeroEmpleado = NumEmpleado; // numero de empleado a evaluar

            UIActividades servAct = new UIActividades();
            List<ObjetivosUIModel> lstObjetivos = new List<ObjetivosUIModel>();
            lstObjetivos = servicio.ObtenerObjetivos(NumEmpleado, EvaluacionId, null, 0).ToList();//tambien preguntar si es de medicion***

            int valor_nuevo = 0;
            decimal valorpeso = 0;
            decimal valormultiplicado = 0;
            decimal Result = 0;
            decimal ResultJefe = 0;
            string valorsindecimal = "";

            List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
            lstempleado = servicio.ObtenerEmpleado(NumEmpleado).Where(x => x.EvaluacionId == EvaluacionId).ToList();
            foreach (var item in lstempleado)
            {
                //Obtengo las Actividades
                ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                ViewBag.EstatusEvaluacion = item.EstatusEva;
                ViewBag.IdTipoRevision = item.IdTipoRevision;
                ViewBag.AutoEva = item.TipoCalif;
                ViewBag.FechaIni = item.FechaInicio;
                ViewBag.FechaFin = item.FechaFin;
            }

            foreach (var item in lstObjetivos)
            {
                ViewBag.AutoEva = item.TipoCalif;
                //Obtiene la suma de los pesos 
                valor_nuevo = item.Peso + valor_nuevo;
                //Obtiene el promedio de la calificacion de colaborador
                if (item.Peso <= 9)
                {
                    valorpeso = decimal.Parse("0.0" + item.Peso);
                }
                else
                {
                    valorpeso = decimal.Parse("0." + item.Peso);
                }
                if (item.TipoCalif == 1) // solo si el colaborador puede autoevaluarse
                {

                    valormultiplicado = item.CalificacionPropia * valorpeso;
                    Result += valormultiplicado;
                }

                //Obtiene el Numero de empleado

                //Obtiene de que Tipo viene Medicion u Obetivos 
                ViewBag.TipoEval = item.Tipo;
                //Obtiene el promedio de la calificacion del jefe 
                if (item.CalificacionJefe != "")
                {
                    valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                    ResultJefe += valormultiplicado;
                }
                ViewBag.Actividades = item.Actividades;

                item.SubActividadesCont = servAct.ObtieneSubActividades(0, item.ObjetivoId, 0, 0);

            }

            if (Result.ToString().Contains(".00"))
            {
                valorsindecimal = Result.ToString("G0");
                ViewBag.Calificacion = valorsindecimal;
            }
            else
            {
                ViewBag.Calificacion = Result;
            }

            ViewBag.NumEmpJefe = NumJefe;


            //Obtengo el numero de colaboradores
            List<EvaluacionDetalleUIModel> lstColaboradores = new List<EvaluacionDetalleUIModel>();
            lstColaboradores = servicio.ObtenerListaColaboradores(NumJefe, EvaluacionId).ToList();

            ViewBag.NumEmpleados = lstColaboradores.Count();

            //ViewBag.CalJefe = ResultJefe;



            return PartialView("_CuestionarioJefesEval", lstCoportamiento);
        }


        public PartialViewResult _CuestionarioJefesEval_Edit(int IdTipoComportamiento, int EvaluacionId, int NumEmpleado, decimal Promedio)
        {

            ViewBag.EvaluacionId = EvaluacionId;
            ViewBag.NumEmpleado = NumEmpleado;
            ViewBag.IdComportamiento = IdTipoComportamiento;
            ViewBag.CalJefe = Promedio;


            UIObjetivos servicio = new UIObjetivos();
            List<ComportamientoEvaluacion> lstCoportamiento = new List<ComportamientoEvaluacion>();
            lstCoportamiento = servicio.ObtenerCuestionarioEvalJefe_2(NumEmpleado,EvaluacionId);
            ObtenerRespuestaComportamientoEval(NumEmpleado, EvaluacionId, IdTipoComportamiento);

            ViewBag.EvaluacionId = EvaluacionId;
            ViewBag.NumeroEmpleado = NumEmpleado; // numero de empleado a evaluar


            return PartialView("_CuestionarioJefesEval_Edit", lstCoportamiento);
        }


        public ActionResult CuestionarioObjetivos(int EvaluacionId, int NumJefe, int Numempleado, decimal Promedio, string NombreCorto, string NombreJefe)
        {
            ViewBag.EvaluacioId = EvaluacionId;
            ViewBag.NumJefe = NumJefe;
            ViewBag.Numempleado = Numempleado;
            ViewBag.Promedio = Promedio;
            ViewBag.NombreCorto = NombreCorto;
            ViewBag.NombreJefe = NombreJefe;

            UIObjetivos servicio = new UIObjetivos();
            List<ComportamientoEvaluacion> lstCoportamiento = new List<ComportamientoEvaluacion>();
            lstCoportamiento = servicio.ObtenerCuestionarioEvalJefe_2(Numempleado,EvaluacionId);
            ViewBag.Comportamiento = lstCoportamiento;

            return PartialView("CuestionarioObjetivos", lstCoportamiento);
        }

        public void ObtenerRespuestaComportamientoEval(int NumEmpleado, int IdEval, int IdComportamiento)
        {
            UIObjetivos servicio = new UIObjetivos();
            List<ComportamientoResEval> lstres = servicio.ObtenerRespuestaComportamiento(NumEmpleado, IdEval, IdComportamiento);
            ViewBag.RespuestaComp = lstres;
        }

        // Cambio
        public PartialViewResult _ListObtenerColaborador(int EvaluacionId, int NumEmpleado, Nullable<int> IdPeriodo, int ValBandera, decimal PromedioCom)
        {

            ViewBag.EvaluacionId = EvaluacionId;
            ViewBag.NumeroEmpleado = NumEmpleado; // numero de empleado a evaluar
            ViewBag.IdPeriodo = IdPeriodo;
            ViewBag.ValBandera = ValBandera;
            ViewBag.PromedioCom = PromedioCom;

            UIObjetivos servicio = new UIObjetivos();
            UIActividades servAct = new UIActividades();
            List<ObjetivosUIModel> lstObjetivos = new List<ObjetivosUIModel>();
            lstObjetivos = servicio.ObtenerObjetivos(NumEmpleado, EvaluacionId, IdPeriodo, ValBandera).ToList();//tambien preguntar si es de medicion***

            int valor_nuevo = 0;
            decimal valorpeso = 0;
            decimal valormultiplicado = 0;
            decimal Result = 0;
            decimal ResultJefe = 0;
            string valorsindecimal = "";
            decimal valorpocentaje = .70m;
            decimal promfinal = 0;
            int clave_periodo = 0;

            List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
            lstempleado = servicio.ObtenerEmpleado(NumEmpleado).Where(x => x.EvaluacionId == EvaluacionId).ToList();
            foreach (var item in lstempleado)
            {
                //Obtengo las Actividades
                ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                ViewBag.EstatusEvaluacion = item.EstatusEva;
                ViewBag.IdTipoRevision = item.IdTipoRevision;
                ViewBag.AutoEva = item.TipoCalif;
                ViewBag.FechaIni = item.FechaInicio;
                ViewBag.FechaFin = item.FechaFin;
                ViewBag.Autorizado = item.Autorizado;
            }

            foreach (var item in lstObjetivos)
            {
                ViewBag.AutoEva = item.TipoCalif;
                clave_periodo = item.iClavePeriodo;
                //Obtiene la suma de los pesos 
                valor_nuevo = item.Peso + valor_nuevo;
                //Obtiene el promedio de la calificacion de colaborador

                //Obtiene el Numero de empleado
                ViewBag.NumEmpJefe = item.NumeroEmpleadoJefe;
                //Obtiene de que Tipo viene Medicion u Obetivos 
                ViewBag.TipoEval = item.Tipo;

                if (lstObjetivos.Count() == 1)  //Codigo por el momento cuando el colab solo ponga un objetivo de 100
                {
                    if (item.Peso == 100)
                    {
                        if (item.CalificacionPropia == 100)
                        {
                            Result = 100;
                        }
                        else
                        {
                            Result = 100 * decimal.Parse("0." + item.CalificacionPropia);
                        }

                        if (item.CalificacionJefe != "")
                        {

                            if (int.Parse(item.CalificacionJefe) == 100)
                            {
                                ResultJefe = 70;
                            }
                            else
                            {

                                ResultJefe = 70 * decimal.Parse("0." + item.CalificacionJefe);
                            }
                        }
                    }
                }
                else
                {

                    if (item.Peso <= 9)
                    {
                        valorpeso = decimal.Parse("0.0" + item.Peso);
                    }
                    else
                    {
                        valorpeso = decimal.Parse("0." + item.Peso);
                    }
                    if (item.TipoCalif == 1) // solo si el colaborador puede autoevaluarse
                    {

                        valormultiplicado = item.CalificacionPropia * valorpeso;
                        Result += valormultiplicado;
                    }



                    //Obtiene el promedio de la calificacion del jefe 
                    if (item.CalificacionJefe != "")
                    {
                        if (item.NumeroEmpleado == 1297 || item.NumeroEmpleado == 1213 || item.NumeroEmpleado == 890 || item.NumeroEmpleado == 782 || item.NumeroEmpleado == 1272 || item.NumeroEmpleado == 3056 || item.NumeroEmpleado == 345 || item.NumeroEmpleado == 991 || item.NumeroEmpleado == 1383 || item.NumeroEmpleado == 1548 || item.NumeroEmpleado == 1731 || item.NumeroEmpleado == 1938 || item.NumeroEmpleado == 3370 || item.NumeroEmpleado == 3384 || item.NumeroEmpleado == 1515 || item.NumeroEmpleado == 459 || item.NumeroEmpleado == 652 || item.NumeroEmpleado == 949 || item.NumeroEmpleado == 1230 || item.NumeroEmpleado == 1519 || item.NumeroEmpleado == 2293 || item.NumeroEmpleado == 2294 || item.NumeroEmpleado == 2295 || item.NumeroEmpleado == 2873 && item.iClavePeriodo != 4)
                        {

                            valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                            ResultJefe += valormultiplicado;
                        }
                        else if (item.NumeroEmpleado == 1318 || item.NumeroEmpleado == 864 && item.iClavePeriodo != 4 && EvaluacionId== 12037)
                        {

                            valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                            ResultJefe += valormultiplicado;
                        }
                        else
                        {
                            valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                            ResultJefe += decimal.Round(decimal.Round(valormultiplicado, 2) * decimal.Round(valorpocentaje, 2), 2);
                        }
                    }
                }
                ViewBag.Actividades = item.Actividades;

                item.SubActividadesCont = servAct.ObtieneSubActividades(0, item.ObjetivoId, 0, 0);


                //Obtengo el numero de colaboradores
                List<EvaluacionDetalleUIModel> lstColaboradores = new List<EvaluacionDetalleUIModel>();
                lstColaboradores = servicio.ObtenerListaColaboradores(item.NumeroEmpleadoJefe, EvaluacionId).ToList();

                ViewBag.NumEmpleados = lstColaboradores.Count();
            }

            if (Result.ToString().Contains(".00"))
            {
                valorsindecimal = Result.ToString("G0");
                ViewBag.Calificacion = valorsindecimal;
            }
            else
            {
                ViewBag.Calificacion = Result;
            }
            //if (ResultJefe.ToString().Contains(".00"))
            //{
            //    valorsindecimal = ResultJefe.ToString("G0");
            //    ViewBag.CalJefe = valorsindecimal;
            //}
            //else
            //{

            //}

            if(NumEmpleado == 172 && clave_periodo == 1) // solo sera para el mensual presupuestado 
            {
                List<InfoMensualPresupuesto> lstmensualPres = new List<InfoMensualPresupuesto>();
                lstmensualPres = servicio.ObtenerMensualPresupuesto(NumEmpleado, EvaluacionId,IdPeriodo).ToList();
                InfoMensualPresupuesto mensualobj = new InfoMensualPresupuesto();
                mensualobj = lstmensualPres.FirstOrDefault();


                if (lstmensualPres.Count > 0)
                {
                    ViewBag.Pres = 1;
                    ViewBag.Presupuesto = mensualobj.Presupuesto;
                    ViewBag.PresupuestoCapital = mensualobj.PresupuestoCapital;
                }
                else
                {
                    ViewBag.Pres = 0;
                    ViewBag.Presupuesto = 0;
                    ViewBag.PresupuestoCapital = 0;

                }

            }

            promfinal = decimal.Round(PromedioCom, 2) + decimal.Round(ResultJefe, 2);
            ViewBag.CalJefe = ResultJefe;
            ViewBag.PromFinal = decimal.Round(promfinal, 2).ToString("G0");
            ViewBag.Suma = valor_nuevo;
            ViewBag.Suma = valor_nuevo;


            return PartialView("_ListObtenerColaborador", lstObjetivos);
        }
        public PartialViewResult _Create(int EvaluacionId, int NumEmpleado, int AutoEva, string FechaIni, string FechaFin)
        {
            UIObjetivos servicio = new UIObjetivos();
            ObjetivosUIModel objetivos = new ObjetivosUIModel();
            CargaPesos();
            ObtenerTipoObjetivo();
            LlenaEvaluadores(NumEmpleado);
            CargaCalif();
            ViewBag.EvaluacionId = EvaluacionId;
            ViewBag.NumEmpleado = NumEmpleado;
            ViewBag.AutoEva = AutoEva;
            ViewBag.FechaIni = FechaIni;
            ViewBag.FechaFin = FechaFin;
            List<AyudaToltip> lstToltip = new List<AyudaToltip>();
            lstToltip = servicio.ObtenerTooltip().ToList();
            objetivos.listAyudaTooltip = lstToltip;
            return PartialView("_Create", objetivos);
        }
        //cambio
        public PartialViewResult _Edit(int Bandera, int Estatus, int ObjetivoId, int EvaluacionId, int NumEmpleado, int AutoEva, int ValBandera, Nullable<int> IdPeriodo, Nullable<int> ActividadId)
        {
            List<ObjetivosUIModel> lstObjetivos = new List<ObjetivosUIModel>();
            int EstatusPer = 0;
            UIObjetivos servicio = new UIObjetivos();
            UIActividades objAct = new UIActividades();
            ViewBag.Boton = Session["Boton"];
            ViewBag.Bandera = Bandera;
            ViewBag.Estatus = Estatus;
            ViewBag.AutoEva = AutoEva;
            ViewBag.ValBandera = ValBandera;//PeriodoPorObjetivo
            ViewBag.IdPeriodo = IdPeriodo;
            //Obtiene el numero de la persona logueada
            ViewBag.NumeroEmpleadoLogueado = Session["NoEmp"].ToString();
            List<AyudaToltip> lstToltip = new List<AyudaToltip>();
            lstToltip = servicio.ObtenerTooltip().ToList();


            ObtenerTipoObjetivo();
            //ViewBag.Suma = 0;
            CargaPesos();
            LlenaEvaluadores(NumEmpleado);
            CargaCalif();
            ObjetivosUIModel Objetivos = new ObjetivosUIModel();
            lstObjetivos = servicio.ObtenerObjetivos(NumEmpleado, EvaluacionId, IdPeriodo, ValBandera).Where(x => x.ObjetivoId == ObjetivoId).ToList();//tambien preguntar si es de medicion
            Objetivos = lstObjetivos.FirstOrDefault();
            foreach (var item in lstObjetivos)
            {
                ViewBag.IdTipoRevision = item.IdTipoRevision;
                item.listAyudaTooltip = lstToltip;
                ViewBag.EstatusPeriodo = item.EstatusPeriodo;

                if (item.EstatusPeriodo == "4")
                {
                    ViewBag.RevisionFeed = item.ComentariosJefeFeed;
                }
                else
                {
                    ViewBag.RevisionFeed = "";
                }

            }

            #region Justificaciones
            List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
            lstempleado = servicio.ObtenerEmpleado(NumEmpleado).Where(x => x.EvaluacionId == EvaluacionId).ToList();
            foreach (var item in lstempleado)
            {
                //Obtengo las Actividades
                ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                ViewBag.EstatusEvaluacion = item.EstatusEva;
                ViewBag.IdTipoRevision = item.IdTipoRevision;
                ViewBag.AutoEva = item.TipoCalif;
                ViewBag.FechaIni = item.FechaInicio;
                ViewBag.FechaFin = item.FechaFin;
                ViewBag.Comentarios = item.ComentariosRechazo;
                Estatus = item.EstatusEva;
            }

            LLenaPeriodo(EvaluacionId, Estatus, NumEmpleado);


            //Parte de PeriodoPorJefe     
            List<PeriodoUImodel> LstPeriodo = servicio.ObtenerPeriodo(EvaluacionId, Estatus, NumEmpleado);
            IEnumerable<SelectListItem> itemPeriodo = LstPeriodo.Select(c => new SelectListItem
            {
                Value = c.idPeriodo.ToString(),
                Text = c.Descripcion
            });

            ViewBag.PeriodosJefe = itemPeriodo;



            if (ActividadId != null)
            {
                List<SubActividadesUIModel> lstActividades = new List<SubActividadesUIModel>();
                lstActividades = objAct.ObtieneSubActividades(0, ObjetivoId, 0, 0).Where(x => x.ActividadId == ActividadId).ToList();
                foreach (var item in lstActividades)
                {
                    ViewBag.Justi = item.Descripcion;
                    ViewBag.ComentJusti = item.Observaciones;
                    if (item.AutoEval == 0)
                    {
                        ViewBag.AutoEval = "";
                    }
                    else
                    {
                        ViewBag.AutoEval = item.AutoEval;
                    }
                    if (item.Calificacion == 0)
                    {
                        ViewBag.Calificacion = "";
                    }
                    else
                    {
                        ViewBag.Calificacion = item.Calificacion;
                    }

                }

                ViewBag.ActividadId = ActividadId;
            }
            else
            {
                ViewBag.Justi = "";
                ViewBag.ActividadId = "";
                ViewBag.ComentJusti = "";
                ViewBag.AutoEval = "";
                ViewBag.Calificacion = "";
            }
            #endregion

            CargaAutoEval();
            CargaCalif();

            return PartialView("_Edit", Objetivos);
        }
        public PartialViewResult _Delete(int Bandera, int ObjetivoId, int Estatus, int EvaluacionId, int NumEmpleado, int AutoEva)
        {
            List<ObjetivosUIModel> lstObjetivos = new List<ObjetivosUIModel>();
            CargaPesos();
            LlenaEvaluadores(NumEmpleado);
            ViewBag.Estatus = Estatus;
            ViewBag.Bandera = Bandera;
            ViewBag.AutoEva = AutoEva;
            ObtenerTipoObjetivo();
            ObjetivosUIModel Objetivos = new ObjetivosUIModel();
            UIObjetivos servicio = new UIObjetivos();
            lstObjetivos = servicio.ObtenerObjetivos(NumEmpleado, EvaluacionId, null, 0).Where(x => x.ObjetivoId == ObjetivoId).ToList();//tambien preguntar si es de medicion
            Objetivos = lstObjetivos.FirstOrDefault();
            return PartialView("_Delete", Objetivos);

        }

        private void LlenaEvaluaciones(int NumeroEmpleado, int Tipo)
        {
            //Combo Evaluaciones
            UIObjetivos Objetivos = new UIObjetivos();
            List<EvaluacionUIModel> LstsObjetivos = Objetivos.ObtenerEvaluacion(NumeroEmpleado, Tipo);
            IEnumerable<SelectListItem> itemsObjetivos = LstsObjetivos.Select(c => new SelectListItem
            {
                Value = c.EvaluacionId.ToString(),
                Text = String.Join("/", new string[] { c.Descripcion.ToString(), c.Estatus.ToString() }),

            });
            ViewBag.Evaluaciones = itemsObjetivos;

        }

        private void LlenaEvaluacionesJefe(int NumeroEmpleado)
        {
            //Combo Evaluaciones Jefe
            UIObjetivos Objetivos = new UIObjetivos();
            List<EvaluacionUIModel> LstsObjetivos = Objetivos.ObtenerEvaluacionJefe(NumeroEmpleado);
            IEnumerable<SelectListItem> itemsObjetivos = LstsObjetivos.Select(c => new SelectListItem
            {
                Value = c.EvaluacionId.ToString(),
                Text = String.Join("/", new string[] { c.Descripcion.ToString(), c.EstatusEval.ToString() }),

            });
            ViewBag.Evaluaciones = itemsObjetivos;
        }
        private void LLenaPeriodo(int EvaluacionId, int Estatus, int NumEmpleado)
        {
            UIObjetivos Objetivos = new UIObjetivos();

            List<PeriodoUImodel> LstPeriodo = Objetivos.ObtenerPeriodo(EvaluacionId, Estatus, NumEmpleado);
            IEnumerable<SelectListItem> itemPeriodo = LstPeriodo.Select(c => new SelectListItem
            {
                Value = c.idPeriodo.ToString(),
                Text = c.Descripcion
            });

            ViewBag.Periodos = itemPeriodo;
        }
        //public JsonResult _LLenaPeriodo(int EvaluacionId)
        //{
        //    UIObjetivos Objetivos = new UIObjetivos();
        //    List<PeriodoUImodel> LstPeriodo = Objetivos.ObtenerPeriodo(EvaluacionId, 0); // no se usa **

        //    IEnumerable<SelectListItem> itemPeriodo = LstPeriodo.Select(c => new SelectListItem
        //    {
        //        Value = c.idPeriodo.ToString(),
        //        Text = c.Descripcion
        //    });

        //    return Json(itemPeriodo, JsonRequestBehavior.AllowGet);
        //}
        [HttpPost]
        public ActionResult AgregarObjetivos(string Descripcion, string EvaluacionId, string Como, string Medicion, string Peso, string Calificacion, string Comentarios, string NumEmpleado, string NumEvaluador, string TipoObj, string FechaCumpl)
        {

            try
            {
                string Result = string.Empty;
                UIObjetivos servicio = new UIObjetivos();
                List<ObjetivosUIModel> lstObjetivos = new List<ObjetivosUIModel>();
                //int NumeroEmpleado = int.Parse(Session["NoEmp"].ToString());
                string Userid = Session["UsuarioId_Interno"].ToString();

                Result = servicio.ObjetivosCRUD(1, 0, int.Parse(EvaluacionId), Descripcion, Como, Medicion, int.Parse(Peso), int.Parse(Calificacion), 0, Comentarios, int.Parse(NumEmpleado), "", 0, 0, int.Parse(NumEvaluador), 0, 0, TipoObj, FechaCumpl, 1, 0, "");


                ViewBag.NumeroEmpleado = NumEmpleado;
                ViewBag.EvaluacionId = EvaluacionId;

                lstObjetivos = servicio.ObtenerObjetivos(int.Parse(NumEmpleado), int.Parse(EvaluacionId), null, 0).ToList();//tambien preguntar si es de medicion
                int valor_nuevo = 0;
                decimal valorpeso = 0;
                decimal valormultiplicado = 0;
                decimal Resultado = 0;
                decimal ResultJefe = 0;
                string valorsindecimal = "";


                List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
                lstempleado = servicio.ObtenerEmpleado(int.Parse(NumEmpleado)).Where(x => x.EvaluacionId == int.Parse(EvaluacionId)).ToList();
                foreach (var item in lstempleado)
                {
                    //Obtengo las Actividades
                    ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                    ViewBag.EstatusEvaluacion = item.EstatusEva;
                    ViewBag.IdTipoRevision = item.IdTipoRevision;
                    ViewBag.AutoEva = item.TipoCalif;
                    ViewBag.FechaIni = item.FechaInicio;
                    ViewBag.FechaFin = item.FechaFin;
                    ViewBag.Comentarios = item.ComentariosRechazo;

                }

                foreach (var item in lstObjetivos)
                {
                    ViewBag.AutoEva = item.TipoCalif;
                    //Obtiene la suma de los pesos 
                    valor_nuevo = item.Peso + valor_nuevo;
                    if (item.Peso <= 9)
                    {
                        valorpeso = decimal.Parse("0.0" + item.Peso);
                    }
                    else
                    {
                        valorpeso = decimal.Parse("0." + item.Peso);
                    }
                    //Obtiene el promedio de la calificacion de colaborador
                    if (item.TipoCalif == 1) // solo si el colaborador puede autoevaluarse
                    {

                        valormultiplicado = item.CalificacionPropia * valorpeso;
                        Resultado += valormultiplicado;
                    }
                    //Obtiene el promedio de la calificacion del jefe 
                    if (item.CalificacionJefe != "")
                    {
                        valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                        ResultJefe += valormultiplicado;
                    }
                    //Obtiene si tiene actividad
                    ViewBag.Actividades = item.Actividades;

                }
                if (Resultado != 0)// solo si el colaborador se puede autoevaluar
                {
                    if (Resultado.ToString().Contains(".00"))
                    {
                        valorsindecimal = Resultado.ToString("G0");
                        ViewBag.Calificacion = valorsindecimal;
                    }
                    else
                    {
                        ViewBag.Calificacion = Resultado;
                    }
                }
                //if (ResultJefe.ToString().Contains(".00"))
                //{
                //    valorsindecimal = ResultJefe.ToString("G0");
                //    ViewBag.CalJefe = valorsindecimal;
                //}
                //else
                //{
                ViewBag.CalJefe = ResultJefe;
                //}

                ViewBag.Suma = valor_nuevo;



                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        view = RenderHelper.PartialView(this, "_List", lstObjetivos),
                        Result = Result,

                    }

                };
            }
            catch (Exception ex)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }

        }

        [HttpPost]
        //cambio
        public ActionResult EditarObjetivos(string Descripcion, string ObjetivoId, string EvaluacionId, string Como, string Medicion, string Peso, string Calificacion, string CalificacionJefe, string Comentarios, string NumEmpleado, string ComentariosJefe, string Bandera, string EstatusMed, string NumEvaluador, string valBandera, string IdPeriodo, string TipoObj, string FechaCumpl, string ActualizadoPor, string MiJustificacion)
        {

            try
            {
                string Result = string.Empty;
                int Estatus = 0;
                UIObjetivos servicio = new UIObjetivos();
                List<ObjetivosUIModel> lstObjetivos = new List<ObjetivosUIModel>();
                string Userid = Session["UsuarioId_Interno"].ToString();

                Result = servicio.ObjetivosCRUD(3, int.Parse(ObjetivoId), int.Parse(EvaluacionId), Descripcion, Como, Medicion, int.Parse(Peso), int.Parse(Calificacion), int.Parse(CalificacionJefe), Comentarios, int.Parse(NumEmpleado), ComentariosJefe, int.Parse(Bandera), int.Parse(EstatusMed), int.Parse(NumEvaluador), int.Parse(valBandera), int.Parse(IdPeriodo), TipoObj, FechaCumpl, 1, int.Parse(ActualizadoPor), MiJustificacion);

                lstObjetivos = servicio.ObtenerObjetivos(int.Parse(NumEmpleado), int.Parse(EvaluacionId), int.Parse(IdPeriodo), int.Parse(valBandera)).ToList();
                int valor_nuevo = 0;
                decimal valorpeso = 0;
                decimal valormultiplicado = 0;
                decimal Resultado = 0;
                decimal ResultJefe = 0;
                string valorsindecimal = "";
                decimal valorpocentaje = .70m;

                List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
                lstempleado = servicio.ObtenerEmpleado(int.Parse(NumEmpleado)).Where(x => x.EvaluacionId == int.Parse(EvaluacionId)).ToList();
                foreach (var item in lstempleado)
                {
                    //Obtengo las Actividades
                    ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                    ViewBag.EstatusEvaluacion = item.EstatusEva;
                    ViewBag.IdTipoRevision = item.IdTipoRevision;
                    ViewBag.AutoEva = item.TipoCalif;
                    ViewBag.FechaIni = item.FechaInicio;
                    ViewBag.FechaFin = item.FechaFin;
                    ViewBag.Comentarios = item.ComentariosRechazo;
                    Estatus = item.EstatusEva;
                }
                LLenaPeriodo(int.Parse(EvaluacionId), Estatus, int.Parse(NumEmpleado));

                //Parte de PeriodoPorJefe     
                List<PeriodoUImodel> LstPeriodo = servicio.ObtenerPeriodo(int.Parse(EvaluacionId), Estatus, int.Parse(NumEmpleado));
                IEnumerable<SelectListItem> itemPeriodo = LstPeriodo.Select(c => new SelectListItem
                {
                    Value = c.idPeriodo.ToString(),
                    Text = c.Descripcion
                });

                ViewBag.PeriodosJefe = itemPeriodo;


                foreach (var item in lstObjetivos)
                {

                    ViewBag.AutoEva = item.TipoCalif;
                    //Obtiene la suma de los pesos
                    valor_nuevo = item.Peso + valor_nuevo;
                    //Obtiene el promedio de la calificacion de colaborador
                    if (item.TipoCalif == 1) // solo si el colaborador puede autoevaluarse
                    {
                        if (item.Peso <= 9)
                        {
                            valorpeso = decimal.Parse("0.0" + item.Peso);
                        }
                        else
                        {
                            valorpeso = decimal.Parse("0." + item.Peso);
                        }
                        valormultiplicado = item.CalificacionPropia * valorpeso;
                        Resultado += valormultiplicado;
                    }
                    //Obtiene el estatus del colaborador 
                    ViewBag.Estatus = item.Estatus;
                    //Obtiene el promedio de la calificacion del jefe 
                    if (item.CalificacionJefe != "")
                    {
                        if (item.Peso <= 9)
                        {
                            valorpeso = decimal.Parse("0.0" + item.Peso);
                        }
                        else
                        {
                            valorpeso = decimal.Parse("0." + item.Peso);
                        }
                        valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                        ResultJefe += valormultiplicado * valorpocentaje;
                    }
                    //Obtiene si tiene actividad
                    ViewBag.Actividades = item.Actividades;

                    //Obtiene el Numero de empleado
                    ViewBag.NumEmpJefe = item.NumeroEmpleadoJefe;
                    //Obtiene de que Tipo viene Medicion u Obetivos 
                    ViewBag.TipoEval = item.Tipo;


                    //Obtengo el numero de colaboradores
                    List<EvaluacionDetalleUIModel> lstColaboradores = new List<EvaluacionDetalleUIModel>();
                    lstColaboradores = servicio.ObtenerListaColaboradores(item.NumeroEmpleadoJefe, int.Parse(EvaluacionId)).ToList();

                    ViewBag.NumEmpleados = lstColaboradores.Count();

                }
                if (Resultado != 0)// solo si el colaborador se puede autoevaluar
                {

                    if (Resultado.ToString().Contains(".00"))
                    {

                        valorsindecimal = Resultado.ToString("G0");
                        ViewBag.Calificacion = valorsindecimal;
                    }
                    else
                    {
                        ViewBag.Calificacion = Resultado;
                    }
                }
                //if (ResultJefe.ToString().Contains(".00"))
                //{
                //    valorsindecimal = ResultJefe.ToString("G0");
                //    ViewBag.CalJefe = valorsindecimal;
                //}
                //else
                //{
                ViewBag.CalJefe = ResultJefe;
                //}



                ViewBag.Suma = valor_nuevo;
                ViewBag.NumeroEmpleado = NumEmpleado;
                ViewBag.EvaluacionId = EvaluacionId;
                ViewBag.ValBandera = int.Parse(valBandera);
                ViewBag.IdPeriodo = IdPeriodo;

                if (Bandera == "2" || Bandera == "3")
                {
                    return new JsonResult()
                    {
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                        Data = new
                        {
                            view = RenderHelper.PartialView(this, "_ListObtenerColaborador", lstObjetivos),
                            Result = Result,
                            Bandera = Bandera,

                        }

                    };

                }

                else
                {

                    return new JsonResult()
                    {
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                        Data = new
                        {
                            view = RenderHelper.PartialView(this, "_List", lstObjetivos),
                            Result = Result,
                            Bandera = Bandera,

                        }

                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
                //TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }

        }

        [HttpPost]
        public ActionResult EliminarObjetivos(string Descripcion, string ObjetivoId, string EvaluacionId, string Como, string Medicion, string Peso, string Calificacion, string Comentarios, string NumEmpleado, string NumEvaluador, string TipoObj, string FechaCumpl)
        {

            try
            {
                string Result = string.Empty;
                UIObjetivos servicio = new UIObjetivos();
                List<ObjetivosUIModel> lstObjetivos = new List<ObjetivosUIModel>();
                //int NumeroEmpleado = int.Parse(Session["NoEmp"].ToString());
                string Userid = Session["UsuarioId_Interno"].ToString();

                Result = servicio.ObjetivosCRUD(2, int.Parse(ObjetivoId), int.Parse(EvaluacionId), Descripcion, Como, Medicion, int.Parse(Peso), int.Parse(Calificacion), 0, Comentarios, int.Parse(NumEmpleado), "", 0, 0, int.Parse(NumEvaluador), 0, 0, TipoObj, FechaCumpl, 1, 0, "");

                ViewBag.NumeroEmpleado = NumEmpleado;
                ViewBag.EvaluacionId = EvaluacionId;
                lstObjetivos = servicio.ObtenerObjetivos(int.Parse(NumEmpleado), int.Parse(EvaluacionId), null, 0).ToList();
                int valor_nuevo = 0;
                decimal valorpeso = 0;
                decimal valormultiplicado = 0;
                decimal Resultado = 0;
                decimal ResultJefe = 0;
                string valorsindecimal = "";

                List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
                lstempleado = servicio.ObtenerEmpleado(int.Parse(NumEmpleado)).Where(x => x.EvaluacionId == int.Parse(EvaluacionId)).ToList();
                foreach (var item in lstempleado)
                {
                    //Obtengo las Actividades
                    ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                    ViewBag.EstatusEvaluacion = item.EstatusEva;
                    ViewBag.IdTipoRevision = item.IdTipoRevision;
                    ViewBag.AutoEva = item.TipoCalif;
                    ViewBag.FechaIni = item.FechaInicio;
                    ViewBag.FechaFin = item.FechaFin;
                    ViewBag.Comentarios = item.ComentariosRechazo;

                }

                foreach (var item in lstObjetivos)
                {
                    ViewBag.AutoEva = item.TipoCalif;
                    //Obtiene la suma de los pesos
                    valor_nuevo = item.Peso + valor_nuevo;
                    if (item.Peso <= 9)
                    {
                        valorpeso = decimal.Parse("0.0" + item.Peso);
                    }
                    else
                    {
                        valorpeso = decimal.Parse("0." + item.Peso);
                    }
                    //Obtiene el promedio de la calificacion de colaborador
                    if (item.TipoCalif == 1) // solo si el colaborador puede autoevaluarse
                    {

                        valormultiplicado = item.CalificacionPropia * valorpeso;
                        Resultado += valormultiplicado;
                    }
                    //Obtiene el estatus del colaborador
                    ViewBag.Estatus = item.Estatus;
                    //Obtiene el promedio de la calificacion del jefe 
                    if (item.CalificacionJefe != "")
                    {
                        valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                        ResultJefe += valormultiplicado;
                    }
                    //Obtiene si tiene actividad
                    ViewBag.Actividades = item.Actividades;

                }
                if (Resultado != 0)// solo si el colaborador se puede autoevaluar
                {
                    if (Resultado.ToString().Contains(".00"))
                    {
                        valorsindecimal = Resultado.ToString("G0");
                        ViewBag.Calificacion = valorsindecimal;
                    }
                    else
                    {
                        ViewBag.Calificacion = Resultado;
                    }
                }
                if (ResultJefe.ToString().Contains(".00"))
                {
                    valorsindecimal = ResultJefe.ToString("G0");
                    ViewBag.CalJefe = valorsindecimal;
                }
                else
                {
                    ViewBag.CalJefe = ResultJefe;
                }

                ViewBag.Suma = valor_nuevo;

                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        view = RenderHelper.PartialView(this, "_List", lstObjetivos),
                        Result = Result,

                    }

                };

            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }

        }

        //cambio para bono
        [HttpPost]
        public ActionResult UpdColaboradores(string NumEmpleado, string NumEmpleadoJefe, string EvaluacionId, string ComentariosGenerales, string Action, Nullable<decimal> CalJefe, Nullable<int> idPeriodo, Nullable<decimal> Bono)
        {

            try
            {
                string Result = string.Empty;
                int Bloqueo = 0;
                string UserId = Session["UsuarioId_Interno"].ToString();
                string EstatusFinal = string.Empty;
                var validado = 0;
                var validado1 = 0;
                ViewBag.busqueda = 1;
                ViewBag.Entra = 1;
                ViewBag.EntraColap = 1;
                ViewData["GroupIDModel"] = NumEmpleado;


                UIObjetivos servicio = new UIObjetivos();
                UIActividades servAct = new UIActividades();

                Result = servicio.UpdateListadoColb(int.Parse(Action), int.Parse(NumEmpleado), int.Parse(EvaluacionId), ComentariosGenerales, CalJefe, idPeriodo, Bono);
                Bloqueo = int.Parse(servicio.ObtenerBloqueoCalob(NumEmpleado, int.Parse(EvaluacionId)));



                if (int.Parse(Action) == 1)
                {
                    List<ObjetivosUIModel> lstObjetivos = new List<ObjetivosUIModel>();
                    lstObjetivos = servicio.ObtenerObjetivos(int.Parse(NumEmpleado), int.Parse(EvaluacionId), null, 0).ToList();
                    int valor_nuevo = 0;
                    decimal valorpeso = 0;
                    decimal valormultiplicado = 0;
                    decimal Resultado = 0;
                    decimal ResultJefe = 0;
                    string valorsindecimal = "";
                    List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
                    lstempleado = servicio.ObtenerEmpleado(int.Parse(NumEmpleado)).Where(x => x.EvaluacionId == int.Parse(EvaluacionId)).ToList();
                    foreach (var item in lstempleado)
                    {
                        //Obtengo las Actividades
                        ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                        ViewBag.EstatusEvaluacion = item.EstatusEva;
                        ViewBag.IdTipoRevision = item.IdTipoRevision; // no tendra Calificacion si es 1
                        ViewBag.AutoEva = item.TipoCalif;
                        ViewBag.FechaIni = item.FechaInicio;
                        ViewBag.FechaFin = item.FechaFin;

                    }
                    foreach (var item in lstObjetivos)
                    {

                        ViewBag.AutoEva = item.TipoCalif;
                        //Obtiene la suma de los pesos
                        valor_nuevo = item.Peso + valor_nuevo;
                        if (item.Peso <= 9)
                        {
                            valorpeso = decimal.Parse("0.0" + item.Peso);
                        }
                        else
                        {
                            valorpeso = decimal.Parse("0." + item.Peso);
                        }
                        //Obtiene el promedio de la calificacion de colaborador
                        if (item.TipoCalif == 1) // solo si el colaborador puede autoevaluarse
                        {

                            valormultiplicado = item.CalificacionPropia * valorpeso;
                            Resultado += valormultiplicado;
                        }
                        //Obtiene el estatus del colaborador
                        ViewBag.Estatus = item.Estatus;
                        //Obtiene el promedio de la calificacion del jefe 
                        if (item.CalificacionJefe != "")
                        {
                            valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                            ResultJefe += valormultiplicado;
                        }


                        item.SubActividadesCont = servAct.ObtieneSubActividades(0, item.ObjetivoId, 0, 0);
                    }

                    if (Resultado != 0)// solo si el colaborador se puede autoevaluar
                    {
                        if (Resultado.ToString().Contains(".00"))
                        {
                            valorsindecimal = Resultado.ToString("G0");
                            ViewBag.Calificacion = valorsindecimal;
                        }
                        else
                        {
                            ViewBag.Calificacion = Resultado;
                        }
                    }
                    //if (ResultJefe.ToString().Contains(".00"))
                    //{
                    //    valorsindecimal = ResultJefe.ToString("G0");
                    //    ViewBag.CalJefe = valorsindecimal;
                    //}
                    //else
                    //{
                    ViewBag.CalJefe = ResultJefe;
                    //}

                    ViewBag.Suma = valor_nuevo;
                    ViewBag.NumeroEmpleado = NumEmpleado;
                    ViewBag.EvaluacionId = EvaluacionId;
                    return new JsonResult()
                    {
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                        Data = new
                        {
                            view = RenderHelper.PartialView(this, "_List", lstObjetivos),
                            Result = Result

                        }

                    };
                }
                else
                {
                    List<SubObjetivosPeriodoUIModel> menu = new List<SubObjetivosPeriodoUIModel>();

                    menu = servicio.ObtieneSubObjetivosPeriodo(int.Parse(NumEmpleado), int.Parse(EvaluacionId));
                    foreach (var item in menu)
                    {
                        ViewBag.Compesacion = item.Compensacion;
                        ViewBag.IdTipoRevision = item.IdTipoRevision;
                    }
                    //List<EvaluacionDetalleUIModel> lstColaboradores = new List<EvaluacionDetalleUIModel>();
                    //lstColaboradores = servicio.ObtenerListaColaboradores(int.Parse(NumEmpleadoJefe), int.Parse(EvaluacionId)).ToList();
                    List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
                    lstempleado = servicio.ObtenerEmpleado(int.Parse(NumEmpleado)).Where(x => x.EvaluacionId == int.Parse(EvaluacionId)).ToList();
                    foreach (var item in lstempleado)
                    {
                        //Obtengo las Actividades
                        ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                        ViewBag.EstatusEvaluacion = item.EstatusEva;

                    }

                    List<EvaluacionDetalleUIModel> lstColaboradores = new List<EvaluacionDetalleUIModel>();
                    lstColaboradores = servicio.ObtenerListaColaboradores(int.Parse(NumEmpleadoJefe), int.Parse(EvaluacionId)).ToList();
                    foreach (var item in lstColaboradores)
                    {
                        if (item.IdComportamientoEval == 6)
                        {
                            ViewBag.Operativo = 1;
                        }


                    }


                    return new JsonResult()
                    {
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                        Data = new
                        {
                            error = validado
                        ,
                            error1 = validado1
                        ,
                            view = RenderHelper.PartialView(this, "_ListColaboradores", lstColaboradores)
                        ,
                            Bloqueo = Bloqueo
                        ,
                            Id_Elemento = NumEmpleado

                        ,
                            Action = Action

                        ,
                            Result = Result

                        ,
                            EstatusFinal = ViewBag.EstatusEvaluacion


                        }

                    };
                }

            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }

        }

        //cambio para bono
        [HttpPost]
        public ActionResult UpdateListadoColbTrimestralPm(string NumEmpleado, string NumEmpleadoJefe, string EvaluacionId, Nullable<decimal> CalJefe, Nullable<int> idPeriodo, Nullable<decimal> Bono, int Puntualidad,int Asistencia, int Desempeño, int Herramientas)
        {

            try
            {
                string Result = string.Empty;
                int Bloqueo = 0;
                string UserId = Session["UsuarioId_Interno"].ToString();
                string EstatusFinal = string.Empty;
                var validado = 0;
                var validado1 = 0;
                ViewBag.busqueda = 1;
                ViewBag.Entra = 1;
                ViewBag.EntraColap = 1;
                ViewData["GroupIDModel"] = NumEmpleado;


                UIObjetivos servicio = new UIObjetivos();
                UIActividades servAct = new UIActividades();

                Result = servicio.UpdateListadoColbTrimestralPm(int.Parse(NumEmpleado), int.Parse(EvaluacionId), CalJefe, idPeriodo, Bono,Puntualidad,Asistencia,Desempeño,Herramientas);
                Bloqueo = int.Parse(servicio.ObtenerBloqueoCalob(NumEmpleado, int.Parse(EvaluacionId)));



                    List<SubObjetivosPeriodoUIModel> menu = new List<SubObjetivosPeriodoUIModel>();

                    menu = servicio.ObtieneSubObjetivosPeriodo(int.Parse(NumEmpleado), int.Parse(EvaluacionId));
                    foreach (var item in menu)
                    {
                        ViewBag.Compesacion = item.Compensacion;
                        ViewBag.IdTipoRevision = item.IdTipoRevision;
                    }
                    //List<EvaluacionDetalleUIModel> lstColaboradores = new List<EvaluacionDetalleUIModel>();
                    //lstColaboradores = servicio.ObtenerListaColaboradores(int.Parse(NumEmpleadoJefe), int.Parse(EvaluacionId)).ToList();
                    List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
                    lstempleado = servicio.ObtenerEmpleado(int.Parse(NumEmpleado)).Where(x => x.EvaluacionId == int.Parse(EvaluacionId)).ToList();
                    foreach (var item in lstempleado)
                    {
                        //Obtengo las Actividades
                        ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                        ViewBag.EstatusEvaluacion = item.EstatusEva;

                    }

                    List<EvaluacionDetalleUIModel> lstColaboradores = new List<EvaluacionDetalleUIModel>();
                    lstColaboradores = servicio.ObtenerListaColaboradores(int.Parse(NumEmpleadoJefe), int.Parse(EvaluacionId)).ToList();
                    foreach (var item in lstColaboradores)
                    {
                        if (item.IdComportamientoEval == 6)
                        {
                            ViewBag.Operativo = 1;
                        }


                    }


                    return new JsonResult()
                    {
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                        Data = new
                        {
                            error = validado
                        ,
                            error1 = validado1
                        ,
                            view = RenderHelper.PartialView(this, "_ListColaboradores", lstColaboradores)
                        ,
                            Bloqueo = Bloqueo
                        ,
                            Id_Elemento = NumEmpleado

                        ,
                            Action = 3

                        ,
                            Result = Result

                        ,
                            EstatusFinal = ViewBag.EstatusEvaluacion


                        }

                    };
                

            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }

        }



        public void CargaPesos()
        {

            List<SelectListItem> lstPeso = new List<SelectListItem>();

            lstPeso.Add(new SelectListItem() { Text = "Seleccionar", Value = " " });

            //for (int i = 5; i <= 100; i += 5)
            //{

            //    lstPeso.Add(new SelectListItem() { Text = i.ToString(), Value = i.ToString() });

            //}

            for (int i = 1; i <= 100; i += 1)
            {

                lstPeso.Add(new SelectListItem() { Text = i.ToString(), Value = i.ToString() });

            }


            ViewBag.UPeso = lstPeso;

        }

        public void CargaAutoEval()
        {

            List<SelectListItem> lstAutoEval = new List<SelectListItem>();

            lstAutoEval.Add(new SelectListItem() { Text = "Seleccionar", Value = " " });

            for (int i = 5; i <= 100; i += 5)
            {

                lstAutoEval.Add(new SelectListItem() { Text = i.ToString(), Value = i.ToString() });

            }


            ViewBag.UAutoEval = lstAutoEval;

        }

        public void CargaCalif()
        {

            List<SelectListItem> lstCalif = new List<SelectListItem>();

            lstCalif.Add(new SelectListItem() { Text = "Seleccionar", Value = " " });

            for (int i = 5; i <= 100; i += 5)
            {

                lstCalif.Add(new SelectListItem() { Text = i.ToString(), Value = i.ToString() });

            }


            ViewBag.UCalif = lstCalif;

        }


        private void LlenaEvaluadores(int NumEmpleado)
        {
            //Combo Evaluaciones
            UIObjetivos Evaluadores = new UIObjetivos();
            List<EvaluadoresUImodel> lstEvaluadores = Evaluadores.ObtenerEvaluadores_Jefes(NumEmpleado);
            IEnumerable<SelectListItem> itemsEvaluadores = lstEvaluadores.Select(c => new SelectListItem
            {
                Value = c.EvaluadorID.ToString(),
                Text = c.NombreEvaluador

            });
            ViewBag.Evaluadores = itemsEvaluadores;

        }

        [HttpPost]
        public ActionResult LoadSubPeriodos(int Id_Elemento = 0, int EvaluacionId = 0, int EstatusObjId = 0)
        {

            try
            {
                UIObjetivos servicio = new UIObjetivos();
                var validado = 0;
                var validado1 = 0;
                ViewBag.busqueda = 1;
                ViewBag.Entra = 1;
                ViewBag.EntraColap = 1;
                ViewData["GroupIDModel"] = Id_Elemento;
                ViewBag.EvaluacionId = EvaluacionId;
                ViewBag.EstatusObj = EstatusObjId;


                List<SubObjetivosPeriodoUIModel> menu = new List<SubObjetivosPeriodoUIModel>();

                menu = servicio.ObtieneSubObjetivosPeriodo(Id_Elemento, EvaluacionId);
                foreach (var item in menu)
                {
                    ViewBag.Compesacion = item.Compensacion;
                    ViewBag.IdTipoRevision = item.IdTipoRevision;
                    ViewBag.TipoEval = item.tipo_evaluacion;
                }

                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        error = validado
                        ,
                        error1 = validado1
                        ,
                        view = RenderHelper.PartialView(this, "_ObtenerPeriodosRows", menu)
                        ,
                        Id_Elemento = Id_Elemento

                    }

                };
            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }

        }

        public PartialViewResult _ObtenerPeriodosRows(int Id_Elemento)
        {

            //UIActividades servicio = new UIActividades();
            //List<SubActividadesUIModel> menu = new List<SubActividadesUIModel>();
            //menu = servicio.ObtieneSubActividades(0, Id_Objetivo, 0);


            return PartialView("_ObtenerPeriodosRows");
        }

        [HttpGet]
        [DeleteFileAttribute]
        public FileResult DescargarManual()
        {


            string path = AppDomain.CurrentDomain.BaseDirectory + "Archivo_Objetivos/";
            byte[] fileBytes = System.IO.File.ReadAllBytes(path + "objetivos-SMART.pdf");
            string fileName = "Formato Objetivos.pdf";
            return File(fileBytes, "application/pdf", fileName);

            //byte[] fileBytes = System.IO.File.ReadAllBytes(ruta);
            //string fileName = "myfile.ext";
            //return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);

        }

        [HttpPost]
        public JsonResult MandarMensajeRechazo(int NumEmpleado, int EvaluacionId, string Observaciones)
        {
            string Result = string.Empty;
            UIObjetivos servicio = new UIObjetivos();
            Result = servicio.MandarMensajeCancel(NumEmpleado, EvaluacionId, Observaciones);

            return new JsonResult()
            {
                Data = new
                {
                    success = true,
                    Result = Result,

                },
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
        }

        [HttpPost]
        public ActionResult AutorizadoEmpleados(string EvaluacionId, string[] EmpleadosIds)
        {
            try
            {
                UIObjetivos servicio = new UIObjetivos();
                string idEmpleados = string.Join(",", EmpleadosIds);

                string Result = string.Empty;
                Result = servicio.AutorizadoEmpleados(int.Parse(EvaluacionId), idEmpleados);


                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {

                        Result = Result,

                    }

                };
            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }
        }

        public ActionResult MostrarManual()
        {
            return View();
        }

        public ActionResult ByteConverter()
        {
            string path = AppDomain.CurrentDomain.BaseDirectory + "Archivo_Objetivos/objetivos-SMART.pdf";
            //byte[] fileBytes = System.IO.File.ReadAllBytes(path + "objetivos-SMART.pdf");
            ////byte[] pdf = db.MiTabla.Where(r => r.Id == id).Single().MiColumna;
            //var stream = new MemoryStream(fileBytes);
            //return File("objetivos-SMART.pdf", "application/pdf");
            FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            return File(fs, "application/pdf");
        }

        public ActionResult ByteConverterManualCalif()
        {
            string path = AppDomain.CurrentDomain.BaseDirectory + "Archivo_Objetivos/ABC_Formula.pdf";
            //FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            //return File(fs, "application/pdf");
            //byte[] fileBytes = System.IO.File.ReadAllBytes(path);
            //byte[] pdf = db.MiTabla.Where(r => r.Id == id).Single().MiColumna;
            //FileStream fs = new FileStream(stream, FileMode.Open, FileAccess.Read);
            //return File(stream, "application/pdf");
            FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            return File(fs, "application/pdf");
        }

        [HttpPost]
        public JsonResult ObtenerJustificacionesJefe(int Periodo, int EvaluacionId, int NumEmpleado, int ObjetivoId)
        {

            List<SubActividadesUIModel> lstActividades = new List<SubActividadesUIModel>();
            UIActividades objAct = new UIActividades();
            string DescripcionJusti = string.Empty;
            int Calificacion = 0;
            string Observaciones = string.Empty;
            int AutoEval = 0;
            lstActividades = objAct.ObtieneSubActividades(0, ObjetivoId, Periodo, 0).Where(x => x.PeriodoId == Periodo).ToList();
            foreach (var item in lstActividades)
            {
                if (item.Descripcion != "")
                {
                    DescripcionJusti = item.Descripcion;
                }
                if (item.Observaciones != "")
                {
                    Observaciones = item.Observaciones;
                }

                if (item.Calificacion != 0)
                {
                    item.Calificacion = Calificacion;
                }

                if (item.AutoEval != 0)
                {
                    item.AutoEval = AutoEval;
                }
            }

            return new JsonResult()
            {
                Data = new
                {
                    success = true,
                    Descripcion = DescripcionJusti,
                    ObservacionesJefe = Observaciones,
                    CalificacionJefe = Calificacion,
                    AutoEvaluacion = AutoEval

                },

                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };

        }

        [HttpPost]
        public JsonResult MandarMensaAutoEval(int NumEmpleado, int EvaluacionId)
        {
            string Result = string.Empty;
            UIObjetivos servicio = new UIObjetivos();
            Result = servicio.MandarMensaAutoEval(NumEmpleado, EvaluacionId);

            return new JsonResult()
            {
                Data = new
                {
                    success = true,
                    Result = Result,

                },
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
        }

        //CalificacionRango
        [HttpPost]
        public JsonResult AddUpdCalificacionRango(int EvaluacionId, int NumJefe, int Numempleado, decimal Promedio, decimal PromedioComp, string Rango, decimal PromedioObj, int Idcomportamiento, string[] Respuesta_Array, string Respuesta_1, string[] Respuesta_ArrayObjetivo)
        {

            string Result = string.Empty;



            UIObjetivos servicio = new UIObjetivos();
            UIActividades servAct = new UIActividades();
            List<ComportamientoResEval> lstresp = new List<ComportamientoResEval>();
            List<ObjetivosResEval> lstrespObj = new List<ObjetivosResEval>();


            if (Respuesta_Array != null)
            {
                for (int i = 0; i < Respuesta_Array.Length; i++)
                {
                    lstresp.Add(new ComportamientoResEval { IdComportamiento = Idcomportamiento, IdPregunta = i + 1, Respuesta = int.Parse(Respuesta_Array[i].ToString()) });

                }
            }
            if (Respuesta_1 != "")
            {
                string[] valor = Respuesta_1.Split(',');
                for (int i = 0; i < valor.Length; i++)
                {
                    lstresp.Add(new ComportamientoResEval { IdComportamiento = Idcomportamiento, IdPregunta = i + 1, Respuesta = int.Parse(valor[i].ToString()) });

                }
            }
            if (Respuesta_ArrayObjetivo != null)
            {
                for (int i = 0; i < Respuesta_ArrayObjetivo.Length; i++)
                {
                    string[] valor = Respuesta_ArrayObjetivo[i].ToString().Split(',');


                    lstrespObj.Add(new ObjetivosResEval { ObjetoId = int.Parse(valor[0].ToString()), Calificacion_Jefe = decimal.Parse(valor[1].ToString()), ComentariosJefe = valor[2].ToString() });

                }

            }


            Result = servicio.AddUpdCalificacionRango(EvaluacionId, NumJefe, Numempleado, Promedio, PromedioComp, Rango, PromedioObj, Idcomportamiento, lstresp, lstrespObj);


            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {

                    Result = Result

                }

            };


        }

        //CalificacionRango
        [HttpPost]
        public JsonResult ObtenerNumRango(string Rango, int EvaluacionId, int NumJefe)
        {

            int ResultCont = 0;
            List<RangoCalif> listRango = new List<RangoCalif>();

            UIObjetivos servicio = new UIObjetivos();
            UIActividades servAct = new UIActividades();

            listRango = servicio.ObtenerColabRango(Rango, EvaluacionId, NumJefe);
            ResultCont = listRango.Count();


            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {

                    Result = ResultCont

                }

            };


        }

        [HttpGet]
        [DeleteFileAttribute]
        public ActionResult DowloadFiles(string Archivo)
        {
            byte[] fileBytes;


            byte[] decryted = Convert.FromBase64String(Archivo);
            string resultfinal = System.Text.Encoding.Unicode.GetString(decryted);


            string[] path = Archivo.Split('\\');


            fileBytes = System.IO.File.ReadAllBytes(resultfinal);

            if (fileBytes == null)
            {
                ViewBag.Error = "No se descargo correctamente";
            }

            //MutipleFileDownload obj = new MutipleFileDownload();
            // fileBytes = obj.GetFilename(Archivo);
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, resultfinal.TrimEnd());


        }

        #region Medicion
        public ActionResult ObtenerMedicion(int Tipo = 2)
        {

            try
            {
                Session["Tipo"] = Tipo;

                //Obtiene los valores del Empleado
                int NumeroEmpleado = int.Parse(Session["NoEmp"].ToString());
                LlenaEvaluaciones(NumeroEmpleado, Tipo);
                UIObjetivos obj = new UIObjetivos();
                EvaluacionDetalleUIModel Empleados = new EvaluacionDetalleUIModel();
                List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
                lstempleado = obj.ObtenerEmpleado(NumeroEmpleado);
                Empleados = lstempleado.FirstOrDefault();

                return View(Empleados);
            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }


        }
        public JsonResult _LLenaEvaluador1(int EvaluacionId)
        {
            UIObjetivos Objetivos = new UIObjetivos();
            int Tipo = int.Parse(Session["Tipo"].ToString());
            int NumeroEmpleado = int.Parse(Session["NoEmp"].ToString());
            List<EvaluacionUIModel> LstEv1 = Objetivos.ObtenerEvaluacion(NumeroEmpleado, Tipo).Where(x => x.EvaluacionId == EvaluacionId).ToList();

            IEnumerable<SelectListItem> itemEv1 = LstEv1.Select(c => new SelectListItem
            {
                Value = c.iEval1.ToString(),
                Text = c.Evaluador1

            });
            ViewBag.Evaluador1 = itemEv1;

            return Json(itemEv1, JsonRequestBehavior.AllowGet);

        }
        public JsonResult _LLenaEvaluador2(int EvaluacionId)
        {
            UIObjetivos Objetivos = new UIObjetivos();
            int NumeroEmpleado = int.Parse(Session["NoEmp"].ToString());
            int Tipo = int.Parse(Session["Tipo"].ToString());
            List<EvaluacionUIModel> LstEv2 = Objetivos.ObtenerEvaluacion(NumeroEmpleado, Tipo).Where(x => x.EvaluacionId == EvaluacionId).ToList();

            IEnumerable<SelectListItem> itemEv2 = LstEv2.Select(c => new SelectListItem
            {
                Value = c.iEval2.ToString(),
                Text = c.Evaluador2

            });
            ViewBag.Evaluador1 = itemEv2;

            return Json(itemEv2, JsonRequestBehavior.AllowGet);

        }
        public PartialViewResult _ListMedicion(string EvaluacionId)
        {
            ViewBag.EvaluacionId = EvaluacionId;
            UIObjetivos servicio = new UIObjetivos();
            List<ObjetivosMedicionUIModel> lstObjetivosMed = new List<ObjetivosMedicionUIModel>();
            lstObjetivosMed = servicio.ObtenerObjetivoMedicion(int.Parse(EvaluacionId)).ToList();
            int valor_nuevo = 0;

            foreach (var item in lstObjetivosMed)
            {
                //Obtiene la suma de los pesos 
                valor_nuevo = item.Peso + valor_nuevo;

            }


            ViewBag.Suma = valor_nuevo;
            return PartialView("_ListMedicion", lstObjetivosMed);

        }
        public PartialViewResult _CreateMed(int EvaluacionId)
        {
            ObjetivosMedicionUIModel objetivos = new ObjetivosMedicionUIModel();
            CargaPesos();
            ObtenerTipoObjetivo();
            int Tipo = int.Parse(Session["Tipo"].ToString());
            LLenarEvaluadoresCombo(Tipo, EvaluacionId);
            ViewBag.EvaluacionId = EvaluacionId;
            return PartialView("_CreateMed", objetivos);
        }
        public PartialViewResult _EditMEd(int EvaluacionId, int NumEmpleado, int ObjetivoMedId)
        {
            List<ObjetivosMedicionUIModel> lstObjetivosMed = new List<ObjetivosMedicionUIModel>();
            ViewBag.EvaluacionId = EvaluacionId;
            ViewBag.NumEmpleado = NumEmpleado;
            ViewBag.ObjetivoMedId = ObjetivoMedId;
            int Tipo = int.Parse(Session["Tipo"].ToString());
            //ViewBag.Suma = Suma;
            CargaPesos();
            ObtenerTipoObjetivo();
            LLenarEvaluadoresCombo(Tipo, EvaluacionId);
            ObjetivosMedicionUIModel ObjetivosMed = new ObjetivosMedicionUIModel();
            UIObjetivos servicio = new UIObjetivos();
            lstObjetivosMed = servicio.ObtenerObjetivoMedicion(EvaluacionId).Where(x => x.ObjetivoMedId == ObjetivoMedId).ToList();
            ObjetivosMed = lstObjetivosMed.FirstOrDefault();
            return PartialView("_EditMEd", ObjetivosMed);
        }
        public PartialViewResult _DeleteMEd(int EvaluacionId, int NumEmpleado, int ObjetivoMedId)
        {
            List<ObjetivosMedicionUIModel> lstObjetivosMed = new List<ObjetivosMedicionUIModel>();
            ViewBag.EvaluacionId = EvaluacionId;
            ViewBag.NumEmpleado = NumEmpleado;
            ViewBag.ObjetivoMedId = ObjetivoMedId;
            int Tipo = int.Parse(Session["Tipo"].ToString());
            CargaPesos();
            ObtenerTipoObjetivo();
            LLenarEvaluadoresCombo(Tipo, EvaluacionId);
            ObjetivosMedicionUIModel ObjetivosMed = new ObjetivosMedicionUIModel();
            UIObjetivos servicio = new UIObjetivos();
            lstObjetivosMed = servicio.ObtenerObjetivoMedicion(EvaluacionId).Where(x => x.ObjetivoMedId == ObjetivoMedId).ToList();
            ObjetivosMed = lstObjetivosMed.FirstOrDefault();
            return PartialView("_DeleteMEd", ObjetivosMed);

        }
        public ActionResult ObtenerIndexMed(int Tipo = 2)
        {
            try
            {
                LlenaArea(Tipo);
                LlenaCombos();
                int NumeroEmpleado = int.Parse(Session["NoEmp"].ToString());
                LlenaEvaluaciones(NumeroEmpleado, Tipo);
                return View();
            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }


        }
        public PartialViewResult _ListColaboradoresMed(int EvaluacionId, string Id_Area, string Id_Depto)
        {
            UIObjetivos servicio = new UIObjetivos();
            List<MedicionEmpleadosUIModel> lstColabMed = new List<MedicionEmpleadosUIModel>();
            lstColabMed = servicio.ObtenerMedicionEmpleados(EvaluacionId, Id_Area, Id_Depto).ToList();
            return PartialView("_ListColaboradoresMed", lstColabMed);
        }

        [HttpPost]
        public ActionResult AgregarObjetivosMed(string Descripcion, string EvaluacionId, string Como, string Medicion, string Peso, string TipoEval, string NumSupevisor, string TipoCal, string TipoObj, string FechaCumpl)
        {

            try
            {
                string Result = string.Empty;
                UIObjetivos servicio = new UIObjetivos();
                List<ObjetivosMedicionUIModel> lstObjetivosMed = new List<ObjetivosMedicionUIModel>();
                //int NumeroEmpleado = int.Parse(Session["NoEmp"].ToString());
                string Userid = Session["UsuarioId_Interno"].ToString();

                Result = servicio.ObjetivosMedicionCRUD(1, 0, int.Parse(EvaluacionId), Descripcion, Como, Medicion, int.Parse(Peso), int.Parse(NumSupevisor), TipoEval, int.Parse(TipoCal), TipoObj, FechaCumpl);


                ViewBag.NumeroEmpleado = NumSupevisor;
                ViewBag.EvaluacionId = EvaluacionId;

                lstObjetivosMed = servicio.ObtenerObjetivoMedicion(int.Parse(EvaluacionId)).ToList();


                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        view = RenderHelper.PartialView(this, "_ListMedicion", lstObjetivosMed),
                        Result = Result,

                    }

                };
            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }


        }

        [HttpPost]
        public ActionResult EditarObjetivosMed(string Descripcion, string ObjetivoMedId, string EvaluacionId, string Como, string Medicion, string Peso, string TipoEval, string NumSupevisor, string TipoCal, string TipoObj, string FechaCumpl)
        {

            try
            {
                string Result = string.Empty;
                UIObjetivos servicio = new UIObjetivos();
                List<ObjetivosMedicionUIModel> lstObjetivosMed = new List<ObjetivosMedicionUIModel>();
                //int NumeroEmpleado = int.Parse(Session["NoEmp"].ToString());
                string Userid = Session["UsuarioId_Interno"].ToString();
                int valor_nuevo = 0;
                Result = servicio.ObjetivosMedicionCRUD(3, int.Parse(ObjetivoMedId), int.Parse(EvaluacionId), Descripcion, Como, Medicion, int.Parse(Peso), int.Parse(NumSupevisor), TipoEval, int.Parse(TipoCal), TipoObj, FechaCumpl);


                ViewBag.NumeroEmpleado = NumSupevisor;
                ViewBag.EvaluacionId = EvaluacionId;

                lstObjetivosMed = servicio.ObtenerObjetivoMedicion(int.Parse(EvaluacionId)).ToList();

                foreach (var item in lstObjetivosMed)
                {
                    //Obtiene la suma de los pesos 
                    valor_nuevo = item.Peso + valor_nuevo;

                }


                ViewBag.Suma = valor_nuevo;


                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        view = RenderHelper.PartialView(this, "_ListMedicion", lstObjetivosMed),
                        Result = Result,

                    }

                };
            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }

        }

        [HttpPost]
        public ActionResult EliminarObjetivosMed(string Descripcion, string ObjetivoMedId, string EvaluacionId, string Como, string Medicion, string Peso, string TipoEval, string NumSupevisor, string TipoCal, string TipoObj, string FechaCumpl)
        {
            try
            {
                string Result = string.Empty;
                UIObjetivos servicio = new UIObjetivos();
                List<ObjetivosMedicionUIModel> lstObjetivosMed = new List<ObjetivosMedicionUIModel>();
                //int NumeroEmpleado = int.Parse(Session["NoEmp"].ToString());
                string Userid = Session["UsuarioId_Interno"].ToString();
                int valor_nuevo = 0;

                Result = servicio.ObjetivosMedicionCRUD(2, int.Parse(ObjetivoMedId), int.Parse(EvaluacionId), Descripcion, Como, Medicion, int.Parse(Peso), int.Parse(NumSupevisor), TipoEval, int.Parse(TipoCal), TipoObj, FechaCumpl);


                ViewBag.NumeroEmpleado = NumSupevisor;
                ViewBag.EvaluacionId = EvaluacionId;

                lstObjetivosMed = servicio.ObtenerObjetivoMedicion(int.Parse(EvaluacionId)).ToList();


                foreach (var item in lstObjetivosMed)
                {
                    //Obtiene la suma de los pesos 
                    valor_nuevo = item.Peso + valor_nuevo;

                }


                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        view = RenderHelper.PartialView(this, "_ListMedicion", lstObjetivosMed),
                        Result = Result,

                    }

                };

            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }


        }

        public PartialViewResult _ObtenerTodosColaboradores(int EvaluacionId)
        {
            LlenaCombos();
            ViewBag.EvaluacionId = EvaluacionId;
            return PartialView("_ObtenerTodosColaboradores");
        }

        public JsonResult _LLenaDepto(string AreaId)
        {
            UIObjetivos Objetivos = new UIObjetivos();
            List<DeptoUImodel> LstsDeptos = Objetivos.ObtenerDepto().Where(x => x.Id_Area == AreaId).ToList();
            IEnumerable<SelectListItem> itemsDepto = LstsDeptos.Select(c => new SelectListItem
            {
                Value = c.Id_Depto.ToString(),
                Text = c.Departamento

            });
            ViewBag.Depto = itemsDepto;
            return Json(itemsDepto, JsonRequestBehavior.AllowGet);

        }

        public PartialViewResult _LisTodosColab(string idArea, string idDepto, int EvaluacionId)
        {

            UIObjetivos servicio = new UIObjetivos();
            ViewBag.EvaluacionId = EvaluacionId;
            List<EvaluacionDetalleUIModel> lstColab = new List<EvaluacionDetalleUIModel>();
            lstColab = servicio.ObtenerTodosColaboradores(idArea, idDepto, EvaluacionId).ToList();
            return PartialView("_LisTodosColab", lstColab);


        }
        private void LlenaArea(int Tipo)
        {

            //Combo Areas
            UIObjetivos Objetivos = new UIObjetivos();
            List<AreaUImodel> LstsArea = Objetivos.ObtenerArea(Tipo);
            IEnumerable<SelectListItem> itemsArea = LstsArea.Select(c => new SelectListItem
            {
                Value = c.Id_Area.ToString(),
                Text = c.Area

            });
            ViewBag.Areas = itemsArea;
        }

        private void LlenaCombos()
        {

            UIObjetivos Objetivos = new UIObjetivos();

            //Combo Deptos

            List<DeptoUImodel> LstsDeptos = Objetivos.ObtenerDepto();
            IEnumerable<SelectListItem> itemsDepto = LstsDeptos.Select(c => new SelectListItem
            {
                Value = c.Id_Depto.ToString(),
                Text = c.Departamento

            });
            ViewBag.Depto = itemsDepto;

        }
        public void ObtenerTipoObjetivo()
        {
            UIObjetivos Objetivos = new UIObjetivos();
            List<TipoObjetivoUImodel> LstsTipoObj = Objetivos.ObtenerTipoObjetivo();
            IEnumerable<SelectListItem> itemsTipoObj = LstsTipoObj.Select(c => new SelectListItem
            {
                Value = c.IdTipoObjetivo.ToString(),
                Text = c.Descripcion

            });
            ViewBag.TipoObj = itemsTipoObj;
        }
        private void LLenarEvaluadoresCombo(int Tipo, int EvaluacionId)
        {
            int NumeroEmpleado = int.Parse(Session["NoEmp"].ToString());
            UIObjetivos servicio = new UIObjetivos();
            List<EvaluacionUIModel> lstObjetivosMed = new List<EvaluacionUIModel>();
            lstObjetivosMed = servicio.ObtenerEvaluacion(NumeroEmpleado, Tipo).ToList().Where(x => x.EvaluacionId == EvaluacionId).ToList();

            List<SelectListItem> lstEvCmbo = new List<SelectListItem>();
            foreach (var item in lstObjetivosMed)
            {
                lstEvCmbo.Add(new SelectListItem() { Text = "Seleccionar", Value = " " });
                lstEvCmbo.Add(new SelectListItem() { Text = item.NombreTipoEval1, Value = item.iEval1.ToString() });
                lstEvCmbo.Add(new SelectListItem() { Text = item.NombreTipoEval2, Value = item.iEval2.ToString() });
                lstEvCmbo.Add(new SelectListItem() { Text = item.NombreRH, Value = item.iRH.ToString() });

            }


            ViewBag.UEvComb = lstEvCmbo;

        }

        [HttpPost]
        public ActionResult InsertMedEmpleados(string EvaluacionId, string[] EmpleadosIds)
        {
            try
            {
                UIObjetivos servicio = new UIObjetivos();
                string idEmpleados = string.Join(",", EmpleadosIds);

                string Result = string.Empty;
                Result = servicio.InsertEmpledosMed(int.Parse(EvaluacionId), idEmpleados);


                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {

                        Result = Result,

                    }

                };
            }
            catch (Exception ex)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });

            }
        }

        [HttpPost]
        public ActionResult InsertObjetivosMed(string EvaluacionId)
        {
            try
            {
                UIObjetivos servicio = new UIObjetivos();
                List<ObjetivosMedicionUIModel> lstObjetivosMed = new List<ObjetivosMedicionUIModel>();
                string Result = string.Empty;
                Result = servicio.InsertObjetivosMed(int.Parse(EvaluacionId));
                ViewBag.EvaluacionId = EvaluacionId;
                int valor_nuevo = 0;

                lstObjetivosMed = servicio.ObtenerObjetivoMedicion(int.Parse(EvaluacionId)).ToList();

                foreach (var item in lstObjetivosMed)
                {
                    //Obtiene la suma de los pesos 
                    valor_nuevo = item.Peso + valor_nuevo;

                }

                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        view = RenderHelper.PartialView(this, "_ListMedicion", lstObjetivosMed),
                        Result = Result,

                    }

                };
            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }
        }

        private void LlenaPeriodos()
        {
            UIPeriodos Objetivos = new UIPeriodos();
            List<PeriodoUImodel> lstPeriodos = Objetivos.ObtienePeriodo();
            IEnumerable<SelectListItem> itemsPeriodo = lstPeriodos.Select(c => new SelectListItem
            {
                Value = c.idPeriodo.ToString(),
                Text = c.Descripcion

            });
            ViewBag.Periodos = itemsPeriodo;

        }
        //private void LlenaPeriodosMed(int EvaluacionId)
        //{
        //    UIObjetivos Objetivos = new UIObjetivos();
        //    List<PeriodoUImodel> LstPeriodo = Objetivos.ObtenerPeriodo(EvaluacionId, 0);

        //    IEnumerable<SelectListItem> itemPeriodo = LstPeriodo.Select(c => new SelectListItem
        //    {
        //        Value = c.idPeriodo.ToString(),
        //        Text = c.Descripcion
        //    });

        //    ViewBag.Periodos = itemPeriodo;
        //}

        public PartialViewResult _EvaluaActividades(int EvaluacionId, int ObjetivoId, int NumEmpleado, string ObjetivoDesc)
        {

            List<ActividadesUIModel> lstActividades = new List<ActividadesUIModel>();
            ActividadesUIModel Actividades = new ActividadesUIModel();

            LlenaPeriodos();

            ViewBag.ObjetivoText = ObjetivoDesc;
            ViewBag.ObjetivoId = ObjetivoId;

            return PartialView("_EvaluaActividades", lstActividades);
        }

        public PartialViewResult _EvaluaActividadesRows(int Id_Elemento)
        {
            return PartialView("_EvaluaActividadesRows");
        }

        [HttpGet]
        public JsonResult GetActividades(int ObjetivoId, int PeriodoId)
        {

            try
            {
                UIActividades oActividades = new UIActividades();
                UIActividades servicio = new UIActividades();
                List<ActividadesUIModel> lstActividades = new List<ActividadesUIModel>();
                lstActividades = servicio.ObtieneActividades(0, ObjetivoId, PeriodoId, 0).ToList();

                if (lstActividades.Count == 0)
                {
                    return Json(new { Error = "Sin Registros" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var jsonResult = Json(lstActividades, JsonRequestBehavior.AllowGet);
                    jsonResult.MaxJsonLength = int.MaxValue;

                    return jsonResult;
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                return Json(new { Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult ModificaActividades(string ActividadId, string Calificacion, string Comentarios, string ObjetivoDesc, string ObjetivoId, string Avance, string TipoRevision)
        {

            try
            {
                string Result = string.Empty;
                UIActividades servicio = new UIActividades();
                List<ActividadesUIModel> lstActividades = new List<ActividadesUIModel>();

                Result = servicio.ActividadesCRUD(2, int.Parse(ActividadId), 0, 0, "", "", 0, int.Parse(Calificacion), Comentarios, "", 0, int.Parse(Avance), int.Parse(TipoRevision));

                ViewBag.ObjetivoText = ObjetivoDesc;
                ViewBag.ObjetivoId = ObjetivoId;

                LlenaPeriodos();

                lstActividades = servicio.ObtieneActividades(0, int.Parse(ObjetivoId), 0, 0).ToList();


                return PartialView("_EvaluaActividades", lstActividades);
            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }

        }

        [HttpPost]
        public ActionResult LoadSubActividades(int Id_Elemento = 0, int EvaluacionId = 0, int NumEmpleado = 0)
        {
            try
            {
                UIActividades servicio = new UIActividades();
                UIObjetivos objeto = new UIObjetivos();
                var validado = 0;
                var validado1 = 0;
                ViewBag.busqueda = 1;
                ViewBag.Entra = 1;
                ViewBag.EntraColap = 1;
                ViewData["GroupIDModel"] = Id_Elemento;
                ViewBag.EvaluacionId = EvaluacionId;
                ViewBag.NumEmpleado = NumEmpleado;
                ViewBag.ObjetivoId = Id_Elemento;


                List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
                lstempleado = objeto.ObtenerEmpleado(NumEmpleado).Where(x => x.EvaluacionId == EvaluacionId).ToList();
                foreach (var item in lstempleado)
                {
                    //Obtengo las Actividades
                    ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                    ViewBag.EstatusEvaluacion = item.EstatusEva;
                    ViewBag.IdTipoRevision = item.IdTipoRevision; // no tendra AutoEvaluacion si es 1
                    ViewBag.AutoEva = item.TipoCalif;
                    ViewBag.FechaIni = item.FechaInicio;
                    ViewBag.FechaFin = item.FechaFin;
                }

                List<SubActividadesUIModel> menu = new List<SubActividadesUIModel>();

                menu = servicio.ObtieneSubActividades(0, Id_Elemento, 0, 0);
                var model = menu.Where(x => x.ObjetivoId == Id_Elemento);

                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        error = validado
                        ,
                        error1 = validado1
                        ,
                        view = RenderHelper.PartialView(this, "_ObtenerActividadesRows", model)
                        ,
                        Id_Elemento = Id_Elemento

                    }

                };
            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }

        }

        public PartialViewResult _ObtenerActividadesRows(int Id_Elemento)
        {

            //UIActividades servicio = new UIActividades();
            //List<SubActividadesUIModel> menu = new List<SubActividadesUIModel>();
            //menu = servicio.ObtieneSubActividades(0, Id_Objetivo, 0);


            return PartialView("_ObtenerActividadesRows");
        }

        public PartialViewResult _ObtenerActividadesCalifRows(int Id_Elemento)
        {

            //UIActividades servicio = new UIActividades();
            //List<SubActividadesUIModel> menu = new List<SubActividadesUIModel>();
            //menu = servicio.ObtieneSubActividades(0, Id_Objetivo, 0);


            return PartialView("_ObtenerActividadesCalifRows");
        }

        public ActionResult _AgregarSubActividadesRows(int EvaluacionId, int idObjetivo, int NumEmpleado)
        {

            try
            {
                int Estatus = 0;
                UIObjetivos objeto = new UIObjetivos();
                ViewBag.ObjetivoId = idObjetivo;
                ViewBag.Id_Elemento = idObjetivo;
                ViewBag.EvaluacionId = EvaluacionId;
                ViewBag.NumEmpleado = NumEmpleado;
                CargaAutoEval();
                CargaCalif();
                //LLenaPeriodoSubActividades(EvaluacionId,idObjetivo);

                List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
                lstempleado = objeto.ObtenerEmpleado(NumEmpleado).Where(x => x.EvaluacionId == EvaluacionId).ToList();
                foreach (var item in lstempleado)
                {
                    //Obtengo las Actividades
                    ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                    ViewBag.EstatusEvaluacion = item.EstatusEva;
                    ViewBag.IdTipoRevision = item.IdTipoRevision; // no tendra AutoEvaluacion si es 1
                    ViewBag.AutoEva = item.TipoCalif;
                    ViewBag.FechaIni = item.FechaInicio;
                    ViewBag.FechaFin = item.FechaFin;
                    Estatus = item.EstatusEva;
                }

                List<AyudaToltip> lstToltip = new List<AyudaToltip>();
                lstToltip = objeto.ObtenerTooltip().ToList();

                UIPeriodos servicio = new UIPeriodos();
                ActividadesUIModel actividades = new ActividadesUIModel();
                actividades.listAyudaTooltip = lstToltip;
                //List<ActividadesUIModel> lstActividades = new List<ActividadesUIModel>();
                LLenaPeriodo(EvaluacionId, Estatus, NumEmpleado);
                return PartialView("_AgregarSubActividadesRows", actividades);
            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }


        }

        public ActionResult _BorrarActividadesRows(int Id_Elemento, int Actividad_id)
        {

            try
            {

                if (Id_Elemento == 0)
                {
                    ViewBag.Actividad_id = Actividad_id;
                    ViewBag.Id_Elemento = Id_Elemento;

                }

                else
                {

                    List<SubActividadesUIModel> menu = new List<SubActividadesUIModel>();
                    UIActividades servicio = new UIActividades();
                    menu = servicio.ObtieneSubActividades(0, Id_Elemento, 0, 0);
                    var model = menu.Where(x => x.ObjetivoId == Id_Elemento && x.ActividadId == Actividad_id);
                    foreach (var item in model)
                    {
                        ViewBag.Id_Elemento = item.ObjetivoId;
                        ViewBag.Actividad_id = item.ActividadId;
                        ViewBag.Description = item.Descripcion;
                        ViewBag.Periodo = item.PeriodoDesc;
                        ViewBag.NumEmpleado = item.NumeroEmpleado;
                        ViewBag.ObjetivoId = item.ObjetivoId;
                        ViewBag.EvaluacionId = item.EvaluacionId;
                    }



                }

                return PartialView("_BorrarActividadesRows");

            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }
        }


        [HttpPost]
        public ActionResult AgregarSubActividades(int Id_Elemento, int EvaluacionId, int NumEmpleado, string Descripcion, string idPeriodo, string Comentarios, int TipoRevision, int Bandera, int AutoEval = 0)
        {
            try
            {
                ViewBag.busqueda = 1;
                ViewBag.Entra = 1;
                ViewBag.EntraColap = 1;
                ViewData["GroupIDModel"] = Id_Elemento;

                string Resultfinal = string.Empty;
                UIActividades servicio = new UIActividades();
                UIActividades servAct = new UIActividades();
                UIObjetivos objeto = new UIObjetivos();
                List<ActividadesUIModel> lstActividades = new List<ActividadesUIModel>();

                // string varmultiappend = string.Empty;
                //foreach (var item in idPeriodo)
                //{
                //    varmultiappend += item + ",";

                //    //varmultiappend = item.Replace('&', ',');
                //}

                List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
                lstempleado = objeto.ObtenerEmpleado(NumEmpleado).Where(x => x.EvaluacionId == EvaluacionId).ToList();
                foreach (var item in lstempleado)
                {
                    //Obtengo las Actividades
                    ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                    ViewBag.EstatusEvaluacion = item.EstatusEva;
                    ViewBag.IdTipoRevision = item.IdTipoRevision; // no tendra AutoEvaluacion si es 1
                    ViewBag.AutoEva = item.TipoCalif;
                    ViewBag.FechaIni = item.FechaInicio;
                    ViewBag.FechaFin = item.FechaFin;
                }

                Resultfinal = servicio.ActividadesCRUD(1, 0, Id_Elemento, EvaluacionId, idPeriodo, Descripcion, NumEmpleado, 0, "", Comentarios, 0, AutoEval, TipoRevision);

                ViewBag.NumeroEmpleado = NumEmpleado;
                ViewBag.ObjetivoId = Id_Elemento;
                ViewBag.EvaluacionId = EvaluacionId;


                List<ObjetivosUIModel> lstObjetivos = new List<ObjetivosUIModel>();
                if (Bandera == 0)
                {
                    lstObjetivos = objeto.ObtenerObjetivos(NumEmpleado, EvaluacionId, null, 0).ToList();
                }
                else
                {
                    lstObjetivos = objeto.ObtenerObjetivos(NumEmpleado, EvaluacionId, int.Parse(idPeriodo), Bandera).ToList();

                }
                List<SubActividadesUIModel> menu = new List<SubActividadesUIModel>();
                int valor_nuevo = 0;
                decimal valorpeso = 0;
                decimal valormultiplicado = 0;
                decimal ResultCant = 0;
                decimal ResultJefe = 0;
                decimal Result = 0;
                string valorsindecimal = "";
                foreach (var item in lstObjetivos)
                {
                    //Obtiene la suma de los pesos 

                    valor_nuevo = item.Peso + valor_nuevo;
                    if (item.Peso <= 9)
                    {
                        valorpeso = decimal.Parse("0.0" + item.Peso);
                    }
                    else
                    {
                        valorpeso = decimal.Parse("0." + item.Peso);
                    }
                    //Obtiene el promedio de la calificacion de colaborador 
                    if (item.TipoCalif == 1) // solo si el colaborador puede autoevaluarse
                    {

                        valormultiplicado = item.CalificacionPropia * valorpeso;
                        Result += valormultiplicado;
                    }
                    //Obtiene el estatus del colaborador 
                    ViewBag.Estatus = item.Estatus;
                    //Obtiene el promedio de la calificacion del jefe 
                    if (item.CalificacionJefe != "")
                    {
                        valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                        ResultJefe += valormultiplicado;
                    }

                    item.SubActividadesCont = servicio.ObtieneSubActividades(0, item.ObjetivoId, 0, 0);

                }

                if (ResultCant != 0)
                {
                    if (Result.ToString().Contains(".00"))
                    {
                        valorsindecimal = ResultCant.ToString("G0");
                        ViewBag.Calificacion = valorsindecimal;
                    }
                    else
                    {
                        ViewBag.Calificacion = Result;
                    }
                }
                ViewBag.Suma = valor_nuevo;

                menu = servicio.ObtieneSubActividades(0, Id_Elemento, 0, 0);
                var model = menu.Where(x => x.ObjetivoId == Id_Elemento);



                //return PartialView("_list", lstObjetivos);
                // return RedirectToAction("_list", new RouteValueDictionary(new { controller = "Objetivos", action = "_list", EvaluacionId = EvaluacionId, NumEmpleado= NumEmpleado }));

                //return RedirectToAction("_list",new { Area = "" });

                //return new JsonResult()
                //{
                //    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                //    Data = new
                //    {
                //        view = lstObjetivos,
                //        Result = Result,
                //        Bandera = "0",

                //    }

                //};

                if (Bandera == 0)
                {
                    return new JsonResult()
                    {
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                        Data = new
                        {
                            view = RenderHelper.PartialView(this, "_List", lstObjetivos),
                            Result = Resultfinal,
                            Bandera = "0",

                        }

                    };
                }
                else
                {

                    ViewBag.IdPeriodo = idPeriodo;
                    ViewBag.ValBandera = Bandera;
                    return new JsonResult()
                    {
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                        Data = new
                        {
                            view = RenderHelper.PartialView(this, "_ListObtenerColaborador", lstObjetivos),
                            Result = Resultfinal,
                            Bandera = "2",

                        }

                    };
                }
                //return new JsonResult()
                //{
                //    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                //    Data = new
                //    {
                //        error = validado
                //         ,
                //        error1 = validado1
                //         ,
                //        view = RenderHelper.PartialView(this, "_ObtenerActividadesRows", model)
                //         ,
                //        Id_Elemento = Id_Elemento

                //    }

                //};

            }
            catch (Exception ex)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }


        }

        [HttpPost]
        public ActionResult AgregarActividades(string Id_Elemento, string EvaluacionId, string PeriodoId, string Descripcion, string NumeroEmpleado, string Observaciones, string Avance)
        {

            try
            {
                var validado = 0;
                var validado1 = 0;
                ViewBag.busqueda = 1;
                ViewBag.Entra = 1;
                ViewBag.EntraColap = 1;
                ViewData["GroupIDModel"] = Id_Elemento;

                string Result = string.Empty;
                UIActividades servicio = new UIActividades();
                List<ActividadesUIModel> lstActividades = new List<ActividadesUIModel>();


                string varmultiappend = PeriodoId.Replace('&', ',');

                Result = servicio.ActividadesCRUD(1, 0, int.Parse(Id_Elemento), int.Parse(EvaluacionId), varmultiappend, Descripcion, int.Parse(NumeroEmpleado), 0, "", Observaciones, 0, int.Parse(Avance), 1);


                ViewBag.NumEmpleado = NumeroEmpleado;
                ViewBag.ObjetivoId = Id_Elemento;
                ViewBag.EvaluacionId = EvaluacionId;

                List<SubActividadesUIModel> menu = new List<SubActividadesUIModel>();

                menu = servicio.ObtieneSubActividades(0, int.Parse(Id_Elemento), 0, 0);
                var model = menu.Where(x => x.ObjetivoId == int.Parse(Id_Elemento));

                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        error = validado
                         ,
                        error1 = validado1
                         ,
                        view = RenderHelper.PartialView(this, "_ObtenerActividadesRows", model)
                         ,
                        Id_Elemento = Id_Elemento

                    }

                };
            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }

        }

        [HttpPost]
        public ActionResult DeleteSubActividades(int Id_Actividad = 0, int Id_Elemento = 0, int Evaluacion_Id = 0, int NumEmpleado = 0, int Avance = 0)
        {

            try
            {
                ViewBag.busqueda = 1;
                ViewBag.Entra = 1;
                ViewBag.EntraColap = 1;

                ViewData["GroupIDModel"] = Id_Elemento;
                ViewBag.Alias = string.Empty;

                string Resultfinal = string.Empty;
                UIActividades servicio = new UIActividades();
                List<ActividadesUIModel> lstActividades = new List<ActividadesUIModel>();
                UIObjetivos objeto = new UIObjetivos();
                UIActividades servAct = new UIActividades();

                Resultfinal = servicio.ActividadesCRUD(3, Id_Actividad, Id_Elemento, 0, "", "", 0, 0, "", "", 0, 0, 1);

                ViewBag.ObjetivoId = Id_Elemento;
                ViewBag.EvaluacionId = Evaluacion_Id;
                ViewBag.NumeroEmpleado = NumEmpleado;

                List<SubActividadesUIModel> menu = new List<SubActividadesUIModel>();



                List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
                lstempleado = objeto.ObtenerEmpleado(NumEmpleado).Where(x => x.EvaluacionId == Evaluacion_Id).ToList();
                foreach (var item in lstempleado)
                {
                    //Obtengo las Actividades
                    ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                    ViewBag.EstatusEvaluacion = item.EstatusEva;
                    ViewBag.IdTipoRevision = item.IdTipoRevision; // no tendra AutoEvaluacion si es 1
                    ViewBag.AutoEva = item.TipoCalif;
                    ViewBag.FechaIni = item.FechaInicio;
                    ViewBag.FechaFin = item.FechaFin;
                }

                List<ObjetivosUIModel> lstObjetivos = new List<ObjetivosUIModel>();
                lstObjetivos = objeto.ObtenerObjetivos(NumEmpleado, Evaluacion_Id, null, 0).ToList();
                int valor_nuevo = 0;
                decimal valorpeso = 0;
                decimal valormultiplicado = 0;
                decimal ResultCant = 0;
                decimal ResultJefe = 0;
                decimal Result = 0;
                string valorsindecimal = "";
                foreach (var item in lstObjetivos)
                {
                    //Obtiene la suma de los pesos 
                    valor_nuevo = item.Peso + valor_nuevo;
                    if (item.Peso <= 9)
                    {
                        valorpeso = decimal.Parse("0.0" + item.Peso);
                    }
                    else
                    {
                        valorpeso = decimal.Parse("0." + item.Peso);
                    }
                    //Obtiene el promedio de la calificacion de colaborador 
                    if (item.TipoCalif == 1) // solo si el colaborador puede autoevaluarse
                    {

                        valormultiplicado = item.CalificacionPropia * valorpeso;
                        Result += valormultiplicado;
                    }
                    //Obtiene el estatus del colaborador 
                    ViewBag.Estatus = item.Estatus;
                    //Obtiene el promedio de la calificacion del jefe 
                    if (item.CalificacionJefe != "")
                    {
                        valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                        ResultJefe += valormultiplicado;
                    }

                    item.SubActividadesCont = servicio.ObtieneSubActividades(0, item.ObjetivoId, 0, 0);

                }

                if (ResultCant != 0)
                {
                    if (Result.ToString().Contains(".00"))
                    {
                        valorsindecimal = ResultCant.ToString("G0");
                        ViewBag.Calificacion = valorsindecimal;
                    }
                    else
                    {
                        ViewBag.Calificacion = Result;
                    }
                }
                ViewBag.Suma = valor_nuevo;

                menu = servicio.ObtieneSubActividades(0, Id_Elemento, 0, 0);
                var model = menu.Where(x => x.ObjetivoId == Id_Elemento);

                //return new JsonResult()
                //{
                //    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                //    Data = new
                //    {

                //        view = RenderHelper.PartialView(this, "_ObtenerActividadesRows", model)
                //        ,
                //        Id_Elemento = Id_Elemento,

                //        Result = Result


                //    }

                //};

                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        view = RenderHelper.PartialView(this, "_List", lstObjetivos),
                        Result = Resultfinal,
                        Bandera = "0",

                    }

                };
            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }

        }

        [HttpPost]
        public ActionResult LoadSubActividadesCalif(int Id_Elemento = 0, int EvaluacionId = 0, int NumEmpleado = 0, int IdPeriodo = 0)
        {
            try
            {
                UIActividades servicio = new UIActividades();
                var validado = 0;
                var validado1 = 0;
                ViewBag.busqueda = 1;
                ViewBag.Entra = 1;
                ViewBag.EntraColap = 1;
                ViewData["GroupIDModel"] = Id_Elemento;
                ViewBag.EvaluacionId = EvaluacionId;
                ViewBag.NumEmpleado = NumEmpleado;
                ViewBag.ObjetivoId = Id_Elemento;

                UIObjetivos objeto = new UIObjetivos();
                List<ActividadesUIModel> lstActividades = new List<ActividadesUIModel>();
                lstActividades = servicio.ObtieneActividades(0, Id_Elemento, IdPeriodo, 0).ToList();
                var model = lstActividades.Where(x => x.ObjetivoId == Id_Elemento);

                List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
                lstempleado = objeto.ObtenerEmpleado(NumEmpleado).Where(x => x.EvaluacionId == EvaluacionId).ToList();
                foreach (var item in lstempleado)
                {
                    //Obtengo las Actividades
                    ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                    ViewBag.EstatusEvaluacion = item.EstatusEva;
                    ViewBag.IdTipoRevision = item.IdTipoRevision; // no tendra AutoEvaluacion si es 1
                    ViewBag.AutoEva = item.TipoCalif;
                    ViewBag.FechaIni = item.FechaInicio;
                    ViewBag.FechaFin = item.FechaFin;
                }

                //List<SubActividadesUIModel> menu = new List<SubActividadesUIModel>();

                //menu = servicio.ObtieneSubActividades(0, Id_Elemento, 0);
                //var model = menu.Where(x => x.ObjetivoId == Id_Elemento);

                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        error = validado
                        ,
                        error1 = validado1
                        ,
                        view = RenderHelper.PartialView(this, "_EvaluaActividadesRows", model)
                        ,
                        Id_Elemento = Id_Elemento

                    }

                };

            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }

        }

        //public ActionResult _EditarActividadesCalifRows(string Id_Actividad, string Id_Elemento, string EaluacionId, int Estatus, int IdTipoRevision)
        //{
        //    try
        //    {
        //        int EstatusPer = Estatus;
        //        int IdPeriodo = 0;
        //        ViewBag.ObjetivoId = Id_Elemento;
        //        ViewBag.IdActividad = Id_Actividad;
        //        ViewBag.Id_Elemento = Id_Elemento;
        //        ViewBag.Estatus = Estatus;
        //        ViewBag.EaluacionId = EaluacionId;
        //        ViewBag.IdTipoRevision = IdTipoRevision;
        //        CargaAutoEval();
        //        CargaCalif();
        //        UIActividades servicio = new UIActividades();
        //        List<ActividadesUIModel> lstActividades = new List<ActividadesUIModel>();

        //        lstActividades = servicio.ObtieneActividades(int.Parse(Id_Actividad), int.Parse(Id_Elemento), 0, 0).ToList();

        //        foreach (var item in lstActividades)
        //        {
        //            ViewBag.Periodo = item.idPeriodo;
        //            ViewBag.AutoEval = item.AutoEval;
        //            ViewBag.Calificacion = item.Calificacion;
        //            IdPeriodo = item.idPeriodo;
        //        }

        //        UIObjetivos Objetivos = new UIObjetivos();
        //        List<PeriodoUImodel> LstPeriodo = new List<PeriodoUImodel>();

        //        if (Estatus == 4)
        //        {
        //            LstPeriodo = Objetivos.ObtenerPeriodo(int.Parse(EaluacionId), Estatus).Where(a => a.idPeriodo == IdPeriodo).ToList();
        //        }
        //        else
        //        {
        //            LstPeriodo = Objetivos.ObtenerPeriodo(int.Parse(EaluacionId), Estatus);
        //        }
        //        IEnumerable<SelectListItem> itemPeriodo = LstPeriodo.Select(c => new SelectListItem
        //        {
        //            Value = c.idPeriodo.ToString(),
        //            Text = c.Descripcion
        //        });

        //        ViewBag.Periodos = itemPeriodo;

        //        return PartialView("_EditarActividadesCalifRows", lstActividades);
        //    }
        //    catch (Exception)
        //    {


        //        TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
        //        return RedirectToAction("Index", "Home", new { Area = "" });
        //    }

        //}

        [HttpPost]
        public ActionResult ActualizaActividadesCalif([Bind(Include = "Id_Elemento")] int Id_Elemento, int IdActividad, int IdPeriodos, Nullable<int> Calificacion, int IdTipoRevision, string Comentario)
        {

            try
            {
                UIObjetivos objeto = new UIObjetivos();
                var validado = 0;
                var validado1 = 0;
                ViewBag.busqueda = 1;
                ViewBag.Entra = 1;
                ViewBag.EntraColap = 1;
                ViewData["GroupIDModel"] = Id_Elemento;


                string Result = string.Empty;
                UIActividades servicio = new UIActividades();
                Result = servicio.ActividadesCRUD(2, IdActividad, 0, 0, "", "", 0, Calificacion, Comentario, "", 0, 0, IdTipoRevision);

                ViewBag.ObjetivoId = Id_Elemento;
                ViewBag.IdTipoRevision = IdTipoRevision;

                List<ActividadesUIModel> lstActividades = new List<ActividadesUIModel>();
                lstActividades = servicio.ObtieneActividades(0, Id_Elemento, IdPeriodos, 0).ToList();
                var model = lstActividades.Where(x => x.ObjetivoId == Id_Elemento);



                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        error = validado
                         ,
                        error1 = validado1
                         ,
                        view = RenderHelper.PartialView(this, "_EvaluaActividadesRows", model)
                         ,
                        Id_Elemento = Id_Elemento,

                        Result = Result,

                    }

                };
            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }

        }

        public ActionResult _EditarActividadesRows(string Id_Elemento, string IdGrupo, string EvaluacionId, string NumEmpleado, string Actividad_id)
        {
            try
            {
                UIObjetivos objeto = new UIObjetivos();
                int Estatus = 0;
                ViewBag.ObjetivoId = Id_Elemento;
                ViewBag.GrupoId = IdGrupo;
                ViewBag.EvaluacionId = EvaluacionId;
                ViewBag.NumEmpleado = NumEmpleado;
                ViewBag.ActividadId = Actividad_id;
                CargaAutoEval();
                CargaCalif();
                List<AyudaToltip> lstToltip = new List<AyudaToltip>();
                lstToltip = objeto.ObtenerTooltip().ToList();


                //LLenaPeriodoSubActividades(int.Parse(EvaluacionId), int.Parse(Id_Elemento));

                UIActividades servicio = new UIActividades();
                List<SubActividadesUIModel> lstActividades = new List<SubActividadesUIModel>();
                lstActividades = servicio.ObtieneSubActividades(0, 0, 0, 0).Where(x => x.ActividadId == int.Parse(Actividad_id)).ToList();
                foreach (var item in lstActividades)
                {
                    ViewBag.Periodo = item.idPeriodo;
                    ViewBag.AutoEval = item.AutoEval;
                    Estatus = item.EstatusId;
                    item.listTooltip = lstToltip;
                }
                List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
                lstempleado = objeto.ObtenerEmpleado(int.Parse(NumEmpleado)).Where(x => x.EvaluacionId == int.Parse(EvaluacionId)).ToList();
                foreach (var item in lstempleado)
                {
                    //Obtengo las Actividades
                    ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                    ViewBag.EstatusEvaluacion = item.EstatusEva;
                    ViewBag.IdTipoRevision = item.IdTipoRevision; // no tendra AutoEvaluacion si es 1
                    ViewBag.AutoEva = item.TipoCalif;
                    ViewBag.FechaIni = item.FechaInicio;
                    ViewBag.FechaFin = item.FechaFin;
                    Estatus = item.EstatusEva;
                }


                //ViewBag.PeriodosLista = Periodos;
                LLenaPeriodo(int.Parse(EvaluacionId), Estatus, int.Parse(NumEmpleado));
                return PartialView("_EditarActividadesRows", lstActividades);
            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }


        }

        [HttpPost]
        public ActionResult ActualizaActividades(int Id_Elemento, int EvaluacionId, int NumEmpleado, string Descripcion, string idPeriodo, string Comentarios, int ActividadesId, int AutoEval, string Bandera, int ValBandera, int CalifJefe, int GrupoId = 0)
        {

            try
            {
                ViewBag.busqueda = 1;
                ViewBag.Entra = 1;
                int Estatus = 0;
                ViewBag.EntraColap = 1;
                ViewData["GroupIDModel"] = Id_Elemento;

                string Resultfinal = string.Empty;
                UIActividades servicio = new UIActividades();
                UIObjetivos objeto = new UIObjetivos();
                List<ActividadesUIModel> lstActividades = new List<ActividadesUIModel>();
                string varmultiappend = string.Empty;

                //foreach (var item in idPeriodo)
                //{
                //    varmultiappend += item + ",";

                //    //varmultiappend = item.Replace('&', ',');
                //}
                List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();


                Resultfinal = servicio.ActividadesCRUD(4, ActividadesId, Id_Elemento, EvaluacionId, idPeriodo, Descripcion, NumEmpleado, CalifJefe, "", Comentarios, GrupoId, AutoEval, 1);

                ViewBag.NumeroEmpleado = NumEmpleado;
                ViewBag.ObjetivoId = Id_Elemento;
                ViewBag.EvaluacionId = EvaluacionId;
                ViewBag.IdPeriodo = idPeriodo;
                ViewBag.ValBandera = ValBandera;

                List<SubActividadesUIModel> menu = new List<SubActividadesUIModel>();

                List<ObjetivosUIModel> lstObjetivos = new List<ObjetivosUIModel>();
                if (Bandera == "1")
                {
                    lstObjetivos = objeto.ObtenerObjetivos(NumEmpleado, EvaluacionId, null, 0).ToList();
                }
                else
                {
                    lstObjetivos = objeto.ObtenerObjetivos(NumEmpleado, EvaluacionId, int.Parse(idPeriodo), ValBandera).ToList();

                }
                int valor_nuevo = 0;
                decimal valorpeso = 0;
                decimal valormultiplicado = 0;
                decimal Result = 0;
                decimal PromedioCom = 0;
                decimal ResultJefe = 0;
                string valorsindecimal = "";
                decimal valorpocentaje = .70m;
                decimal promfinal = 0;
                int clave_periodo = 0;

                lstempleado = objeto.ObtenerEmpleado(NumEmpleado).Where(x => x.EvaluacionId == EvaluacionId).ToList();
                foreach (var item in lstempleado)
                {
                    //Obtengo las Actividades
                    ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                    ViewBag.EstatusEvaluacion = item.EstatusEva;
                    ViewBag.IdTipoRevision = item.IdTipoRevision;
                    ViewBag.AutoEva = item.TipoCalif;
                    ViewBag.FechaIni = item.FechaInicio;
                    ViewBag.FechaFin = item.FechaFin;
                    ViewBag.Autorizado = item.Autorizado;
                }

                foreach (var item in lstObjetivos)
                {
                    ViewBag.AutoEva = item.TipoCalif;
                    clave_periodo = item.iClavePeriodo;
                    //Obtiene la suma de los pesos 
                    valor_nuevo = item.Peso + valor_nuevo;
                    //Obtiene el promedio de la calificacion de colaborador

                    //Obtiene el Numero de empleado
                    ViewBag.NumEmpJefe = item.NumeroEmpleadoJefe;
                    //Obtiene de que Tipo viene Medicion u Obetivos 
                    ViewBag.TipoEval = item.Tipo;

                    if (lstObjetivos.Count() == 1)  //Codigo por el momento cuando el colab solo ponga un objetivo de 100
                    {
                        if (item.Peso == 100)
                        {
                            if (item.CalificacionPropia == 100)
                            {
                                Result = 100;
                            }
                            else
                            {
                                Result = 100 * decimal.Parse("0." + item.CalificacionPropia);
                            }

                            if (item.CalificacionJefe != "")
                            {

                                if (int.Parse(item.CalificacionJefe) == 100)
                                {
                                    ResultJefe = 70;
                                }
                                else
                                {

                                    ResultJefe = 70 * decimal.Parse("0." + item.CalificacionJefe);
                                }
                            }
                        }
                    }
                    else
                    {

                        if (item.Peso <= 9)
                        {
                            valorpeso = decimal.Parse("0.0" + item.Peso);
                        }
                        else
                        {
                            valorpeso = decimal.Parse("0." + item.Peso);
                        }
                        if (item.TipoCalif == 1) // solo si el colaborador puede autoevaluarse
                        {

                            valormultiplicado = item.CalificacionPropia * valorpeso;
                            Result += valormultiplicado;
                        }



                        //Obtiene el promedio de la calificacion del jefe 
                        if (item.CalificacionJefe != "")
                        {
                            if (item.NumeroEmpleado == 1297 || item.NumeroEmpleado == 1213 || item.NumeroEmpleado == 890 || item.NumeroEmpleado == 782 || item.NumeroEmpleado == 1272 || item.NumeroEmpleado == 3056 || item.NumeroEmpleado == 345 || item.NumeroEmpleado == 991 || item.NumeroEmpleado == 1383 || item.NumeroEmpleado == 1548 || item.NumeroEmpleado == 1731 || item.NumeroEmpleado == 1938 || item.NumeroEmpleado == 3370 || item.NumeroEmpleado == 3384 || item.NumeroEmpleado == 1515 || item.NumeroEmpleado == 459 || item.NumeroEmpleado == 652 || item.NumeroEmpleado == 949 || item.NumeroEmpleado == 1230 || item.NumeroEmpleado == 1519 || item.NumeroEmpleado == 2293 || item.NumeroEmpleado == 2294 || item.NumeroEmpleado == 2295 || item.NumeroEmpleado == 2873 && item.iClavePeriodo != 4)
                            {

                                valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                                ResultJefe += valormultiplicado;
                            }
                            else
                            {
                                valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                                ResultJefe += decimal.Round(decimal.Round(valormultiplicado, 2) * decimal.Round(valorpocentaje, 2), 2);
                            }
                        }
                    }
                    ViewBag.Actividades = item.Actividades;

                    item.SubActividadesCont = servicio.ObtieneSubActividades(0, item.ObjetivoId, 0, 0);


                    //Obtengo el numero de colaboradores
                    List<EvaluacionDetalleUIModel> lstColaboradores = new List<EvaluacionDetalleUIModel>();
                    lstColaboradores = objeto.ObtenerListaColaboradores(item.NumeroEmpleadoJefe, EvaluacionId).ToList();

                    ViewBag.NumEmpleados = lstColaboradores.Count();
                }

                if (Result.ToString().Contains(".00"))
                {
                    valorsindecimal = Result.ToString("G0");
                    ViewBag.Calificacion = valorsindecimal;
                }
                else
                {
                    ViewBag.Calificacion = Result;
                }
                //if (ResultJefe.ToString().Contains(".00"))
                //{
                //    valorsindecimal = ResultJefe.ToString("G0");
                //    ViewBag.CalJefe = valorsindecimal;
                //}
                //else
                //{

                //}

                if (NumEmpleado == 172 && clave_periodo == 1) // solo sera para el mensual presupuestado 
                {
                    List<InfoMensualPresupuesto> lstmensualPres = new List<InfoMensualPresupuesto>();
                    lstmensualPres = objeto.ObtenerMensualPresupuesto(NumEmpleado, EvaluacionId, int.Parse(idPeriodo)).ToList();
                    InfoMensualPresupuesto mensualobj = new InfoMensualPresupuesto();
                    mensualobj = lstmensualPres.FirstOrDefault();


                    ViewBag.Pres = 1;
                    ViewBag.Presupuesto = mensualobj.Presupuesto;
                    ViewBag.PresupuestoCapital = mensualobj.PresupuestoCapital;

                }

                promfinal = decimal.Round(PromedioCom, 2) + decimal.Round(ResultJefe, 2);
                ViewBag.CalJefe = ResultJefe;
                ViewBag.PromFinal = decimal.Round(promfinal, 2).ToString("G0");
                ViewBag.Suma = valor_nuevo;
                ViewBag.Suma = valor_nuevo;


                menu = servicio.ObtieneSubActividades(0, Id_Elemento, 0, 0);
                var model = menu.Where(x => x.ObjetivoId == Id_Elemento);


                if (Bandera == "2" || Bandera == "3")
                {
                    return new JsonResult()
                    {
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                        Data = new
                        {
                            view = RenderHelper.PartialView(this, "_ListObtenerColaborador", lstObjetivos),
                            Result = Resultfinal,
                            Bandera = Bandera,

                        }

                    };

                }

                else
                {

                    return new JsonResult()
                    {
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                        Data = new
                        {
                            view = RenderHelper.PartialView(this, "_List", lstObjetivos),
                            Result = Resultfinal,
                            Bandera = Bandera,

                        }

                    };
                }

                //return new JsonResult()
                //{
                //    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                //    Data = new
                //    {
                //        view = RenderHelper.PartialView(this, "_List", lstObjetivos),
                //        Result = Resultfinal,
                //        Bandera = "0",

                //    }

                //};
            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });

            }

        }
        //cambio
        [HttpPost]
        public ActionResult UpdActividades(string NumEmpleado, string EvaluacionId, string Accion)
        {
            try
            {
                UIActividades servicio = new UIActividades();

                string Result = string.Empty;

                Result = servicio.CalificaActividadesCRUD(int.Parse(Accion), int.Parse(EvaluacionId), int.Parse(NumEmpleado));

                ViewBag.NumeroEmpleado = NumEmpleado;
                ViewBag.EvaluacionId = EvaluacionId;

                UIObjetivos objeto = new UIObjetivos();
                UIActividades servAct = new UIActividades();
                List<ObjetivosUIModel> lstObjetivos = new List<ObjetivosUIModel>();
                lstObjetivos = objeto.ObtenerObjetivos(int.Parse(NumEmpleado), int.Parse(EvaluacionId), null, 0).ToList();
                int valor_nuevo = 0;
                decimal valorpeso = 0;
                decimal valormultiplicado = 0;
                decimal Resultado = 0;
                decimal ResultJefe = 0;
                string valorsindecimal = "";
                List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
                lstempleado = objeto.ObtenerEmpleado(int.Parse(NumEmpleado)).Where(x => x.EvaluacionId == int.Parse(EvaluacionId)).ToList();
                foreach (var item in lstempleado)
                {
                    //Obtengo las Actividades
                    ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                    ViewBag.EstatusEvaluacion = item.EstatusEva;
                    ViewBag.IdTipoRevision = item.IdTipoRevision; // no tendra Calificacion si es 1
                    ViewBag.AutoEva = item.TipoCalif;
                    ViewBag.FechaIni = item.FechaInicio;
                    ViewBag.FechaFin = item.FechaFin;
                }
                foreach (var item in lstObjetivos)
                {
                    ViewBag.AutoEva = item.TipoCalif;
                    //Obtiene la suma de los pesos
                    valor_nuevo = item.Peso + valor_nuevo;
                    if (item.Peso <= 9)
                    {
                        valorpeso = decimal.Parse("0.0" + item.Peso);
                    }
                    else
                    {
                        valorpeso = decimal.Parse("0." + item.Peso);
                    }
                    //Obtiene el promedio de la calificacion de colaborador
                    if (item.TipoCalif == 1) // solo si el colaborador puede autoevaluarse
                    {

                        valormultiplicado = item.CalificacionPropia * valorpeso;
                        Resultado += valormultiplicado;
                    }
                    //Obtiene el estatus del colaborador
                    ViewBag.Estatus = item.Estatus;
                    //Obtiene el promedio de la calificacion del jefe 
                    if (item.CalificacionJefe != "")
                    {
                        valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                        ResultJefe += valormultiplicado;
                    }

                    item.SubActividadesCont = servAct.ObtieneSubActividades(0, item.ObjetivoId, 0, 0);
                }

                if (Resultado != 0)// solo si el colaborador se puede autoevaluar
                {
                    if (Resultado.ToString().Contains(".00"))
                    {
                        valorsindecimal = Resultado.ToString("G0");
                        ViewBag.Calificacion = valorsindecimal;
                    }
                    else
                    {
                        ViewBag.Calificacion = Resultado;
                    }
                }
                if (ResultJefe.ToString().Contains(".00"))
                {
                    valorsindecimal = ResultJefe.ToString("G0");
                    ViewBag.CalJefe = valorsindecimal;
                }
                else
                {
                    ViewBag.CalJefe = ResultJefe;
                }

                ViewBag.Suma = valor_nuevo;
                ViewBag.NumeroEmpleado = NumEmpleado;

                //UIObjetivos servicio1 = new UIObjetivos();
                //lstObjetivos = servicio1.ObtenerObjetivos(int.Parse(NumEmpleado), int.Parse(EvaluacionId), null, 0).ToList();

                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        view = RenderHelper.PartialView(this, "_List", lstObjetivos),
                        Result = Result

                    }

                };

            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }

        }


        [HttpPost]
        public ActionResult UpdActividadesJefe(string NumEmpleado, string EvaluacionId, string Accion, string NumEmpleadoJefe)
        {
            try
            {
                UIActividades servicio = new UIActividades();
                UIObjetivos servicio1 = new UIObjetivos();

                string Result = string.Empty;

                Result = servicio.CalificaActividadesCRUD(int.Parse(Accion), int.Parse(EvaluacionId), int.Parse(NumEmpleado));

                ViewBag.NumEmpleado = NumEmpleado;
                ViewBag.EvaluacionId = EvaluacionId;

                List<EvaluacionDetalleUIModel> lstColaboradores = new List<EvaluacionDetalleUIModel>();
                lstColaboradores = servicio1.ObtenerListaColaboradores(int.Parse(NumEmpleadoJefe), int.Parse(EvaluacionId)).ToList();

                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        view = RenderHelper.PartialView(this, "_ListColaboradores", lstColaboradores),
                        Result = Result
                    }
                };
            }
            catch (Exception)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }


        }


        #endregion

        #region DNC
        public ActionResult AltaDNC()
        {
            UIObjetivos Objetivos = new UIObjetivos();

            //Combo Puesto
            int NumeroEmpleado = int.Parse(Session["NoEmp"].ToString());
            ViewBag.NumEmpleadoAlta = NumeroEmpleado;

            List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
            lstempleado = Objetivos.ObtenerEmpleado(NumeroEmpleado);

            EvaluacionDetalleUIModel Empl = new EvaluacionDetalleUIModel();
            Empl = lstempleado.FirstOrDefault();

            ViewBag.Nombre = Empl.NombreEmpleado;
            ViewBag.Puesto = Empl.Puesto;
            ViewBag.Area = Empl.Area;
            ViewBag.compania = Empl.Compania;
            ViewBag.NumJefe = Empl.NumeroEmpleadoJefe;
            ViewBag.TipoDNC = Empl.TipoDNC;

            List<PuestosJefe> LstsPuestosJefe = Objetivos.ObtenerPuestosJefe(NumeroEmpleado, Empl.TipoDNC);
            List<SeguimientoEstatus> LstsSeguimientoEstatus = Objetivos.ObtenerSeguimientoEstatus(NumeroEmpleado);
            if (LstsSeguimientoEstatus.Count > 0)
            {
                int Estatus = Objetivos.ObtenerSeguimientoEstatus(NumeroEmpleado).FirstOrDefault().IdEstatus;
                ViewBag.IdEstatus = Estatus;
            }
            else
            {
                ViewBag.IdEstatus = 0;
            }


            ViewBag.ConteoPuestos = LstsPuestosJefe.Count();
            ViewBag.TerminoPuestos = LstsPuestosJefe.Where(a => a.Conteo == 3).ToList().Count();

            return View(LstsPuestosJefe);

        }



        [HttpGet]
        public ActionResult CargarListaPuesto(int NoEmpleadoAlta, int TipoDNC)
        {

            UIObjetivos servicio = new UIObjetivos();
            List<PuestosJefe> LstsPuestosJefe = servicio.ObtenerPuestosJefe(NoEmpleadoAlta, TipoDNC);
            ViewBag.NoEmpleadoAlta = NoEmpleadoAlta;
            ViewBag.EstatusDNC = NoEmpleadoAlta;
            return View(LstsPuestosJefe);
        }


        [HttpGet]
        public ActionResult AgregarRegistro(string ClavePuesto, int NoEmpleado, int NumJefe, string puesto, int TipoDNC, int EstatusDNC)
        {

            UIObjetivos Objetivos = new UIObjetivos();
            List<ConocimientosTecnicos_DNC> LstsConocimientos = Objetivos.ObtenerConocimientosTecnicos_DNC(ClavePuesto, NoEmpleado);
            ViewBag.Listado = LstsConocimientos.ToList();
            ViewBag.ClavePuesto = ClavePuesto;
            ViewBag.puesto = puesto;
            ViewBag.NoEmpleadoAlta = NoEmpleado;
            ViewBag.NumJefe = NumJefe;
            ViewBag.TipoDNC = TipoDNC;
            ViewBag.EstatusDNC = EstatusDNC;
            Combos_DNC();

            List<ListadoEspeializacion> ListadoEspeializacion = Objetivos.ObtenerListadoEspecializacion(NoEmpleado, TipoDNC);

            ViewBag.Listado = ListadoEspeializacion;

            //Obtenerconteo de Puesto en tabla_conocimientos

            List<ConteoAvancePuestos> lstListado_conoc = new List<ConteoAvancePuestos>();
            lstListado_conoc = Objetivos.ObtenerConteoAvancePuestos(1, NoEmpleado);

            if (lstListado_conoc.Count > 0)
            {

                ViewBag.TablaContPuesto_conc = lstListado_conoc.Count();
            }
            else
            {
                ViewBag.TablaContPuesto_conc = 0;
            }

            //Obtenerconteo de Puesto en tabla_especializados
            List<ConteoAvancePuestos> lstListado_espe = new List<ConteoAvancePuestos>();
            lstListado_espe = Objetivos.ObtenerConteoAvancePuestos(2, NoEmpleado);

            if (lstListado_espe.Count > 0)
            {

                ViewBag.TablaContPuesto_espe = lstListado_espe.Count();
            }
            else
            {
                ViewBag.TablaContPuesto_espe = 0;
            }

            //Obtenerconteo de Puesto en tabla_conocimientosblandos
            List<ConteoAvancePuestos> lstListado_conocblandoos = new List<ConteoAvancePuestos>();
            lstListado_conocblandoos = Objetivos.ObtenerConteoAvancePuestos(3, NoEmpleado);

            if (lstListado_espe.Count > 0)
            {

                ViewBag.TablaContPuesto_blandos = lstListado_conocblandoos.Count();
            }
            else
            {
                ViewBag.TablaContPuesto_blandos = 0;
            }


            return View();
        }

        public void Combos_DNC()
        {
            UIObjetivos Objetivos = new UIObjetivos();
            //CompetenciaTecnica
            List<CompetenciaTecnica_DNC> lstCompetenciaTecnica = Objetivos.ObtenerCompetenciaTenica_DNC();
            IEnumerable<SelectListItem> itemsCompetenciaTecnica = lstCompetenciaTecnica.Select(c => new SelectListItem
            {
                Value = c.IdCompetenciaTecnica.ToString(),
                Text = c.Descripcion

            });
            ViewBag.CompetenciaTecnica = itemsCompetenciaTecnica;


            //DesarrolloInternos
            List<DesarrollosInternos_DNC> lstDesarrollosInternos = Objetivos.ObtenerDesarrollosInternos_DNC();
            IEnumerable<SelectListItem> itemsDesarrollosInternos = lstDesarrollosInternos.Select(c => new SelectListItem
            {
                Value = c.IdDesarrollo.ToString(),
                Text = c.Descripcion

            });
            ViewBag.DesarrollosInternos = itemsDesarrollosInternos;


            //AreaConocimiento

            List<AreaConocimiento_DNC> LstsAreaConocimiento = Objetivos.ObtenerAreaConocimiento_DNC();
            IEnumerable<SelectListItem> itemsAreaConocimiento = LstsAreaConocimiento.Select(c => new SelectListItem
            {
                Value = c.IdAreaConoc.ToString(),
                Text = c.Descripcion

            });
            ViewBag.Areaconocimiento = itemsAreaConocimiento;

            //CompetenciaBlanda
            List<CompetenciaBlanda_DNC> LstsCompetenciaBlanda = Objetivos.ObtenerCompetenciaBlanda_DNC();
            IEnumerable<SelectListItem> itemsCompetenciaBlanda = LstsCompetenciaBlanda.Select(c => new SelectListItem
            {
                Value = c.IdCompetenciaBlanda.ToString(),
                Text = c.Descripcion

            });
            ViewBag.CompetenciaBlanda = itemsCompetenciaBlanda;


            //ConsecuenciaIdentificada
            List<ConsecuenciaIdentificada_DNC> LstsConsecuenciaIdentificada = Objetivos.ObtenerConsecuenciaIdentificada_DNC();
            IEnumerable<SelectListItem> itemsConsecuenciaIdentificada = LstsConsecuenciaIdentificada.Select(c => new SelectListItem
            {
                Value = c.IdConsecuencia.ToString(),
                Text = string.Join(":", new string[] { c.Descripcion, c.Tooltip }),

            });
            ViewBag.ConsecuendiaIdentificada = itemsConsecuenciaIdentificada;


            //NivelDominioActual
            List<NivelDominioActual> LstsNivelDominioActual = Objetivos.ObtenerNivelDominioActual();
            IEnumerable<SelectListItem> itemsNivelDominioActual = LstsNivelDominioActual.Select(c => new SelectListItem
            {
                Value = c.IdNivelActual.ToString(),
                Text = c.Descripcion

            });
            ViewBag.NivelDominioActual = itemsNivelDominioActual;


            //NivelDominioEsperado 
            List<NivelDominioEsperado> LstsNivelDominioEsperado = Objetivos.ObtenerNivelDominioEsperado();
            IEnumerable<SelectListItem> itemsNivelDominioEsperado = LstsNivelDominioEsperado.Select(c => new SelectListItem
            {
                Value = c.IdNivelEsperado.ToString(),
                Text = c.Descripcion

            });
            ViewBag.NivelDominioEsperado = itemsNivelDominioEsperado;


            //NivelImportancia
            List<NivelImportancia> LstsNivelImportancia = Objetivos.ObtenerNivelImportancia();
            IEnumerable<SelectListItem> itemsNivelImportancia = LstsNivelImportancia.Select(c => new SelectListItem
            {
                Value = c.IdNivelImportancia.ToString(),
                Text = c.Descripcion

            });
            ViewBag.NivelImportancia = itemsNivelImportancia;


            //NivelUrgencia
            List<NivelUrgencia> LstsNivelUrgencia = Objetivos.ObtenerNivelUrgencia();
            IEnumerable<SelectListItem> itemsNivelUrgencia = LstsNivelUrgencia.Select(c => new SelectListItem
            {
                Value = c.IdNivelUrgencia.ToString(),
                Text = c.Descripcion

            });
            ViewBag.NivelUrgencia = itemsNivelUrgencia;
        }

        public ActionResult AltaSolicitudDNC()
        {

            //Combo Puesto
            UIObjetivos Objetivos = new UIObjetivos();
            List<PuestosJefe> LstsPuestosJefe = Objetivos.ObtenerPuestosJefe(0, 0);
            IEnumerable<SelectListItem> itemsPuestos = LstsPuestosJefe.Select(c => new SelectListItem
            {
                Value = c.clave_puesto.ToString(),
                Text = c.puesto

            });
            ViewBag.Puestos = itemsPuestos;

            ViewBag.ConteoPuestos = LstsPuestosJefe.Count();


            //CompetenciaTecnica
            List<CompetenciaTecnica_DNC> lstCompetenciaTecnica = Objetivos.ObtenerCompetenciaTenica_DNC();
            IEnumerable<SelectListItem> itemsCompetenciaTecnica = lstCompetenciaTecnica.Select(c => new SelectListItem
            {
                Value = c.IdCompetenciaTecnica.ToString(),
                Text = c.Descripcion

            });
            ViewBag.CompetenciaTecnica = itemsCompetenciaTecnica;


            //DesarrolloInternos
            List<DesarrollosInternos_DNC> lstDesarrollosInternos = Objetivos.ObtenerDesarrollosInternos_DNC();
            IEnumerable<SelectListItem> itemsDesarrollosInternos = lstDesarrollosInternos.Select(c => new SelectListItem
            {
                Value = c.IdDesarrollo.ToString(),
                Text = c.Descripcion

            });
            ViewBag.DesarrollosInternos = itemsDesarrollosInternos;


            //AreaConocimiento

            List<AreaConocimiento_DNC> LstsAreaConocimiento = Objetivos.ObtenerAreaConocimiento_DNC();
            IEnumerable<SelectListItem> itemsAreaConocimiento = LstsAreaConocimiento.Select(c => new SelectListItem
            {
                Value = c.IdAreaConoc.ToString(),
                Text = c.Descripcion

            });
            ViewBag.Areaconocimiento = itemsAreaConocimiento;

            //CompetenciaBlanda
            List<CompetenciaBlanda_DNC> LstsCompetenciaBlanda = Objetivos.ObtenerCompetenciaBlanda_DNC();
            IEnumerable<SelectListItem> itemsCompetenciaBlanda = LstsCompetenciaBlanda.Select(c => new SelectListItem
            {
                Value = c.IdCompetenciaBlanda.ToString(),
                Text = c.Descripcion

            });
            ViewBag.CompetenciaBlanda = itemsCompetenciaBlanda;



            //NivelDominioActual
            List<NivelDominioActual> LstsNivelDominioActual = Objetivos.ObtenerNivelDominioActual();
            IEnumerable<SelectListItem> itemsNivelDominioActual = LstsNivelDominioActual.Select(c => new SelectListItem
            {
                Value = c.IdNivelActual.ToString(),
                Text = c.Descripcion

            });
            ViewBag.NivelDominioActual = itemsNivelDominioActual;


            //NivelDominioEsperado 
            List<NivelDominioEsperado> LstsNivelDominioEsperado = Objetivos.ObtenerNivelDominioEsperado();
            IEnumerable<SelectListItem> itemsNivelDominioEsperado = LstsNivelDominioEsperado.Select(c => new SelectListItem
            {
                Value = c.IdNivelEsperado.ToString(),
                Text = c.Descripcion

            });
            ViewBag.NivelDominioEsperado = itemsNivelDominioEsperado;


            //NivelImportancia
            List<NivelImportancia> LstsNivelImportancia = Objetivos.ObtenerNivelImportancia();
            IEnumerable<SelectListItem> itemsNivelImportancia = LstsNivelImportancia.Select(c => new SelectListItem
            {
                Value = c.IdNivelImportancia.ToString(),
                Text = c.Descripcion

            });
            ViewBag.NivelImportancia = itemsNivelImportancia;


            //NivelUrgencia
            List<NivelUrgencia> LstsNivelUrgencia = Objetivos.ObtenerNivelUrgencia();
            IEnumerable<SelectListItem> itemsNivelUrgencia = LstsNivelUrgencia.Select(c => new SelectListItem
            {
                Value = c.IdNivelUrgencia.ToString(),
                Text = c.Descripcion

            });
            ViewBag.NivelUrgencia = itemsNivelUrgencia;


            //List<ListadoEspeializacion> ListadoEspeializacion = Objetivos.ObtenerListadoEspecializacion();

            //ViewBag.Listado = ListadoEspeializacion;

            //Obtenerconteo de Puesto en tabla_conocimientos

            List<ConteoAvancePuestos> lstListado_conoc = new List<ConteoAvancePuestos>();
            lstListado_conoc = Objetivos.ObtenerConteoAvancePuestos(1, 1260);

            if (lstListado_conoc.Count > 0)
            {

                ViewBag.TablaContPuesto_conc = lstListado_conoc.Count();
            }
            else
            {
                ViewBag.TablaContPuesto_conc = 0;
            }

            //Obtenerconteo de Puesto en tabla_especializados
            List<ConteoAvancePuestos> lstListado_espe = new List<ConteoAvancePuestos>();
            lstListado_espe = Objetivos.ObtenerConteoAvancePuestos(2, 1260);

            if (lstListado_espe.Count > 0)
            {

                ViewBag.TablaContPuesto_espe = lstListado_espe.Count();
            }
            else
            {
                ViewBag.TablaContPuesto_espe = 0;
            }

            //Obtenerconteo de Puesto en tabla_conocimientosblandos
            List<ConteoAvancePuestos> lstListado_conocblandoos = new List<ConteoAvancePuestos>();
            lstListado_conocblandoos = Objetivos.ObtenerConteoAvancePuestos(3, 1260);

            if (lstListado_espe.Count > 0)
            {

                ViewBag.TablaContPuesto_blandos = lstListado_conocblandoos.Count();
            }
            else
            {
                ViewBag.TablaContPuesto_blandos = 0;
            }



            return View();

        }

        public ActionResult AprobacionDNC()
        {
            int NumeroEmpledoJefe = int.Parse(Session["NoEmp"].ToString());
            ViewBag.NumJefe = NumeroEmpledoJefe;


            UIObjetivos Objetivos = new UIObjetivos();

            List<ListaPuestosDirector> LstsPuestosJefeDir = Objetivos.ObtenerListaPuestosDirector(NumeroEmpledoJefe);
            IEnumerable<SelectListItem> itemsPuestosDir = LstsPuestosJefeDir.Select(c => new SelectListItem
            {
                Value = c.clave_puesto.ToString(),
                Text = c.puesto

            });
            ViewBag.PuestosDir = itemsPuestosDir;


            return View();

        }


        public ActionResult AprobacionDirector_DNC()
        {
            //int NumeroEmpledoJefe = int.Parse(Session["NoEmp"].ToString());
            UIObjetivos Objetivos = new UIObjetivos();
            int NumeroEmpledoJefe = int.Parse(Session["NoEmp"].ToString());
            ViewBag.NumJefeAut = NumeroEmpledoJefe;

            List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
            lstempleado = Objetivos.ObtenerEmpleado(NumeroEmpledoJefe);

            EvaluacionDetalleUIModel Empl = new EvaluacionDetalleUIModel();
            Empl = lstempleado.FirstOrDefault();

            ViewBag.Nombre = Empl.NombreEmpleado;
            ViewBag.Puesto = Empl.Puesto;
            ViewBag.Area = Empl.Area;
            ViewBag.compania = Empl.Compania;
            ViewBag.NumJefe = Empl.NumeroEmpleadoJefe;
            ViewBag.TipoDNC = Empl.TipoDNC;


            List<ListaPuestosDirector> LstsPuestosJefeDir = Objetivos.ObtenerListaPuestosDirector(NumeroEmpledoJefe);
            IEnumerable<SelectListItem> itemsPuestosDir = LstsPuestosJefeDir.Select(c => new SelectListItem
            {
                Value = c.clave_puesto.ToString(),
                Text = c.puesto

            });
            ViewBag.PuestosDir = itemsPuestosDir;


            return View();

        }

        public JsonResult _LLenaHabilidad(int IdCompetenciaTecnica)
        {
            UIObjetivos Objetivos = new UIObjetivos();

            List<string> lstCompetenciaTecnica = new List<string>();

            if (IdCompetenciaTecnica != 20)
            {


                lstCompetenciaTecnica.Add(IdCompetenciaTecnica.ToString());
                lstCompetenciaTecnica.Add("0");
            }
            else
            {
                lstCompetenciaTecnica.Add("0");
            }
            List<HabilidadTecnica_DNC> LstHabilidadTecnica = Objetivos.ObtenerHabilidadTecnica_DNC().Where(a => lstCompetenciaTecnica.Contains(a.IdCompetenciaTecnica.ToString())).ToList();


            IEnumerable<SelectListItem> itemHabilidad = LstHabilidadTecnica.Select(c => new SelectListItem
            {
                Value = c.IdHabildiad.ToString(),
                Text = c.Descripcion
            });

            return Json(itemHabilidad, JsonRequestBehavior.AllowGet);


        }

        public JsonResult _LLenaHabilidadTecnico(int IdConocimientoTec)
        {
            UIObjetivos Objetivos = new UIObjetivos();

            List<string> lstConocimiento = new List<string>();

            if (IdConocimientoTec != 15)
            {
                lstConocimiento.Add(IdConocimientoTec.ToString());
                lstConocimiento.Add("0");
            }
            else
            {
                lstConocimiento.Add("0");
            }

            List<HabilidadConocimiento_DNC> lstAreaConocimiento = Objetivos.ObtenerHabilidadConocimiento_DNC().Where(a => lstConocimiento.Contains(a.IdAreaConoc.ToString())).ToList();

            IEnumerable<SelectListItem> itemHabilidadConocimiento = lstAreaConocimiento.Select(c => new SelectListItem
            {
                Value = c.IdHabilidad.ToString(),
                Text = c.Descripcion
            });

            return Json(itemHabilidadConocimiento, JsonRequestBehavior.AllowGet);
        }

        public JsonResult _LLenaComportamientoBlando(int IdCompetenciaBlanda)
        {
            UIObjetivos Objetivos = new UIObjetivos();

            List<string> lstComportamiento = new List<string>();

            if (IdCompetenciaBlanda != 12)
            {
                lstComportamiento.Add(IdCompetenciaBlanda.ToString());
                lstComportamiento.Add("0");
            }
            else
            {
                lstComportamiento.Add("0");
            }


            List<ComportamientoBlanda_DNC> lstComportamientoBlando = Objetivos.ObtenerComportamientoBlanda_DNC().Where(a => lstComportamiento.Contains(a.IdCompetencia.ToString())).ToList();

            IEnumerable<SelectListItem> itemComportamientoBlando = lstComportamientoBlando.Select(c => new SelectListItem
            {
                Value = c.IdComportamiento.ToString(),
                Text = c.Descripcion
            });

            return Json(itemComportamientoBlando, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult ObtenerInfoConocimientos(int NumEmpleado, string Clave_Puesto)
        {

            UIObjetivos Objetivos = new UIObjetivos();
            List<ConocimientosTecnicos_DNC> LstsConocimientos = Objetivos.ObtenerConocimientosTecnicos_DNC(Clave_Puesto, NumEmpleado);
            ConocimientosTecnicos_DNC ObjConocimientos = new ConocimientosTecnicos_DNC();
            int NumEmpleadoAlta = 0;
            string ClavePuesto = string.Empty;
            int TieneCon = 0;

            if (LstsConocimientos.Count > 0)
            {
                NumEmpleadoAlta = LstsConocimientos.FirstOrDefault().NumEmpleadoAlta;
                ClavePuesto = LstsConocimientos.FirstOrDefault().ClavePuesto;
                TieneCon = LstsConocimientos.FirstOrDefault().TieneConoc;



                return new JsonResult()
                {
                    Data = new
                    {
                        success = true,
                        NumEmpleadoAlta = NumEmpleadoAlta,
                        ClavePuesto = ClavePuesto,
                        TieneCon = TieneCon
                    },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            else
            {
                return new JsonResult()
                {
                    Data = new { success = false },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }



        }


        [HttpPost]
        public JsonResult AddConocimientoTecnico_Arrays(string[] Competencias, string[] Habilidades, string[] Desarrollos, string[] NivelDominioActual, string[] NivelDominioEsperado, string[] NivelImportancia, string[] NivelUrgencia, int NomEmpleadoAlta, string ClavePuesto, string[] DetallesAdicionales, int TieneConoc)
        {

            string Result = string.Empty;

            UIObjetivos servicio = new UIObjetivos();
            UIActividades servAct = new UIActividades();
            List<ConocimientosTecnicos_DNC_Table> lstresp = new List<ConocimientosTecnicos_DNC_Table>();

            if (TieneConoc == 1)
            {

                if (Competencias != null)
                {
                    for (int i = 0; i < Competencias.Length; i++)
                    {
                        lstresp.Add(new ConocimientosTecnicos_DNC_Table { NumEmpleadoAlta = NomEmpleadoAlta, ClavePuesto = ClavePuesto, TieneConoc = TieneConoc, IdCompetencia = int.Parse(Competencias[i].ToString()), IdHabilidad = int.Parse(Habilidades[i].ToString()), OtroHabilidad = "", IdDesarrolloInterno = int.Parse(Desarrollos[i].ToString()), OtroDesarrolloInterno = "", IdNivelDominioActual = int.Parse(NivelDominioActual[i].ToString()), IdNivelDominioEsperado = int.Parse(NivelDominioEsperado[i].ToString()), DetallesAdic = DetallesAdicionales[i].ToString(), IdNivelImportancia = int.Parse(NivelImportancia[i].ToString()), IdNivelUrgencia = int.Parse(NivelUrgencia[i].ToString()) });

                    }
                }

            }

            Result = servicio.AddConocimientoTecnico(NomEmpleadoAlta, ClavePuesto, TieneConoc, lstresp);


            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {

                    Result = Result

                }

            };


        }

        [HttpPost]
        public JsonResult AddConocimientoTecnico(int Action, int IdConocTecnico, int NomEmpleadoAlta, int NumJefe, string ClavePuesto, int TieneConoc, int IdCompetencia, int IdHabilidad, string HabilidadOtro, int IdNivelDominioActual, int IdNivelDominioEsperado, int IdNivelImportancia, int IdNivelUrgencia, string DetallesAdic, string Puesto, int BanderaDirec)
        {

            string Result = string.Empty;

            UIObjetivos servicio = new UIObjetivos();
            UIActividades servAct = new UIActividades();
            List<ConocimientosTecnicos_DNC_Table> lstresp = new List<ConocimientosTecnicos_DNC_Table>();


            Result = servicio.CRUDConocimientoTecnico(Action, IdConocTecnico, NomEmpleadoAlta, NumJefe, ClavePuesto, TieneConoc, IdCompetencia, IdHabilidad, HabilidadOtro, IdNivelDominioActual, IdNivelDominioEsperado, DetallesAdic, IdNivelImportancia, IdNivelUrgencia, Puesto, BanderaDirec);

            List<ConteoAvancePuestos> lstListado = new List<ConteoAvancePuestos>();
            lstListado = servicio.ObtenerConteoAvancePuestos(1, NomEmpleadoAlta);
            int valorconteo = 0;

            if (lstListado.Count > 0)
            {

                valorconteo = lstListado.Count();
            }

            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {

                    Result = Result,
                    valorconteo = valorconteo

                }

            };

        }

        [HttpGet]
        public JsonResult DeleteConocimientoTecnico(int IdConocmientoTecnico, int NumEmpleadoAlta)
        {

            string Result = string.Empty;

            UIObjetivos servicio = new UIObjetivos();
            UIActividades servAct = new UIActividades();
            List<ConocimientosTecnicos_DNC_Table> lstresp = new List<ConocimientosTecnicos_DNC_Table>();

            Result = servicio.CRUDConocimientoTecnico(3, IdConocmientoTecnico, NumEmpleadoAlta, 0, "", 0, 0, 0, "", 0, 0, "", 0, 0, "", 0);

            List<ConteoAvancePuestos> lstListado = new List<ConteoAvancePuestos>();
            lstListado = servicio.ObtenerConteoAvancePuestos(1, NumEmpleadoAlta);
            int valorconteo = 0;

            if (lstListado.Count > 0)
            {

                valorconteo = lstListado.Count();
            }



            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {

                    Result = Result,
                    valorconteo = valorconteo

                }

            };

        }

        [HttpGet]
        public ActionResult listtablaconocimientostec(int TipoConoc, string ClavePuesto, int NoEmpleado)
        {

            UIObjetivos servicio = new UIObjetivos();
            List<ConocimientosTecnicos_DNC> LstsConocimientos = servicio.ObtenerConocimientosTecnicos_DNC(ClavePuesto, NoEmpleado);
            ViewBag.Listado = LstsConocimientos.ToList();
            ViewBag.TipoConoc = TipoConoc;
            ViewBag.ClavePuesto = ClavePuesto;
            ViewBag.NoEmpleado = NoEmpleado;
            return View(LstsConocimientos);
        }

        public ActionResult EditarConocTecnico(int IdConocmientoTecnico, string ClavePuesto, int NumEmpleadoAlta)
        {
            Combos_DNC();
            UIObjetivos Objetivos = new UIObjetivos();
            List<ConocimientosTecnicos_DNC> LstsConocimientos = Objetivos.ObtenerConocimientosTecnicos_DNC(ClavePuesto, NumEmpleadoAlta).Where(a => a.IdConocmientoTecnico == IdConocmientoTecnico).ToList();
            ConocimientosTecnicos_DNC ObjConocimientos = new ConocimientosTecnicos_DNC();
            ViewBag.LstConocimientosTec = LstsConocimientos;
            ObjConocimientos = LstsConocimientos.FirstOrDefault();

            return PartialView("EditarConocTecnico", ObjConocimientos);
        }


        [HttpGet]
        public JsonResult ObtenerInfoConocimientosEspecializados(int NumEmpleado, string Clave_Puesto)
        {

            UIObjetivos Objetivos = new UIObjetivos();
            List<ConocimientosEspecializados_DNC> LstsConocimientos = Objetivos.ObtenerConocimientosEspecializados_DNC(Clave_Puesto, NumEmpleado);
            ConocimientosEspecializados_DNC ObjConocimientos = new ConocimientosEspecializados_DNC();
            int NumEmpleadoAlta = 0;
            string ClavePuesto = string.Empty;
            int TieneCon = 0;

            if (LstsConocimientos.Count > 0)
            {
                NumEmpleadoAlta = LstsConocimientos.FirstOrDefault().NumEmpleadoAlta;
                ClavePuesto = LstsConocimientos.FirstOrDefault().ClavePuesto;
                TieneCon = LstsConocimientos.FirstOrDefault().TieneConoc;



                return new JsonResult()
                {
                    Data = new
                    {
                        success = true,
                        NumEmpleadoAlta = NumEmpleadoAlta,
                        ClavePuesto = ClavePuesto,
                        TieneCon = TieneCon

                    },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            else
            {
                return new JsonResult()
                {
                    Data = new { success = false },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }



        }

        [HttpPost]
        public JsonResult AddConocimientoEspecializados(int Action, int IdConocmientoEspecializado, int NomEmpleadoAlta, int NumJefe, string ClavePuesto, int TieneConoc, int IdAreaCompetenciaTec, int IdHabilidad, string HabilidadOtro, int IdNivelDominioActual, int IdNivelDominioEsperado, int IdNivelImportancia, int IdNivelUrgencia, string DetallesAdic, string Puesto, int BanderaDirec)
        {

            string Result = string.Empty;

            UIObjetivos servicio = new UIObjetivos();
            UIActividades servAct = new UIActividades();
            List<ConocimientosTecnicos_DNC_Table> lstresp = new List<ConocimientosTecnicos_DNC_Table>();


            Result = servicio.CRUDConocimientoEspecializado(Action, IdConocmientoEspecializado, NomEmpleadoAlta, NumJefe, ClavePuesto, TieneConoc, IdAreaCompetenciaTec, IdHabilidad, HabilidadOtro, IdNivelDominioActual, IdNivelDominioEsperado, DetallesAdic, IdNivelImportancia, IdNivelUrgencia, Puesto, BanderaDirec);

            List<ConteoAvancePuestos> lstListado = new List<ConteoAvancePuestos>();
            lstListado = servicio.ObtenerConteoAvancePuestos(2, NomEmpleadoAlta);
            int valorconteo = 0;

            if (lstListado.Count > 0)
            {

                valorconteo = lstListado.Count();
            }



            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {

                    Result = Result,
                    valorconteo = valorconteo

                }

            };

        }

        [HttpGet]
        public ActionResult listtablaconocimientosEspecializados(int TipoConoc, string ClavePuesto, int NoEmpleado)
        {

            UIObjetivos servicio = new UIObjetivos();
            List<ConocimientosEspecializados_DNC> LstsEspecializados = servicio.ObtenerConocimientosEspecializados_DNC(ClavePuesto, NoEmpleado);
            ViewBag.Listado = LstsEspecializados.ToList();
            ViewBag.TipoConoc = TipoConoc;
            return View(LstsEspecializados);
        }

        public ActionResult EditarConocEspec(int IdConocmientoEspecializado, string ClavePuesto, int NumEmpleadoAlta)
        {
            Combos_DNC();
            UIObjetivos Objetivos = new UIObjetivos();
            List<ConocimientosEspecializados_DNC> LstsEspecializados = Objetivos.ObtenerConocimientosEspecializados_DNC(ClavePuesto, NumEmpleadoAlta).Where(a => a.IdConocmientoEspecializado == IdConocmientoEspecializado).ToList();
            ConocimientosEspecializados_DNC ObjConocimientosEsp = new ConocimientosEspecializados_DNC();
            ViewBag.LstConocimientoEspc = LstsEspecializados;
            ObjConocimientosEsp = LstsEspecializados.FirstOrDefault();

            return PartialView("EditarConocEspec", ObjConocimientosEsp);
        }


        [HttpGet]
        public JsonResult DeleteConocimientoEspc(int IdConocmientoEspecializado, int NumEmpleadoAlta)
        {

            string Result = string.Empty;

            UIObjetivos servicio = new UIObjetivos();
            UIActividades servAct = new UIActividades();

            Result = servicio.CRUDConocimientoEspecializado(3, IdConocmientoEspecializado, NumEmpleadoAlta, 0, "", 0, 0, 0, "", 0, 0, "", 0, 0, "", 0);

            List<ConteoAvancePuestos> lstListado = new List<ConteoAvancePuestos>();
            lstListado = servicio.ObtenerConteoAvancePuestos(2, NumEmpleadoAlta);
            int valorconteo = 0;

            if (lstListado.Count > 0)
            {

                valorconteo = lstListado.Count();
            }



            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {

                    Result = Result,
                    valorconteo = valorconteo

                }

            };

        }

        [HttpGet]
        public JsonResult ObtenerInfoConocimientosBlandos(int NumEmpleado, string Clave_Puesto)
        {

            UIObjetivos Objetivos = new UIObjetivos();
            List<ConocimientosBlandos_DNC> LstsConocimientos = Objetivos.ObtenerConocimientosBlandos_DNC(Clave_Puesto, NumEmpleado);
            ConocimientosBlandos_DNC ObjConocimientos = new ConocimientosBlandos_DNC();
            int NumEmpleadoAlta = 0;
            string ClavePuesto = string.Empty;
            int TieneCon = 0;

            if (LstsConocimientos.Count > 0)
            {
                NumEmpleadoAlta = LstsConocimientos.FirstOrDefault().NumEmpleadoAlta;
                ClavePuesto = LstsConocimientos.FirstOrDefault().ClavePuesto;
                TieneCon = LstsConocimientos.FirstOrDefault().TieneConoc;


                return new JsonResult()
                {
                    Data = new
                    {
                        success = true,
                        NumEmpleadoAlta = NumEmpleadoAlta,
                        ClavePuesto = ClavePuesto,
                        TieneCon = TieneCon
                    },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            else
            {
                return new JsonResult()
                {
                    Data = new { success = false },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }


        }

        [HttpPost]
        public JsonResult AddConocimientoBlandos(int Action, int IdConocmientoBlandos, int NomEmpleadoAlta, int NumJefe, string ClavePuesto, int TieneConoc, int IdCompetenciaBlanda, int IdComportamientoBlando, string OtroComportamientoBlando, int IdNivelDominioActual, int IdNivelDominioEsperado, int IdNivelImportancia, int IdNivelUrgencia, string DetallesAdic, int IdConsecuencia, string Puesto, int BanderaDirec)
        {

            string Result = string.Empty;

            UIObjetivos servicio = new UIObjetivos();
            UIActividades servAct = new UIActividades();


            Result = servicio.CRUDConocimientoBlando(Action, IdConocmientoBlandos, NomEmpleadoAlta, NumJefe, ClavePuesto, TieneConoc, IdCompetenciaBlanda, IdComportamientoBlando, OtroComportamientoBlando, IdNivelDominioActual, IdNivelDominioEsperado, DetallesAdic, IdNivelImportancia, IdNivelUrgencia, IdConsecuencia, Puesto, BanderaDirec);

            List<ConteoAvancePuestos> lstListado = new List<ConteoAvancePuestos>();
            lstListado = servicio.ObtenerConteoAvancePuestos(3, NomEmpleadoAlta);
            int valorconteo = 0;

            if (lstListado.Count > 0)
            {

                valorconteo = lstListado.Count();
            }



            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {

                    Result = Result,
                    valorconteo = valorconteo

                }

            };

        }

        [HttpGet]
        public ActionResult listtablaconocimientosBlandos(int TipoConoc, string ClavePuesto, int NoEmpleado)
        {

            UIObjetivos servicio = new UIObjetivos();
            List<ConocimientosBlandos_DNC> LstsBlandos = servicio.ObtenerConocimientosBlandos_DNC(ClavePuesto, NoEmpleado);
            ViewBag.Listado = LstsBlandos.ToList();
            ViewBag.TipoConoc = TipoConoc;
            return View(LstsBlandos);
        }

        public ActionResult EditarConocBlandos(int IdConocmientoBlandos, string ClavePuesto, int NumEmpleadoAlta)
        {
            Combos_DNC();
            UIObjetivos Objetivos = new UIObjetivos();
            List<ConocimientosBlandos_DNC> LstsBlandos = Objetivos.ObtenerConocimientosBlandos_DNC(ClavePuesto, NumEmpleadoAlta).Where(a => a.IdConocmientoBlandos == IdConocmientoBlandos).ToList();
            ConocimientosBlandos_DNC ObjConocimientosBlandos = new ConocimientosBlandos_DNC();
            ViewBag.LstConocimientoBlandos = LstsBlandos;
            ObjConocimientosBlandos = LstsBlandos.FirstOrDefault();

            return PartialView("EditarConocBlandos", ObjConocimientosBlandos);
        }


        [HttpGet]
        public JsonResult DeleteConocimientoBlandos(int IdConocmientoBlandos, int NumEmpleadoAlta)
        {

            string Result = string.Empty;

            UIObjetivos servicio = new UIObjetivos();

            Result = servicio.CRUDConocimientoBlando(3, IdConocmientoBlandos, NumEmpleadoAlta, 0, "", 0, 0, 0, "", 0, 0, "", 0, 0, 0, "", 0);

            List<ConteoAvancePuestos> lstListado = new List<ConteoAvancePuestos>();
            lstListado = servicio.ObtenerConteoAvancePuestos(3, NumEmpleadoAlta);
            int valorconteo = 0;

            if (lstListado.Count > 0)
            {

                valorconteo = lstListado.Count();
            }



            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {

                    Result = Result,
                    valorconteo = valorconteo

                }

            };

        }

        [HttpGet]
        public JsonResult ListaPuestos(int NoEmpleadoAlta, int TipoDNC)
        {

            UIObjetivos Objetivos = new UIObjetivos();
            List<PuestosJefe> LstsPuestosJefe = Objetivos.ObtenerPuestosJefe(NoEmpleadoAlta, TipoDNC);
            int ConteoPuestos = 0;
            int TerminoPuestos = 0;
            ConteoPuestos = LstsPuestosJefe.Count();
            TerminoPuestos = LstsPuestosJefe.Where(a => a.Conteo == 3).ToList().Count();


            //List<ListotalEmpleadoConcTecnico> lsttotalempleadostecnicos = new List<ListotalEmpleadoConcTecnico>();
            //lsttotalempleadostecnicos = servicio.ObtenerListatotalconocTenicos(1213, "");

            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {

                    ConteoPuestos = ConteoPuestos,
                    TerminoPuestos = TerminoPuestos,
                    view = RenderHelper.PartialView(this, "CargarListaPuesto", LstsPuestosJefe),
                }

            };
        }

        [HttpGet]
        public ActionResult AgregarEspecialista(int NoEmpleadoAlta, int EstatusDNC, int TipoDNC)
        {

            UIObjetivos servicio = new UIObjetivos();

            List<ListadoEspeializacion> Lstsespecialista = servicio.ObtenerListadoEspecializacion(NoEmpleadoAlta, TipoDNC);
            IEnumerable<SelectListItem> itemsEspecialista = Lstsespecialista.Select(c => new SelectListItem
            {
                Value = c.Empleado.ToString(),
                Text = c.Nombre

            });
            ViewBag.Especialista = itemsEspecialista;

            ViewBag.NoEmpleadoAlta = NoEmpleadoAlta;
            ViewBag.EstatusDNC = EstatusDNC;
            ViewBag.TipoDNC = TipoDNC;

            return View();
        }
        [HttpGet]
        public JsonResult TerminarEspecialista(int NumEmpleadoAlta, int TipoDNC)
        {

            UIObjetivos Objetivos = new UIObjetivos();
            string Result = string.Empty;

            Result = Objetivos.TerminarEspecialista(NumEmpleadoAlta, TipoDNC);

            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {

                    Result = Result
                }

            };
        }

        [HttpPost]
        public JsonResult AddUpdateSeguimientoSolDNC(int NumEmpleadoAlta, int EstatusVideo)
        {

            string Result = string.Empty;

            UIObjetivos servicio = new UIObjetivos();

            Result = servicio.AddUpdateSeguimientoSolDNC(NumEmpleadoAlta, EstatusVideo);


            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {
                    success = true,
                    Result = Result,

                }

            };

        }

        [HttpGet]
        public ActionResult listtablaProgramacionFormacion(int NoEmpleadoAlta, int TipoDNC)
        {

            UIObjetivos servicio = new UIObjetivos();
            List<ProgramacionFormacionDNC> LstsProgramacion = servicio.ObtenerProgramacionFormacion(NoEmpleadoAlta);
            ViewBag.Listado = LstsProgramacion.ToList();
            ViewBag.NoEmpleadoAlta = NoEmpleadoAlta;
            ViewBag.TipoDNC = TipoDNC;
            return View(LstsProgramacion);
        }

        [HttpPost]
        public JsonResult AddUpdateProgramaFormacion_DNC(int Action, int IdPrograma, int Empleado, string NombreCompleto, string EspecialistaDetalle, int NumEmpleadoAlta)
        {

            string Result = string.Empty;
            //string idEmpleado = string.Join(",", Empleado);
            UIObjetivos servicio = new UIObjetivos();

            Result = servicio.AddUpdateProgramaFormacion_DNC(Action, IdPrograma, NumEmpleadoAlta, Empleado, NombreCompleto, EspecialistaDetalle);


            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {
                    success = true,
                    Result = Result,

                }

            };

        }


        [HttpGet]
        public JsonResult DeleteProgamacionEsp(int IdPrograma)
        {

            string Result = string.Empty;

            UIObjetivos servicio = new UIObjetivos();

            Result = servicio.AddUpdateProgramaFormacion_DNC(3, IdPrograma, 0, 0, "", "");


            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {

                    Result = Result,

                }

            };

        }

        public ActionResult EditarProgEsp(int IdPrograma, int NumEmpleadoAlta, string TipoDNC)
        {
            Combos_DNC();
            UIObjetivos servicio = new UIObjetivos();
            List<ListadoEspeializacion> Lstsespecialista = servicio.ObtenerListadoEspecializacion(NumEmpleadoAlta, int.Parse(TipoDNC));
            IEnumerable<SelectListItem> itemsEspecialista = Lstsespecialista.Select(c => new SelectListItem
            {
                Value = c.Empleado.ToString(),
                Text = c.Nombre

            });
            ViewBag.Especialista = itemsEspecialista;
            List<ProgramacionFormacionDNC> LstsProgramacion = servicio.ObtenerProgramacionFormacion(NumEmpleadoAlta).Where(a => a.IdPrograma == IdPrograma).ToList();
            ProgramacionFormacionDNC ObjProgramacion = new ProgramacionFormacionDNC();
            ViewBag.LstProgramacion = LstsProgramacion;
            ObjProgramacion = LstsProgramacion.FirstOrDefault();

            return PartialView("EditarProgEsp", ObjProgramacion);
        }


        [HttpGet]
        public ActionResult lsttotalempleadostecnicos(int NumJefe, string ClavePuesto)
        {

            UIObjetivos servicio = new UIObjetivos();
            List<ListotalEmpleadoConcTecnico> lsttotalempleadostecnicos = new List<ListotalEmpleadoConcTecnico>();
            lsttotalempleadostecnicos = servicio.ObtenerListatotalconocTenicos(NumJefe, ClavePuesto);
            ViewBag.Listado = lsttotalempleadostecnicos.ToList();
            ViewBag.NumJefe = NumJefe;
            return View(lsttotalempleadostecnicos);

        }


        public ActionResult VerDetallePuestos(string IdConocmientoTecnico, string ClavePuesto, string Puesto)
        {
            UIObjetivos servicio = new UIObjetivos();
            Combos_DNC();
            List<string> lstConocimientos = new List<string>();
            List<string> lstClvPuestos = new List<string>();
            List<string> lstPuestos = new List<string>();

            if (IdConocmientoTecnico.Contains(","))
            {
                string[] valores = IdConocmientoTecnico.Split(',');

                foreach (var item in valores)
                {
                    lstConocimientos.Add(item);
                }
            }
            else
            {
                lstConocimientos.Add(IdConocmientoTecnico.ToString());

            }
            if (ClavePuesto.Contains(","))
            {
                string[] valores = ClavePuesto.Split(',');

                foreach (var item in valores)
                {
                    lstClvPuestos.Add(item);
                }
            }
            else
            {
                lstClvPuestos.Add(ClavePuesto.ToString());

            }
            if (Puesto.Contains(","))
            {
                string[] valores = Puesto.Split(',');

                foreach (var item in valores)
                {
                    lstPuestos.Add(item);
                }
            }
            else
            {
                lstPuestos.Add(Puesto.ToString());

            }

            List<ConocimientosTecnicos_DNC> LstsConocimientostodos = servicio.ObtenerConocimientosTecnicos_DNC("", 0).Where(a => lstConocimientos.Contains(a.IdConocmientoTecnico.ToString()) && lstClvPuestos.Contains(a.ClavePuesto.ToString())).ToList();


            ViewBag.ListaPuesto = LstsConocimientostodos;
            ViewBag.Puesto = lstPuestos;
            ViewBag.Conteo = lstPuestos.Count();
            return PartialView("VerDetallePuestos", LstsConocimientostodos);
        }

        [HttpPost]
        public JsonResult AutRecConocTec(int Action, int IdConocmientoTecnico, int IdCompetencia, int IdHabilidad, string OtroHabilidad, int IdNivelDominioActual, int IdNivelDominioEsperado, int IdNivelImportancia, int IdNivelUrgencia, int NumJefeAlta, string ClavePuesto, string DetallesAdic)
        {

            string Result = string.Empty;

            UIObjetivos servicio = new UIObjetivos();

            Result = servicio.AutRecConocTecnicos_Direc(Action, IdConocmientoTecnico, IdCompetencia, IdHabilidad, OtroHabilidad, IdNivelDominioActual, IdNivelDominioEsperado, IdNivelImportancia, IdNivelUrgencia, DetallesAdic);
            List<ConocimientosTecnicos_DNC> LstsConocimientos = servicio.ObtenerConocimientosTecnicos_DNC(ClavePuesto, NumJefeAlta).Where(a => a.IdConocmientoTecnico == IdConocmientoTecnico).ToList();
            ConocimientosTecnicos_DNC Conoc = new ConocimientosTecnicos_DNC();
            Conoc = LstsConocimientos.FirstOrDefault();


            //List<ListotalEmpleadoConcTecnico> lsttotalempleadostecnicos = new List<ListotalEmpleadoConcTecnico>();
            //lsttotalempleadostecnicos = servicio.ObtenerListatotalconocTenicos(1213, "");


            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {
                    success = true,
                    Result = Result,
                    Autorizado = Conoc.Autorizado,
                    Rechazado = Conoc.Rechazado,
                    TieneConoc = Conoc.TieneConoc
                    //view = RenderHelper.PartialView(this, "lsttotalempleadostecnicos", lsttotalempleadostecnicos),

                }

            };

        }
        [HttpPost]
        public JsonResult AutRecConocEsp(int Action, int IdConocmientoEspecializado, int IdAreaConoc, int IdHabilidad, String OtroHabilidad, int IdNivelDominioActual, int IdNivelDominioEsperado, int IdNivelImportancia, int IdNivelUrgencia, int NumJefeAlta, string ClavePuesto, string DetallesAdic)
        {

            string Result = string.Empty;

            UIObjetivos servicio = new UIObjetivos();

            Result = servicio.AutRecConocEspecializacion_Direc(Action, IdConocmientoEspecializado, IdAreaConoc, IdHabilidad, OtroHabilidad, IdNivelDominioActual, IdNivelDominioEsperado, IdNivelImportancia, IdNivelUrgencia, DetallesAdic);
            List<ConocimientosEspecializados_DNC> LstsEspecializados = servicio.ObtenerConocimientosEspecializados_DNC(ClavePuesto, NumJefeAlta).Where(a => a.IdConocmientoEspecializado == IdConocmientoEspecializado).ToList();
            ConocimientosEspecializados_DNC conocimientosEsp = new ConocimientosEspecializados_DNC();
            conocimientosEsp = LstsEspecializados.FirstOrDefault();
            //List<ListotalEmpleadoConcTecnico> lsttotalempleadostecnicos = new List<ListotalEmpleadoConcTecnico>();
            //lsttotalempleadostecnicos = servicio.ObtenerListatotalconocTenicos(1213, "");


            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {
                    success = true,
                    Result = Result,
                    Autorizado = conocimientosEsp.Autorizado,
                    Rechazado = conocimientosEsp.Rechazado,
                    TieneConoc = conocimientosEsp.TieneConoc
                    //view = RenderHelper.PartialView(this, "lsttotalempleadostecnicos", lsttotalempleadostecnicos),

                }

            };

        }
        [HttpPost]
        public JsonResult AutRecConocBlandos(int Action, int IdConocmientoBlandos, int IdCompetenciaBlanda, int IdComportamientoBlando, string OtroComportamientoBlando, int IdNivelDominioActual, int IdNivelDominioEsperado, int IdNivelImportancia, int IdNivelUrgencia, int Consecuencia, int NumJefeAlta, string ClavePuesto, string DetallesAdic)
        {

            string Result = string.Empty;

            UIObjetivos servicio = new UIObjetivos();

            Result = servicio.AutRecConocBlandos_Direc(Action, IdConocmientoBlandos, IdCompetenciaBlanda, IdComportamientoBlando, OtroComportamientoBlando, IdNivelDominioActual, IdNivelDominioEsperado, IdNivelImportancia, IdNivelUrgencia, Consecuencia, DetallesAdic);
            List<ConocimientosBlandos_DNC> LstsBlandas = servicio.ObtenerConocimientosBlandos_DNC(ClavePuesto, NumJefeAlta).Where(a => a.IdConocmientoBlandos == IdConocmientoBlandos).ToList();
            ConocimientosBlandos_DNC conocimientosBlandas = new ConocimientosBlandos_DNC();
            conocimientosBlandas = LstsBlandas.FirstOrDefault();
            //List<ListotalEmpleadoConcTecnico> lsttotalempleadostecnicos = new List<ListotalEmpleadoConcTecnico>();
            //lsttotalempleadostecnicos = servicio.ObtenerListatotalconocTenicos(1213, "");


            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {
                    success = true,
                    Result = Result,
                    Autorizado = conocimientosBlandas.Autorizado,
                    Rechazado = conocimientosBlandas.Rechazado,
                    TieneConoc = conocimientosBlandas.TieneConoc
                    //view = RenderHelper.PartialView(this, "lsttotalempleadostecnicos", lsttotalempleadostecnicos),

                }

            };

        }


        [HttpGet]
        public JsonResult ReportePuestos(int NumDirec)
        {
            UIObjetivos servicio = new UIObjetivos();

            List<ListaGraficaDirector> objLista = servicio.InfoGraficaPuestos(NumDirec);

            return Json(objLista, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult MandarRecordatorio(int NomEmpleado)
        {

            string Result = string.Empty;

            UIObjetivos servicio = new UIObjetivos();

            Result = servicio.MandarRecordatorioDNC(NomEmpleado);


            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {
                    success = true,
                    Result = Result,

                }

            };

        }


        [HttpGet]
        public ActionResult listaPuestoDirec(int NumJefe)
        {

            UIObjetivos servicio = new UIObjetivos();
            List<ListaPuestosDirector> lsttaPuestoDirec = new List<ListaPuestosDirector>();
            lsttaPuestoDirec = servicio.ObtenerListaPuestosDirector(NumJefe);
            ViewBag.Listado = lsttaPuestoDirec.ToList();
            ViewBag.NumJefe = NumJefe;
            return View(lsttaPuestoDirec);

        }

        [HttpPost]
        public ActionResult LoadSubPuestosAut(int Id_Elemento = 0, int NumDirec = 0)
        {

            try
            {
                UIObjetivos servicio = new UIObjetivos();
                var validado = 0;
                var validado1 = 0;
                ViewBag.busqueda = 1;
                ViewBag.Entra = 1;
                ViewBag.EntraColap = 1;
                ViewData["GroupIDModel"] = Id_Elemento;
                ViewBag.NumEnpleadoJefe = Id_Elemento;
                ViewBag.NumDirec = NumDirec;


                List<PuestosJefe> LstsPuestosJefe = servicio.ObtenerPuestosJefe(Id_Elemento, 1);



                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        error = validado
                        ,
                        error1 = validado1
                        ,
                        view = RenderHelper.PartialView(this, "_ObtenerPusestosDirecRows", LstsPuestosJefe)
                        ,
                        Id_Elemento = Id_Elemento

                    }

                };
            }
            catch (Exception ex)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }

        }

        public PartialViewResult _ObtenerPusestosDirecRows(int Id_Elemento)
        {

            //UIActividades servicio = new UIActividades();
            //List<SubActividadesUIModel> menu = new List<SubActividadesUIModel>();
            //menu = servicio.ObtieneSubActividades(0, Id_Objetivo, 0);


            return PartialView("_ObtenerPusestosDirecRows");
        }


        [HttpGet]
        public ActionResult AutNecesidadesPuesto(string ClavePuesto, int NumJefe, int NumDirec, string Puesto)
        {

            UIObjetivos Objetivos = new UIObjetivos();
            List<ConocimientosTecnicos_DNC> LstsConocimientos = Objetivos.ObtenerConocimientosTecnicos_DNC(ClavePuesto, NumJefe);
            List<ConocimientosEspecializados_DNC> LstsEspecializados = Objetivos.ObtenerConocimientosEspecializados_DNC(ClavePuesto, NumJefe);
            List<ConocimientosBlandos_DNC> LstsBlandas = Objetivos.ObtenerConocimientosBlandos_DNC(ClavePuesto, NumJefe);
            List<ProgramacionFormacionDNC> LstsProgramacion = Objetivos.ObtenerProgramacionFormacion(NumJefe).ToList();
            //List<ProgramacionFormacionDNC> LstsProgramacion = Objetivos.ObtenerProgramacionFormacion(NumJefe).Where(a => a.Clave_puesto == ClavePuesto).ToList();
            ViewBag.ListadoTec = LstsConocimientos.ToList();
            ViewBag.ListadoEspc = LstsEspecializados.ToList();
            ViewBag.ListadoBlandas = LstsBlandas.ToList();
            ViewBag.LstsProgramacion = LstsProgramacion.ToList();
            ViewBag.ClavePuesto = ClavePuesto;
            ViewBag.NumDirec = NumDirec;
            ViewBag.NumJefe = NumJefe;
            ViewBag.puesto = Puesto;
            if (LstsConocimientos.Count > 0)
            {
                ViewBag.Responsable = LstsConocimientos.ToList().FirstOrDefault().NombreResponsable;
            }
            else
            {
                ViewBag.Responsable = "";
            }

            Combos_DNC();

            return View();
        }


        [HttpPost]
        public JsonResult AprobarTodasNecesidades(string ClavePuesto)
        {

            string Result = string.Empty;

            UIObjetivos servicio = new UIObjetivos();

            Result = servicio.AprobarTodasNecesidades_Direc(ClavePuesto);

            //List<ListotalEmpleadoConcTecnico> lsttotalempleadostecnicos = new List<ListotalEmpleadoConcTecnico>();
            //lsttotalempleadostecnicos = servicio.ObtenerListatotalconocTenicos(1213, "");


            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {
                    success = true,
                    Result = Result
                    //view = RenderHelper.PartialView(this, "lsttotalempleadostecnicos", lsttotalempleadostecnicos),

                }

            };

        }

        [HttpPost]
        public JsonResult Aceptar_CerrarAutNec(int NumAlta)
        {
            UIObjetivos servicio = new UIObjetivos();
            int NumeroEmpledoJefe = int.Parse(Session["NoEmp"].ToString());
            ViewBag.NumJefe = NumeroEmpledoJefe;
            List<ListaPuestosDirector> lsttaPuestoDirec = new List<ListaPuestosDirector>();
            lsttaPuestoDirec = servicio.ObtenerListaPuestosDirector(NumeroEmpledoJefe);

            List<PuestosJefe> LstsPuestosJefe = servicio.ObtenerPuestosJefe(NumAlta, 1);

            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {

                    view = RenderHelper.PartialView(this, "listaPuestoDirec", lsttaPuestoDirec)


                }

            };

        }

        public ActionResult MostrarEspecialistasAut(int NumEmpeladoAlta)
        {

            UIObjetivos servicio = new UIObjetivos();
            List<ProgramacionFormacionDNC> LstsProgramacion = servicio.ObtenerProgramacionFormacion(NumEmpeladoAlta);
            ViewBag.Listado = LstsProgramacion;

            return View();
        }

        [HttpGet]
        public ActionResult ModalNotificar(int TipoNecesidad, int Id, int NumEmpeladoAlta)
        {


            ViewBag.TipoNecesidad = TipoNecesidad;
            ViewBag.Id = Id;
            ViewBag.NumEmpeladoAlta = NumEmpeladoAlta;

            return View();
        }




        [HttpPost]
        public JsonResult MandarCorreoNotificacion(int TipoNecesidad, int Id, int NumEmpeladoAlta, string Necesidad)
        {

            string Result = string.Empty;

            UIObjetivos servicio = new UIObjetivos();

            Result = servicio.NotificacionLiderDNC(TipoNecesidad, NumEmpeladoAlta, Id, Necesidad);


            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {
                    success = true,
                    Result = Result

                }

            };

        }


        [HttpPost]
        public JsonResult AutRecProgramacionEspc(int Action, int IdPrograma, string Clave_puesto, int NumJefe)
        {

            string Result = string.Empty;

            UIObjetivos servicio = new UIObjetivos();

            Result = servicio.AddUpdateProgramaFormacion_DNC(Action, IdPrograma, 0, 0, "", "");

            List<ProgramacionFormacionDNC> LstsProgramacion = servicio.ObtenerProgramacionFormacion(NumJefe).Where(a => a.Clave_puesto == Clave_puesto && a.IdPrograma == IdPrograma).ToList();

            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {

                    Result = Result,
                    View = LstsProgramacion,
                    Autorizado = LstsProgramacion.FirstOrDefault().Autorizado,
                    Rechazado = LstsProgramacion.FirstOrDefault().Rechazado

                }

            };

        }


        [HttpPost]
        public ActionResult LoadSubObjetivosEvaluar(int Id_Elemento = 0, int EvaluacionId = 0, int EstatusObjId = 0, int IdComportamientoEval = 0, decimal PromedioComp = 0, string NombreCorto = "", string NombreJefe = "", decimal Promedio = 0, int NumeroEmpleadoJefe = 0)
        {

            try
            {
                UIObjetivos servicio = new UIObjetivos();
                var validado = 0;
                var validado1 = 0;
                ViewBag.busqueda = 1;
                int valor_nuevo = 0;
                decimal valorpeso = 0;
                decimal valormultiplicado = 0;
                decimal Result = 0;
                decimal ResultJefe = 0;
                string valorsindecimal = "";
                decimal valorpocentaje = .70m;
                decimal promfinal = 0;
                ViewBag.Entra = 1;
                ViewBag.EntraColap = 1;
                ViewData["GroupIDModel"] = Id_Elemento;
                ViewBag.NumEmpleadoEval = Id_Elemento;
                ViewBag.EvaluacionId = EvaluacionId;
                ViewBag.EstatusObjId = EstatusObjId;
                ViewBag.IdComportamientoEval = IdComportamientoEval;
                ViewBag.PromedioCom = PromedioComp;
                ViewBag.NombreCorto = NombreCorto;
                ViewBag.NombreJefe = NombreJefe;
                ViewBag.Promedio = Promedio;
                ViewBag.NumeroEmpleadoJefe = NumeroEmpleadoJefe;
                ViewBag.ValBandera = 0;

                UIActividades servAct = new UIActividades();
                List<ObjetivosUIModel> lstObjetivos = new List<ObjetivosUIModel>();
                lstObjetivos = servicio.ObtenerObjetivos(Id_Elemento, EvaluacionId, null, 0).ToList();//tambien preguntar si es de medicion***

                List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
                lstempleado = servicio.ObtenerEmpleado(Id_Elemento).Where(x => x.EvaluacionId == EvaluacionId).ToList();
                foreach (var item in lstempleado)
                {
                    //Obtengo las Actividades
                    ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                    ViewBag.EstatusEvaluacion = item.EstatusEva;
                    ViewBag.IdTipoRevision = item.IdTipoRevision;
                    ViewBag.AutoEva = item.TipoCalif;
                    ViewBag.FechaIni = item.FechaInicio;
                    ViewBag.FechaFin = item.FechaFin;
                    ViewBag.Autorizado = item.Autorizado;
                    ViewBag.ComportamientoId = item.IdComportamientoEval;
                }
                foreach (var item in lstObjetivos)
                {
                    ViewBag.AutoEva = item.TipoCalif;
                    //Obtiene la suma de los pesos 
                    valor_nuevo = item.Peso + valor_nuevo;
                    //Obtiene el promedio de la calificacion de colaborador

                    //Obtiene el Numero de empleado
                    ViewBag.NumEmpJefe = item.NumeroEmpleadoJefe;
                    //Obtiene de que Tipo viene Medicion u Obetivos 
                    ViewBag.TipoEval = item.Tipo;

                    if (lstObjetivos.Count() == 1)  //Codigo por el momento cuando el colab solo ponga un objetivo de 100
                    {
                        if (item.Peso == 100)
                        {
                            if (item.CalificacionPropia == 100)
                            {
                                Result = 100;
                            }
                            else
                            {
                                Result = 100 * decimal.Parse("0." + item.CalificacionPropia);
                            }

                            if (item.CalificacionJefe != "")
                            {

                                if (int.Parse(item.CalificacionJefe) == 100)
                                {
                                    ResultJefe = 70;
                                }
                                else
                                {

                                    ResultJefe = 70 * decimal.Parse("0." + item.CalificacionJefe);
                                }
                            }
                        }
                    }
                    else
                    {

                        if (item.Peso <= 9)
                        {
                            valorpeso = decimal.Parse("0.0" + item.Peso);
                        }
                        else
                        {
                            valorpeso = decimal.Parse("0." + item.Peso);
                        }
                        if (item.TipoCalif == 1) // solo si el colaborador puede autoevaluarse
                        {

                            valormultiplicado = item.CalificacionPropia * valorpeso;
                            Result += valormultiplicado;
                        }



                        //Obtiene el promedio de la calificacion del jefe 
                        if (item.CalificacionJefe != "")
                        {
                            if ((item.NumeroEmpleado == 1297 || item.NumeroEmpleado == 1213 || item.NumeroEmpleado == 890 || item.NumeroEmpleado == 782 || item.NumeroEmpleado == 1272 || item.NumeroEmpleado == 3056 || item.NumeroEmpleado == 345 || item.NumeroEmpleado == 991 || item.NumeroEmpleado == 3476 || item.NumeroEmpleado == 3477 || item.NumeroEmpleado == 3478 || item.NumeroEmpleado == 3479 || item.NumeroEmpleado == 3480 || item.NumeroEmpleado == 3481 || item.NumeroEmpleado == 3482 || item.NumeroEmpleado == 3483 || item.NumeroEmpleado == 3484 || item.NumeroEmpleado == 3485 || item.NumeroEmpleado == 3486 || item.NumeroEmpleado == 3487 || item.NumeroEmpleado == 3488 || item.NumeroEmpleado == 3489 || item.NumeroEmpleado == 1383 || item.NumeroEmpleado == 1548 || item.NumeroEmpleado == 1731 || item.NumeroEmpleado == 1938 || item.NumeroEmpleado == 3370 || item.NumeroEmpleado == 3384 || item.NumeroEmpleado == 1515) && item.iClavePeriodo != 4)
                            {

                                valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                                ResultJefe += valormultiplicado;
                            }
                            else
                            {
                                valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                                ResultJefe += decimal.Round(decimal.Round(valormultiplicado, 2) * decimal.Round(valorpocentaje, 2), 2);
                            }
                        }
                    }
                    ViewBag.Actividades = item.Actividades;
                    ViewBag.ClavePeriodo = item.iClavePeriodo;

                    item.SubActividadesCont = servAct.ObtieneSubActividades(0, item.ObjetivoId, 0, 0);


                }

                if (Result.ToString().Contains(".00"))
                {
                    valorsindecimal = Result.ToString("G0");
                    ViewBag.Calificacion = valorsindecimal;
                }
                else
                {
                    ViewBag.Calificacion = Result;
                }
                //if (ResultJefe.ToString().Contains(".00"))
                //{
                //    valorsindecimal = ResultJefe.ToString("G0");
                //    ViewBag.CalJefe = valorsindecimal;
                //}
                //else
                //{

                //}

                promfinal = decimal.Round(PromedioComp, 2) + decimal.Round(ResultJefe, 2);
                ViewBag.CalJefe_Eva = ResultJefe;
                ViewBag.PromFinal = decimal.Round(promfinal, 2).ToString("G0");
                ViewBag.Suma = valor_nuevo;
                ViewBag.Suma = valor_nuevo;


                //Obtengo el numero de colaboradores
                List<EvaluacionDetalleUIModel> lstColaboradores = new List<EvaluacionDetalleUIModel>();
                lstColaboradores = servicio.ObtenerListaColaboradores(NumeroEmpleadoJefe, EvaluacionId).ToList();

                ViewBag.NumEmpleados = lstColaboradores.Count();

                List<ComportamientoEvaluacion> lstCoportamiento = new List<ComportamientoEvaluacion>();
                List<ComportamientoResEval> lstres = servicio.ObtenerRespuestaComportamiento(Id_Elemento, EvaluacionId, IdComportamientoEval);
                lstCoportamiento = servicio.ObtenerCuestionarioEvalJefe_2(Id_Elemento,EvaluacionId);
                if (IdComportamientoEval == 6) //son 100%comportamiento
                {

                    ObjetivosUIModel appointment = new ObjetivosUIModel();
                    appointment.NumeroEmpleado = Id_Elemento;
                    appointment.EvaluacionId = EvaluacionId;
                    lstObjetivos.Add(appointment);

                    ViewBag.CalJefe_Eva = Promedio;
                    ViewBag.NumEmpJefe = NumeroEmpleadoJefe;
                    ViewBag.IdComportamientoEval = IdComportamientoEval;

                }

                ViewBag.Comportamiento = lstCoportamiento;

                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        error = validado
                                            ,
                        error1 = validado1
                                            ,
                        view = RenderHelper.PartialView(this, "_ObtenerObjetivosRowsColab", lstObjetivos)
                                            ,
                        Id_Elemento = Id_Elemento

                    }

                };
            }
            catch (Exception ex)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }

        }

        [HttpPost]
        public ActionResult LoadSubObjetivosEvaluarOp(int Id_Elemento = 0, int EvaluacionId = 0, int EstatusObjId = 0, int IdComportamientoEval = 0, decimal PromedioComp = 0, string NombreCorto = "", string NombreJefe = "", decimal Promedio = 0, int NumeroEmpleadoJefe = 0)
        {

            try
            {
                UIObjetivos servicio = new UIObjetivos();
                var validado = 0;
                var validado1 = 0;
                ViewBag.busqueda = 1;
                int valor_nuevo = 0;
                decimal valorpeso = 0;
                decimal valormultiplicado = 0;
                decimal Result = 0;
                decimal ResultJefe = 0;
                string valorsindecimal = "";
                decimal valorpocentaje = .70m;
                decimal promfinal = 0;
                ViewBag.Entra = 1;
                ViewBag.EntraColap = 1;
                ViewData["GroupIDModelOP"] = Id_Elemento;
                ViewBag.NumEmpleadoEval = Id_Elemento;
                ViewBag.EvaluacionId = EvaluacionId;
                ViewBag.EstatusObjId = EstatusObjId;
                ViewBag.IdComportamientoEval = IdComportamientoEval;
                ViewBag.PromedioCom = PromedioComp;
                ViewBag.NombreCorto = NombreCorto;
                ViewBag.NombreJefe = NombreJefe;
                ViewBag.Promedio = Promedio;
                ViewBag.NumeroEmpleadoJefe = NumeroEmpleadoJefe;
                ViewBag.ValBandera = 0;

                UIActividades servAct = new UIActividades();
                List<ObjetivosUIModel> lstObjetivos = new List<ObjetivosUIModel>();
                lstObjetivos = servicio.ObtenerObjetivos(Id_Elemento, EvaluacionId, null, 0).ToList();//tambien preguntar si es de medicion***

                List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
                lstempleado = servicio.ObtenerEmpleado(Id_Elemento).Where(x => x.EvaluacionId == EvaluacionId).ToList();
                foreach (var item in lstempleado)
                {
                    //Obtengo las Actividades
                    ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                    ViewBag.EstatusEvaluacion = item.EstatusEva;
                    ViewBag.IdTipoRevision = item.IdTipoRevision;
                    ViewBag.AutoEva = item.TipoCalif;
                    ViewBag.FechaIni = item.FechaInicio;
                    ViewBag.FechaFin = item.FechaFin;
                    ViewBag.Autorizado = item.Autorizado;
                    ViewBag.ComportamientoId = item.IdComportamientoEval;
                }
                foreach (var item in lstObjetivos)
                {
                    ViewBag.AutoEva = item.TipoCalif;
                    //Obtiene la suma de los pesos 
                    valor_nuevo = item.Peso + valor_nuevo;
                    //Obtiene el promedio de la calificacion de colaborador

                    //Obtiene el Numero de empleado
                    ViewBag.NumEmpJefe = item.NumeroEmpleadoJefe;
                    //Obtiene de que Tipo viene Medicion u Obetivos 
                    ViewBag.TipoEval = item.Tipo;

                    if (lstObjetivos.Count() == 1)  //Codigo por el momento cuando el colab solo ponga un objetivo de 100
                    {
                        if (item.Peso == 100)
                        {
                            if (item.CalificacionPropia == 100)
                            {
                                Result = 100;
                            }
                            else
                            {
                                Result = 100 * decimal.Parse("0." + item.CalificacionPropia);
                            }

                            if (item.CalificacionJefe != "")
                            {

                                if (int.Parse(item.CalificacionJefe) == 100)
                                {
                                    ResultJefe = 70;
                                }
                                else
                                {

                                    ResultJefe = 70 * decimal.Parse("0." + item.CalificacionJefe);
                                }
                            }
                        }
                    }
                    else
                    {

                        if (item.Peso <= 9)
                        {
                            valorpeso = decimal.Parse("0.0" + item.Peso);
                        }
                        else
                        {
                            valorpeso = decimal.Parse("0." + item.Peso);
                        }
                        if (item.TipoCalif == 1) // solo si el colaborador puede autoevaluarse
                        {

                            valormultiplicado = item.CalificacionPropia * valorpeso;
                            Result += valormultiplicado;
                        }



                        //Obtiene el promedio de la calificacion del jefe 
                        if (item.CalificacionJefe != "")
                        {
                            if (item.NumeroEmpleado == 1297 || item.NumeroEmpleado == 1213 || item.NumeroEmpleado == 890 || item.NumeroEmpleado == 782 || item.NumeroEmpleado == 1272 || item.NumeroEmpleado == 3056 || item.NumeroEmpleado == 345 || item.NumeroEmpleado == 991 || item.NumeroEmpleado == 3476 || item.NumeroEmpleado == 3477 || item.NumeroEmpleado == 3478 || item.NumeroEmpleado == 3479 || item.NumeroEmpleado == 3480 || item.NumeroEmpleado == 3481 || item.NumeroEmpleado == 3482 || item.NumeroEmpleado == 3483 || item.NumeroEmpleado == 3484 || item.NumeroEmpleado == 3485 || item.NumeroEmpleado == 3486 || item.NumeroEmpleado == 3487 || item.NumeroEmpleado == 3488 || item.NumeroEmpleado == 3489 || item.NumeroEmpleado == 1383 || item.NumeroEmpleado == 1548 || item.NumeroEmpleado == 1731 || item.NumeroEmpleado == 1938 || item.NumeroEmpleado == 3370 || item.NumeroEmpleado == 3384 || item.NumeroEmpleado == 1515 || item.NumeroEmpleado == 459 || item.NumeroEmpleado == 652 || item.NumeroEmpleado == 949 || item.NumeroEmpleado == 1230 || item.NumeroEmpleado == 1519 || item.NumeroEmpleado == 2293 || item.NumeroEmpleado == 2294 || item.NumeroEmpleado == 2295 || item.NumeroEmpleado == 2873 && item.iClavePeriodo != 4)
                            {

                                valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                                ResultJefe += valormultiplicado;
                            }
                            else
                            {
                                valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                                ResultJefe += decimal.Round(decimal.Round(valormultiplicado, 2) * decimal.Round(valorpocentaje, 2), 2);
                            }
                        }
                    }
                    ViewBag.Actividades = item.Actividades;

                    item.SubActividadesCont = servAct.ObtieneSubActividades(0, item.ObjetivoId, 0, 0);


                }

                if (Result.ToString().Contains(".00"))
                {
                    valorsindecimal = Result.ToString("G0");
                    ViewBag.Calificacion = valorsindecimal;
                }
                else
                {
                    ViewBag.Calificacion = Result;
                }
                //if (ResultJefe.ToString().Contains(".00"))
                //{
                //    valorsindecimal = ResultJefe.ToString("G0");
                //    ViewBag.CalJefe = valorsindecimal;
                //}
                //else
                //{

                //}

                promfinal = decimal.Round(PromedioComp, 2) + decimal.Round(ResultJefe, 2);
                ViewBag.CalJefe_Eva = ResultJefe;
                ViewBag.PromFinal = decimal.Round(promfinal, 2).ToString("G0");
                ViewBag.Suma = valor_nuevo;
                ViewBag.Suma = valor_nuevo;


                //Obtengo el numero de colaboradores
                List<EvaluacionDetalleUIModel> lstColaboradores = new List<EvaluacionDetalleUIModel>();
                lstColaboradores = servicio.ObtenerListaColaboradores(NumeroEmpleadoJefe, EvaluacionId).ToList();

                ViewBag.NumEmpleados = lstColaboradores.Count();

                List<ComportamientoEvaluacion> lstCoportamiento = new List<ComportamientoEvaluacion>();
                List<ComportamientoResEval> lstres = servicio.ObtenerRespuestaComportamiento(Id_Elemento, EvaluacionId, IdComportamientoEval);
                lstCoportamiento = servicio.ObtenerCuestionarioEvalJefe_2(Id_Elemento, EvaluacionId);
                if (IdComportamientoEval == 6) //son 100%comportamiento
                {

                    ObjetivosUIModel appointment = new ObjetivosUIModel();
                    appointment.NumeroEmpleado = Id_Elemento;
                    appointment.EvaluacionId = EvaluacionId;
                    lstObjetivos.Add(appointment);

                    ViewBag.CalJefe_Eva = Promedio;
                    ViewBag.NumEmpJefe = NumeroEmpleadoJefe;
                    ViewBag.IdComportamientoEval = IdComportamientoEval;

                }

                ViewBag.Comportamiento = lstCoportamiento;

                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        error = validado
                                            ,
                        error1 = validado1
                                            ,
                        view = RenderHelper.PartialView(this, "_ObtenerObjetivosRowsColabOperativo", lstObjetivos)
                                            ,
                        Id_Elemento = Id_Elemento

                    }

                };
            }
            catch (Exception ex)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }

        }


        public PartialViewResult _ObtenerObjetivosRowsColab(int Id_Elemento)
        {

            //UIActividades servicio = new UIActividades();
            //List<SubActividadesUIModel> menu = new List<SubActividadesUIModel>();
            //menu = servicio.ObtieneSubActividades(0, Id_Objetivo, 0);



            return PartialView("_ObtenerObjetivosRowsColab");
        }

        public PartialViewResult _ObtenerObjetivosRowsColabOperativo(int Id_Elemento)
        {

            //UIActividades servicio = new UIActividades();
            //List<SubActividadesUIModel> menu = new List<SubActividadesUIModel>();
            //menu = servicio.ObtieneSubActividades(0, Id_Objetivo, 0);



            return PartialView("_ObtenerObjetivosRowsColabOperativo");
        }

        [HttpPost]
        //cambio
        public ActionResult GuardarEvalNuevo(int NumEmpleado, int EvaluacionId, int ObjetivoId, int Calif, string Comentarios)
        {
            string ResultEval = string.Empty;
            ViewBag.busqueda = 1;
            int valor_nuevo = 0;
            decimal valorpeso = 0;
            decimal valormultiplicado = 0;
            decimal Result = 0;
            decimal ResultJefe = 0;
            string valorsindecimal = "";
            decimal valorpocentaje = .70m;
            decimal promfinal = 0;
            UIObjetivos servicio = new UIObjetivos();
            List<ObjetivosUIModel> lstObjetivos = new List<ObjetivosUIModel>();
            string Userid = Session["UsuarioId_Interno"].ToString();

            ResultEval = servicio.GuardarEvalNuevo(NumEmpleado,ObjetivoId,Calif,Comentarios);

            lstObjetivos = servicio.ObtenerObjetivos(NumEmpleado, EvaluacionId, null, 0).ToList();//tambien preguntar si es de medicion***

            List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
            lstempleado = servicio.ObtenerEmpleado(NumEmpleado).Where(x => x.EvaluacionId == EvaluacionId).ToList();
            foreach (var item in lstempleado)
            {
                //Obtengo las Actividades
                ViewBag.Actividades = item.Actividades; //Serian Justificaciones
                ViewBag.EstatusEvaluacion = item.EstatusEva;
                ViewBag.IdTipoRevision = item.IdTipoRevision;
                ViewBag.AutoEva = item.TipoCalif;
                ViewBag.FechaIni = item.FechaInicio;
                ViewBag.FechaFin = item.FechaFin;
                ViewBag.Autorizado = item.Autorizado;
            }
            foreach (var item in lstObjetivos)
            {
                ViewBag.AutoEva = item.TipoCalif;
                //Obtiene la suma de los pesos 
                valor_nuevo = item.Peso + valor_nuevo;
                //Obtiene el promedio de la calificacion de colaborador

                //Obtiene el Numero de empleado
                ViewBag.NumEmpJefe = item.NumeroEmpleadoJefe;
                //Obtiene de que Tipo viene Medicion u Obetivos 
                ViewBag.TipoEval = item.Tipo;

                if (lstObjetivos.Count() == 1)  //Codigo por el momento cuando el colab solo ponga un objetivo de 100
                {
                    if (item.Peso == 100)
                    {
                        if (item.CalificacionPropia == 100)
                        {
                            Result = 100;
                        }
                        else
                        {
                            Result = 100 * decimal.Parse("0." + item.CalificacionPropia);
                        }

                        if (item.CalificacionJefe != "")
                        {

                            if (int.Parse(item.CalificacionJefe) == 100)
                            {
                                ResultJefe = 70;
                            }
                            else
                            {

                                ResultJefe = 70 * decimal.Parse("0." + item.CalificacionJefe);
                            }
                        }
                    }
                }
                else
                {

                    if (item.Peso <= 9)
                    {
                        valorpeso = decimal.Parse("0.0" + item.Peso);
                    }
                    else
                    {
                        valorpeso = decimal.Parse("0." + item.Peso);
                    }
                    if (item.TipoCalif == 1) // solo si el colaborador puede autoevaluarse
                    {

                        valormultiplicado = item.CalificacionPropia * valorpeso;
                        Result += valormultiplicado;
                    }



                    //Obtiene el promedio de la calificacion del jefe 
                    if (item.CalificacionJefe != "")
                    {
                        if (item.NumeroEmpleado == 1297 || item.NumeroEmpleado == 1213 || item.NumeroEmpleado == 890 || item.NumeroEmpleado == 782 || item.NumeroEmpleado == 1272 || item.NumeroEmpleado == 3056 || item.NumeroEmpleado == 345 || item.NumeroEmpleado == 991 || item.NumeroEmpleado == 3476 || item.NumeroEmpleado == 3477 || item.NumeroEmpleado == 3478 || item.NumeroEmpleado == 3479 || item.NumeroEmpleado == 3480 || item.NumeroEmpleado == 3481 || item.NumeroEmpleado == 3482 || item.NumeroEmpleado == 3483 || item.NumeroEmpleado == 3484 || item.NumeroEmpleado == 3485 || item.NumeroEmpleado == 3486 || item.NumeroEmpleado == 3487 || item.NumeroEmpleado == 3488 || item.NumeroEmpleado == 3489 || item.NumeroEmpleado == 1383 || item.NumeroEmpleado == 1548 || item.NumeroEmpleado == 1731 || item.NumeroEmpleado == 1938 || item.NumeroEmpleado == 3370 || item.NumeroEmpleado == 3384 || item.NumeroEmpleado == 1515 || item.NumeroEmpleado == 459 || item.NumeroEmpleado == 652 || item.NumeroEmpleado == 949 || item.NumeroEmpleado == 1230 || item.NumeroEmpleado == 1519 || item.NumeroEmpleado == 2293 || item.NumeroEmpleado == 2294 || item.NumeroEmpleado == 2295 || item.NumeroEmpleado == 2873 && item.iClavePeriodo != 4)
                        {

                            valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                            ResultJefe += valormultiplicado;
                        }
                        else
                        {
                            valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                            ResultJefe += decimal.Round(decimal.Round(valormultiplicado, 2) * decimal.Round(valorpocentaje, 2), 2);
                        }
                    }
                }
               

                //Obtengo el numero de colaboradores
                List<EvaluacionDetalleUIModel> lstColaboradores = new List<EvaluacionDetalleUIModel>();
                lstColaboradores = servicio.ObtenerListaColaboradores(item.NumeroEmpleadoJefe, EvaluacionId).ToList();

                ViewBag.NumEmpleados = lstColaboradores.Count();
            }

            if (Result.ToString().Contains(".00"))
            {
                valorsindecimal = Result.ToString("G0");
                ViewBag.Calificacion = valorsindecimal;
            }
            else
            {
                ViewBag.Calificacion = Result;
            }
            //if (ResultJefe.ToString().Contains(".00"))
            //{
            //    valorsindecimal = ResultJefe.ToString("G0");
            //    ViewBag.CalJefe = valorsindecimal;
            //}
            //else
            //{

            //}

            ViewBag.CalJefe_Eva = ResultJefe;
            ViewBag.PromFinal = decimal.Round(promfinal, 2).ToString("G0");
            ViewBag.Suma = valor_nuevo;



            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {
                    CalifJefe = ResultJefe
                   

                }

            };


        }

        [HttpGet]
        public ActionResult MostrarResumenJefe(int NumEmpleado, int EvaluacionId, int IdComportamientoEval, decimal PromedioComp)
        {

            try
            {
                UIObjetivos servicio = new UIObjetivos();
                var validado = 0;
                var validado1 = 0;
                ViewBag.busqueda = 1;
                int valor_nuevo = 0;
                decimal valorpeso = 0;
                decimal valormultiplicado = 0;
                decimal Result = 0;
                decimal ResultJefe = 0;
                string valorsindecimal = "";
                decimal valorpocentaje = .70m;
                decimal promfinal = 0;
                ViewBag.Entra = 1;
                ViewBag.EntraColap = 1;
                ViewBag.EvaluacionId = EvaluacionId;
                ViewBag.IdComportamientoEval = IdComportamientoEval;
                ViewBag.PromedioComp = PromedioComp;


                ViewBag.ValBandera = 0;

                UIActividades servAct = new UIActividades();
                List<ObjetivosUIModel> lstObjetivos = new List<ObjetivosUIModel>();
                lstObjetivos = servicio.ObtenerObjetivos(NumEmpleado, EvaluacionId, null, 0).ToList();//tambien preguntar si es de medicion***

               

                foreach (var item in lstObjetivos)
                {
                    ViewBag.AutoEva = item.TipoCalif;
                    //Obtiene la suma de los pesos 
                    valor_nuevo = item.Peso + valor_nuevo;
                    //Obtiene el promedio de la calificacion de colaborador

                    //Obtiene el Numero de empleado
                    ViewBag.NumEmpJefe = item.NumeroEmpleadoJefe;
                    //Obtiene de que Tipo viene Medicion u Obetivos 
                    ViewBag.TipoEval = item.Tipo;

                    if (lstObjetivos.Count() == 1)  //Codigo por el momento cuando el colab solo ponga un objetivo de 100
                    {
                        if (item.Peso == 100)
                        {
                            if (item.CalificacionPropia == 100)
                            {
                                Result = 100;
                            }
                            else
                            {
                                Result = 100 * decimal.Parse("0." + item.CalificacionPropia);
                            }

                            if (item.CalificacionJefe != "")
                            {

                                if (int.Parse(item.CalificacionJefe) == 100)
                                {
                                    ResultJefe = 70;
                                }
                                else
                                {

                                    ResultJefe = 70 * decimal.Parse("0." + item.CalificacionJefe);
                                }
                            }
                        }
                    }
                    else
                    {

                        if (item.Peso <= 9)
                        {
                            valorpeso = decimal.Parse("0.0" + item.Peso);
                        }
                        else
                        {
                            valorpeso = decimal.Parse("0." + item.Peso);
                        }
                        if (item.TipoCalif == 1) // solo si el colaborador puede autoevaluarse
                        {

                            valormultiplicado = item.CalificacionPropia * valorpeso;
                            Result += valormultiplicado;
                        }



                        //Obtiene el promedio de la calificacion del jefe 
                        if (item.CalificacionJefe != "")
                        {
                            if ((item.NumeroEmpleado == 1297 || item.NumeroEmpleado == 1213 || item.NumeroEmpleado == 890 || item.NumeroEmpleado == 782 || item.NumeroEmpleado == 1272 || item.NumeroEmpleado == 3056 || item.NumeroEmpleado == 345 || item.NumeroEmpleado == 991 || item.NumeroEmpleado == 3476 || item.NumeroEmpleado == 3477 || item.NumeroEmpleado == 3478 || item.NumeroEmpleado == 3479 || item.NumeroEmpleado == 3480 || item.NumeroEmpleado == 3481 || item.NumeroEmpleado == 3482 || item.NumeroEmpleado == 3483 || item.NumeroEmpleado == 3484 || item.NumeroEmpleado == 3485 || item.NumeroEmpleado == 3486 || item.NumeroEmpleado == 3487 || item.NumeroEmpleado == 3488 || item.NumeroEmpleado == 3489 || item.NumeroEmpleado == 1383 || item.NumeroEmpleado == 1548 || item.NumeroEmpleado == 1731 || item.NumeroEmpleado == 1938 || item.NumeroEmpleado == 3370 || item.NumeroEmpleado == 3384 || item.NumeroEmpleado == 1515 || item.NumeroEmpleado == 459 || item.NumeroEmpleado == 652 || item.NumeroEmpleado == 949 || item.NumeroEmpleado == 1230 || item.NumeroEmpleado == 1519 || item.NumeroEmpleado == 2293 || item.NumeroEmpleado == 2294 || item.NumeroEmpleado == 2295) && item.iClavePeriodo != 4)
                            {

                                valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                                ResultJefe += valormultiplicado;
                            }
                            else
                            {
                                valormultiplicado = int.Parse(item.CalificacionJefe) * valorpeso;
                                ResultJefe += decimal.Round(decimal.Round(valormultiplicado, 2) * decimal.Round(valorpocentaje, 2), 2);
                            }
                        }
                    }
                    ViewBag.Actividades = item.Actividades;
                    ViewBag.ClavePeriodo = item.iClavePeriodo;

                    item.SubActividadesCont = servAct.ObtieneSubActividades(0, item.ObjetivoId, 0, 0);


                }

                if (Result.ToString().Contains(".00"))
                {
                    valorsindecimal = Result.ToString("G0");
                    ViewBag.Calificacion = valorsindecimal;
                }
                else
                {
                    ViewBag.Calificacion = Result;
                }
               
                promfinal = decimal.Round(PromedioComp, 2) + decimal.Round(ResultJefe, 2);
                ViewBag.CalJefe_Eva = ResultJefe;
                ViewBag.PromFinal = decimal.Round(promfinal, 2).ToString("G0");
                ViewBag.Suma = valor_nuevo;
                ViewBag.Suma = valor_nuevo;


                List<ComportamientoEvaluacion> lstCoportamiento = new List<ComportamientoEvaluacion>();
                List<ComportamientoResEval> lstres = servicio.ObtenerRespuestaComportamiento(NumEmpleado, EvaluacionId, IdComportamientoEval);
                lstCoportamiento = servicio.ObtenerCuestionarioEvalJefe_2(NumEmpleado, EvaluacionId);
                if (IdComportamientoEval == 6) //son 100%comportamiento
                {

                    ObjetivosUIModel appointment = new ObjetivosUIModel();
                    appointment.NumeroEmpleado = NumEmpleado;
                    appointment.EvaluacionId = EvaluacionId;
                    lstObjetivos.Add(appointment);

                    ViewBag.IdComportamientoEval = IdComportamientoEval;

                }

                ViewBag.Comportamiento = lstCoportamiento;


                return View("MostrarResumenJefe", lstObjetivos);
            }
            catch (Exception ex)
            {

                TempData["Error"] = "Ocurrio un Error en el Sistema, favor de comunicarse con el área de sistemas.";
                return RedirectToAction("Index", "Home", new { Area = "" });
            }

        }



        #endregion

    }
}