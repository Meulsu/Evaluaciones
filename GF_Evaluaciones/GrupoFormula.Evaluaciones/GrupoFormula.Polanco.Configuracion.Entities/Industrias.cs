using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.Entities
{
    [DataContract]
    public class IndustriasUIModel
    {
        [DataMember]
        public int IndustryGroupId { get; set; }
        [DataMember]
        public string Description_ing { get; set; }
        [DataMember]
        public string Description_Esp { get; set; }
        [DataMember]
        public List<SubIndustrias> SubIndustrias { get; set; }
        [DataMember]
        public int Estatus { get; set; }
        [DataMember]
        public string Fecha_registro { get; set; }
    }


    [DataContract]
    public class SubIndustrias
    {
        [DataMember]
        public int IndustryGroupId { get; set; }
        [DataMember]
        public int IndustryId { get; set; }
        [DataMember]
        public string Description_Esp { get; set; }
        [DataMember]
        public string Description_ing { get; set; }
        [DataMember]
        public int Estatus { get; set; }
        [DataMember]
        public string Fecha_registro { get; set; }
    }
}
