using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.Entities
{
    [DataContract]
    public class ReportesEnt
    {
        [DataMember]
        public string DescripcionPropiedad { get; set; }
        [DataMember]
        public string Contenedor { get; set; }
        [DataMember]
        public string Emisora { get; set; }
        [DataMember]
        public string Elemento { get; set; }
        [DataMember]
        public string Propiedad { get; set; }
        [DataMember]
        public string Audio { get; set; }
        [DataMember]
        public string Video { get; set; }
        [DataMember]
        public string Imagen { get; set; }
        [DataMember]
        public string Pdf { get; set; }
        [DataMember]
        public string Fechas_alerta { get; set; }
        [DataMember]
        public string Nombre_Audio { get; set; }
        [DataMember]
        public string Nombre_Video { get; set; }
        [DataMember]
        public string Nombre_Pdf { get; set; }
        [DataMember]
        public string Nombre_Jpg { get; set; }

    }
}
