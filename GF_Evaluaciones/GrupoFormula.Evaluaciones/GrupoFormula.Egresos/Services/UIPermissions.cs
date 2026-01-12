


using GrupoFormula.Evaluaciones.ServicioConfiguracion;
using GrupoFormula.Polanco.Configuracion.BusinessLogic.Permisos;
using GrupoFormula.Polanco.Configuracion.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using GrupoFormula.Testigos.Areas.Testigos.Models;

namespace GrupoFormula.Testigos.Services
{
    public class UIPermissions
    {
        string Error { get; set; }

        string cadenaConexionInv = ConfigurationManager.ConnectionStrings["ConexionDBIntercambio"].ConnectionString;
   

        internal RolesUIModel cargaPermisosPorRol(int idRol)
        {
            try
            {
                RolesEnt rol = new RolesEnt();
                using (var logic = new PermissionBL(cadenaConexionInv))
                {
                    rol = logic.cargaPermisosPorRol(idRol);
                    RolesUIModel modelo = new RolesUIModel
                    {
                        RoleId = rol.RoleId,
                        listaPermisos =
                        (from Permissions per in rol.listaPermisos
                         select new PermissionUIModel
                         {
                             Description = per.Description,
                             ModuleId = per.ModuleId,
                             PermissionId = per.PermissionId,
                             LongDescription = per.Description,
                             DescriptionModulo = per.DescriptionModulo,
                             PermissionKey = per.PermissionKey
                         }).ToList(),
                        ///lista de todos los permisos existentes
                        listaPermisosUniverso =
                         (from Permissions per2 in rol.listaPermisosUniverso
                          select new PermissionUIModel
                          {
                              Description = per2.Description,
                              ModuleId = per2.ModuleId,
                              PermissionId = per2.PermissionId,
                              LongDescription = per2.LongDescription,
                              DescriptionModulo = per2.DescriptionModulo,
                              PermissionKey = per2.PermissionKey
                          }).ToList(),
                        Comments = rol.Comments,
                        Description = rol.Description,
                    };

                    return modelo;
                }
            }
            catch (Exception ex)
            {
                Error = ex.Message;
                return null;
            }
        }


        internal bool asignaPermisosARol(string idRol, string idsPermisos, string Userid)
        {
            try
            {
                using (var logic = new PermissionBL(cadenaConexionInv))
                {
                    return logic.AsignaPermisosARol(idRol, idsPermisos, Userid);
                }
            }
            catch (Exception ex)
            {
                Error = ex.Message;
                return false;
            }
        }
    }
}