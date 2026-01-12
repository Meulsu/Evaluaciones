using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion
{
    [DataContract]
    public class Deposito
    {
        //nuevas propiedades 
        [DataMember]
        public string Nacional { get; set; }

        [DataMember]
        public string Plaza { get; set; }
        [DataMember]
        public string DescBanco { get; set; }
        [DataMember]
        public string id_divisa { get; set; }

        [DataMember]
        public string DescCliente { get; set; }
        [DataMember]
        public string no_factura { get; set; }

        [DataMember]
        public string fec_fact { get; set; }
        [DataMember]
        public string imp_solic { get; set; }		
        //fin propiedades nuevas 


        [DataMember]
        public string observac { get; set; }

        [DataMember]
        public string id_subcodigo { get; set; }

        [DataMember]
        public string id_codigo { get; set; }

        [DataMember]
        public string no_doc_sap { get; set; }

        [DataMember]
        public string anexo2 { get; set; }
        [DataMember]
        public string anexo1 { get; set; }

        [DataMember]
        public int folio_det { get; set; }

        [DataMember]
        public int secuencia { get; set; }

        [DataMember]
        public string ind_dev { get; set; }

        [DataMember]
        public string mandante { get; set; }
        [DataMember]
        public string causa_rech { get; set; }

        [DataMember]
        public string estatus { get; set; }

        [DataMember]
        public string fecha_imp { get; set; }

        [DataMember]
        public string fecha_exp { get; set; }

        [DataMember]
        public int id_tipo_operacion { get; set; }

        [DataMember]
        public int folio_set { get; set; }

        [DataMember]
        public string cliente { get; set; }

        [DataMember]
        public string via_pago { get; set; }

        [DataMember]
        public decimal tipo_camb { get; set; }

        [DataMember]
        public decimal importe { get; set; }

        [DataMember]
        public string referencia { get; set; }

        [DataMember]
        public string cheque { get; set; }

        [DataMember]
        public string fecha_pago { get; set; }
        [DataMember]
        public string cta_banco { get; set; }

        [DataMember]
        public decimal id_banco { get; set; }

        [DataMember]
        public string empresa { get; set; }
        [DataMember]
        public string importeFact { get; set; }
        

    }
}
