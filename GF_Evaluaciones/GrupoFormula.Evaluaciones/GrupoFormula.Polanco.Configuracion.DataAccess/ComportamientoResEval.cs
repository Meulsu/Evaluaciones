using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess
{
    public class ComportamientoResEval
    {
        public int IdComportamiento { get; set; }
        public int IdPregunta { get; set; }
        public int Respuesta { get; set; }
    }

    public class ObjetivosResEval
    {
        public int ObjetoId { get; set; }
        public decimal Calificacion_Jefe { get; set; }
        public string ComentariosJefe { get; set; }
    }
}
