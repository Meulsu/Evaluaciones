using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using GrupoFormula.Polanco.Configuracion.Entities;
using GrupoFormula.Polanco.Configuracion.BusinessLogic;
using SystemWebHttpContext = System.Web.HttpContext;

namespace GrupoFormula.Polanco.Configuracion.Service
{
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de clase "Configuracion" en el código y en el archivo de configuración a la vez.
    public class Configuracion : IConfiguracion
    {
        HelperDB obj = new HelperDB();
        private string cadenaConexion { get; set; }

        /// <summary>
        /// Constructor donde se obtiene la cadena de conexión.
        /// </summary>
        public Configuracion(/*string strConexion*/)//"ConexionDB"
        {
   
            //cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionDB"].ConnectionString;
            cadenaConexion = obj.ObtenerDBPolanco();
        }

        #region Métodos del Menú
        /// <summary>
        /// ObtieneDatosMenu: Consulta los compnentes del menu desde la capa de servicio
        /// </summary>
        /// <returns>Devuelve los elementos del menú para el uso de las aplicaciones</returns>
        public List<GrupoMenu> ObtieneDatosMenu(string idioma, string idUsuario,int idApp)
        {
            using (var logic = new MenuBL(cadenaConexion))
            {
                return logic.ObtieneDatosMenu(idioma, idUsuario,idApp);
            }
        }
        #endregion

        #region Métodos de los usuarios
        /// <summary>
        /// Método que obtiene la información necesaria del usuario para configurar dinámicamente la aplicación.
        /// </summary>
        /// <param name="filtros">Parámetros de usuario y contraseña</param>
        /// <returns>Datos del usuario asi como sus roles y permisos</returns>
        public Usuario SeguridadUsuariosObtieneDatos(FiltrosUsuario filtros)
        {
            using (var logic = new UsuarioBL(cadenaConexion))
            {
                return logic.SeguridadUsuariosObtieneDatos(filtros);
            }
        }

        /// <summary>
        /// Da de alta un usuario nuevo 
        /// </summary>
        /// <param name="usuario">Clase que contiene los datos del usuario</param>
        /// <param name="opcion">Opción que indica que accion tomar</param>
        /// <returns>Número resultado de la acción</returns>
        public int SeguridadUsuarioAgrega(Usuario usuario, int opcion)
        {
            using (var logic = new UsuarioBL(cadenaConexion))
            {
                return logic.SeguridadUsuarioAgrega(usuario, opcion);
            }
        }

        /// <summary>
        /// Da de baja a un usuario existente
        /// </summary>
        /// <param name="usuario">Clase que contiene los datos del usuario</param>
        /// <param name="opcion">Opción que indica que accion tomar</param>
        /// <returns>Número resultado de la acción</returns>
        public int SeguridadUsuariosElimina(Usuario usuario, int opcion)
        {
            using (var logic = new UsuarioBL(cadenaConexion))
            {
                return logic.SeguridadUsuariosElimina(usuario, opcion);
            }
        }

        /// <summary>
        /// Modifica los datos de un usuario existente
        /// </summary>
        /// <param name="usuario">Clase que contiene los datos del usuario</param>
        /// <param name="opcion">Opción que indica que accion tomar</param>
        /// <returns>Número resultado de la acción</returns>
        public int SeguridadUsuariosEdita(Usuario usuario, int opcion)
        {
            using (var logic = new UsuarioBL(cadenaConexion))
            {
                return logic.SeguridadUsuariosEdita(usuario, opcion);
            }
        }

        /// <summary>
        /// SeguridadRolesObtieneDatos: Obtiene los roles asignados al usuario
        /// </summary>
        /// <param name="filtros">Parámetros de entrada contenidos en un objeto</param>
        /// <returns>Devuelve los roles asignados al usuario</returns>
        public List<RolesPermisosUsuario> SeguridadRolesObtieneDatos(FiltrosRoles filtros)
        {
            using (var logic = new UsuarioBL(cadenaConexion))
            {
                return logic.SeguridadRolesObtieneDatos(filtros);
            }
        }

        /// <summary>
        /// SeguridadRolesMaximoPáginasObtiene: Obtiene el número maximo de páginas en los roles de un usuario
        /// </summary>
        /// <param name="filtros">Parametros de entrada que condicionan el resltado del  metodo web</param>
        /// <returns>Número entero que representa las páginas que van a ser devueltas</returns>
        public int SeguridadRolesMaximoPaginasObtiene(FiltrosRoles filtros)
        {
            using (var logic = new UsuarioBL(cadenaConexion))
            {
                return logic.SeguridadRolesMaximoPaginasObtiene(filtros);
            }
        }

        #endregion

     
    }
}
