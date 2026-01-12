using GrupoFormula.Polanco.Configuracion.DataAccess.Contratos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.Contratos
{
    public class ContratosBL: IDisposable
    {
        #region Variables y propiedades
        string CadenaConexion { get; set; }

        #endregion
        public ContratosBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        public DataTable ObtenerContratos()
        {
            using (var logic = new ContratosDAL(CadenaConexion))
            {
                return logic.ObtenerContratos();
            }
        }
        public bool ContratosCRUD(int Accion, int idContrato, string NombreContrato, int idIntercambio, int idEjecutivo, DateTime FechaInicio, DateTime FechaFin, decimal Monto, bool idEstatus, string UserId)
        {
            using (var logic = new ContratosDAL(CadenaConexion))
            {
                return logic.ContratosCRUD(Accion, idContrato, NombreContrato, idIntercambio, idEjecutivo, FechaInicio, FechaFin,Monto, idEstatus, UserId);
            }
        }


        public void Dispose()
        {
            GC.Collect();
        }
    }
}
