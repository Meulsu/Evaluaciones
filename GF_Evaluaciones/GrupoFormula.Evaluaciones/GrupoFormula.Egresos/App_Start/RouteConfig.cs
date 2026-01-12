using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace GrupoFormula.Evaluaciones
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                //namespaces: new string[] { "GrupoFormula.Testigos" },
                     defaults: new { controller = "Login", action = "Index", id = UrlParameter.Optional }

            )/*.DataTokens = new RouteValueDictionary(new {area="Testigos" })*/;

        }
    }
}
