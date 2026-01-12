using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GrupoFormula.Testigos.Models
{
    public class Menu
    {

        public string IdGrupo { get; set; }
        public string NombreGrupo { get; set; }
        public string Icono { get; set; }
        public string Controlador { get; set; }
        public string Accion { get; set; }
        public string Area { get; set; }
        public string MenuType { get; set; }
        public List<Modulos> Modulos { get; set; }

        public int Id_Emisora { get; set; }
        public string Description { get; set; }
        public string ModuleKey { get; set; }
        public string Visible { get; set; }
        public string UserId { get; set; }
        public int RoleId { get; set; }
        public int PermissionId { get; set; }
        public int GrandParentId { get; set; }
        public int ParentId { get; set; }
        public int ModuleId { get; set; }

    }

    public class Modulos
    {
        public string IdModulo { get; set; }
        public string NombreModulo { get; set; }
        public string Icono { get; set; }
        public string Controlador { get; set; }
        public string Accion { get; set; }
        public string Area { get; set; }
        public List<Procesos> Procesos { get; set; }
        public string ModuleKey { get; set; }
      
    }

    public class Procesos
    {
        public string IdModulo { get; set; }
        public string NombreModulo { get; set; }
        public string Area { get; set; }
        public string Icono { get; set; }
        public string Controlador { get; set; }
        public string Accion { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public string MenuType { get; set; }
        public int RoleId { get; set; }
        public int PermissionId { get; set; }
        public int GrandParentId { get; set; }
        public int ParentId { get; set; }
        public int ModuleId { get; set; }

    }

}