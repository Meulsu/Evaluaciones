using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.Entities
{
    [DataContract]
    public class CatalogosEnt
    {
        [DataMember]
        public int idCatalogoH { get; set; }
       
        [DataMember]
        public string CatalogoH { get; set; }
        
        [DataMember]
        public int IdCatalogo { get; set; }
       
        [DataMember]
        public string Descripcion { get; set; }
        [DataMember]
        public string DescripcionIng { get; set; }

        [DataMember]
        public int Estatus { get; set; }
        [DataMember]
        public String Fecha_registro { get; set; }
    }


    [DataContract]
    public class CatalogosPrincipal
    {
        [DataMember]
        public int idCatalogoP { get; set; }

        [DataMember]
        public string CatalogoH { get; set; }

       
    }

    [DataContract]
    public class CatalogosModel
    {
        [DataMember]
        public int idCatalogoH { get; set; }
        [DataMember]
        public string CatalogoH { get; set; }
        [DataMember]
        public int IdCatalogo { get; set; }
        [DataMember]
        public string Descripcion { get; set; }

        [DataMember]
        public int Estatus { get; set; }

    }
}
