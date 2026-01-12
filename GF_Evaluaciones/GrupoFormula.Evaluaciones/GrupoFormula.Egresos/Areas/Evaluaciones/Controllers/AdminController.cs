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
    public class AdminController : Controller
    {
        // GET: Evaluaciones/Admin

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

        public ActionResult ObtenerAdmin()
        {

            try
            {
                if (Session["NoEmp"].ToString() != null)
                {


                    int NumeroEmpleado = int.Parse(Session["NoEmp"].ToString());

                    LlenaEvaluaciones();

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

        public ActionResult ObtenerReportes()
        {
            LlenaEvaluaciones();
            return View();
        }


        private void LlenaEvaluaciones()
        {
            //Combo Evaluaciones
            UIPeriodos servicio = new UIPeriodos();
            List<EvaluacionUIModel> lstEvaluaciones = servicio.ObtenerEvaluaciones("", 0, 0);
            IEnumerable<SelectListItem> itemsObjetivos = lstEvaluaciones.Select(c => new SelectListItem
            {
                Value = c.EvaluacionId.ToString(),
                Text = c.Descripcion

            });
            ViewBag.Evaluaciones = itemsObjetivos;

        }

        public JsonResult _LLenaPeriodo(int EvaluacionId)
        {
            UIObjetivos Objetivos = new UIObjetivos();
            List<PeriodoUImodel> LstPeriodo = Objetivos.ObtenerPeriodoTotal(EvaluacionId);

            IEnumerable<SelectListItem> itemPeriodo = LstPeriodo.Select(c => new SelectListItem
            {
                Value = c.idPeriodo.ToString(),
                Text = c.Descripcion
            });

            return Json(itemPeriodo, JsonRequestBehavior.AllowGet);
        }

        public JsonResult _LLenaEstatus(int Opcion)
        {
            UIObjetivos Objetivos = new UIObjetivos();
            List<EstatusObjetivos> LstPeriodo = Objetivos.ObtenerEstatusObjetivos(Opcion);

            IEnumerable<SelectListItem> itemEstatus = LstPeriodo.Select(c => new SelectListItem
            {
                Value = c.EstatusId.ToString(),
                Text = c.Descripcion
            });

            return Json(itemEstatus, JsonRequestBehavior.AllowGet);
        }

        public JsonResult BuscarColab(string search)
        {

            UIObjetivos Objetivos = new UIObjetivos();
            List<ColaboradoresEva> allsearch = Objetivos.ObtenerColaboradorEva().Where(x => x.Nombre.Contains(search.ToUpper())).ToList();

            IEnumerable<SelectListItem> item = allsearch.Select(x => new SelectListItem
            {
                Value = x.NumeroEmpleado.ToString(),
                Text = x.Nombre


            }).ToList();
            return new JsonResult { Data = item, JsonRequestBehavior = JsonRequestBehavior.AllowGet };

        }

        [HttpPost]
        public ActionResult GuardarCambios(int EvaluacionId, int PeriodoId, int Tipo, int Estatus, int NumEmpleado)
        {

            try
            {
                string Result = string.Empty;
                UIObjetivos servicio = new UIObjetivos();

                int NumeroEmpleadoAct = int.Parse(Session["NoEmp"].ToString());

                Result = servicio.ActualizarEstatus(Tipo, NumEmpleado, Estatus, EvaluacionId, PeriodoId, NumeroEmpleadoAct);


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


        public PartialViewResult _ListReporte(int EvaluacionId, int Tipo, int PeriodoId)
        {

            UIObjetivos servicio = new UIObjetivos();
            ViewBag.Tipo = Tipo;

            List<Reporte> lstReporte = servicio.ObtenerReporte(EvaluacionId, Tipo, PeriodoId);

            return PartialView("_ListReporte", lstReporte);

        }
    }
}