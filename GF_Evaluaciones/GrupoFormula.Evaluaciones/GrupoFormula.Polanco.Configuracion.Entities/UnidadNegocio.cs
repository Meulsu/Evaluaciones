using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.Entities
{
    [DataContract]
    public class BusinessUnit
    {
        [DataMember]
        public int CompanyID { get; set; }
        [DataMember]
        public string CompanyDes { get; set; }
        [DataMember]
        public int BusinessUnitID { get; set; }
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public string ShortDescription { get; set; }
        [DataMember]
        public bool Active { get; set; }
        [DataMember]
        public string ActiveDes { get; set; }
        [DataMember]
        public byte[] Logo { get; set; }
        [DataMember]
        public DateTime InsertDate { get; set; }
        [DataMember]
        public decimal TaxPercentage { get; set; }
        [DataMember]
        public string BusinessUnitTypeDes { get; set; }
        [DataMember]
        public int ParameterId { get; set; }
        [DataMember]
        public int CatalogTypeId { get; set; }

        [DataContract]
        public class BusinessUnitEle
        {
            [DataMember]
            public int BusinessUnitID { get; set; }
            [DataMember]
            public string Description { get; set; }
            [DataMember]
            public string ShortDescription { get; set; }
            [DataMember]
            public string CompanyDes { get; set; }
            [DataMember]
            public string BusinessUnitTypeDes { get; set; }
            [DataMember]
            public string ActiveDes { get; set; }
        }

        [DataContract]
        public class BusinessUnitCompanies
        {
            [DataMember]
            public int CompanyID { get; set; }
            [DataMember]
            public string Description { get; set; }
            [DataMember]
            public byte[] Logo { get; set; }
            [DataMember]
            public byte[] LogoSmall { get; set; }
        }

        [DataContract]
        public class BusinessUnitTypes
        {
            [DataMember]
            public int BusinessUnitTypeId { get; set; }
            [DataMember]
            public string Description { get; set; }

        }
    }
}
