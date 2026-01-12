using GrupoFormula.Polanco.Configuracion.DataAccess.Reportes;
using GrupoFormula.Polanco.Configuracion.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.Reportes
{
    public class ReportesBL : IDisposable
    {
        string CadenaConexion { get; set; }
        public string Error { get; set; }

        public ReportesBL(string conexion)
        {
            if (string.IsNullOrEmpty(conexion))
                throw new Exception("La cadena de conexión viene nula o vacia.");
            else
                CadenaConexion = conexion;
        }


        public List<ReportesEnt> ObtieneConsultaReporte(string id_emisora, string id_Contenedor, string id_elemento, string id_Propiedad)
        {
            using (var logic = new ReportesDAL(CadenaConexion))
            {
                return logic.ObtieneConsultaReporte(id_emisora,id_Contenedor,id_elemento,id_Propiedad);
            }
        }



        public void Dispose()
        {
            GC.Collect();
        }

    }
}
