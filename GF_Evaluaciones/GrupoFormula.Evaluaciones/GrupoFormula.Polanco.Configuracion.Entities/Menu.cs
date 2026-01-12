using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.Entities
{
    [DataContract]
    public class GrupoMenu
    {
        [DataMember]
        public int IdGrupoMenu { get; set; }

        [DataMember]
        public string Nombre { get; set; }

        [DataMember]
        public string NombreGrupo { get; set; }

        [DataMember]
        public string Icono { get; set; }

        [DataMember]
        public bool Predeterminado { get; set; }

        [DataMember]
        public List<ModuloGrupo> Modulos { get; set; }
    }

    [DataContract]
    public class ModuloGrupo
    {
        [DataMember]
        public int IdModulo { get; set; }

        [DataMember]
        public int IdGrupoMenu { get; set; }

        [DataMember]
        public string Nombre { get; set; }

        [DataMember]
        public string NombreModulo { get; set; }
        [DataMember]
        public string Icono { get; set; }
        [DataMember]
        public string Controlador { get; set; }
        [DataMember]
        public string Accion { get; set; }
        [DataMember]
        public string Area { get; set; }

        [DataMember]
        public bool Predeterminado { get; set; }
        [DataMember]
        public List<ProcesoModulo> Procesos { get; set; }
    }

    [DataContract]
    public class ProcesoModulo
    {
        [DataMember]
        public int IdProceso { get; set; }
        [DataMember]
        public int IdModulo { get; set; }
        [DataMember]
        public int IdGrupoMenu { get; set; }
        [DataMember]
        public string Nombre { get; set; }
        [DataMember]
        public string NombreModulo { get; set; }
        [DataMember]
        public string Icono { get; set; }
        [DataMember]
        public string Controlador { get; set; }
        [DataMember]
        public string Accion { get; set; }
        [DataMember]
        public string Area { get; set; }
        [DataMember]
        public bool Predeterminado { get; set; }
    }
}
