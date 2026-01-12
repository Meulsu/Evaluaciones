using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GrupoFormula.Testigos.Areas.Testigos.Models
{
    public class TestigosUIModel
    {
        public int Id_BusinessUnit { get; set; }
        public string Id_Order { get; set; }
        public string Id_Contract { get; set; }
        public string Cte_Reference { get; set; }
        public int Id_Client { get; set; }
        public int Id_Spot { get; set; }
        public string ShortNameCom { get; set; }
        public string Company { get; set; }
        public string Sigles { get; set; }
        public string Radio { get; set; }
        public int Id_Radio { get; set; }
        public string Client_Ref { get; set; }
        public DateTime Tx_Date { get; set; }
        public DateTime Tx_Time { get; set; }
        public DateTime Time1 { get; set; }
        public int Id_Material { get; set; }
        public string MaterialCode { get; set; }
        public string MaterialRef { get; set; }
        public string MaterialOther { get; set; }
        public string Material { get; set; }
        public string Product { get; set; }
        public string Estatus { get; set; }
        public string Directorio { get; set; }
        public string  Directorio_Fisico { get; set; }
        public string NombreArchivo { get; set; }
    }
}