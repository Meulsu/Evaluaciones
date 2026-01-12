using GrupoFormula.Polanco.Configuracion.DataAccess.UnidadDeNegocio;
using GrupoFormula.Polanco.Configuracion.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GrupoFormula.Polanco.Configuracion.Entities.BusinessUnit;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.UnidadDeNegocio
{
    public class UnidadDeNegocioBL : IDisposable
    {
        public string CadenaConexion { get; set; }
        List<BusinessUnitEle> Unidades = new List<BusinessUnitEle>();
        BusinessUnit Unidad = new BusinessUnit();

        public UnidadDeNegocioBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        public DataTable ObtenerUnidadNegocio()
        {
            using (var logic = new UnidadDeNegocioDAL(CadenaConexion))
            {
                return logic.UnidadListado();
            }
        }

        public void Dispose()
        {
            GC.Collect();
        }
    }
}
