using GrupoFormula.Polanco.Configuracion.DataAccess.Actividades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.Actividades
{
    public class ActividadesBL : IDisposable
    {
        #region Variables y propiedades
        string CadenaConexion { get; set; }
        #endregion
        public ActividadesBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        public string ActividadesCRUD(int Action, int ActividadId, int ObjetivoId, int EvaluacionesId, string PeriodoId, string Descripcion, int NumEmpleado, Nullable<int> Calificacion, string Comentarios, string Observaciones, int GrupoId, int AutoEval, int IdTipoRevision)
        {
            using (var logic = new ActividadesDAL(CadenaConexion))
            {
                return logic.ActividadesCRUD(Action,  ActividadId , ObjetivoId, EvaluacionesId, PeriodoId, Descripcion, NumEmpleado, Calificacion, Comentarios, Observaciones, GrupoId, AutoEval, IdTipoRevision);
            }
        }

        public DataTable ObtenerActividades(int ActividadId, int ObjetivoId, int PeriodoId, int GrupoId)
        {
            using (var logic = new ActividadesDAL(CadenaConexion))
            {
                return logic.ObtenerActividades(ActividadId, ObjetivoId, PeriodoId, GrupoId);
            }
        }

        public string CalificaActividades(int Action, int EvaluacionId, int NumEmpleado)
        {
            using (var logic = new ActividadesDAL(CadenaConexion))
            {
                return logic.CalificaActividades(Action, EvaluacionId, NumEmpleado);
            }
        }

        public void Dispose()
        {
            GC.Collect();
        }
    }
}
