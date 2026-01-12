using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.Entities
{
    [DataContract]
    public class Permissions
    {
        [DataMember]
        public Int16 PermissionId { get; set; }
        [DataMember]
        public Int16 ModuleId { get; set; }
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public string DescriptionModulo { get; set; }
        [DataMember]
        public string LongDescription { get; set; }
        [DataMember]
        public string PermissionKey { get; set; }
    }
}
