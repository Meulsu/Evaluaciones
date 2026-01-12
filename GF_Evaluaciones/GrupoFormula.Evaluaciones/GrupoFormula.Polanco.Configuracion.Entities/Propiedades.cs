using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.Entities
{
    [DataContract]
    public class PropiedadesEnt
    {
        [DataMember]
        public string Description { get; set; }

        [DataMember]
        public int IdPropiedad { get; set; }

        [DataMember]
        public int IdElemento { get; set; }

        [DataMember]
        public bool Audio { get; set; }

        [DataMember]
        public bool Video { get; set; }


        [DataMember]
        public bool Imagen { get; set; }

        [DataMember]
        public bool Pdf { get; set; }

        [DataMember]
        public bool Alerta { get; set; }

        [DataMember]
        public bool Fecha { get; set; }

        [DataMember]
        public bool Estatus { get; set; }

        [DataMember]
        public bool Activo { get; set; }

        [DataMember]
        public string ActiveDes { get; set; }
        [DataMember]
        public bool Texto { get; set; }
    }


    [DataContract]
    public class SubPropiedadesEnt
    {
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public int IdPropiedad { get; set; }
        [DataMember]
        public int IdElemento { get; set; }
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

        [DataMember]
        public bool Estatus { get; set; }

        [DataMember]
        public bool Activo { get; set; }
    }


    [DataContract]
    public class SubPropiedades_ElementosEnt
    {

        [DataMember]
        public int Id_Emisora { get; set; }
        [DataMember]
        public int Id_Contenedor { get; set; }
        [DataMember]
        public int IdPropiedad { get; set; }
        [DataMember]
        public int IdElemento { get; set; }
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public string Audio { get; set; }
        [DataMember]
        public string Video { get; set; }
        [DataMember]
        public string Latitud { get; set; }
        [DataMember]
        public string Longitud { get; set; }
        [DataMember]
        public string PDF_Propiedades { get; set; }
        [DataMember]
        public string JPG_Propiedades { get; set; }
        [DataMember]
        public byte[] Logo { get; set; }
        [DataMember]
        public DateTime Fecha_Ini { get; set; }
        [DataMember]
        public DateTime Fecha_Fin { get; set; }
        [DataMember]
        public DateTime Fecha_AlertaIn { get; set; }
        [DataMember]
        public string Direccion_Coordenadas { get; set; }
        [DataMember]
        public string Nombre_Audio { get; set; }
        [DataMember]
        public string Nombre_Video { get; set; }
        [DataMember]
        public string Nombre_Pdf { get; set; }
        [DataMember]
        public string Nombre_Jpg { get; set; }
        [DataMember]
        public string Texto { get; set; }
    }


}

