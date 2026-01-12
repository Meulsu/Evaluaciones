using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GrupoFormula.Testigos.Areas.Testigos.Models
{
    public class RolesUIModel
    {
        public int RoleId { get; set; }
        public string Description { get; set; }
        public string Comments { get; set; }
        public string Menu { get; set; }
        public int SystemCatalogID { get; set; }
        public List<PermissionUIModel> listaPermisos { get; set; }
        public List<PermissionUIModel> listaPermisosUniverso { get; set; }
        public List<string> Seleccionados { get; set; }
    }

    /// <summary>
    /// clase para contener el listado de los módulos existentes dentro del sistema
    /// </summary>
    public class RootTreeModulosModels
    {
        public Int16 id_nodo { get; set; }
        public string text { get; set; }
        public string id { get; set; }
        public bool asignado { get; set; }
        public States state { get; set; }
        public List<ChildrenPermisoModels> children { get; set; }
    }
    /// <summary>
    /// Clase para almacenar el listado de permisos que existen por cada módulo, así como una propiedad para almacenar si está
    /// asignada o no al permiso de un rol.
    /// </summary>
    public class ChildrenPermisoModels
    {
        public string id { get; set; }
        public string text { get; set; }
        public States state { get; set; }
    }

    /// <summary>
    /// clase utilizada para indicar si está asignada un permiso.
    /// </summary>
    public class States
    {
        string _check = string.Empty;
        public string @checked { get; set; }
    }
}