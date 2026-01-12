using GrupoFormula.Polanco.Configuracion.DataAccess.Radio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.Radio
{
    public class RadioBL : IDisposable
    {
        #region Variables y propiedades
        string CadenaConexion { get; set; }

        #endregion
        public RadioBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        public DataTable ObtenerRadio( int Id_BusinessUnit)
        {
            using (var logic = new RadioDAL(CadenaConexion))
            {
                return logic.ObtenerRadio(Id_BusinessUnit);
            }
        }

        public void Dispose()
        {
            GC.Collect();
        }
    }
}
