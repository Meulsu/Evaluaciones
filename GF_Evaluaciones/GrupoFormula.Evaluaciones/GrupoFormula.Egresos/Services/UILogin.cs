using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.DirectoryServices.Protocols;
using System.Net;
using System.DirectoryServices;
using System.DirectoryServices.ActiveDirectory;
using System.DirectoryServices.AccountManagement;
using System.Configuration;
using GrupoFormula.Polanco.Utilities;
using GrupoFormula.Evaluaciones.ServicioConfiguracion;
using GrupoFormula.Polanco.Configuracion.Entities;
using GrupoFormula.Polanco.Configuracion.BusinessLogic;
using GrupoFormula.Polanco.Configuracion.Service;
using GrupoFormula.Testigos.Areas.Testigos.Models;
using GrupoFormula.Evaluaciones.Services;
using GrupoFormula.Evaluaciones.Areas.Evaluaciones.Models;
using SystemWebHttpContext = System.Web.HttpContext;

namespace GrupoFormula.Testigos
{
    public class UILogin
    {
        private string cadenaConexion { get; set; }
        /// <summary>
        /// ObtieneProxy: Crea la instancia del servicio web de configuración.
        /// </summary>
        /// <returns>Objeto proxy que representa al servicio web invocado.</returns>
        private ConfiguracionClient ObtieneProxy()
        {

            return new ConfiguracionClient();
        }



        /// <summary>
        /// Login: Valida que exista el usuario
        /// </summary>
        /// <param name="strUser">Usuario en active directory </param>
        /// <param name="strPass">Contraseña, igualmente la de active </param>
        /// <returns>Entidad con datos del usuario o el mensaje de error</returns>
        public UsuarioModel Login(string strUser, string strPass)
        {
            UsuarioModel Usuario = new UsuarioModel();

            int tipoAcceso = 0;

            if (int.TryParse(strUser, out int noEmp))
            {
                
                UIObjetivos servicio = new UIObjetivos();
                string Año = strPass.Substring(strPass.Length-4);

                String valor = servicio.ObtenerNombre(noEmp,int.Parse(Año));
                List<EvaluacionDetalleUIModel> lstempleado = new List<EvaluacionDetalleUIModel>();
                lstempleado = servicio.ObtenerEmpleado(noEmp);

                if (valor =="0")
                {
                    Usuario.ErrorId = 3;
                    Usuario.ErrorDes = "Usuario incorrecto.";
                    return Usuario;
                }
                else
                {
                    Usuario.ErrorId = 0;
                    Usuario.ErrorDes = null;
                    HttpContext.Current.Session["NoEmp"] = noEmp;
                    HttpContext.Current.Session["UsuarioId_Interno"] = noEmp;
                    if (lstempleado.Count > 0)
                    {
                        foreach (var item in lstempleado)
                        {


                            Usuario = new UsuarioModel
                            {
                                UserId = item.NumeroEmpleado,
                                Name = item.NombreEmpleado,
                                NumEpleado = item.NumeroEmpleado
                            };

                            HttpContext.Current.Session["NombreUsuario"] = item.NombreEmpleado;
                        }
                    }
                    else
                    {
                        Usuario = new UsuarioModel
                        {
                            UserId = noEmp.ToString(),
                            Name = "",
                            NumEpleado = noEmp.ToString()
                        };


                    }

                    Usuario.Roles = new List<RolesPermisosUsuarioModel>();

                    HttpContext.Current.Session["usuarioAutenticado"] = Usuario;
                    
                }

            }


            else
            {

                if (tipoAcceso == 0)
                {
                    if (UsrActiveExist(strUser, Usuario))
                    {
                        if (UsrActiveValidate(strUser, strPass, Usuario))
                        {
                            Usuario.Password = strPass;
                            Usuario.ValidaContraseña = false;

                            Usuario.OpcionConsulta = (int)TipoDatosUsuario.ConsultaSistema;
                            if (!UserExist(Usuario))
                            {
                                Usuario.ErrorId = 3;
                                Usuario.ErrorDes = "Usuario no tiene acceso a este sistema";
                                return Usuario;
                            }

                            Usuario.OpcionConsulta = (int)TipoDatosUsuario.ConsultaAccesoRolesPermisos;
                            if (!UserExist(Usuario))
                            {
                                Usuario.ErrorId = 3;
                                Usuario.ErrorDes = "Usuario no existe en sistema";
                            }
                            else
                            {
                                Usuario.ErrorId = 0;
                                Usuario.ErrorDes = null;
                            }
                        }
                        else
                        {
                            Usuario.Password = strPass;
                            Usuario.ValidaContraseña = true;


                            Usuario.OpcionConsulta = (int)TipoDatosUsuario.ConsultaSistema;
                            if (!UserExist(Usuario))
                            {
                                Usuario.ErrorId = 3;
                                Usuario.ErrorDes = "Usuario no tiene acceso a este sistema";
                                return Usuario;
                            }

                            Usuario.OpcionConsulta = (int)TipoDatosUsuario.ConsultaAccesoRolesPermisos;
                            if (!UserExist(Usuario))
                            {
                                Usuario.ErrorId = 3;
                                Usuario.ErrorDes = "Usuario no existe en sistema";
                            }
                            else
                            {
                                Usuario.ErrorId = 0;
                                Usuario.ErrorDes = null;
                            }
                        }
                    }
                    else
                    {
                        Usuario.UserId = strUser;
                        Usuario.Password = strPass;
                        Usuario.ValidaContraseña = true;

                        Usuario.OpcionConsulta = (int)TipoDatosUsuario.ConsultaSistema;
                        if (!UserExist(Usuario))
                        {
                            Usuario.ErrorId = 3;
                            Usuario.ErrorDes = "Usuario no tiene acceso a este sistema";
                            return Usuario;
                        }

                        Usuario.OpcionConsulta = (int)TipoDatosUsuario.ConsultaAccesoRolesPermisos;
                        if (!UserExist(Usuario))
                        {
                            Usuario.ErrorId = 3;
                            Usuario.ErrorDes = "Usuario no existe en sistema";
                        }
                        else
                        {
                            Usuario.ErrorId = 0;
                            Usuario.ErrorDes = null;
                        }
                    }

                }
                else
                {
                    Usuario.OpcionConsulta = (int)TipoDatosUsuario.ConsultaSistema;
                    if (!UserExist(Usuario))
                    {
                        Usuario.ErrorId = 3;
                        Usuario.ErrorDes = "Usuario no tiene acceso a este sistema";
                        return null;
                    }

                    Usuario.OpcionConsulta = (int)TipoDatosUsuario.ConsultaAccesoRolesPermisos;
                    if (!UserExist(Usuario))
                    {
                        Usuario.ErrorId = 3;
                        Usuario.ErrorDes = "Usuario no existe en sistema";
                    }
                    else
                    {
                        Usuario.ErrorId = 0;
                        Usuario.ErrorDes = null;
                    }
                }
            }
            return Usuario;
        }

        /// <summary>
        /// UsrActiveValidate: Valida usuario y contraseña en el directorio de active
        /// </summary>
        /// <param name="usr">Usuario </param>
        /// <param name="pwd">Contraseña</param>
        /// <param name="usrModel">Modelo a llenar</param>
        /// <returns>Bandera usuario y contraseña correcta</returns>
        private bool UsrActiveValidate(string usr, string pwd, UsuarioModel usrModel)
        {
            bool retVal = false;
            //Verificar que si existe, valide el password
            string strDominio = ConfigurationManager.AppSettings["dominio"].ToString();
            try
            {
                LdapConnection lcon = new LdapConnection(new LdapDirectoryIdentifier((string)null, false, false));
                NetworkCredential nc = new NetworkCredential(usr, pwd, strDominio /*Environment.UserDomainName*/);
                lcon.Credential = nc;
                lcon.AuthType = AuthType.Negotiate;
                lcon.Bind(nc);
                retVal = true;
            }
            catch (LdapException)
            {
                retVal = false;
                usrModel.ErrorId = 2;
                usrModel.ErrorDes = "Usuario o Contraseña inválida";
            }
            return retVal;
        }

        /// <summary>
        /// UsrActiveExist: Verifica si existe el usuario en el directorio de active
        /// </summary>
        /// <param name="usr">Usuario de active</param>
        /// <param name="usrModel">Entidad a llenar con datos de usuario</param>
        /// <returns>Bandera de existencia </returns>
        private bool UsrActiveExist(string usr, UsuarioModel usrModel)
        {
            bool retVal = false;
            //Verificar que exista en Active Directory
            try
            {
                string strDominio = ConfigurationManager.AppSettings["dominio"].ToString();
                using (var context = new PrincipalContext(ContextType.Domain, strDominio /*Environment.UserDomainName*/))
                {
                    UserPrincipal user = new UserPrincipal(context);
                    user.SamAccountName = usr; //Pasamos el usuario a buscar en FindAll
                    using (var searcher = new PrincipalSearcher(user))
                    {
                        foreach (var result in searcher.FindAll())
                        {
                            DirectoryEntry de = result.GetUnderlyingObject() as DirectoryEntry;
                            if ((string)de.Properties["samAccountName"].Value == usr /*Environment.UserName*/)
                            {
                                //usrModel.UserId = de.Properties["sAMAccountType"].Value.ToString() + "|" + de.Properties["samAccountName"].Value.ToString();
                                usrModel.UserId = de.Properties["samAccountName"].Value.ToString().ToUpper();
                                usrModel.Name = de.Properties["cn"].Value.ToString();
                                usrModel.eMail = de.Properties["userPrincipalName"].Value.ToString();
                                retVal = true;
                            }
                        }
                        //Si salimos sin datos
                        if (!retVal)
                        {
                            usrModel.ErrorId = 1;
                            usrModel.ErrorDes = "Usuario no existe en active";
                        }
                    }
                }
            }
            catch (Exception)
            {
                usrModel.ErrorId = 3;
                usrModel.ErrorDes = "Network error occured.";
            }

            return retVal;
        }

        /// <summary>
        /// UserExist: Valida que el usuario de la entidad exista en el modelo de datos
        /// </summary>
        /// <param name="usr">Entidad Usuario</param>
        /// <returns>Bandera de existencia en el sistema</returns>
        private bool UserExist(UsuarioModel usr)
        {
            bool retVal = false;
            int registrosPorBloque = int.Parse(ConfigurationManager.AppSettings["RegistrosPorBloque"].ToString());
            int aplicacionId = int.Parse(ConfigurationManager.AppSettings["AplicacionId"].ToString());
            //cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionDBEPolanco"].ConnectionString;  
            cadenaConexion = SystemWebHttpContext.Current.Session["ConexionPolanco"].ToString();

            Usuario usrServicio = new Usuario();
            UsuarioModel usuariorServicio;

            try
            {
                //cambio CAT 
                // ConfiguracionClient ObtieneProxy()
                //string cadenaconexion = "Data Source=gfdesarrollo01\\GFSQLSRVDES01,1433;Initial Catalog=Polanco;Integrated Security=False;User ID=sa;Password=GFDes01;Connect Timeout=15;Encrypt=False;TrustServerCertificate=True;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";
                using (var logic = new UsuarioBL(cadenaConexion))
                {

                    if (usr.OpcionConsulta == (int)TipoDatosUsuario.ConsultaSistema)
                    {
                        usrServicio = logic.SeguridadUsuariosObtieneDatos(new FiltrosUsuario
                        {
                            Usuario = usr.UserId,
                            Contraseña = Seguridad.EncriptarCadena(usr.Password),
                            AplicacionId = aplicacionId,
                            ValidaContraseña = usr.ValidaContraseña,
                            OpcionConsulta = usr.OpcionConsulta,

                        });

                        return usrServicio.AccesoASistema == 0 ? false : true;
                    };

                    usrServicio = logic.SeguridadUsuariosObtieneDatos(new FiltrosUsuario
                    {
                        //Usuario = usr.UserId,
                        //Contraseña = Seguridad.EncriptarCadena(usr.Password),
                        //ValidaContraseña = usr.ValidaContraseña,
                        //OpcionConsulta = usr.OpcionConsulta
                        Usuario = usr.UserId,
                        Contraseña = Seguridad.EncriptarCadena(usr.Password),
                        AplicacionId = aplicacionId,
                        ValidaContraseña = usr.ValidaContraseña,
                        OpcionConsulta = usr.OpcionConsulta,


                    });

                    usuariorServicio = new UsuarioModel
                    {
                        UserId = usrServicio.UsuarioId,
                        Name = usrServicio.Nombre,
                        InsertDate = usrServicio.FechaAlta,
                        eMail = usrServicio.CorreoElectronico,
                        LastAccess = usrServicio.UltimoAcceso,
                        Preferences = usrServicio.Preferencias,
                        Gender = usrServicio.Genero,
                        Photo = usrServicio.Foto,
                        Password = usrServicio.Contraseña,
                        IdExterno = usrServicio.IdExterno,
                        NumEpleado = usrServicio.NumEpleado
                    };

                    int numPaginasTotal = logic.SeguridadRolesMaximoPaginasObtiene(new FiltrosRoles
                    {
                        Usuario = usuariorServicio.UserId,
                        Contraseña = usuariorServicio.Password,
                        NumeroPagina = 0,
                        TamañoPagina = registrosPorBloque,
                        Opcion = (int)OpcionesPaginacion.TotalPaginas
                    });

                    usuariorServicio.Roles = new List<RolesPermisosUsuarioModel>();



                    HttpContext.Current.Session["usuarioAutenticado"] = usuariorServicio;

                    ToolsEva tl = new ToolsEva("");

                    if (tl.IsAuthenticated("grupoformula.com.mx", usr.UserId, usr.Password, out List<ToolsEva.adProp> props))
                    {

                        //if (props.Where(t => t.pName == "empid").Count() > 0)
                        //    HttpContext.Current.Session["noEmp"] = props.Single(n => n.pName == "empid").pValue;
                        //else
                        //    HttpContext.Current.Session["noEmp"] = string.Empty;
                        if (usrServicio.NumEpleado == null)
                        {
                            HttpContext.Current.Session["NoEmp"] = props.Single(n => n.pName == "employeeid").pValue;
                            // HttpContext.Current.Session["NoEmp"] = 1318;
                        }
                        else
                        {
                            HttpContext.Current.Session["NoEmp"] = usrServicio.NumEpleado;
                        }

                        //HttpContext.Current.Session["NoEmp"] = 1318; //tanya
                        //HttpContext.Current.Session["NoEmp"] = 287; //carlos


                        retVal = true;

                    }
                    //HttpContext.Current.Session["usuarioAutenticado"] = usuariorServicio.UserId;
                    HttpContext.Current.Session["UsuarioMail"] = usuariorServicio.eMail.ToLower();
                    HttpContext.Current.Session["Usuario"] = usuariorServicio.IdExterno;
                    HttpContext.Current.Session["UsuarioId_Interno"] = usuariorServicio.UserId;
                    HttpContext.Current.Session["NombreUsuario"] = usuariorServicio.Name;

                    //listaRoles.InsertRange(3, listaRoles);

                }
            }
            catch (Exception ex)
            {
                Console.Error.Write(ex.Message);
            }

            return retVal;
        }
    }
}