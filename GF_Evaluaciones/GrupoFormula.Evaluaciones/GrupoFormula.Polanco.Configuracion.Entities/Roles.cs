using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.Entities
{
    [DataContract]
    public class RolesEnt
    {
        [DataMember]
        public int RoleId { get; set; }
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public string Comments { get; set; }
        [DataMember]
        public string Menu { get; set; }
        [DataMember]
        public int SystemCatalogID { get; set; }

        [DataMember]
        public List<Permissions> listaPermisos { get; set; }

        [DataMember]
        public List<Permissions> listaPermisosUniverso { get; set; }

    }
    /// <summary>
    /// Clase que contendrá la estructura de permisos a ser mostrados en el arbol de módulos y permisos con base al rol seleccionado
    /// </summary>

    [DataContract]
    public class RootTreeModulosEnt
    {
        [DataMember]
        public Int16 id_nodo { get; set; }
        [DataMember]
        public string text { get; set; }
        [DataMember]
        public string  id { get; set; }

        [DataMember]
        public List<ChildrenPermisoEnt> children { get; set; }

        [DataMember]
        public bool asignado { get; set; }
    }

    /// <summary>
    /// Clase para almacenar el listado de permisos que existen por cada módulo, así como una propiedad para almacenar si está
    /// asignada o no al permiso de un rol.
    /// </summary>

    [DataContract]
    public class ChildrenPermisoEnt
    {
        [DataMember]
        public string id { get; set; }
        [DataMember]
        public string text { get; set; }
        [DataMember]
        public string LongDescription { get; set; }
        [DataMember]
        public bool asignado { get; set; }
    }
}
