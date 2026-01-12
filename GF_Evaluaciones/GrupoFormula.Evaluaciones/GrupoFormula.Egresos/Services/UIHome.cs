using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using enti = GrupoFormula.Polanco.Configuracion.Entities;
using System.Configuration;
using GrupoFormula.Evaluaciones.ServicioConfiguracion;
using GrupoFormula.Testigos.Areas.Testigos.Models;

namespace GrupoFormula.Testigos
{
    public class UIHome
    {
        /// <summary>
        /// ObtieneProxy: Crea la instancia del servicio web de configuración.
        /// </summary>
        /// <returns>Objeto proxy que representa al servicio web invocado.</returns>
        private ConfiguracionClient ObtieneProxy()
        {
            return new ConfiguracionClient();
        }

        /// <summary>
        /// ConstruyeMenu: construye el conjunto de colecciones que alimentan el menú
        /// </summary>
        /// <returns>Codigo HTML que tiene el menú dibujado</returns>
        internal List<GrupoMenuUIModel> ConstruyeMenu(string idioma)
        {
            enti.GrupoMenu[] grupos;
            //List<GrupoMenu> ListGrupoMenu = new List<GrupoMenu>();

            GrupoMenuUIModel GrupoMenu;
            ModuloGrupoUIModel ModuloMenu;
            ProcesoModuloUIModel ProcesoMenu;

            List<GrupoMenuUIModel> ListGrupoMenu = new List<GrupoMenuUIModel>();

            string htmlMuenu = string.Empty;

            using (ConfiguracionClient servicio = ObtieneProxy())
            {
                int indiceGrupo = 0;
                int indiceModulo = 0;

                int aplicacionId = int.Parse(ConfigurationManager.AppSettings["AplicacionId"].ToString());
                UsuarioModel usuarioAutenticado = HttpContext.Current.Session["usuarioAutenticado"] as UsuarioModel;

                //string idUsuario = "";

                if (usuarioAutenticado == null)
                {
                    grupos = servicio.ObtieneDatosMenu(idioma, "", aplicacionId);
                }
                else
                {
                    grupos = servicio.ObtieneDatosMenu(idioma, usuarioAutenticado.UserId, aplicacionId);
                }

                //var rol = from a in usuarioAutenticado.Roles
                //          where a.DescripcionProceso == "Ventas";


                //grupos = servicio.ObtieneDatosMenu(idioma, usuarioAutenticado.UserId);

                foreach (var grupo in grupos)
                {
                    indiceModulo = 0;

                    GrupoMenu = new GrupoMenuUIModel()
                    {
                        IdGrupoMenu = grupo.IdGrupoMenu,
                        Nombre = grupo.Nombre,
                        Predeterminado = grupo.Predeterminado
                    };

                    ListGrupoMenu.Add(GrupoMenu);
                    ListGrupoMenu[indiceGrupo].Modulos = new List<ModuloGrupoUIModel>();

                    foreach (var modulo in grupos[indiceGrupo].Modulos)
                    {
                        //indiceProceso = 0;

                        ModuloMenu = new ModuloGrupoUIModel()
                        {
                            IdGrupoMenu = modulo.IdGrupoMenu,
                            Icono = modulo.Icono,
                            IdModulo = modulo.IdModulo,
                            Nombre = modulo.Nombre,
                            Predeterminado = modulo.Predeterminado
                        };

                        ListGrupoMenu[indiceGrupo].Modulos.Add(ModuloMenu);
                        ListGrupoMenu[indiceGrupo].Modulos[indiceModulo].Procesos = new List<ProcesoModuloUIModel>();

                        foreach (var proceso in grupos[indiceGrupo].Modulos[indiceModulo].Procesos)
                        {
                            ProcesoMenu = new ProcesoModuloUIModel()
                            {
                                Accion = proceso.Accion,
                                Area = proceso.Area,
                                Controlador = proceso.Controlador,
                                Icono = proceso.Icono,
                                IdGrupoMenu = proceso.IdGrupoMenu,
                                IdModulo = proceso.IdModulo,
                                IdProceso = proceso.IdProceso,
                                Nombre = proceso.Nombre,
                                Predeterminado = proceso.Predeterminado
                            };

                            ListGrupoMenu[indiceGrupo].Modulos[indiceModulo].Procesos.Add(ProcesoMenu);
                        }

                        indiceModulo++;
                    }

                    indiceGrupo++;
                }

                
                return ListGrupoMenu;
            }
        }

        /// <summary>
        /// CreaHTMLMenu: Construye el menu dinámico a modo de html.
        /// </summary>
        /// <returns>HTML resultante</returns>
        public string CreaHTMLMenu(string idioma)
        {
            string htmlMuenu = string.Empty;
            string nl = System.Environment.NewLine;
            List<GrupoMenuUIModel> MenuObjeto = ConstruyeMenu(idioma);
            int contModulo = 0;



            foreach (var grupo in MenuObjeto)
            {
                htmlMuenu = htmlMuenu + "            <li class=\"heading\">" + nl;
                htmlMuenu = htmlMuenu + "                <h3 class=\"uppercase\">" + grupo.Nombre + "</h3>" + nl;
                htmlMuenu = htmlMuenu + "            </li>" + nl;

                contModulo = 0;

                foreach (var modulo in grupo.Modulos)
                {
                    htmlMuenu = htmlMuenu + "                    <li class=\"nav-item open\">" + nl;
                    htmlMuenu = htmlMuenu + "                        <a href=\"javascript:;\" class=\"nav-link nav-toggle\">" + nl;
                    htmlMuenu = htmlMuenu + "                            <i class=></i>" + nl;
                    htmlMuenu = htmlMuenu + "                            <span class=\"title\">" + modulo.Nombre + "</span>" + nl;
                    htmlMuenu = htmlMuenu + "                            <span class=\"arrow\"></span>" + nl;
                    htmlMuenu = htmlMuenu + "                        </a>" + nl;

                    foreach (var proceso in grupo.Modulos[contModulo].Procesos)
                    {
                        htmlMuenu = htmlMuenu + "                        <ul class=\"sub-menu\">" + nl;
                        htmlMuenu = htmlMuenu + "                                <li class=\"nav-item  \">" + nl;
                        htmlMuenu = htmlMuenu + "                                    <a class=\"nav-link \">" + nl;
                        htmlMuenu = htmlMuenu + "                                        <span class=\"title\">" + proceso.Nombre + "</span>" + nl;
                        htmlMuenu = htmlMuenu + "                                    </a>" + nl;
                        htmlMuenu = htmlMuenu + "                                </li>" + nl;
                        htmlMuenu = htmlMuenu + "                        </ul>" + nl;
                    }

                    htmlMuenu = htmlMuenu + "                    </li>" + nl;
                    contModulo++;
                }
            }

            return htmlMuenu;
        }

        /// <summary>
        /// ConstruyeMenu: construye el conjunto de colecciones que alimentan el menú
        /// </summary>
        /// <returns>Colección de opciones del menú principal</returns>
        public List<GrupoMenuUIModel> ConstruyeMenu2()
        {
            enti.GrupoMenu[] grupos;
            //List<GrupoMenu> ListGrupoMenu = new List<GrupoMenu>();
            string idioma = string.Empty;

            CreaHTMLMenu(idioma);

            GrupoMenuUIModel GrupoMenu;
            ModuloGrupoUIModel ModuloMenu;
            ProcesoModuloUIModel ProcesoMenu;
            UsuarioRolesFiltros filtroPermisos;

            List<GrupoMenuUIModel> ListGrupoMenu = new List<GrupoMenuUIModel>();

            string htmlMuenu = string.Empty;

            using (ConfiguracionClient servicio = ObtieneProxy())
            {
                int indiceGrupo = 0;
                int indiceModulo = 0;
                //int indiceProceso = 0;


                //string idUsuario = usuarioAutenticado.UserId;
                //bool permisosVentas = usuarioAutenticado.Roles.Any(a => a.DescripcionProceso == "Auditoría de Ordenes/Líneas");

                SesionUsuario.ValidaPermisos(filtroPermisos = new UsuarioRolesFiltros
                {
                    Grupo = "Configuración",
                    Modulo = "Configuración Base",
                    Proceso = "Regiones",
                    Accion = "Edicion"
                });
                int aplicacionId = int.Parse(ConfigurationManager.AppSettings["AplicacionId"].ToString());
                grupos = servicio.ObtieneDatosMenu(idioma, filtroPermisos.UsuarioId, aplicacionId);

                foreach (var grupo in grupos)
                {
                    indiceModulo = 0;

                    GrupoMenu = new GrupoMenuUIModel()
                    {
                        IdGrupoMenu = grupo.IdGrupoMenu,
                        Nombre = grupo.Nombre,
                        Predeterminado = grupo.Predeterminado
                    };

                    ListGrupoMenu.Add(GrupoMenu);
                    ListGrupoMenu[indiceGrupo].Modulos = new List<ModuloGrupoUIModel>();

                    foreach (var modulo in grupos[indiceGrupo].Modulos)
                    {
                        //indiceProceso = 0;

                        ModuloMenu = new ModuloGrupoUIModel()
                        {
                            IdGrupoMenu = modulo.IdGrupoMenu,
                            Icono = modulo.Icono,
                            IdModulo = modulo.IdModulo,
                            Nombre = modulo.Nombre,
                            Predeterminado = modulo.Predeterminado
                        };

                        ListGrupoMenu[indiceGrupo].Modulos.Add(ModuloMenu);
                        ListGrupoMenu[indiceGrupo].Modulos[indiceModulo].Procesos = new List<ProcesoModuloUIModel>();

                        foreach (var proceso in grupos[indiceGrupo].Modulos[indiceModulo].Procesos)
                        {
                            ProcesoMenu = new ProcesoModuloUIModel()
                            {
                                Accion = proceso.Accion,
                                Area = proceso.Area,
                                Controlador = proceso.Controlador,
                                Icono = proceso.Icono,
                                IdGrupoMenu = proceso.IdGrupoMenu,
                                IdModulo = proceso.IdModulo,
                                IdProceso = proceso.IdProceso,
                                Nombre = proceso.Nombre,
                                Predeterminado = proceso.Predeterminado
                            };

                            ListGrupoMenu[indiceGrupo].Modulos[indiceModulo].Procesos.Add(ProcesoMenu);
                        }

                        indiceModulo++;
                    }

                    indiceGrupo++;
                }

                return ListGrupoMenu;
            }
        }


        public List<GrupoMenuUIModel> ConstruyeMenu_Inventario()
        {
            enti.GrupoMenu[] grupos;
            //List<GrupoMenu> ListGrupoMenu = new List<GrupoMenu>();
            string idioma = string.Empty;

            CreaHTMLMenu(idioma);

            GrupoMenuUIModel GrupoMenu;
            ModuloGrupoUIModel ModuloMenu;
            ProcesoModuloUIModel ProcesoMenu;
            UsuarioRolesFiltros filtroPermisos;

            List<GrupoMenuUIModel> ListGrupoMenu = new List<GrupoMenuUIModel>();

            string htmlMuenu = string.Empty;

            using (ConfiguracionClient servicio = ObtieneProxy())
            {
                int indiceGrupo = 0;
                int indiceModulo = 0;
                //int indiceProceso = 0;


                //string idUsuario = usuarioAutenticado.UserId;
                //bool permisosVentas = usuarioAutenticado.Roles.Any(a => a.DescripcionProceso == "Auditoría de Ordenes/Líneas");

                SesionUsuario.ValidaPermisos(filtroPermisos = new UsuarioRolesFiltros
                {
                    Grupo = "Configuración",
                    Modulo = "Configuración Base",
                    Proceso = "Regiones",
                    Accion = "Edicion"
                });
                int aplicacionId = int.Parse(ConfigurationManager.AppSettings["AplicacionId"].ToString());
                grupos = servicio.ObtieneDatosMenu(idioma, filtroPermisos.UsuarioId, aplicacionId);

                foreach (var grupo in grupos)
                {
                    indiceModulo = 0;

                    GrupoMenu = new GrupoMenuUIModel()
                    {
                        IdGrupoMenu = grupo.IdGrupoMenu,
                        Nombre = grupo.Nombre,
                        Predeterminado = grupo.Predeterminado
                    };

                    ListGrupoMenu.Add(GrupoMenu);
                    ListGrupoMenu[indiceGrupo].Modulos = new List<ModuloGrupoUIModel>();

                    foreach (var modulo in grupos[indiceGrupo].Modulos)
                    {
                        //indiceProceso = 0;

                        ModuloMenu = new ModuloGrupoUIModel()
                        {
                            IdGrupoMenu = modulo.IdGrupoMenu,
                            Icono = modulo.Icono,
                            IdModulo = modulo.IdModulo,
                            Nombre = modulo.Nombre,
                            Predeterminado = modulo.Predeterminado
                        };

                        ListGrupoMenu[indiceGrupo].Modulos.Add(ModuloMenu);
                        ListGrupoMenu[indiceGrupo].Modulos[indiceModulo].Procesos = new List<ProcesoModuloUIModel>();

                        foreach (var proceso in grupos[indiceGrupo].Modulos[indiceModulo].Procesos)
                        {
                            ProcesoMenu = new ProcesoModuloUIModel()
                            {
                                Accion = proceso.Accion,
                                Area = proceso.Area,
                                Controlador = proceso.Controlador,
                                Icono = proceso.Icono,
                                IdGrupoMenu = proceso.IdGrupoMenu,
                                IdModulo = proceso.IdModulo,
                                IdProceso = proceso.IdProceso,
                                Nombre = proceso.Nombre,
                                Predeterminado = proceso.Predeterminado
                            };

                            ListGrupoMenu[indiceGrupo].Modulos[indiceModulo].Procesos.Add(ProcesoMenu);
                        }

                        indiceModulo++;
                    }

                    indiceGrupo++;
                }

                return ListGrupoMenu;
            }
        }


    }
}