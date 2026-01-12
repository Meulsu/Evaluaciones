using GrupoFormula.Polanco.Configuracion.DataAccess.Intercambios;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.Intercambios
{
    public class IntercambiosBL : IDisposable
    {
        #region Variables y propiedades
        string CadenaConexion { get; set; }

        #endregion

        public IntercambiosBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        public DataTable ObtenerIntercambios()
        {
            using (var logic = new IntercambiosDAL(CadenaConexion))
            {
                return logic.ObtenerIntercambios();
            }
        }

        public bool IntercambiosCRUD(int Accion, int idIntercambio, string Descripcion, bool idEstatus, int idAliado,int idEjecutuivo ,int idTipoIntercambio, string UserId)
        {
            using (var logic = new IntercambiosDAL(CadenaConexion))
            {
                return logic.IntercambiosCRUD(Accion, idIntercambio, Descripcion, idEstatus, idEjecutuivo, idAliado,idTipoIntercambio, UserId);
            }
        }


        public void Dispose()
        {
            GC.Collect();
        }
    }
}
