using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.Entities
{
    [DataContract]
    public class ValidaClientesUIModel
    {
        [DataMember]
        public int ID { get; set; }

        [DataMember]
        public string NombreComercial { get; set; }

        [DataMember]
        public string NombreFiscal { get; set; }

        [DataMember]
        public string RFC { get; set; }

        [DataMember]
        public string Calle { get; set; }

        [DataMember]
        public string NumeroExt { get; set; }

        [DataMember]
        public string NumeroInt { get; set; }

        [DataMember]
        public string Colonia { get; set; }

        [DataMember]
        public string CP { get; set; }

        [DataMember]
        public string DelegacionMunicipio { get; set; }

        [DataMember]
        public string CodigoCliente { get; set; }

        [DataMember]
        public string Ciudad { get; set; }

        [DataMember]
        public string Estado { get; set; }

        [DataMember]
        public string Pais { get; set; }

        [DataMember]
        public string Estatus { get; set; }

    }

}
