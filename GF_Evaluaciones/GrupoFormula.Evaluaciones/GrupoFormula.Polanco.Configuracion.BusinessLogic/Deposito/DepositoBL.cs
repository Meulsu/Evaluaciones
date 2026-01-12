using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GrupoFormula.Polanco.Utilities;
using GrupoFormula.Polanco.Configuracion.Entities;
using GrupoFormula.Polanco.Configuracion.DataAccess;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic
{
    public class DepositoBL : IDisposable
    {
        #region Variables y propiedades
        string CadenaConexion { get; set; }
        Deposito TipoCliente = new Deposito();
        #endregion

        #region Constructor
        /// <summary>
        /// PaisesEstadosMunicipiosBL: Constructor que recibe y transmite la cadena de conexión. 
        /// </summary>
        /// <param name="cadenaConexion">Cadena que recibe la conexion a la base de datos</param>
        public DepositoBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }
        #endregion
        public void Dispose()
        {
            GC.Collect();
        }
        public List<Deposito> DepositoObtiene(int folio_set, string cuenta, string empresa,
                                              string fecha_pagoInc, string fecha_pagoFin, string fecha_impInc,
                                              string fecha_impfin, string fecha_expInc, string fecha_expFin,
                                              string estatus, int totRegistros, int bloque, int CargaInicial)
        {
            using (var logic = new DepositoDAL(CadenaConexion))
            {
                  return logic.DepositoObtiene(folio_set, cuenta,  empresa,
                                               fecha_pagoInc,  fecha_pagoFin,  fecha_impInc,
                                               fecha_impfin,  fecha_expInc,  fecha_expFin,
                                               estatus,  totRegistros,  bloque,  CargaInicial);
            }
        }
    }
}
