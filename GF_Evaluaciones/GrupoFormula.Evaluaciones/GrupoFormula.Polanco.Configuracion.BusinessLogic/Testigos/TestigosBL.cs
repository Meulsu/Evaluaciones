using GrupoFormula.Polanco.Configuracion.DataAccess.Testigos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.Testigos
{
    public class TestigosBL : IDisposable
    {
        #region Variables y propiedades
        string CadenaConexion { get; set; }

        #endregion
        public TestigosBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        public DataTable ObtenerTestigos(int Id_BusinessUnit, int Id_Radio, int Id_Order, int Id_Client, int Id_Contract, int Id_Material, DateTime From_Date, DateTime To_Date, string Estatus,string Cte_Reference)
        {
            using (var logic = new TestigosDAL(CadenaConexion))
            {
                return logic.ObtenerTestigos(Id_BusinessUnit,Id_Radio,Id_Order,Id_Client, Id_Contract,Id_Material, From_Date,To_Date,Estatus, Cte_Reference);
            }
        }

        public bool SpotsDetalleCRUD(int Id_BusinessUnit, int Id_Radio, int Id_Contract, int Id_Order, int Id_Client, int Id_Material, DateTime From_Date, DateTime To_Date, string UserId, string Spots)
        {
            using (var logic = new TestigosDAL(CadenaConexion))
            {
                return logic.SpotsDetalleCRUD(Id_BusinessUnit, Id_Radio,Id_Contract,Id_Order,Id_Client,Id_Material,From_Date,To_Date,UserId,Spots);
            }
        }

        public void Dispose()
        {
            GC.Collect();
        }
    }
}
