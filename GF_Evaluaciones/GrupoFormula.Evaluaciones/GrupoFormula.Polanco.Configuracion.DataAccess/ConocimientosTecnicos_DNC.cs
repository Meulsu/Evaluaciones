using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess
{


    public class ConocimientosTecnicos_DNC_Table
    {
        public int NumEmpleadoAlta { get; set; }
        public string ClavePuesto { get; set; }
        public int TieneConoc { get; set; }
        public int IdCompetencia { get; set; }
        public int IdHabilidad { get; set; }
        public string OtroHabilidad { get; set; }
        public int IdDesarrolloInterno { get; set; }
        public string OtroDesarrolloInterno { get; set; }
        public int IdNivelDominioActual { get; set; }
        public int IdNivelDominioEsperado { get; set; }
        public string DetallesAdic { get; set; }
        public int IdNivelImportancia { get; set; }
        public int IdNivelUrgencia { get; set; }
    }
}
