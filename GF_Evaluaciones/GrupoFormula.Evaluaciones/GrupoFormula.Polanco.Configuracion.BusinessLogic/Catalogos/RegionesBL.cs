using GrupoFormula.Polanco.Configuracion.DataAccess.Catalogos;
using GrupoFormula.Polanco.Configuracion.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.Catalogos
{


    public class RegionesBL : IDisposable
    {

        #region Variables y propiedades
        string CadenaConexion { get; set; }
        Regiones Regiones = new Regiones();

        #endregion

        public RegionesBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        #region Métodos de consulta

        public List<Regiones> ObtenerRegiones()
        {
            using (var logic = new RegionesDAL(CadenaConexion))
            {
                return logic.RegionesObtener();
            }
        }

        #endregion

        #region Metodos de Edición
        public bool RegionesGuardar_Borrar(int RegionId, string Description, int Accion)
        {
            string error = string.Empty;
            try
            {

                using (var logic = new RegionesDAL(CadenaConexion))
                {
                    return logic.RegionesCRUD(RegionId, Description, Accion);
                }


            }
            catch (Exception ex)
            {

                return false;
            }
        }
        #endregion

        public void Dispose()
        {
            GC.Collect();
        }
    }
}
