using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.Entities
{
    [DataContract]
    public class EmisoraConfiguracionEnt

    {

        [DataMember]
        public int Id_EmisoraRow { get; set; }

        [DataMember]
        public string User_ID { get; set; }

        [DataMember]
        public int Id_Unidad { get; set; }

        [DataMember]
        public int Id_Region { get; set; }

        [DataMember]
        public int Id_Emisora { get; set; }

        [DataMember]
        public int Id_ConcesionVig { get; set; }

        [DataMember]
        public int Id_Conces { get; set; }


        [DataMember]
        public int Id_DirEmisora { get; set; }
        [DataMember]
        public int Id_DirEmisoraEstudio { get; set; }
        [DataMember]
        public int Id_DirEmisoraPlanta { get; set; }

        [DataMember]
        public string Nombre_Emisora { get; set; }

        [DataMember]
        public bool EstatusProp { get; set; }

        [DataMember]
        public bool EstatusRent { get; set; }

        [DataMember]
        public string NomPropia { get; set; }

        [DataMember]
        public string NomRentada { get; set; }

        [DataMember]
        public string Latitud_Emisora { get; set; }

        [DataMember]
        public string Longitud_Emisora { get; set; }

        [DataMember]
        public string PDF_Emisora { get; set; }

        [DataMember]
        public string JPG_Emisora { get; set; }

        [DataMember]
        public DateTime FechaIni_Emisora { get; set; }

        [DataMember]
        public DateTime FechaFin_Emisora { get; set; }

        [DataMember]
        public DateTime FechaAlertaEmisora { get; set; }

        [DataMember]
        public DateTime Fecha_Movto { get; set; }


        //Datos de la Direccion de Emisora 
        [DataMember]
        public int Id_Direccion { get; set; }

        [DataMember]
        public string Calle { get; set; }

        [DataMember]
        public string Numero { get; set; }

        [DataMember]
        public string Municipio { get; set; }

        [DataMember]
        public string Colonia { get; set; }

        [DataMember]
        public string CodigoPostal { get; set; }

        [DataMember]
        public string Ciudad { get; set; }

        [DataMember]
        public string Estado { get; set; }

        [DataMember]
        public string Telefono { get; set; }

        [DataMember]
        public string NombreDir { get; set; }

        [DataMember]
        public string CelularDir { get; set; }

        [DataMember]
        public string Correo_Electronico { get; set; }

        [DataMember]
        public string NombreIng { get; set; }

        [DataMember]
        public string CelularIng { get; set; }

        [DataMember]
        public string Latitud_DirEmisora { get; set; }

        [DataMember]
        public string Longitud_DirEmisora { get; set; }

        [DataMember]
        public string JPG_DirEmisora { get; set; }
        [DataMember]
        public string NombreDir_Jpg { get; set; }
        [DataMember]
        public string PDF_DirEmisora { get; set; }
        [DataMember]
        public string NombreDir_Pdf { get; set; }
        [DataMember]
        public string Direccion_Coordenadas { get; set; }

        [DataMember]
        public byte[] ImagenDir { get; set; }


        // Datos de Consesionaria-Vigencia

        [DataMember]
        public string PDF_ConsVig { get; set; }

        [DataMember]
        public string NombrePDFConcesion { get; set; }

        [DataMember]
        public string PDF_MemoriaTec { get; set; }

        [DataMember]
        public string NombrePDFMemoriaTec { get; set; }

        [DataMember]
        public DateTime FechaIni_ConsVig { get; set; }

        [DataMember]
        public DateTime FechaFin_ConsVig { get; set; }

        [DataMember]
        public bool Estatus_AlertaVig { get; set; }

        //Datos de Concesionaria
        [DataMember]
        public string Nombre_Concesionaria { get; set; }

        [DataMember]
        public string Nombre_Banda { get; set; }

        [DataMember]
        public string PotenciaAutorz { get; set; }
        [DataMember]
        public string PotenciaNominal { get; set; }
        [DataMember]
        public string PotenciaAparanteRad { get; set; }

        [DataMember]
        public string Frecuencia { get; set; }

        [DataMember]
        public int Id_TipoCon { get; set; }

        [DataMember]
        public int Id_Banda { get; set; }

        [DataMember]
        public bool Brick { get; set; }

        [DataMember]
        public bool RadioEnlace { get; set; }
        [DataMember]
        public string Descripcion_TipoCon { get; set; }
        [DataMember]
        public DateTime Fec_Ini_Concesionaria { get; set; }
        [DataMember]
        public DateTime Fec_Fin_Concesionaria { get; set; }

        [DataMember]
        public DateTime Fec_Ini_Tipo { get; set; }

        [DataMember]
        public DateTime Fec_Fin_Tipo { get; set; }

        [DataMember]
        public DateTime Fec_Ini_Banda { get; set; }

        [DataMember]
        public DateTime Fec_Fin_Banda { get; set; }

        [DataMember]
        public int Enlace { get; set; }


        [DataMember]
        public string Enlance_Descripcion { get; set; }

        [DataMember]
        public string Frec_IP { get; set; }

        [DataMember]
        public string DirEmisora { get; set; }

        [DataMember]
        public string DirEstudio { get; set; }

        [DataMember]
        public string DirPlanta { get; set; }


    }


    [DataContract]
    public class CombosUnidadEnt
    {
        [DataMember]
        public int Id_Unidad { get; set; }
        [DataMember]
        public string Descripcion { get; set; }

    }


    [DataContract]
    public class CombosRegionEnt
    {
        [DataMember]
        public int Id_Region { get; set; }
        [DataMember]
        public string Descripcion { get; set; }

    }

    [DataContract]
    public class CombosTipoConsEnt
    {
        [DataMember]
        public int Id_Tipo { get; set; }
        [DataMember]
        public string Descripcion { get; set; }

    }

    [DataContract]
    public class BandaTipoConsEnt
    {
        [DataMember]
        public int Id_Banda { get; set; }
        [DataMember]
        public string DescripcionBanda { get; set; }

    }
}
