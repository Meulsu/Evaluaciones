using GrupoFormula.Polanco.Configuracion.DataAccess.HorariosReales;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.HorariosReales
{
    public class HorariosBL: IDisposable
    {

        #region Variables y propiedades
        string CadenaConexion { get; set; }

        #endregion
        public HorariosBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;

        }
        public DataTable ObtenerHorariosBitacora(int Id_BusinessUnit, DateTime From_Date, DateTime To_Date)
        {
            using (var logic = new HorariosDAL(CadenaConexion))
            {
                return logic.ObtenerHorariosBitacora( Id_BusinessUnit, From_Date, To_Date);
            }
        }

        public string HorariosCRUD(int Id_BusinessUnit, DateTime FechaIni, DateTime FechaFin, string UserId)
        {
            using (var logic = new HorariosDAL(CadenaConexion))
            {
                return logic.HorariosCRUD(Id_BusinessUnit, FechaIni,FechaFin, UserId);
            }
        }

        public void Dispose()
        {
            GC.Collect();
        }
    }
}
