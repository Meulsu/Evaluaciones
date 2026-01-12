using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GrupoFormula.Polanco.Utilities;
using GrupoFormula.Polanco.Configuracion.Entities;
using GrupoFormula.Polanco.Configuracion.DataAccess;
using System.Data.SqlClient;
using System.Data;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic
{
    public class MenuBL : IDisposable
    {
        string CadenaConexion { get; set; }

        List<GrupoMenu> Grupos = new List<GrupoMenu>();
        List<ModuloGrupo> Modulos = new List<ModuloGrupo>();
        List<ProcesoModulo> Proceso = new List<ProcesoModulo>();

        /// <summary>
        /// Constructor que recibe y transmite la cdena de conexión.
        /// </summary>
        /// <param name="cadenaConexion">Cadena que recibe la conexion a la base de datos</param>
        public MenuBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        /// <summary>
        /// ObtieneDatosMenu: Obtiene los objetos que componen el menú principal
        /// </summary>
        /// <returns>Devuelve el objeto con los datos del menu principal</returns>
        public List<GrupoMenu> ObtieneDatosMenu(string idioma, string idUsuario, int idApp)
        {
            using (var logic = new MenuDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneElementosMenu(idioma, idUsuario, idApp);

                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[(int)NivelesMenu.Proceso].Rows.Count; i++)
                {
                    Proceso.Add(new ProcesoModulo
                    {
                        IdProceso = int.Parse(nodos.Tables[(int)NivelesMenu.Proceso].Rows[i].ItemArray[0].ToString()),
                        IdModulo = int.Parse(nodos.Tables[(int)NivelesMenu.Proceso].Rows[i].ItemArray[1].ToString()),
                        IdGrupoMenu = int.Parse(nodos.Tables[(int)NivelesMenu.Proceso].Rows[i].ItemArray[2].ToString()),
                        Nombre = nodos.Tables[(int)NivelesMenu.Proceso].Rows[i].ItemArray[3].ToString(),
                        Accion = nodos.Tables[(int)NivelesMenu.Proceso].Rows[i].ItemArray[4].ToString() == null ? "" : nodos.Tables[0].Rows[i].ItemArray[4].ToString(),
                        Controlador = nodos.Tables[(int)NivelesMenu.Proceso].Rows[i].ItemArray[5].ToString() == null ? "" : nodos.Tables[0].Rows[i].ItemArray[5].ToString(),
                        Area = nodos.Tables[(int)NivelesMenu.Proceso].Rows[i].ItemArray[6].ToString() == null ? "" : nodos.Tables[0].Rows[i].ItemArray[6].ToString(),
                        Icono = nodos.Tables[(int)NivelesMenu.Proceso].Rows[i].ItemArray[7].ToString() == null ? "" : nodos.Tables[0].Rows[i].ItemArray[7].ToString(),
                        Predeterminado = bool.Parse(nodos.Tables[(int)NivelesMenu.Proceso].Rows[i].ItemArray[9].ToString())
                    });
                }

                //Crea la estructura de los modulo de toda la aplicación y le asigna sus procesos
                for (int i = 0; i < nodos.Tables[(int)NivelesMenu.Modulo].Rows.Count; i++)
                {
                    Modulos.Add(new ModuloGrupo
                    {
                        IdModulo = int.Parse(nodos.Tables[(int)NivelesMenu.Modulo].Rows[i].ItemArray[1].ToString()),
                        IdGrupoMenu = int.Parse(nodos.Tables[(int)NivelesMenu.Modulo].Rows[i].ItemArray[2].ToString()),
                        Nombre = nodos.Tables[(int)NivelesMenu.Modulo].Rows[i].ItemArray[3].ToString(),
                        Icono = nodos.Tables[(int)NivelesMenu.Modulo].Rows[i].ItemArray[7].ToString(),
                        Predeterminado = bool.Parse(nodos.Tables[(int)NivelesMenu.Modulo].Rows[i].ItemArray[9].ToString())
                    });

                }

                //Crea la estructura de los grupos de toda la aplicación y le asigna sus módulos
                for (int i = 0; i < nodos.Tables[(int)NivelesMenu.Grupo].Rows.Count; i++)
                {
                    Grupos.Add(new GrupoMenu
                    {
                        IdGrupoMenu = int.Parse(nodos.Tables[(int)NivelesMenu.Grupo].Rows[i].ItemArray[2].ToString()),
                        Nombre = nodos.Tables[(int)NivelesMenu.Grupo].Rows[i].ItemArray[3].ToString(),
                        Predeterminado = bool.Parse(nodos.Tables[(int)NivelesMenu.Grupo].Rows[i].ItemArray[9].ToString())
                    });

                    var mods1 = (from m in Modulos
                                 where m.IdGrupoMenu == int.Parse(nodos.Tables[(int)NivelesMenu.Grupo].Rows[i].ItemArray[2].ToString())
                                 select new { m.IdModulo, m.IdGrupoMenu, m.Nombre, m.Procesos, m.Icono, m.Predeterminado }).ToList();

                    Grupos[i].Modulos = new List<ModuloGrupo>();

                    int contMod = 0;

                    foreach (var j in mods1)
                    {
                        Grupos[i].Modulos.Add(new ModuloGrupo
                        {
                            IdModulo = j.IdModulo,
                            IdGrupoMenu = j.IdGrupoMenu,
                            Nombre = j.Nombre,
                            Procesos = j.Procesos,
                            Icono = j.Icono,
                            Predeterminado = j.Predeterminado
                        });

                        var mods0 = (from m in Proceso
                                     where m.IdModulo == j.IdModulo
                                        && m.IdGrupoMenu == j.IdGrupoMenu
                                     select new
                                     {
                                         m.IdProceso,
                                         m.IdModulo,
                                         m.IdGrupoMenu,
                                         m.Nombre,
                                         m.Accion,
                                         m.Controlador,
                                         m.Area,
                                         m.Icono,
                                         m.Predeterminado
                                     }).ToList();


                        Grupos[i].Modulos[contMod].Procesos = new List<ProcesoModulo>();

                        foreach (var k in mods0)
                        {
                            Grupos[i].Modulos[contMod].Procesos.Add(new ProcesoModulo
                            {
                                IdProceso = k.IdProceso,
                                IdModulo = k.IdModulo,
                                IdGrupoMenu = k.IdGrupoMenu,
                                Nombre = k.Nombre,
                                Accion = k.Accion,
                                Controlador = k.Controlador,
                                Area = k.Area,
                                Icono = k.Icono,
                                Predeterminado = k.Predeterminado
                            });
                        }
                        contMod++;
                    }
                }
            }
            return Grupos;
        }

        /// <summary>
        /// AnidaGrupos: Establece los niveles jerárquicos entre los grupos y módulos
        /// </summary>
        /// <param name="Modulos">Colección de módulos</param>
        /// <param name="Proceso">Colección de procesos</param>
        /// <param name="IdGrupoMenu">Id del grupo del menú</param>
        private void AnidaProcesos(List<ModuloGrupo> Modulos, List<ProcesoModulo> Proceso, int IdGrupoMenu, int IdModulo)
        {
            if (IdGrupoMenu == 2 && IdModulo == 1)
            {
                Console.WriteLine("hola");
            }

            int cont = -1;

            var mods0 = (from m in Proceso
                         where m.IdModulo == IdModulo
                            && m.IdGrupoMenu == IdGrupoMenu
                         select new
                         {
                             m.IdProceso,
                             m.IdModulo,
                             m.IdGrupoMenu,
                             m.Nombre,
                             m.Accion,
                             m.Controlador,
                             m.Area,
                             m.Icono,
                             m.Predeterminado
                         }).ToList();

            var indice = (from n in Modulos
                          where /*n.IdModulo == IdModulo
                            && */ n.IdGrupoMenu == IdGrupoMenu
                          select n.IdModulo).ToList();

            foreach (int i in indice) { cont++; }

            Modulos[cont].Procesos = new List<ProcesoModulo>();

            foreach (var i in mods0)
            {
                Modulos[cont].Procesos.Add(new ProcesoModulo { IdGrupoMenu = i.IdGrupoMenu, IdModulo = i.IdModulo, IdProceso = i.IdProceso, Nombre = i.Nombre, Icono = i.Icono, Accion = i.Accion, Controlador = i.Controlador, Area = i.Area, Predeterminado = i.Predeterminado });
            }
        }


        /// <summary>
        /// AnidaModulos: Establece los niveles jerárquicos entre los grupos y los módulos
        /// </summary>
        /// <param name="Grupos">Colección de grupos del menú</param>
        /// <param name="Modulos">Colección de Módulos del menú</param>
        /// <param name="IdModulo">Identificador del módulo</param>
        private void AnidaModulos(List<GrupoMenu> Grupos, List<ModuloGrupo> Modulos, int IdGrupoMenu, int IdModulo)
        {
            var mods1 = (from m in Modulos
                         where m.IdGrupoMenu == IdGrupoMenu
                         select new { m.IdModulo, m.IdGrupoMenu, m.Nombre, m.Procesos, m.Icono, m.Predeterminado }).ToList();

            Grupos[IdGrupoMenu - 1].Modulos = new List<ModuloGrupo>();

            foreach (var i in mods1)
            {
                Grupos[IdGrupoMenu - 1].Modulos.Add(new ModuloGrupo
                {
                    IdModulo = i.IdModulo,
                    IdGrupoMenu = i.IdGrupoMenu,
                    Nombre = i.Nombre,
                    Procesos = i.Procesos,
                    Icono = i.Icono,
                    Predeterminado = i.Predeterminado
                });
            }
        }

        /// <summary>
        /// Método que se obtiene de la implementación IDispose para liberar recursos
        /// </summary>
        public void Dispose()
        {
            GC.Collect();
        }
    }
}
