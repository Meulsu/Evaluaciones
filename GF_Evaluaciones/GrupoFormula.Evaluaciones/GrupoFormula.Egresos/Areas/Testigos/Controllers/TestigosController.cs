using GrupoFormula.Testigos.Areas.Testigos.Models;
using GrupoFormula.Testigos.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace GrupoFormula.Testigos.Areas.Testigos.Controllers
{
    public class TestigosController : Controller
    {
        // GET: Testigos/Testigos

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
        public ActionResult ObtenerTestigos()
        {
            LlenaCombos();
            CargaEstatus();
            ViewBag.FecIni = string.Empty;
            ViewBag.FecFin = string.Empty;
            return View();
        }


        public PartialViewResult _List(string Id_BusinessUnit, string Id_Radio, string Id_Order, string Id_Client, string Id_Contract, string From_Date, string To_Date,string Estatus, string Cte_Reference)
        {
            ViewBag.Id_BusinessUnit = Id_BusinessUnit;
            ViewBag.Id_Radio = Id_Radio;
            ViewBag.Id_Order = Id_Order;
            ViewBag.Id_Client = Id_Client;
            ViewBag.Id_Contract = Id_Contract;
            ViewBag.From_Date = From_Date;
            ViewBag.To_Date = To_Date;
            ViewBag.Estatus = Estatus;
            List<TestigosUIModel> lstTestigos = new List<TestigosUIModel>();
            UITestigos servicio = new UITestigos();
            lstTestigos = servicio.ObtenerTestigos(int.Parse(Id_BusinessUnit),int.Parse(Id_Radio),int.Parse(Id_Order),int.Parse(Id_Client),int.Parse(Id_Contract),0, DateTime.Parse(From_Date),DateTime.Parse(To_Date), Estatus,Cte_Reference).ToList();
            return PartialView("_List", lstTestigos);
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

        public JsonResult _CargaComboClientes(int Id_BusinessUnit)
        {
            //Clientes
            UIClientes Clientes = new UIClientes();
            List<ClientesUIModel> LstClientes = Clientes.ObtenerClientes(Id_BusinessUnit);

            IEnumerable<SelectListItem> itemClientes = LstClientes.Select(x => new SelectListItem
            {
                Value = x.Id_Client.ToString(),
                Text = x.Company

            });
            ViewBag.UClientes = itemClientes;
            return Json(itemClientes, JsonRequestBehavior.AllowGet);

        }


        public void CargaEstatus()
        {

            List<SelectListItem> lstEstatus = new List<SelectListItem>();

            lstEstatus.Add(new SelectListItem() { Text = "Seleccionar", Value = " " });
            lstEstatus.Add(new SelectListItem() { Text = "Pendiente", Value = "P" });
            //lstEstatus.Add(new SelectListItem() { Text = "Procesado", Value = "G" });
            lstEstatus.Add(new SelectListItem() { Text = "Terminado", Value = "T" });

            ViewBag.UEstatus = lstEstatus;

        }


        [HttpPost]
        public ActionResult GuardaSpots(string Id_BusinessUnit, string Id_Radio, string Id_Contract, string Id_Order, string Id_Client, string From_Date, string To_Date,string[] Spots)
        {
            try
            {
                UITestigos servicio = new UITestigos();
                string Userid = Session["UsuarioId_Interno"].ToString();
                string idSpots = string.Join(",", Spots);

                bool Guardar = false;
                Guardar = servicio.SpotsDetalleCRUD(int.Parse(Id_BusinessUnit),int.Parse(Id_Radio),int.Parse(Id_Contract),int.Parse(Id_Order),int.Parse(Id_Client),0,DateTime.Parse(From_Date),DateTime.Parse(To_Date),Userid,idSpots);

                List<TestigosUIModel> lstTestigos = new List<TestigosUIModel>();

                lstTestigos = servicio.ObtenerTestigos(int.Parse(Id_BusinessUnit), int.Parse(Id_Radio), int.Parse(Id_Order), int.Parse(Id_Client), int.Parse(Id_Contract), 0, DateTime.Parse(From_Date), DateTime.Parse(To_Date),"","").ToList();
                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new
                    {
                        view = RenderHelper.PartialView(this, "_List", lstTestigos),

                    }

                };
            }
            catch (Exception ex)
            {

                throw new ApplicationException(ex.Message);
            }
        }

        [HttpGet]
        [DeleteFileAttribute]
        public ActionResult VerFiles(string Archivo)
        {

            string[] path = Archivo.Split('\\');
            byte[] fileBytes;
  
            fileBytes = System.IO.File.ReadAllBytes(Archivo);

            if (fileBytes == null)
            {
                ViewBag.Error = "No se descargo correctamente";
            }

            //MutipleFileDownload obj = new MutipleFileDownload();
            //fileBytes = obj.GetFilename(Archivo);


            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, Archivo.TrimEnd());
        }

        [HttpPost]
        //[DeleteFileAttribute]
        public FileResult DescargarSpots(string[] Audios)
        {
            string Audios_Spots = string.Join(",", Audios);
            
            byte[] fileBytes;
            string nombre = string.Empty;
            string nombreZip = "SpotsGenerados.zip";

            using (Ionic.Zip.ZipFile zip = new Ionic.Zip.ZipFile())
            {
                foreach (var item in Audios)
                {
                    fileBytes = System.IO.File.ReadAllBytes(item);
                    nombre = Path.GetFileName(item);
                    zip.AddEntry(nombre, fileBytes);

                }

                using (MemoryStream ms = new MemoryStream())
                {
                    zip.Save(ms);
                    //fileBytes = ms.ToArray();

                    return File(ms.ToArray(), "application/zip", nombreZip);
                }


            }
     

            //fileBytes = System.IO.File.ReadAllBytes(Audios_Spots);
            //return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, nombreZip.TrimEnd());

        }

        [HttpPost]
        public FileResult Descarga()
        {

            using (Ionic.Zip.ZipFile zip = new Ionic.Zip.ZipFile())
            {



                var nombre = Server.MapPath("~/Images/Polanco/BanderaMexico.png");
                var nombre2 = Server.MapPath("~/Images/Polanco/GrupoFormula.png");
                var archivo_nombre = Path.GetFileName(nombre);
                var archivo_nombre2 = Path.GetFileName(nombre2);

                var archivo_Arreglo = System.IO.File.ReadAllBytes(nombre);
                var archivo_Arreglo2 = System.IO.File.ReadAllBytes(nombre2);

                zip.AddEntry(archivo_nombre, archivo_Arreglo);
                zip.AddEntry(archivo_nombre2, archivo_Arreglo2);

                var nombrezip = "Ejemplo.zip";

                using (MemoryStream outpout= new MemoryStream())
                {

                    zip.Save(outpout);

                    return File(outpout.ToArray(), "application/zip", nombrezip);
                }

            }   

        }

        [HttpPost]
        public ActionResult Download(string[] Audios)
        {
            using (Ionic.Zip.ZipFile zip = new Ionic.Zip.ZipFile())
            {
                zip.AddDirectory(Server.MapPath("~/Directories/hello"));
                zip.Save(Server.MapPath("~/Directories/hello/sample.zip"));
                return File(Server.MapPath("~/Directories/hello/sample.zip"),
                                           "application/zip", "sample.zip");
            }
        }

        public PartialViewResult _Audio(string Archivo, string Nombre)
        {
            
            ViewBag.Archivo = Archivo;
            ViewBag.Nombre = Nombre;


            return PartialView();
        }

    }
}