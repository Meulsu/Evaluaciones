using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GrupoFormula.Polanco.Configuracion.DataAccess;
using GrupoFormula.Polanco.Configuracion.Entities;
using System.Data;
using GrupoFormula.Polanco.Utilities;
using GrupoFormula.Polanco.Configuracion.DataAccess.Roles;


namespace GrupoFormula.Polanco.Configuracion.BusinessLogic
{
    public class UsuarioBL : IDisposable
    {
        string CadenaConexion { get; set; }
        Usuario usuario = new Usuario();

        /// <summary>
        /// Constructor: que recibe y transmite la cadena de conexión. 
        /// </summary>
        /// <param name="cadenaConexion">Cadena que recibe la conexion a la base de datos</param>
        public UsuarioBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        /// <summary>
        /// Consulta en ala base de datos la información del usuario en caso de que exista
        /// </summary>
        /// <param name="filtros">Parámetros de entrada para filtrar la consulta por usuario</param>
        /// <returns>Datos del usuario consultado</returns>
        public Usuario SeguridadUsuariosObtieneDatos(FiltrosUsuario filtros)
        {
            using (var logic = new UsuariosDAL(CadenaConexion))
            {
                Usuario usuarioActual = new Usuario();
                DataSet usuarioFirmado = logic.SeguridadUsuariosObtiene(filtros.Usuario, filtros.Contraseña, filtros.ValidaContraseña,filtros.OpcionConsulta, filtros.AplicacionId);
                List<RolesPermisosUsuario> roles = new List<RolesPermisosUsuario>();

                var usuario = usuarioFirmado.Tables[(int)DatosUsuario.InfoUsuario];

                //usuarioActual.UsuarioId = usuario.Columns[(int)CamposUsuario.UserId].Caption;
                //usuarioActual.UsuarioId = usuario.Columns[(int)CamposUsuario.UserId][0];

                //en caso de que tenga acceso 
                if (usuario.Rows[(int)DatosUsuario.InfoUsuario][(int)CamposUsuario.UserId].ToString() == "1")
                {
                    usuarioActual.AccesoASistema = 1;
                    return usuarioActual;

                }
                usuarioActual.UsuarioId = usuario.Rows[(int)DatosUsuario.InfoUsuario][(int)CamposUsuario.UserId].ToString();
                usuarioActual.Nombre = usuario.Rows[(int)DatosUsuario.InfoUsuario][(int)CamposUsuario.Name].ToString();
                usuarioActual.FechaAlta = DateTime.Parse(usuario.Rows[(int)DatosUsuario.InfoUsuario][(int)CamposUsuario.InsertDate].ToString());
                usuarioActual.CorreoElectronico = usuario.Rows[(int)DatosUsuario.InfoUsuario][(int)CamposUsuario.eMail].ToString();
                usuarioActual.UltimoAcceso = DateTime.Parse(usuario.Rows[(int)DatosUsuario.InfoUsuario][(int)CamposUsuario.LastAccess].ToString());
                usuarioActual.Preferencias = usuario.Rows[(int)DatosUsuario.InfoUsuario][(int)CamposUsuario.Preferences].ToString();
                usuarioActual.Genero = usuario.Rows[(int)DatosUsuario.InfoUsuario][(int)CamposUsuario.Gender].ToString();
                //usuarioActual.Foto = byte.Parse(usuario.Rows[(int)TablasUsuariosRoles.TablaUsuario][(int)CamposUsuario.Photo].ToString());
                usuarioActual.Contraseña = usuario.Rows[(int)DatosUsuario.InfoUsuario][(int)CamposUsuario.Password].ToString();
                usuarioActual.IdExterno = usuario.Rows[(int)DatosUsuario.InfoUsuario][(int)CamposUsuario.IdExterno].ToString();
                usuarioActual.NumEpleado = usuario.Rows[(int)DatosUsuario.InfoUsuario][(int)CamposUsuario.NumEmpleado].ToString();
                //usuarioActual.RolesPermisos = new List<RolesPermisosUsuario>();

                //for (int i = 0; i < usuarioFirmado.Tables[(int)DatosUsuario.RolesPermisos].Rows.Count; i++)
                //{
                //    usuarioActual.RolesPermisos.Add(new RolesPermisosUsuario
                //    {
                //        UsuarioId = usuarioFirmado.Tables[(int)DatosUsuario.RolesPermisos].Rows[i][(int)CamposRoles.UserId].ToString(),
                //        Nombre = usuarioFirmado.Tables[(int)DatosUsuario.RolesPermisos].Rows[i][(int)CamposRoles.Name].ToString(),
                //        DescripcionRol = usuarioFirmado.Tables[(int)DatosUsuario.RolesPermisos].Rows[i][(int)CamposRoles.DescripcionRol].ToString(),
                //        PermisoId = int.Parse(usuarioFirmado.Tables[(int)DatosUsuario.RolesPermisos].Rows[i][(int)CamposRoles.PermissionId].ToString()),
                //        DescripcionPermiso = usuarioFirmado.Tables[(int)DatosUsuario.RolesPermisos].Rows[i][(int)CamposRoles.PermissionDescription].ToString(),
                //        GrupoId = int.Parse(usuarioFirmado.Tables[(int)DatosUsuario.RolesPermisos].Rows[i][(int)CamposRoles.GroupId].ToString()),
                //        DescripcionGrupo = usuarioFirmado.Tables[(int)DatosUsuario.RolesPermisos].Rows[i][(int)CamposRoles.GroupDescription].ToString(),
                //        ModuloId = int.Parse(usuarioFirmado.Tables[(int)DatosUsuario.RolesPermisos].Rows[i][(int)CamposRoles.ModuleId].ToString()),
                //        DescripcionModulo = usuarioFirmado.Tables[(int)DatosUsuario.RolesPermisos].Rows[i][(int)CamposRoles.ModuleDesciption].ToString(),
                //        ProcesoId = int.Parse(usuarioFirmado.Tables[(int)DatosUsuario.RolesPermisos].Rows[i][(int)CamposRoles.ProcessId].ToString()),
                //        DescripcionProceso = usuarioFirmado.Tables[(int)DatosUsuario.RolesPermisos].Rows[i][(int)CamposRoles.ProcessDescription].ToString()
                //    });
                //}

                return usuarioActual;
            }
        }

        /// <summary>
        /// SeguridadRolesObtieneDatos: Obtiene los roles asignados por el usuario
        /// </summary>
        /// <param name="filtros">Diferentes parametros que son necesarios para la consulta 
        ///                         Usuario, Contraseña, NumeroPagina, TamañoPagina, Opcion
        /// </param>
        /// <returns>Listado de paises</returns>
        public List<RolesPermisosUsuario> SeguridadRolesObtieneDatos(FiltrosRoles filtros)
        {
            using (var logic = new UsuariosDAL(CadenaConexion))
            {
                return logic.SeguridadRolesObtiene(filtros.Usuario, filtros.Contraseña, filtros.NumeroPagina, 
                                                    filtros.TamañoPagina, filtros.Opcion);
            }
        }

        /// <summary>
        /// SeguridadRolesMaximoPaginasObtiene: Número de paginaciones que son necesarias para una conslta externa
        /// </summary>
        /// <param name="filtros">Diferentes parametros que son necesarios para la consulta 
        ///                         Usuario, Contraseña, NumeroPagina, TamañoPagina, Opcion
        /// </param>
        /// <returns>Número entero</returns>
        public int SeguridadRolesMaximoPaginasObtiene(FiltrosRoles filtros)
        {
            using (var logic = new UsuariosDAL(CadenaConexion))
            {
                return logic.SeguridadRolesMaximoPaginasObtiene(filtros.Usuario, filtros.Contraseña, filtros.NumeroPagina,
                                                    filtros.TamañoPagina, filtros.Opcion);
            }
        }

        /// <summary>
        /// Da de alta a un usuario nuevo en la base de datos
        /// </summary>
        /// <param name="usuario">Objeto que contiene la información detallada del usuario</param>
        /// <param name="opcion">Tipo de acción que se ejecuta con respecto al usuario (1=altas, 2=bajas, 3=edición)</param>
        /// <returns>Valor numérico que indica las cantidad de registros afectados</returns>
        public int SeguridadUsuarioAgrega(Usuario usuario, int opcion)
        {
            int resultado = 0;

            using (var logic = new UsuariosDAL(CadenaConexion))
            {
                resultado = logic.SeguridadUsuariosGuarda(usuario.UsuarioId, usuario.Nombre, usuario.FechaAlta,
                                                            usuario.CorreoElectronico, usuario.UltimoAcceso,
                                                            usuario.Preferencias, usuario.Genero, usuario.Foto,
                                                            usuario.Contraseña, usuario.IdExterno, opcion);
            }

            return resultado;
        }

        public int UsuarioPrueba(Usuario usuario, int opcion)
        {
            int resultado = 0;

            using (var logic = new UsuariosDAL(CadenaConexion))
            {
                resultado = logic.UsuarioPrueba(usuario.UsuarioId, opcion);
            }

            return resultado;
        }

        public List<Emisoras> CargaInfoEmsioras()
        {
            using (var logic = new UsuariosDAL(CadenaConexion))
            {
                return logic.CargaInfoEmsioras();
            }
        }


        /// <summary>
        /// Da de baja un usuario existente
        /// </summary>
        /// <param name="usuario">Objeto que contiene el Id del usuario que se va a eliminar</param>
        /// <param name="opcion">Tipo de acción que se ejecuta con respecto al usuario (1=altas, 2=bajas, 3=edicion)</param>
        /// <returns>Valor numérico que indica las cantidad de registros afectados</returns>
        public int SeguridadUsuariosElimina(Usuario usuario, int opcion)
        {
            int resultado = 0;

            using (var logic = new UsuariosDAL(CadenaConexion))
            {
                resultado = logic.SeguridadUsuariosGuarda(usuario.UsuarioId, null, default(DateTime), null, 
                                                            default(DateTime), null, null, null, null, null, opcion);
            }

            return resultado;
        }

        /// <summary>
        /// Modifica la información del 
        /// </summary>
        /// <param name="usuario">Objeto que contiene la información que se va a cambiar</param>
        /// <param name="opcion">Tipo de acción que se ejecuta con respecto al usuario (1=altas, 2=bajas, 3=edicion)</param>
        /// <returns>Valor numérico que indica las cantidad de registros afectados</returns>
        public int SeguridadUsuariosEdita(Usuario usuario, int opcion)
        {
            int resultado = 0;

            using (var logic = new UsuariosDAL(CadenaConexion))
            {
                resultado = logic.SeguridadUsuariosGuarda(usuario.UsuarioId, usuario.Nombre, usuario.FechaAlta,
                                                            usuario.CorreoElectronico, usuario.UltimoAcceso,
                                                            usuario.Preferencias, usuario.Genero, usuario.Foto,
                                                            usuario.Contraseña,usuario.IdExterno, opcion);
            }

            return resultado;
        }


        public List<Usuario> ObtenerUsuarios()
        {
            using (var logic = new UsuariosDAL(CadenaConexion))
            {
                return logic.ObtenerUsuarios();
            }
        }

        public List<Usuario> CargaInfoUsuario(string id)
        {
            using (var logic = new UsuariosDAL(CadenaConexion))
            {
                return logic.CargaInfoUsuario(id);
            }
        }


        public List<RolesEnt> CargaMisRoles(string id)
        {
            using (var logic = new UsuariosDAL(CadenaConexion))
            {
                return logic.CargaMisRoles(id);
            }
        }

        public List<RolesEnt> CargaUniversoRoles()
        {
            using (var logic = new RolesDAL(CadenaConexion))
            {
                return logic.ObtieneRoles();
            }
        }

        /// <summary>
        /// Método que se encarga de limpiar a la memoria del sistema de basura creda por las instancias
        /// </summary>
        public void Dispose()
        {
            GC.Collect();
        }

    }
}
