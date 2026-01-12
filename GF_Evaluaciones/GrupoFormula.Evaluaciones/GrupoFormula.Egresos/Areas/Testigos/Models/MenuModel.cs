using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using GrupoFormula.Polanco.CultureResources;
using System.ComponentModel;

namespace GrupoFormula.Testigos
{
    public class GrupoMenuUIModel
    {
        [Display(Name = "IdGrupoMenu", ResourceType=typeof(Recursos))]
        public int IdGrupo { get; set; }

        public int IdGrupoMenu { get; set; }

        [Display(Name = "NombreMenu", ResourceType = typeof(Recursos))]
        public string NombreGrupo { get; set; }

        public string Nombre { get; set; }

        public bool Predeterminado { get; set; }

        public string Icono { get; set; }

        public List<ModuloGrupoUIModel> Modulos { get; set; }
    }

    public class ModuloGrupoUIModel
    {
        public int IdModulo { get; set; }

        public int IdGrupoMenu { get; set; }

        public string NombreModulo { get; set; }

        public string Nombre { get; set; }

        public bool Predeterminado { get; set; }

        public string Icono { get; set; }

        public string Controlador { get; set; }

        public string Accion { get; set; }

        public string Area { get; set; }


        public List<ProcesoModuloUIModel> Procesos { get; set; }
    }

    public class ProcesoModuloUIModel
    {
        public int IdProceso { get; set; }

        public int IdModulo { get; set; }

        public int IdGrupoMenu { get; set; }

        public string Nombre { get; set; }

        public string NombreModulo { get; set; }

        public string Controlador { get; set; }

        public string Accion { get; set; }

        public string Area { get; set; }

        public string Icono { get; set; }

        public bool Predeterminado { get; set; }

    }

}