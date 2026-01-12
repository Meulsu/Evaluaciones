

using GrupoFormula.Polanco.Configuracion.BusinessLogic;
using GrupoFormula.Polanco.Configuracion.Entities;
using GrupoFormula.Testigos.Areas.Testigos.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace GrupoFormula.Testigos.Services
{
    public class UIUsuario
    {
        public string Error { get; set; }

        string cadenaConexionInv = ConfigurationManager.ConnectionStrings["ConexionDBIntercambio"].ConnectionString;


        public List<UserModel> cargaListadoUsuario()
        {
            try
            {
                List<Usuario> listaUsuario = new List<Usuario>();
                List<UserModel> listaUsuarioModel = new List<UserModel>();
                UserModel UsuarioElement;

                using (var logic = new UsuarioBL(cadenaConexionInv))
                {
                    listaUsuario = logic.ObtenerUsuarios().ToList();

                    foreach (var usuario in listaUsuario)
                    {

                        UsuarioElement = new UserModel()
                        {
                            UserId = usuario.UsuarioId,
                            Name = usuario.Nombre,
                            InsertDate = usuario.FechaAlta,
                            eMail = usuario.CorreoElectronico,
                            LastAccess = usuario.UltimoAcceso,
                            IdExterno = usuario.IdExterno,
                            AccesoAsistema = usuario.AccesoASistema,
                            Gender = usuario.Genero

                        };

                        listaUsuarioModel.Add(UsuarioElement);
                    }

                    return listaUsuarioModel;
                }
            }
            catch (Exception ex)
            {
                Error = ex.Message;
                return null;
            }
        }

        //CargaInfoEmsioras


        public List<UserModel> CargaInfoUsuario(string idusuario)
        {
            try
            {
                List<Usuario> listaUsuario = new List<Usuario>();
                List<RolesEnt> listaRoles = new List<RolesEnt>();
                List<RolesEnt> listRolesUniverso = new List<RolesEnt>();
                List<UserModel> listaUsuarioModel = new List<UserModel>();
                UserModel UsuarioElement;

                using (var logic = new UsuarioBL(cadenaConexionInv))
                {
                    listaUsuario = logic.CargaInfoUsuario(idusuario).ToList();
                    listaRoles = logic.CargaMisRoles(idusuario).ToList();
                    listRolesUniverso = logic.CargaUniversoRoles().ToList();

                    foreach (var usuario in listaUsuario)
                    {

                        UsuarioElement = new UsuarioModel()
                        {
                            UserId = usuario.UsuarioId,
                            Name = usuario.Nombre,
                            InsertDate = usuario.FechaAlta,
                            eMail = usuario.CorreoElectronico,
                            LastAccess = usuario.UltimoAcceso,
                            Preferences = usuario.Preferencias,
                            IdExterno = usuario.IdExterno,
                            Gender = usuario.Genero,
                            RolesAsignados= (from RolesEnt r in listaRoles
                                             select new RolesUIModel
                                             {
                                                 Comments = r.Comments,
                                                 Description = r.Description,
                                                 RoleId = r.RoleId,

                                             }).ToList(),
                            RolesUniverso = (from RolesEnt r in listRolesUniverso
                                             select new RolesUIModel
                                             {
                                                 Comments = r.Comments,
                                                 Description = r.Description,
                                                 RoleId = r.RoleId,

                                             }).ToList(),

                        };
                        usuario.Genero = usuario.Genero.Replace(" ", "");
                        if (usuario.Genero == "M") UsuarioElement.Generos = Genero.Masculino;
                        else
                            UsuarioElement.Generos = Genero.Femenino;


                        listaUsuarioModel.Add(UsuarioElement);
                    }


                    return listaUsuarioModel;
                }
            }
            catch (Exception ex)
            {
                Error = ex.Message;
                return null;
            }
        }

        public bool altaModificaUsuario(UsuarioModel info, int opcion)
        {
            try
            {
                string _error = string.Empty;
                using (var logic = new UsuarioBL(cadenaConexionInv))
                {
                    if (info != null)
                    {
                        if (string.IsNullOrEmpty(info.Name) || string.IsNullOrEmpty(info.eMail) || string.IsNullOrEmpty(info.UserId))
                        {
                            Error = "El nombre, e-Mail o Identificardor no pueden estar vacios. ";
                            return false;
                        }
                        Usuario infoUsuario = new Usuario();

                        infoUsuario.CorreoElectronico = info.eMail;
                        infoUsuario.Nombre = info.Name;
                        infoUsuario.UsuarioId = info.UserId;
                        if (info.Generos.ToString() == "Masculino") { infoUsuario.Genero = "M"; }
                        else infoUsuario.Genero = "F";
                        int valor = logic.SeguridadUsuarioAgrega(infoUsuario, opcion);
                       
                        return true;
                    }
                    Error = "Error al recibir la información del usuario. ";
                    return false;
                };
            }
            catch (Exception ex)
            {
                Error = ex.Message;
                return false;
            }
        }


        public bool UsuarioPrueba(UsuarioModel info, int opcion)
        {
            try
            {
                string _error = string.Empty;
                using (var logic = new UsuarioBL(cadenaConexionInv))
                {
                    if (info != null)
                    {
                        
                        Usuario infoUsuario = new Usuario();

                        infoUsuario.UsuarioId = info.UserId;
                       
                        int valor = logic.UsuarioPrueba(infoUsuario, opcion);

                        return true;
                    }
                    Error = "Error al recibir la información del usuario. ";
                    return false;
                };
            }
            catch (Exception ex)
            {
                Error = ex.Message;
                return false;
            }
        }

        public List<EmisorasModel> CargaListadoEmisoras()
        {
            try
            {
                List<Emisoras> listaEmisora = new List<Emisoras>();
                List<EmisorasModel> listaEmisoraModel = new List<EmisorasModel>();
                EmisorasModel EmisoraElement;

                using (var logic = new UsuarioBL(cadenaConexionInv))
                {
                    listaEmisora = logic.CargaInfoEmsioras().ToList();

                    foreach (var Emisora in listaEmisora)
                    {

                        EmisoraElement = new EmisorasModel()
                        {
                            Id_Emisora = Emisora.Id_Emisora,
                            Descripcion = Emisora.Descripcion
                        };

                        listaEmisoraModel.Add(EmisoraElement);
                    }

                    return listaEmisoraModel;
                }
            }
            catch (Exception ex)
            {
                Error = ex.Message;
                return null;
            }
        }


        public int SeguridadUsuariosEdita(Usuario usuario, int opcion)
        {
            int resultado = 0;
            try
            {
                using (var logic = new UsuarioBL(cadenaConexionInv))
                {
                    resultado = logic.SeguridadUsuariosEdita(usuario, opcion);
                }

            }
            catch (Exception ex)
            {
                Console.Error.Write(ex.Message);
                return resultado;
            }

            return resultado;
        }

        public int SeguridadUsuariosElimina(Usuario usuario, int opcion)
        {
            int resultado = 0;
            try
            {
                using (var logic = new UsuarioBL(cadenaConexionInv))
                {
                    resultado = logic.SeguridadUsuariosElimina(usuario, opcion);
                }

            }
            catch (Exception ex)
            {
                Console.Error.Write(ex.Message);
                return resultado;
            }

            return resultado;
        }


    }

}
