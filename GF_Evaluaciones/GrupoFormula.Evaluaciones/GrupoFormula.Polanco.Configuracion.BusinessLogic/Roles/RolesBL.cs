using GrupoFormula.Polanco.Configuracion.DataAccess;
using GrupoFormula.Polanco.Configuracion.DataAccess.Roles;
using GrupoFormula.Polanco.Configuracion.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.Roles
{
    public class RolesBL: IDisposable
    {
        string CadenaConexion { get; set; }
        public string Error { get; set; }


        public RolesBL(string conexion)
        {
            if (string.IsNullOrEmpty(conexion))
                throw new Exception("La cadena de conexión viene nula o vacia.");
            else
                CadenaConexion = conexion;
        }


        public List<RolesEnt> ObtieneRoles()
        {
            using (var logic = new RolesDAL(CadenaConexion))
            {
                return logic.ObtieneRoles();
            }
        }

        public List<RolesEnt> CargaInfoRol(int id)
        {
            using (var logic = new RolesDAL(CadenaConexion))
            {
                return logic.CargaInfoRol(id);
            }
        }

        public bool RolesGuardarBorrar(int idRol, string description, string comments, string menu, int systemCatalog, int opcion)
        {
            try
            {
                using (var logic = new RolesDAL(CadenaConexion))
                {
                    return logic.RolesCRUD(idRol, description, comments, menu, systemCatalog, opcion);
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
                return false;
            }
        }


        public List<RootTreeModulosEnt> cargaTreeModulesPermisos()
        {
        
            try
            {
                RolesDAL rol = new RolesDAL(CadenaConexion);
                List<RootTreeModulosEnt> arbol = new List<RootTreeModulosEnt>();

                ///Se OBTIENEN LOS MÓDULOS EXISTENTES /////
                DataSet ds = rol.cargaModulosTodos();
                arbol = ds.Tables[0].AsEnumerable().Select(
                    dataRow => new RootTreeModulosEnt
                    {
                        id_nodo = dataRow.Field<Int16>("ModuleId"),
                        text = dataRow.Field<string>("Modulo"),
                    }
                    ).ToList();


                ///POR CADA MÓDULO SE OBTIENEN SUS PERMISOS RESPECTIVOS Y SE INDICA SI YA ESTÁ ASIGNADO AL ROL/
                int i = 0;
                foreach (RootTreeModulosEnt permiso in arbol)
                {
                    PermissionDAL permisos = new PermissionDAL(CadenaConexion);
                    DataSet dsPermisos = permisos.CargaPermisosPorModulo(permiso.id_nodo);


                    //foreach (DataRow row in dsPermisos.Tables[0].Rows)
                    //{
                    //    permiso.id = row["PermissionId"].ToString() + "," + permiso.id;
                    //    permiso.asignado = false;
                    //}

                    permiso.children = dsPermisos.Tables[0].AsEnumerable().Select(
                              dataRow => new ChildrenPermisoEnt
                              {
                                  id = dataRow.Field<Int16>("PermissionId").ToString() + "," + permiso.id,
                                  text = dataRow.Field<string>("NombrePermiso"),
                                  LongDescription = dataRow.Field<string>("LongDescription"),
                                  asignado = false,
                              }
                          ).ToList();
                    arbol[i].children = permiso.children;
                    i++;

                    //    dsPermisos.Tables[0].AsEnumerable().Select(
                    //    dataRow => new RootTreeModulosEnt
                    //    {

                    //        id_nodos = dataRow.Field<Int16>("PermissionId").ToString() + "," + permiso.id,
                    //        //text = dataRow.Field<string>("NombrePermiso"),
                    //        // LongDescription = dataRow.Field<string>("LongDescription"),
                    //        asignado = false,
                    //    }
                    //).ToList();

                }   

                return arbol;
            }
            catch (Exception ex)
            {
                Error = ex.Message;
                return null;
            }
        }

        public bool AsignaRolesaUsuario(string UserId, string idsRoles)
        {
            try
            {
                RolesDAL rolesAlta = new RolesDAL(CadenaConexion);
                bool res = rolesAlta.guardaRolesUsuario(UserId, idsRoles);
                if (!res)
                {
                    Error = rolesAlta.Error;
                    return false;
                }
                return true;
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
