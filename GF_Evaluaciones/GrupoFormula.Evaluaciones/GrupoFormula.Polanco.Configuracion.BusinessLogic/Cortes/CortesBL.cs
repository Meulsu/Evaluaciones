using GrupoFormula.Polanco.Configuracion.DataAccess.Cortes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.Cortes
{
    public class CortesBL : IDisposable
    {

        #region Variables y propiedades
        string CadenaConexion { get; set; }
        Deposito TipoCliente = new Deposito();
        #endregion

        public CortesBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion; 

        }

    
        public DataTable ObtenerCortes(int Id_BusinessUnit, int Id_Radio, DateTime FechaIni, DateTime FechaFin, string Estatus)
        {
            using (var logic = new CortesDAL(CadenaConexion))
            {
                return logic.ObtenerCortes(Id_BusinessUnit, Id_Radio, FechaIni, FechaFin, Estatus);
            }
        }

        public bool CortesCRUD(int Id_BusinessUnit, int Id_Radio, string Descripcion, DateTime Fecha, TimeSpan HoraInicio, TimeSpan HoraFinal, string UserId)
        {
            using (var logic = new CortesDAL(CadenaConexion))
            {
                return logic.CortesCRUD(Id_BusinessUnit, Id_Radio, Descripcion, Fecha, HoraInicio, HoraFinal,UserId);
            }
        }
        public void Dispose()
        {
            GC.Collect();
        }
    }
}
