using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
//using System.Web.Http.Controllers;
//using System.Web.Http.Filters;
using System.Web.Mvc;

namespace GrupoFormula.Polanco.Utilities
{
    public class AtributoLenguajeLocal : ActionFilterAttribute
    {
        private string _LenguajePredeterminado = "en";

        /// <summary>
        /// AtributoLenguajeLocal: Recibe la configuracion del lenguaje predeterminado
        /// </summary>
        /// <param name="lenguajePredeterminado">Devuelve el lenguaje predeterminado</param>
        public AtributoLenguajeLocal(string lenguajePredeterminado)
        {
            _LenguajePredeterminado = lenguajePredeterminado;
        }

        /// <summary>
        /// OnActionExecuting: Metodo sobre escrito de la clase heredada "ActionFilterAttribute"
        /// Se auto-ejecuta cada vez que se instancia la clase. Cambia la configuración del 
        /// lenguaje del sitio en general.
        /// </summary>
        /// <param name="filterContext">Contexto del lenguaje actual</param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            string lang = (string)filterContext.RouteData.Values["lang"] ?? _LenguajePredeterminado;

            if (lang != _LenguajePredeterminado)
            {
                try
                {
                    Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(lang);
                }
                catch (Exception e)
                {
                    throw new NotSupportedException(string.Format("Error: Código de lenguaje inválido '{0}'", lang));
                }
            }
        }
    }
}
