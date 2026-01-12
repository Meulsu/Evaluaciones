using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GrupoFormula.Testigos.Areas.Testigos.Models
{
    public class HorariosRealesUIModel
    {
        public int Id_BusinessUnit { get; set; }
        public string NombreUnidad { get; set; }
        public DateTime Fecha_Inicio { get; set; }
        public DateTime Fecha_Fin { get; set; }
        public DateTime Fecha { get; set; }
        public string Estatus { get; set; }

    }
}