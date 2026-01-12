using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GrupoFormula.Polanco.Configuracion.Entities;

namespace GrupoFormula.Polanco.Configuracion.DataAccess
{
    public class UsuariosDAL : ConexionesBase, IDisposable
    {
        internal SqlCommand comando;

        /// <summary>
        /// Consutructor: Inicializa la cadena de conexion
        /// </summary>
        /// <param name="cadenaConexion">Cadena de conexion que se obtiene del Web.Config</param>
        public UsuariosDAL(string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        /// <summary>
        /// Consulta los datos del usuario verificado por AD previamente
        /// </summary>
        /// <param name="Usuario">Clave de usuario que se esta ocultando</param>
        /// <param name="Contraseña">Contraseña del usuario que se está ocultando</param>
        /// <returns>Datos de usuario que se está cosultando</returns>
        public DataSet SeguridadUsuariosObtiene(string Usuario, string Contraseña, bool validaContraseña, int opcionConsulta, int aplicacionId)
        {
            //Usuario usuarioEnt = null;
            DataSet DS = new DataSet();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.SP_SeguridadUsuariosObtener";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@UserId", SqlDbType.VarChar).Value = Usuario;
                    comando.Parameters.Add("@Password", SqlDbType.VarChar).Value = Contraseña;
                    comando.Parameters.Add("@SystemCatalogId", SqlDbType.Int).Value = aplicacionId;
                    comando.Parameters.Add("@PaswordValidate", SqlDbType.Bit).Value = validaContraseña;
                    comando.Parameters.Add("@OptionQuery", SqlDbType.Int).Value = opcionConsulta;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(DS);
                }

                //using (SqlDataReader dr = comando.ExecuteReader())
                //{
                //    while (dr.Read())
                //    {
                //        usuarioEnt = new Usuario
                //        {
                //            UsuarioId = dr["UserId"].ToString(),
                //            Nombre = dr["Name"].ToString(),
                //            FechaAlta = DateTime.Parse(dr["InsertDate"].ToString()),
                //            CorreoElectronico = dr["eMail"].ToString(),
                //            UltimoAcceso = DateTime.Parse(dr["LastAccess"].ToString()),
                //            Preferencias = dr["Preferences"].ToString(),
                //            Genero = dr["Gender"].ToString(),
                //            Foto = null,
                //            Contraseña = dr["Password"].ToString()
                //        };
                //    };

                //};
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return DS;
        }

        /// <summary>
        /// SeguridadRolesObtiene: Devuelve los roles asignados al usuario firmado
        /// </summary>
        /// <param name="Usuario">Clave del usuario autenticado</param>
        /// <param name="Contraseña">Contraseña del usuario autenticado</param>
        /// <param name="NumeroPagina">Numero de paginación de la consulta</param>
        /// <param name="TamañoPagina">Tamaño de la pagina</param>
        /// <param name="Opcion">Bandera indicadora para saber si se requiere el máximo de paginas o el listado de las paginas </param>
        /// <returns></returns>
        public List<RolesPermisosUsuario> SeguridadRolesObtiene(string Usuario, string Contraseña, int NumeroPagina,
                                                                int TamañoPagina, int Opcion)
        {
            RolesPermisosUsuario roles;
            List<RolesPermisosUsuario> listaRoles = new List<RolesPermisosUsuario>();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.SP_SeguridadRolesObtener_Intercambios";
                    comando.CommandType = CommandType.StoredProcedure;

                    comando.Parameters.Add("@UserId", SqlDbType.VarChar).Value = Usuario;
                    comando.Parameters.Add("@Password", SqlDbType.VarChar).Value = Contraseña;
                    comando.Parameters.Add("@BlockNumber", SqlDbType.Int).Value = NumeroPagina;
                    comando.Parameters.Add("@SizeBlock", SqlDbType.Int).Value = TamañoPagina;
                    comando.Parameters.Add("@Option", SqlDbType.Int).Value = Opcion;

                };

                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        roles = new RolesPermisosUsuario
                        {
                            UsuarioId = dr["UserId"].ToString(),
                            Nombre = dr["Name"].ToString(),
                            DescripcionRol = dr["DescripcionRol"].ToString(),
                            PermisoId = int.Parse(dr["PermissionId"].ToString()),
                            DescripcionPermiso = dr["PermissionDescription"].ToString(),
                            GrupoId = int.Parse(dr["GroupId"].ToString()),
                            DescripcionGrupo = dr["GroupDescription"].ToString(),
                            ModuloId = int.Parse(dr["ModuleId"].ToString()),
                            DescripcionModulo = dr["ModuleDesciption"].ToString(),
                            ProcesoId = int.Parse(dr["ProcessId"].ToString()),
                            DescripcionProceso = dr["ProcessDescription"].ToString()
                        };

                        listaRoles.Add(roles);
                    };
                }

            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return listaRoles;
        }

        public int SeguridadRolesMaximoPaginasObtiene(string Usuario, string Contraseña, int NumeroPagina,
                                                                int TamañoPagina, int Opcion)
        {
            RolesPermisosUsuario roles;
            //List<RolesPermisosUsuario> listaRoles = new List<RolesPermisosUsuario>();
            int totalPaginas = 0;

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.SP_SeguridadRolesObtener";
                    comando.CommandType = CommandType.StoredProcedure;

                    comando.Parameters.Add("@UserId", SqlDbType.VarChar).Value = Usuario;
                    comando.Parameters.Add("@Password", SqlDbType.VarChar).Value = Contraseña;
                    comando.Parameters.Add("@BlockNumber", SqlDbType.Int).Value = NumeroPagina;
                    comando.Parameters.Add("@SizeBlock", SqlDbType.Int).Value = TamañoPagina;
                    comando.Parameters.Add("@Option", SqlDbType.Int).Value = Opcion;

                    using (SqlDataReader dr = comando.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            totalPaginas = int.Parse(dr["TotalPages"].ToString());
                        };

                    };
                }
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return totalPaginas;
        }

        /// <summary>
        /// /// Método que da de alta el usuario
        /// </summary>
        /// <param name="UsuarioId">Identificador del usuario</param>
        /// <param name="Nombre">Nombre del usuario</param>
        /// <param name="FechaAlta">Fecha en que se dió de alta</param>
        /// <param name="CorreoElectronico">Correo electrónico del usuario</param>
        /// <param name="UltimoAcceso">Fecha del ultimo acceso del usuario</param>
        /// <param name="Preferencias">Configuración predeterminado de la aplicación según el usuario</param>
        /// <param name="Genero">Genotipo del usuario</param>
        /// <param name="Foto">Fotografía del usuario</param>
        /// <param name="Contraseña">Contraseña del usuario</param>
        /// <returns>Valor numérico resultado de la operación</returns>
        public int SeguridadUsuariosGuarda(string UsuarioId, string Nombre, DateTime FechaAlta, string CorreoElectronico,
                                DateTime UltimoAcceso, string Preferencias, string Genero, byte[] Foto,
                                string Contraseña, string IdExterno, int Opcion)
        {
            int resultado = 0;
            string Error = string.Empty;


            if (!base.Conectar())
            {
                Console.Error.WriteLine("Error en la conexión");
            }

            try
            {
                using (comando = base.CrearCommand())
                {
                    comando.CommandText = "SP_SeguridadUsuariosGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;

                    comando.Parameters.Add("@UserId", SqlDbType.VarChar).Value = UsuarioId;
                    comando.Parameters.Add("@Name", SqlDbType.VarChar).Value = Nombre;
                    if (Opcion == 1)
                        //comando.Parameters.Add("@InsertDate", SqlDbType.DateTime).Value = FechaAlta;
                        comando.Parameters.Add("@eMail", SqlDbType.VarChar).Value = CorreoElectronico;
                    if (Opcion == 1)
                        //comando.Parameters.Add("@LastAccess", SqlDbType.DateTime).Value = FechaAlta;
                    //else
                    //    comando.Parameters.Add("@LastAccess", SqlDbType.DateTime).Value = UltimoAcceso;
                    comando.Parameters.Add("@Preferences", SqlDbType.Xml).Value = string.IsNullOrEmpty(Preferencias) ? XmlWriteMode.WriteSchema.ToString() : Preferencias;
                    comando.Parameters.Add("@Gender", SqlDbType.VarChar).Value = string.IsNullOrEmpty(Genero) ? "" : Genero;
                    comando.Parameters.Add("@Photo", SqlDbType.Image).Value = Foto;
                    comando.Parameters.Add("@Password", SqlDbType.VarChar).Value = string.IsNullOrEmpty(Contraseña) ? "" : "123456";
                    comando.Parameters.Add("@ExternalId", SqlDbType.VarChar).Value = string.IsNullOrEmpty(IdExterno) ? "" : IdExterno;
                    comando.Parameters.Add("@Option", SqlDbType.VarChar).Value = Opcion;
                    comando.Parameters.Add("@errormsg", SqlDbType.VarChar, 1000).Value = string.Empty;
                    comando.Parameters["@errormsg"].Direction = ParameterDirection.Output;

                    resultado = comando.ExecuteNonQuery();
                    if (resultado != 1)
                        Error = comando.Parameters["@errormsg"].Value.ToString();
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return resultado;
        }


        public int UsuarioPrueba(string UsuarioId, int Opcion)
        {
            int resultado = 0;

            if (!base.Conectar())
            {
                Console.Error.WriteLine("Error en la conexión");
            }

            try
            {
                using (comando = base.CrearCommand())
                {
                    comando.CommandText = "SP_PruebaUsuario";
                    comando.CommandType = CommandType.StoredProcedure;

                    comando.Parameters.Add("@UserId", SqlDbType.VarChar).Value = UsuarioId;
                    comando.Parameters.Add("@Option", SqlDbType.VarChar).Value = Opcion;
                    resultado = comando.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return resultado;
        }

        public int UsuarioEmisoraCRUD(string UsuarioId, int id_emisora)
        {
            int resultado = 0;

            if (!base.Conectar())
            {
                Console.Error.WriteLine("Error en la conexión");
            }

            try
            {
                using (comando = base.CrearCommand())
                {
                    comando.CommandText = "SP_InsertarEditarEmisoras_Usuario";
                    comando.CommandType = CommandType.StoredProcedure;

                    comando.Parameters.Add("@user_id", SqlDbType.VarChar).Value = UsuarioId;
                    comando.Parameters.Add("@id_emisora", SqlDbType.Int).Value = id_emisora;
                    resultado = comando.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return resultado;
        }

        public List<Usuario> ObtenerUsuarios()
        {
            Usuario Usuario;
            List<Usuario> _lstUsuario = new List<Usuario>();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.SP_SeguridadUsuariosObtenerTodos";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.CommandTimeout = 600;
                }
                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Usuario = new Usuario
                        {
                            UsuarioId = dr["UserId"].ToString(),
                            Nombre = dr["Name"].ToString(),
                            FechaAlta = DateTime.Parse(dr["InsertDate"].ToString()),
                            CorreoElectronico = dr["eMail"].ToString(),
                            UltimoAcceso = DateTime.Parse(dr["LastAccess"].ToString()),
                            Preferencias = dr["Preferences"].ToString(),
                            IdExterno = dr["ExternalId"].ToString(),
                            Genero = dr["Gender"].ToString()
                        };

                        _lstUsuario.Add(Usuario);
                    };
                }

            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }
            finally
            {
                Dispose();
            }

            return _lstUsuario;

        }

        public List<Usuario> CargaInfoUsuario(string idUsuario)
        {
            Usuario Usuario;
            List<Usuario> _lstUsuario = new List<Usuario>();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.SP_SeguridadUsuarioObtener";
                    comando.Parameters.Add("@UserId", SqlDbType.VarChar).Value = idUsuario;
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.CommandTimeout = 600;
                }
                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Usuario = new Usuario
                        {
                            UsuarioId = dr["UserId"].ToString(),
                            Nombre = dr["Name"].ToString(),
                            FechaAlta = DateTime.Parse(dr["InsertDate"].ToString()),
                            CorreoElectronico = dr["eMail"].ToString(),
                            UltimoAcceso = DateTime.Parse(dr["LastAccess"].ToString()),
                            Preferencias = dr["Preferences"].ToString(),
                            IdExterno = dr["ExternalId"].ToString(),
                            Genero = dr["Gender"].ToString(),
                        };

                        _lstUsuario.Add(Usuario);
                    };
                }

            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }
            finally
            {
                Dispose();
            }

            return _lstUsuario;
        }

     
        public List<RolesEnt> CargaMisRoles(string idUsuario)
        {
            RolesEnt Roles;
            List<RolesEnt> _lstRoles = new List<RolesEnt>();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.SP_SeguridadUsuarioObtieneRoles";
                    comando.Parameters.Add("@UserId", SqlDbType.VarChar).Value = idUsuario;
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.CommandTimeout = 600;
                }
                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Roles = new RolesEnt
                        {
                            RoleId = int.Parse(dr["RoleId"].ToString()),
                            Description = dr["Description"].ToString(),
                            Comments = dr["Comments"].ToString(),

                        };

                        _lstRoles.Add(Roles);
                    };
                }

            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }
            finally
            {
                Dispose();
            }

            return _lstRoles;
        }

        public List<Emisoras> CargaInfoEmsioras()
        {
            Emisoras Emisora;
            List<Emisoras> _lstEmisora = new List<Emisoras>();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.Sp_ObtenerEmisoras";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.CommandTimeout = 600;
                }
                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Emisora = new Emisoras
                        {
                            Id_Emisora = int.Parse(dr["Id_Emisora"].ToString()),
                            Descripcion = dr["Descripcion"].ToString(),
                        };

                        _lstEmisora.Add(Emisora);
                    };
                }

            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }
            finally
            {
                Dispose();
            }

            return _lstEmisora;
        }
    }
}
