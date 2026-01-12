using GrupoFormula.Evaluaciones.Areas.Evaluaciones.Models;
using GrupoFormula.Evaluaciones.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GrupoFormula.Evaluaciones.Areas.Evaluaciones.Controllers
{
    public class EvaluacionesPeriodoController : Controller
    {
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

        // GET: Evaluaciones/EvaluacionesPeriodo
        public ActionResult IndexEvaluacionesPeriodo()
        {
            try
            {

                if (Session["NoEmp"].ToString() != null)
                {

                    LlenaTipo();

                    return View();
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

        public PartialViewResult _ListEvaluaciones(string strDescripcion, int iTipo)
        {

            UIPeriodos servicio = new UIPeriodos();
            List<EvaluacionUIModel> lstEvaluaciones = new List<EvaluacionUIModel>();
            lstEvaluaciones = servicio.ObtenerEvaluaciones(strDescripcion, iTipo, 0).ToList();

            return PartialView("_ListEvaluaciones", lstEvaluaciones);

        }

        public PartialViewResult _CreateEval()
        {
            LlenaTipo();
            LlenaTemporalidad();
            LlenaEvaluadores();
            llenarTipoRevision();
            return PartialView("_CreateEval");
        }

        public PartialViewResult _Edit(int EvaluacionId, int Tipo, int Temporalidad)

        {
            List<EvaluacionUIModel> lstEvaluaciones = new List<EvaluacionUIModel>();
            ViewBag.Boton = Session["Boton"];
            ViewBag.Evaluacion = EvaluacionId;
            ViewBag.Tipo = Tipo;
            ViewBag.Temporalidad = Temporalidad;

            LlenaTipo();
            LlenaTemporalidad();
            LlenaEvaluadores();
            llenarTipoRevision();

            EvaluacionUIModel Evaluacion = new EvaluacionUIModel();
            UIPeriodos servicio = new UIPeriodos();
            lstEvaluaciones = servicio.ObtenerEvaluaciones("", 0, EvaluacionId);
            Evaluacion = lstEvaluaciones.FirstOrDefault();
            return PartialView("_Edit", Evaluacion);
        }

        public PartialViewResult _Delete(int EvaluacionId)
        {
            List<EvaluacionUIModel> lstEvaluaciones = new List<EvaluacionUIModel>();

            LlenaTipo();
            LlenaTemporalidad();
            LlenaEvaluadores();
            llenarTipoRevision();

            EvaluacionUIModel Evaluacion = new EvaluacionUIModel();
            UIPeriodos servicio = new UIPeriodos();
            lstEvaluaciones = servicio.ObtenerEvaluaciones("", 0, EvaluacionId);
            Evaluacion = lstEvaluaciones.FirstOrDefault();
            return PartialView("_Delete", Evaluacion);
        }

        [HttpPost]
        public ActionResult AgregarEvaluaciones(string Accion, string EvaluacionId, string Descripcion, string FechaInicio, string FechaFin,
            string MinObjetivo, string MaxObjetivo, string Tipo, string ClavePeriodo, string Eval1, string Eval2, string RH, string Actividades, string IdTipoRev)
        {

            try
            {
                string Result = string.Empty;
                UIPeriodos servicio = new UIPeriodos();
                List<EvaluacionUIModel> lstEvaluaciones = new List<EvaluacionUIModel>();
                //int NumeroEmpleado = int.Parse(Session["NoEmp"].ToString());
                string Userid = Session["UsuarioId_Interno"].ToString();

                Result = servicio.EvaluacionesCRUD(int.Parse(Accion), int.Parse(EvaluacionId), Descripcion, Convert.ToDateTime(FechaInicio), Convert.ToDateTime(FechaFin), Userid, int.Parse(MinObjetivo),
                    int.Parse(MaxObjetivo), int.Parse(Tipo), int.Parse(ClavePeriodo), int.Parse(Eval1), int.Parse(Eval2), int.Parse(RH), int.Parse(Actividades), int.Parse(IdTipoRev));

                ViewBag.EvaluacionId = Result;
                lstEvaluaciones = servicio.ObtenerEvaluaciones("", 0, 0).ToList();


                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        view = RenderHelper.PartialView(this, "_ListEvaluaciones", lstEvaluaciones),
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

        private void LlenaTipo()
        {
            //Combo Evaluaciones
            UIPeriodos Objetivos = new UIPeriodos();
            List<TipoUIModel> lstTipos = Objetivos.ObtieneTipo();
            IEnumerable<SelectListItem> itemsTipos = lstTipos.Select(c => new SelectListItem
            {
                Value = c.TipoId.ToString(),
                Text = c.Descripcion

            });
            ViewBag.Tipos = itemsTipos;

        }
        private void LlenaTemporalidad()
        {
            //Combo Evaluaciones
            UIPeriodos Temporalidad = new UIPeriodos();
            List<TemporalidadUImodel> lstTemporalidad = Temporalidad.ObtieneTemporalidad();
            IEnumerable<SelectListItem> itemsTemporalidad = lstTemporalidad.Select(c => new SelectListItem
            {
                Value = c.ClavePeriodo.ToString(),
                Text = c.DescripcionClave

            });
            ViewBag.Temporalidad = itemsTemporalidad;

        }
        private void LlenaEvaluadores()
        {
            //Combo Evaluaciones
            UIPeriodos Evaluadores = new UIPeriodos();
            List<EvaluadoresUImodel> lstEvaluadores = Evaluadores.ObtieneEvaluadores();
            IEnumerable<SelectListItem> itemsEvaluadores = lstEvaluadores.Select(c => new SelectListItem
            {
                Value = c.EvaluadorID.ToString(),
                Text = c.NombreEvaluador

            });
            ViewBag.Evaluadores = itemsEvaluadores;

        }

        private void llenarTipoRevision()
        {
            //Combo TipoRevision
            UIObjetivos obj = new UIObjetivos();
            List<TipoRevision> lstTipoRev = obj.ObtenerTipoRevision();
            IEnumerable<SelectListItem> itemsTipoRev = lstTipoRev.Select(c => new SelectListItem
            {
                Value = c.IdTipo.ToString(),
                Text = c.Descripcion

            });
            ViewBag.TipoRev = itemsTipoRev;

        }

        public PartialViewResult _ObtenerTodosColaboradores(int EvaluacionId, int Tipo)
        {
            LlenaCombos();
            //LlenaArea(Tipo);
            LlenaListaNoDeseada();
            ViewBag.EvaluacionId = EvaluacionId;
            return PartialView("_ObtenerTodosColaboradores");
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
        private void LlenaListaNoDeseada()
        {

            //Combo ListaNoDeseada
            UIObjetivos ListaNoDeseada = new UIObjetivos();
            List<ListaNoDeseada> LstsArea = ListaNoDeseada.ObtenerListaNoDeseada();
            IEnumerable<SelectListItem> itemsListaNoDeseada = LstsArea.Select(c => new SelectListItem
            {
                Value = c.NumeroEmpleado.ToString(),
                Text = c.Nombre

            });
            ViewBag.Lista = itemsListaNoDeseada;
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

        public PartialViewResult _LisTodosColab(int EvaluacionId, string NumEmpleado)
        {

            UIObjetivos servicio = new UIObjetivos();
            ViewBag.EvaluacionId = EvaluacionId;
            List<EvaluacionDetalleUIModel> lstColab = new List<EvaluacionDetalleUIModel>();
            lstColab = servicio.ObtenerTodosColaboradoresEval(EvaluacionId, NumEmpleado).ToList();
            return PartialView("_LisTodosColab", lstColab);


        }

        [HttpPost]
        public ActionResult InsertEmpleadosEv(string EvaluacionId, string[] EmpleadosIds)
        {
            try
            {
                UIObjetivos servicio = new UIObjetivos();
                string idEmpleados = string.Join(",", EmpleadosIds);

                string Result = string.Empty;
                Result = servicio.InsertEmpledosEv(int.Parse(EvaluacionId), idEmpleados);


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



    }
}