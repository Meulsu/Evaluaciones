using GrupoFormula.Polanco.Configuracion.DataAccess.TipoAliado;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.TipoAliado
{
    public class TipoAliadoBL: IDisposable
    {
        #region Variables y propiedades
        string CadenaConexion { get; set; }

        #endregion

        public TipoAliadoBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;

        }

        public DataTable ObtenerTipoAliado()
        {
            using (var logic = new TipoAliadoDAL(CadenaConexion))
            {
                return logic.ObtenerTipoAliado();
            }
        }
        public bool TipoAliadoCRUD(int Accion, int idTipoAliado, string Descripcion, bool idEstatus, string UserId)
        {
            using (var logic = new TipoAliadoDAL(CadenaConexion))
            {
                return logic.TipoAliadoCRUD(Accion,idTipoAliado,Descripcion,idEstatus,UserId);
            }
        }

        public void Dispose()
        {
            GC.Collect();
        }

    }
}
