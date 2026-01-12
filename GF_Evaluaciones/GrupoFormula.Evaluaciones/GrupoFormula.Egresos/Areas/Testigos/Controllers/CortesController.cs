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
    public class CortesController : Controller
    {
        // GET: Testigos/Cortes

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
        public ActionResult ObtenerCortes()
        { 
            LlenaCombos();
            CargaEstatus();
            ViewBag.FecIni = string.Empty;
            return View();
        }


        public PartialViewResult _List(string Id_BusinessUnit,string Id_Radio, string FechaIni,string FechaFin, string Estatus)
        {
            ViewBag.idUnidad = Id_BusinessUnit;
            ViewBag.idEmisora = Id_Radio;

            List<CortesUIModel> lstCortes = new List<CortesUIModel>();
            UICortes servicio = new UICortes();
            lstCortes = servicio.ObtenerCortes(int.Parse(Id_BusinessUnit), int.Parse(Id_Radio), DateTime.Parse(FechaIni), DateTime.Parse(FechaFin), Estatus);

            return PartialView("_List",lstCortes);
        }

        public PartialViewResult _CreateCortes(string id_unidad, string id_emisora)
        {
            ViewBag.idUnidad = id_unidad;
            ViewBag.idEmisora = id_emisora;
            ViewBag.StartTime = DateTime.Now.ToString("hh:mm:ss");
            ViewBag.EndTime = DateTime.Now.ToString("hh:mm:ss");
            CortesUIModel cortes = new CortesUIModel();
            return PartialView("_CreateCortes",cortes);
        }
        /// <summary>
        /// Obtiene combos
        /// </summary>
        private void LlenaCombos()
        {
            //UnidadNegocio
            UIUnidadNegocio unidadnegocio = new UIUnidadNegocio();
            List<UnidadNegocioUIModel> LstsUnidad = unidadnegocio.ObtenerUnidadNegocio();
            //LstsUnidad.Add(new UnidadNegocioUIModel() { Id_BusinessUnit = 0, Name = "-- SELECCIONE UNIDAD --" });
            IEnumerable<SelectListItem> itemsUnidad = LstsUnidad.Select(c => new SelectListItem
            {
                Value = c.Id_BusinessUnit.ToString(),
                Text = c.Name

            });
            ViewBag.Id_BusinessUnit = itemsUnidad;

        }

        public JsonResult _CargaComboEmisoras(int Id_BusinessUnit)
        {
            //Radio
            List<RadioUIModel> lstEmisoras = new List<RadioUIModel>();
            UIRadio servicio = new UIRadio();

            lstEmisoras = servicio.ObtenerRadio(Id_BusinessUnit);

            IEnumerable<SelectListItem> itemRadio = lstEmisoras.Select(c => new SelectListItem
            {
                Value = c.Id_Radio.ToString(),
                Text = c.Name

            });

            ViewBag.URadio = itemRadio;
            return Json(itemRadio, JsonRequestBehavior.AllowGet);

        }

        public void CargaEstatus()
        {

            List<SelectListItem> lstEstatus = new List<SelectListItem>();

            lstEstatus.Add(new SelectListItem() { Text = "Seleccionar", Value = " " });
            lstEstatus.Add(new SelectListItem() { Text = "Pendiente", Value = "Pendiente" });
            lstEstatus.Add(new SelectListItem() { Text = "Terminado", Value = "Terminado" });

            ViewBag.UEstatus = lstEstatus;

        }

        [HttpPost]
        public ActionResult AgregarCortes(string Id_Unidad, string IdRadio, string Descripcion, string Fecha, string HoraIni, string HoraFin)
        {
            var final = HoraFin.Replace("PM", "").Replace("AM","");
            var inicial = HoraIni.Replace("PM", "").Replace("AM", "");
            bool valor = true;
            UICortes servicio = new UICortes();
            List<CortesUIModel> lstcortes = new List<CortesUIModel>();
            string Userid = Session["UsuarioId_Interno"].ToString();

            valor = servicio.CortesCRUD(int.Parse(Id_Unidad), int.Parse(IdRadio), Descripcion, DateTime.Parse(Fecha), TimeSpan.Parse(inicial), TimeSpan.Parse(final), Userid);

            if (valor)
            {
                lstcortes = servicio.ObtenerCortes(int.Parse(Id_Unidad), int.Parse(IdRadio), DateTime.Parse(Fecha), DateTime.Parse(Fecha), "");
            }

            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new
                {
                    view = RenderHelper.PartialView(this, "_List", lstcortes),

                }

            };
        }

    }
}