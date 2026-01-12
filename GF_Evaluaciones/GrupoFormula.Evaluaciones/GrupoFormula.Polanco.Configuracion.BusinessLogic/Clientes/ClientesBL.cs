using GrupoFormula.Polanco.Configuracion.DataAccess.Clientes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.Clientes
{
    public class ClientesBL : IDisposable
    {

        #region Variables y propiedades
        string CadenaConexion { get; set; }

        #endregion

        public ClientesBL(string cadenaConexion)
        {

            CadenaConexion = cadenaConexion;
        }

        public DataTable ObtenerCliente(int Id_BusinessUnit)
        {
            using (var logic = new ClientesDAL(CadenaConexion))
            {
                return logic.ObtenerClientes(Id_BusinessUnit);
            }
        }

        public void Dispose()
        {
            GC.Collect();
        }
    }
}
