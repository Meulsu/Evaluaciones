using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.Entities
{ 
    [DataContract]
    public class ComponentesEnt
    {
        [DataMember]
        public int Id_Elemento { get; set; }

        [DataMember]
        public string Descripcion { get; set; }

        [DataMember]
        public bool Activo { get; set; }

        [DataMember]
        public string ActiveDes { get; set; }
        [DataMember]
        public bool Audio { get; set; }
        [DataMember]
        public bool Video { get; set; }
        [DataMember]
        public bool Ubicacion { get; set; }
        [DataMember]
        public bool Imagen { get; set; }
        [DataMember]
        public bool Pdf { get; set; }
        [DataMember]
        public bool Alerta { get; set; }
        [DataMember]
        public bool Fecha { get; set; }

    }
}
