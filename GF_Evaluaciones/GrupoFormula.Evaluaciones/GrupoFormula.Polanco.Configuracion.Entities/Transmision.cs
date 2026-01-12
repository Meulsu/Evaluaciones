using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.Entities
{
    [DataContract]
    public  class TransmisionUIModel
    {
        [DataMember]
        public int idTransmisionH { get; set; }
        [DataMember]
        public string TransmisionH { get; set; }
        [DataMember]
        public int IdTransmision { get; set; }
        [DataMember]
        public string Descripcion { get; set; }
        [DataMember]
        public string DescripcionIng { get; set; }

        [DataMember]
        public int Estatus { get; set; }

        [DataMember]
        public string Fecha_registro { get; set; }

        [DataMember]
        public bool Billable { get; set; }

        [DataMember]
        public string Types { get; set; }
    }
}
