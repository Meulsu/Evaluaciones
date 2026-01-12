using GrupoFormula.Polanco.Configuracion.DataAccess.TipoIntercambio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.TipoIntercambio
{
    public class TipoIntercambioBL: IDisposable
    {
        #region Variables y propiedades
        string CadenaConexion { get; set; }

        #endregion

        public TipoIntercambioBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }
        
        public DataTable ObtenerTipoIntercambio()
        {
            using (var logic = new TipoIntercambioDAL(CadenaConexion))
            {
                return logic.ObtenerTipoIntercambio();
            }
        }

        public bool TipoIntercambioCRUD(int Accion, int idTipoIntercambio, string Descripcion, bool idEstatus, string UserId)
        {
            using (var logic = new TipoIntercambioDAL(CadenaConexion))
            {
                return logic.TipoIntercambioCRUD(Accion, idTipoIntercambio, Descripcion, idEstatus, UserId);
            }
        }

        public void Dispose()
        {
            GC.Collect();
        }
    }
}
