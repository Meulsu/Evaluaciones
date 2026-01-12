using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using GrupoFormula.Evaluaciones.Tools;
using GrupoFormula.Testigos;
using GrupoFormula.Testigos.Areas.Testigos.Models;
using SystemWebHttpContext = System.Web.HttpContext;

namespace GrupoFormula.Evaluaciones.Controllers
{
    public class AuthController : Controller
    {
        //BlWebinar.BisnessWebinar blPaso = new BlWebinar.BisnessWebinar();
        //HelperDB obj = new HelperDB();


        [HttpGet]
        public ActionResult LoginWithToken(string token)
        {
            if (string.IsNullOrEmpty(token))
                TempData["Message"] = "Token inválido o expirado" + token;
            return RedirectToAction("Index", "Login");

            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = "https://colaboradores.grupoformula.com.mx/",   // Proyecto A
                    ValidAudience = "https://evaluaciones.grupoformula.com.mx/", // Proyecto B

                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes("e7f1c8d94b2a4c8f9a6e3d5b7c1a0f24")),

                    ClockSkew = TimeSpan.Zero
                };

                SecurityToken validatedToken;
                var principal = tokenHandler.ValidateToken(
                    token,
                    validationParameters,
                    out validatedToken
                );

                // ===========================
                // Claims
                // ===========================
                var strUsr = principal.Claims
                    .FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;

                var pwdEncrypted = principal.Claims
                    .FirstOrDefault(c => c.Type == "pwd")?.Value;

                if (string.IsNullOrEmpty(strUsr) || string.IsNullOrEmpty(pwdEncrypted))
                    return RedirectToAction("SessionAdmin", "Home");


                var strPas = strUsr+CryptoHelper.Decrypt(pwdEncrypted);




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
                    TempData["Message"] = "Token inválido o expirado" + token;
                    return RedirectToAction("Index", "Login");
                    //return RedirectToAction("Index", "Login", new { Area = "" });
                }

            }
            catch (Exception ex)
            {
                TempData["Message"] = $"Error: {ex.Message}" + token;
                return RedirectToAction("Index", "Login");
            }
        }

        public ActionResult TokenInvalido()
        {
            ViewBag.Mensaje = "El token es inválido o ha expirado.";
            return View("Error");
        }
    }
}