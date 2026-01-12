using GrupoFormula.Testigos.Areas.Testigos.Models;
using GrupoFormula.Testigos.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GrupoFormula.Testigos.Areas.Testigos.Controllers
{
    public class HorariosRealesController : Controller
    {
        // GET: Testigos/HorariosReales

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
        public ActionResult Index()
        {
            LlenaCombos();
            ViewBag.FecIni = string.Empty;
            ViewBag.FecFin = string.Empty;
            return View();
        }

        public PartialViewResult _List(string Id_BusinessUnit, string FechaIni, string FechaFin)
        {
            ViewBag.Id_BusinessUnit = Id_BusinessUnit;
            List<HorariosRealesUIModel> lsthorarios = new List<HorariosRealesUIModel>();
            UIHorariosReales servicio = new UIHorariosReales();
            lsthorarios = servicio.ObtenerHorariosBitacora(int.Parse(Id_BusinessUnit), DateTime.Parse(FechaIni), DateTime.Parse(FechaFin));

            return PartialView("_List",lsthorarios);
        }
        /// <summary>
        /// Obtiene combos
        /// </summary>
        private void LlenaCombos()
        {
            //UnidadNegocio
            UIUnidadNegocio unidadnegocio = new UIUnidadNegocio();
            List<UnidadNegocioUIModel> LstsUnidad = unidadnegocio.ObtenerUnidadNegocio();

            IEnumerable<SelectListItem> itemsUnidad = LstsUnidad.Select(c => new SelectListItem
            {
                Value = c.Id_BusinessUnit.ToString(),
                Text = c.Name

            });
            ViewBag.UUnidadNegocio = itemsUnidad;

        }

        [HttpPost]
        public ActionResult AgregarHorarios(string Id_Unidad, string FechaIni, string FechaFin)
        {
            string Result = string.Empty;
            string UserId = Session["UsuarioId_Interno"].ToString();

            UIHorariosReales servicio = new UIHorariosReales();

            Result = servicio.HorariosCRUD(int.Parse(Id_Unidad), DateTime.Parse(FechaIni), DateTime.Parse(FechaFin), UserId);


            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {
                    Result = Result

                }

            };

        }

    }
}