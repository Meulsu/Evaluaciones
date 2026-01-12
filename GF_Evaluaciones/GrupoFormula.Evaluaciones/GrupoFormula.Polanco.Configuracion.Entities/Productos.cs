using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.Entities
{
    [DataContract]
    public class SubProductosUIModel
    {

        [DataMember]
        public int idProductoEncH { get; set; }
        [DataMember]
        public int idProductoH { get; set; }
        [DataMember]
        public string ProductoH { get; set; }
        [DataMember]
        public int IdSubProducto { get; set; }
        [DataMember]
        public string Descripcion { get; set; }
        [DataMember]
        public string DescripcionIng { get; set; }
        [DataMember]
        public int Estatus { get; set; }
        [DataMember]
        public string Fecha_registro { get; set; }
    }

    [DataContract]
    public class SubRequisicionesUIModel
    {

        
        [DataMember]
        public string id_Encabezado { get; set; }
        [DataMember]
        public string id_Articulo { get; set; }
        [DataMember]
        public string Articulo { get; set; }
        [DataMember]
        public string Cantidad { get; set; }
        [DataMember]
        public string Precio { get; set; }
        [DataMember]

        public string IVA { get; set; }
        [DataMember]
        public string Moneda { get; set; }
        [DataMember]
        public string Comentario { get; set; }
        [DataMember]
        public string Fecha_Pago { get; set; }


    }

    [DataContract]
    public class ProductosUIModel
    {
        [DataMember]
        public int idEncabezadoH { get; set; }
        [DataMember]
        public int ProductosId { get; set; }
        [DataMember]
        public string Description_Esp { get; set; }
        [DataMember]
        public string Description_Ing { get; set; }
        [DataMember]
        public string Estatus { get; set; }
        [DataMember]
        public string Fecha_registro { get; set; }

        [DataMember]
        public int id_compania { get; set; }
        [DataMember]
        public string compania { get; set; }


        [DataMember]
        public string Requisitor { get; set; }
        [DataMember]
        public string num_requisitor { get; set; }
        [DataMember]
        public string Proveedor { get; set; }
        [DataMember]
        public string Num_referencia { get; set; }
        [DataMember]
        public string fecha_creacion { get; set; }

        [DataMember]
        public List<SubProductosUIModel> SubProductos { get; set; }
        [DataMember]
        public List<WEBSET_IMPORT> WEBSET_IMPORT { get; set; }
        [DataMember]
        public List<WEBSET_EXPORT> WEBSET_EXPORT { get; set; }

        [DataMember]

        public List<SapBussines> SapBussines { get; set; }

        [DataMember]
        public List<AutorizadoresRequisitorUIModel> AutorizadoresRequisitorUIModel { get; set; }
    }

    [DataContract]
    public class EncabezadoProductosUIModel
    {
        [DataMember]
        public int idEncabezadoH { get; set; }
        [DataMember]
        public string EncabezadoH { get; set; }

        [DataMember]
        public string idRequisiciones { get; set; }
    }

    [DataContract]
    public class SapBussines
    {
        [DataMember]
        public string numRequ { get; set; }
        [DataMember]
        public string DoctoSAP { get; set; }
        [DataMember]
        public string Proveedor { get; set; }
        [DataMember]
        public string Fecha_factura { get; set; }
        [DataMember]

        public string Moneda { get; set; }
        [DataMember]
        public string Referencia { get; set; }
        [DataMember]
        public string Importe { get; set; }
        [DataMember]
        public string Comentarios { get; set; }
        [DataMember]
        public string Cancelada { get; set; }
    }

    [DataContract]
    public class WEBSET_IMPORT
    {
        [DataMember]
        public string dcto_SAP { get; set; }
        [DataMember]
        public string Fact_proveedor { get; set; }
        [DataMember]
        public string Fecha_Factura { get; set; }
        [DataMember]
        public string Proveedor { get; set; }

        [DataMember]
        public string Importe { get; set; }
        [DataMember]
        public string Moneda { get; set; }
        [DataMember]
        public string Concepto { get; set; }
        [DataMember]

        public string Tipo_cambio { get; set; }
        [DataMember]
        public string Estatus { get; set; }
        [DataMember]
        public string Causa_rech { get; set; }

        [DataMember]
        public string id_compania { get; set; }

        [DataMember]
        public string num_requisicion { get; set; }
    }

    [DataContract]
    public class WEBSET_EXPORT
    {
        [DataMember]
        public string dcto_SAP { get; set; }
        [DataMember]
        public string Folio_SET { get; set; }
        [DataMember]
        public string Factura { get; set; }
        [DataMember]
        public string Fecha_Factura { get; set; }
        [DataMember]
        public string Origen { get; set; }

        [DataMember]
        public string Importe { get; set; }
        [DataMember]
        public string Moneda { get; set; }
        [DataMember]
        public string Tipo_cambio { get; set; }
        [DataMember]
        public string Banco { get; set; }
        [DataMember]
        public string id_cheque { get; set; }
        [DataMember]
        public string Estatus { get; set; }
        [DataMember]
        public string Causa_rech { get; set; }
        [DataMember]

        public string Concepto { get; set; }
    }

    [DataContract]
    public class AutorizadoresRequisitorUIModel
    {
        [DataMember]
        public string Autorizadores { get; set; }

        [DataMember]
        public string Estatus { get; set; }

        [DataMember]
        public string FechAut { get; set; }

    }
}
