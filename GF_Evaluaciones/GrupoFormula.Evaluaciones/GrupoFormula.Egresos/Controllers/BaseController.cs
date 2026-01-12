using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GrupoFormula.Polanco.Utilities;
using System.Threading;

namespace GrupoFormula.Testigos
{
    public class BaseController : Controller
    {
        /// <summary>
        /// BeginExecuteCore: Metodo que ejecuta automáticamente el inicio del controlador actual.
        /// </summary>
        /// <param name="llamado">Captura el tpo de llamado que se le hace al controlador</param>
        /// <param name="estado">Momento en el que se encuentra el controlador</param>
        /// <returns>El controlador llamado automáticamente</returns>
        protected override IAsyncResult BeginExecuteCore(AsyncCallback llamado, object estado)
        {
            string nombreIdioma = null;

            
            HttpCookie idiomaCookie = Request.Cookies["_Idioma"];

            if (idiomaCookie != null)
            {
                nombreIdioma = idiomaCookie.Value;
            }
            else
            {
                // Se obtiene desde el encabzado HTTP AcceptLanguages
                nombreIdioma = Request.UserLanguages != null && Request.UserLanguages.Length > 0 ? Request.UserLanguages[0] : null;
            }

            // Valida el nombre del idioma
            nombreIdioma = IdiomaHelper.ObtieneIdiomaImplementado(nombreIdioma); // esto es seguro

            // Modifica los idiomas de la tarea actual.
            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(nombreIdioma);
            Thread.CurrentThread.CurrentUICulture = Thread.CurrentThread.CurrentCulture;

            return base.BeginExecuteCore(llamado, estado);
        }
    }
}