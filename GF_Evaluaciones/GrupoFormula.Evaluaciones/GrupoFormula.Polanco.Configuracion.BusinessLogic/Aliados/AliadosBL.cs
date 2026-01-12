using GrupoFormula.Polanco.Configuracion.DataAccess.Aliados;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.Aliados
{
    public class AliadosBL: IDisposable
    {
        #region Variables y propiedades
        string CadenaConexion { get; set; }

        #endregion

        public AliadosBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        public DataTable ObtenerAliados()
        {
            using (var logic = new AliadosDAL(CadenaConexion))
            {
                return logic.ObtenerAliados();
            }
        }


        public bool AiadosCRUD(int Accion, int idAliado, string NombreAliado, int idTipoAliado, string ContactoNombre, string ContactoTelefono, bool idEstatus, string UserId)
        {
            using (var logic = new AliadosDAL(CadenaConexion))
            {
                return logic.AliadosCRUD(Accion,idAliado,NombreAliado,idTipoAliado,ContactoNombre,ContactoTelefono,idEstatus,UserId);
            }
        }


        public void Dispose()
        {
            GC.Collect();
        }
    }
}
