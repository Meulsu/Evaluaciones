using GrupoFormula.Polanco.Utilities;
using GrupoFormula.Testigos.Areas.Testigos.Models;
using GrupoFormula.Testigos.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GrupoFormula.Testigos.Areas.Home.Controllers
{
    public class PrincipalController : BaseController
    {
        // GET: Home/Principal
        public List<GrupoMenuUIModel> MainLayoutViewModel { get; set; }
        public static string idiomaSitio { get; set; }
        public ActionResult Index(string lang)
        {

            UIHome servicio = new UIHome();
            //string varusurario = Session["Usuario"].ToString();
            List<GrupoMenuUIModel> menu = new List<GrupoMenuUIModel>();
            List<PendienteAutorizado> resumenanticipos = new List<PendienteAutorizado>();
            UsuarioRolesFiltros filtroPermisos;
            SesionUsuario.ValidaPermisos(filtroPermisos = new UsuarioRolesFiltros
            {
                Grupo = "Configuración",
                Modulo = "Configuración Base",
                Proceso = "Regiones",
                Accion = "Edicion"
            });

            ViewData["DatosUsuario"] = filtroPermisos;
            ViewBag.Usuario= Session["NoEmp"].ToString();

            menu = servicio.ConstruyeMenu2();

            ViewData["menuModel"] = menu;



            return View(resumenanticipos);
        }


        [HttpPost]
        public JsonResult MenuDinamico()
        {
            string htmlMenu = string.Empty;
            UIHome servicio = new UIHome();
            string idioma = string.Empty;

            htmlMenu = servicio.CreaHTMLMenu(idioma);

            return Json(htmlMenu);
        }

        public PartialViewResult MenuPrincipal(string strUsuario)
        {
            UIMenu servicioMenu = new UIMenu();
            List<Menu> menu = new List<Menu>();
            DataTable dt = new DataTable();
            int aplicacionId = int.Parse(ConfigurationManager.AppSettings["AplicacionId"].ToString());

            menu = servicioMenu.MenuUsuario(strUsuario,aplicacionId);

            //Session["NoEmp"] = servicioMenu.ObtenerNumEmpleado(strUsuario);
            //Session["NoEmp"] = 1318;
            //1318 tanya
            //490 camila 33 1382
            //287 carlos

        

            return PartialView("_MenuPrincipal", menu);
        }

        private List<Menu> PermisosMenuUsuario(string varusurario, int aplicacionId)
        {
            UIMenu servicioPermisos = new UIMenu();
            List<Menu> menu = new List<Menu>();
            DataTable dt = new DataTable();
            menu = servicioPermisos._PermisosPorUsuario(varusurario, aplicacionId);
            string role_id = string.Empty;

            Session["Id_Emisora_Login"] = string.Empty;

            if (menu == null)
            {
                menu = new List<Menu>();
            }
            return menu;
        }

        private void MenuSeleccion()
        {
            ViewBag.colapse = "none";
            if (Session["MenuSleccionado"] != null)
            {
                if (Session["MenuSleccionado"].ToString() == "compras")
                {
                    ViewBag.MenuSleccionadoCompras = "open";
                    ViewBag.MenuSleccionadoautorizacion = " ";
                    ViewBag.MenuSleccionadoTutorial = " ";
                    ViewBag.SubMenuTuto1 = " ";
                    ViewBag.SubMenuTuto2 = " ";
                }
                else if (Session["MenuSleccionado"].ToString() == "tutorial")
                {
                    ViewBag.MenuSleccionadoCompras = " ";
                    ViewBag.MenuSleccionadoautorizacion = " ";
                    ViewBag.MenuSleccionadoTutorial = "open";
                    ViewBag.SubMenuTuto1 = " ";
                    ViewBag.SubMenuTuto2 = " ";


                }
                else if (Session["MenuSleccionado"].ToString() == "autorizacion")
                {
                    ViewBag.MenuSleccionadoCompras = " ";
                    ViewBag.MenuSleccionadoautorizacion = "open";
                    ViewBag.MenuSleccionadoTutorial = " ";
                    ViewBag.SubMenuTuto1 = " ";
                    ViewBag.SubMenuTuto2 = " ";
                }

                else if (Session["MenuSleccionado"].ToString() == "SubMenuTuto1")
                {
                    ViewBag.MenuSleccionadoCompras = " ";
                    ViewBag.MenuSleccionadoautorizacion = " ";
                    ViewBag.MenuSleccionadoTutorial = "Open";
                    ViewBag.SubMenuTuto1 = "active";
                    ViewBag.SubMenuTuto2 = " ";
                    ViewBag.colapse = "block";
                }
                else if (Session["MenuSleccionado"].ToString() == "SubMenuTuto2")
                {
                    ViewBag.MenuSleccionadoCompras = " ";
                    ViewBag.MenuSleccionadoautorizacion = " ";
                    ViewBag.MenuSleccionadoTutorial = "Open";
                    ViewBag.SubMenuTuto1 = " ";
                    ViewBag.SubMenuTuto2 = "active";
                    ViewBag.colapse = "block";
                }
            }
        }
        public ActionResult EstablecerIdioma(string idioma)
        {
            // Valida la entrada
            idioma = IdiomaHelper.ObtieneIdiomaImplementado(idioma);

            //ViewBag.Idioma = idioma.Substring(0, 2).ToUpper();
            idiomaSitio = idioma.Substring(0, 2).ToUpper();

            // Guardar el idioma en la cookie
            HttpCookie cookie = Request.Cookies["_idioma"];

            if (cookie != null)
            {
                cookie.Value = idioma; // actualiza el valor de la cookie
            }
            else
            {
                cookie = new HttpCookie("_idioma");
                cookie.Value = idioma;
                cookie.Expires = DateTime.Now.AddYears(1);
            }

            Response.Cookies.Add(cookie);

            return RedirectToAction("Index");
        }


        public ActionResult UrlRedirectHome()

        {
            return RedirectToAction("Index", "Principal");


        }
    }
}