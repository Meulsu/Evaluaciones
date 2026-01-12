using GrupoFormula.Polanco.Configuracion.DataAccess.EvaluacionesPeriodo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.EvaluacionesPeriodo
{
    public  class EvaluacionesPeriodoBL : IDisposable
    {
        #region Variables y propiedades
        string CadenaConexion { get; set; }
        #endregion
        public EvaluacionesPeriodoBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }


        public DataTable ObtenerEvaluaciones(string strDescripcion, int iTipo, int iEvaluacion)
        {
            using (var logic = new EvaluacionesPeriodoDAL(CadenaConexion))
            {
                return logic.ObtenerEvaluacion(strDescripcion, iTipo, iEvaluacion);
            }
        }

        public DataTable ObtenerTemporalidad()
        {
            using (var logic = new EvaluacionesPeriodoDAL(CadenaConexion))
            {
                return logic.ObtenerTemporalidad();
            }
        }

        public DataTable ObtenerEvaluadores()
        {
            using (var logic = new EvaluacionesPeriodoDAL(CadenaConexion))
            {
                return logic.ObtenerEvaluadores();
            }
        }

        public string EvaluacionesCRUD(int Action,int EvaluacionId, string Descripcion, DateTime FechaInicio, DateTime FechaFin, string UsuarioId, int MinObjetivos,
            int MaxObjetivos, int Tipo, int ClavePeriodo, int Eval1, int Eval2, int RH, int Actividades, int IdTipoRev)
        {
            using (var logic = new EvaluacionesPeriodoDAL(CadenaConexion))
            {
                 return logic.EvaluacionesCRUD(Action, EvaluacionId, Descripcion, FechaInicio, FechaFin, UsuarioId, MinObjetivos, MaxObjetivos, Tipo, ClavePeriodo
                    , Eval1, Eval2, RH, Actividades,IdTipoRev);
            }
        }

        public DataTable ObtenerPeriodo()
        {
            using (var logic = new EvaluacionesPeriodoDAL(CadenaConexion))
            {
                return logic.ObtenerPeriodo();
            }
        }

        public void Dispose()
        {
            GC.Collect();
        }
    }
}
