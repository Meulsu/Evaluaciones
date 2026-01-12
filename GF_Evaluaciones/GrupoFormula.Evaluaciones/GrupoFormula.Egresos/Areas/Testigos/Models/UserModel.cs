using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace GrupoFormula.Testigos.Areas.Testigos.Models
{
    public enum Genero
    {
        Masculino,
        Femenino
    }
    public class UsuarioModel : UserModel
    {
        public int ErrorId { get; set; }
        public string ErrorDes { get; set; }

    }
    public class UserModel
    {
        [Required(ErrorMessage = "Por favor indique el género del usuario.")]
        public Genero Generos { get; set; }
        [Required(ErrorMessage = "Por favor ingrese el identificador del usuario.")]
        public string UserId { get; set; }
        [Required(ErrorMessage = "Por favor ingrese el nombre del usuario.")]
        public int Id_Emisora { get; set; }
        public string Name { get; set; }
        public string Emisora { get; set; }
        public string NumEpleado { get; set; }
        public DateTime InsertDate { get; set; }
        [Required(ErrorMessage = "Por favor ingrese el E-mail del usuario.")]
        [EmailAddress(ErrorMessage = "El email ingresado no es válido.")]
        //[RegularExpression("^[_a - z0 - 9 -] + (.[a - z0 - 9 -] +)@[a-z0-9-]+(.[a-z0-9-]+)*(.[a-z]{2,4})$", ErrorMessage = "E-mail is not valid")]
        public string eMail { get; set; }

        public DateTime LastAccess { get; set; }

        public string Preferences { get; set; }

        public string Gender { get; set; }

        public byte[] Photo { get; set; }

        public string Password { get; set; }

        public string IdExterno { get; set; }

        public List<RolesPermisosUsuarioModel> Roles { get; set; }

        public bool ValidaContraseña { get; set; }

        public int AccesoAsistema { get; set; }

        public int OpcionConsulta { get; set; }

        public int IdAplicacion { get; set; }

        public List<RolesUIModel> RolesAsignados { get; set; }

        public List<RolesUIModel> RolesUniverso { get; set; }

        public List<string> Seleccionados { get; set; }

    }
    public class UserAcc
    {
        public string strUser { get; set; }
        public string strPass { get; set; }
    }

    public class RolesPermisosUsuarioModel
    {
        public string UsuarioId { get; set; }

        public string Nombre { get; set; }

        public string DescripcionRol { get; set; }

        public int PermisoId { get; set; }

        public string DescripcionPermiso { get; set; }

        public int GrupoId { get; set; }

        public string DescripcionGrupo { get; set; }

        public int ModuloId { get; set; }

        public string DescripcionModulo { get; set; }

        public int ProcesoId { get; set; }

        public string DescripcionProceso { get; set; }
    }

    public class UsuarioRolesFiltros
    {
        public string UsuarioId { get; set; }

        public string Nombre { get; set; }

        public int GrupoId { get; set; }

        public string Grupo { get; set; }

        public int ModuloId { get; set; }

        public string Modulo { get; set; }

        public int ProcesoId { get; set; }

        public string Proceso { get; set; }

        public int AccionId { get; set; }

        public string Accion { get; set; }

        public bool ExisteOpcion { get; set; }

        public string filtroPermisos { get; set; }
    }

    public class EmisorasModel
    {
        public int Id_Emisora { get; set; }
        public string Descripcion { get; set; }
    }

    public static class SesionUsuario
    {
        /// <summary>
        /// ValidaPermisos: Obtiene los roles y permisos del usuario autenticado
        /// </summary>
        /// <param name="filtros"> 
        /// Conjunto de parámetros necesarios para la lectura de roles y permisos
        /// UsuarioId:      Identificador de usuario autenticado
        /// Nombre:         Nombre del usuario autentcado
        /// Grupo:          Nivel general donde se ecuentra ubicada la opción seleccionada del sistema
        /// Modulo:         Nivel medio donde se ecuentra ubicada la opción seleccionada del sistema
        /// Proceso:        Nivel particular donde se ecuentra ubicada la opción seleccionada del sistema
        /// Accion:         Nivel detallado donde se ecuentra ubicada la opción seleccionada del sistema
        /// ExisteOpcion:   Bandera que indica si la acción se encuentra disponible para el usuario
        /// </param>
        /// <returns>Conjunto de roles y permisos y resultado: cierto, falso según la configuración de su perfil</returns>
        public static UsuarioRolesFiltros ValidaPermisos(UsuarioRolesFiltros filtros)
        {
            UsuarioModel usuarioAutenticado = System.Web.HttpContext.Current.Session["usuarioAutenticado"] as UsuarioModel;

            try
            {
                filtros.UsuarioId = usuarioAutenticado.UserId;
                filtros.Nombre = usuarioAutenticado.Name;
                filtros.ExisteOpcion = false;

                if (usuarioAutenticado.Roles.Any(a => a.DescripcionGrupo.ToUpper() == filtros.Grupo.ToUpper()) == true)
                {
                    if (usuarioAutenticado.Roles.Any(a => a.DescripcionModulo.ToUpper() == filtros.Modulo.ToUpper()) == true)
                    {
                        if (usuarioAutenticado.Roles.Any(a => a.DescripcionProceso.ToUpper() == filtros.Proceso.ToUpper()) == true)
                        {
                            if (usuarioAutenticado.Roles.Any(a => a.DescripcionPermiso.ToUpper() == filtros.Accion.ToUpper()) == true)
                            {
                                filtros.ExisteOpcion = true;
                            }
                        }
                    }
                }

                return filtros;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Error: " + ex.HResult + ", Mensaje: " + ex.Message + ".");
                return null;
            }

        }
        public static UsuarioRolesFiltros ValidaPermisosId(UsuarioRolesFiltros filtros)
        {
            UsuarioModel usuarioAutenticado = System.Web.HttpContext.Current.Session["usuarioAutenticado"] as UsuarioModel;

            try
            {
                filtros.UsuarioId = usuarioAutenticado.UserId;
                filtros.Nombre = usuarioAutenticado.Name;
                filtros.ExisteOpcion = false;

                if (usuarioAutenticado.Roles.Any(a => a.GrupoId == filtros.GrupoId) == true)
                {
                    if (usuarioAutenticado.Roles.Any(a => a.ModuloId == filtros.ModuloId) == true)
                    {
                        if (usuarioAutenticado.Roles.Any(a => a.ProcesoId == filtros.ProcesoId) == true)
                        {
                            if (usuarioAutenticado.Roles.Any(a => a.PermisoId == filtros.AccionId) == true)
                            {
                                filtros.ExisteOpcion = true;
                            }
                        }
                    }
                }

                return filtros;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Error: " + ex.HResult + ", Mensaje: " + ex.Message + ".");
                return null;
            }

        }
    }
}