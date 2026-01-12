using GrupoFormula.Evaluaciones.Services;
using GrupoFormula.Testigos;
using GrupoFormula.Testigos.Areas.Testigos.Models;
using reCAPTCHA.MVC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SystemWebHttpContext = System.Web.HttpContext;

namespace GrupoFormula.Testigos.Controllers
{
    public class LoginController : BaseController
    {
        Evaluaciones.HelperDB obj = new Evaluaciones.HelperDB();
        public UsuarioModel user = new UsuarioModel();
      
        // GET: Login
        public ActionResult Index()
        {
            obj.ObtenerDBEva();
            obj.ObtenerDBPolanco();
            return View();
        }

        [HttpPost]
        [CaptchaValidator(ErrorMessage = "Validación Captcha incorrecta.", RequiredMessage = "La validación Captcha es requerida.")]
        public ActionResult Index(FormCollection collection, bool captchaValid)
        {
            try
            {   
                captchaValid = true;
                //Session["usuarioAutenticado"] = null; // Se inicializa la variable
                obj.ObtenerDBEva();
                obj.ObtenerDBPolanco();

                if (!captchaValid)
                {
                    ViewBag.Message = "La validación Captcha es requerida.";
                    return View("Index");
                }

                string strUsr = collection[collection.Keys[0]];
                string strPas = collection[collection.Keys[1]];

                UILogin servicio = new UILogin();

                UsuarioModel Usr = new UsuarioModel();
                Session["externalId"] = strUsr;
               

                Usr = servicio.Login(strUsr, strPas);

                if (Usr.ErrorId == 0)
                {
                 
                  //  Session["UsuarioMail"] = Usr.eMail.ToLower();
                    SystemWebHttpContext.Current.Session["UsuarioTXT"] = Usr.UserId;
                    return RedirectToAction("Index", "Principal", new { Area = "Home" });
                }
                else
                {
                    //Encender el mensaje de error
                    TempData["estilo"] = "display:block;";
                    TempData["error"] = Usr.ErrorDes;
                    
                    return View("Index");
                    //return RedirectToAction("Index", "Login", new { Area = "" });
                }

            }
            catch (Exception ex)
            {
                return View("Index");
            }

        }
    }
}