using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GrupoFormula.Testigos.Areas.Testigos.Models
{
    public class CortesUIModel
    {
        public string Descripcion { get; set; }
        public string NombreUnidad { get; set; }
        public string NombreEmpresa { get; set; }
        public string Directorio { get; set; }
        public string DirectorioFisico { get; set; }
        public string NombreArchivo { get; set; }
        public int Id_BusinessUnit { get; set; }
        public int Id_Radio { get; set; }
        public int IdCortes { get; set; }
        public DateTime From_Date { get; set; }
        public TimeSpan Horario_inicial { get; set; }
        public TimeSpan Horario_final { get; set; }
        public string Estatus { get; set; }

    }
}