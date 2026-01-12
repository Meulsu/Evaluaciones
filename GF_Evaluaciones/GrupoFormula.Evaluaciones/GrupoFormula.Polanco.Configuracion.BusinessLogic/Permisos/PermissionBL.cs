using GrupoFormula.Polanco.Configuracion.BusinessLogic.Roles;
using GrupoFormula.Polanco.Configuracion.DataAccess;
using GrupoFormula.Polanco.Configuracion.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.Permisos
{
    public class PermissionBL : IDisposable
    {
        string CadenaConexion { get; set; }
        public string Error { get; set; }

        public PermissionBL(string conexion)
        {
            if (string.IsNullOrEmpty(conexion))
                throw new Exception("La cadena de conexión viene nula o vacia.");
            else
                CadenaConexion = conexion;
        }


        public List<Permissions> CargaInfoUsuario(int id)
        {
            using (var logic = new PermissionDAL(CadenaConexion))
            {
                return logic.CargaPermisosPorRoles(id);
            }
        }
        public RolesEnt cargaPermisosPorRol(int idRol)
        {
            try
            {
                PermissionDAL permissions = new PermissionDAL(CadenaConexion);
                List<Permissions> permisos = new List<Permissions>();


                ///El objeto Roles tiene un atributo de tipo List<Permissions>
                RolesEnt roles = new RolesEnt();
                RolesBL rolesbl = new RolesBL(CadenaConexion);
                roles = rolesbl.CargaInfoRol(idRol).FirstOrDefault();
                roles.RoleId = (Int16)idRol;
                roles.listaPermisos = permissions.CargaPermisosPorRoles(idRol);
                roles.listaPermisosUniverso = CargaPermisosTodos();

                return roles;
            }
            catch (Exception ex)
            {
                Error = ex.Message;
                return null;
            }
        }


        public List<Permissions> CargaPermisosTodos()
        {
            using (var logic = new PermissionDAL(CadenaConexion))
            {
                return logic.CargaPermisosTodos();
            }
        }


        public bool AsignaPermisosARol(string idRol, string idsPermisos, string Userid)
        {
            try
            {
                PermissionDAL permisosAlta = new PermissionDAL(CadenaConexion);
                return permisosAlta.AsignaPermisosARol(idRol, idsPermisos, Userid);
            }
            catch (Exception ex)
            {
                Error = ex.Message;
                return false;
            }

        }

        public void Dispose()
        {
            GC.Collect();
        }

        

    }
}
