using GrupoFormula.Polanco.Configuracion.DataAccess.Ejecutivos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.Ejecutivos
{
    public class EjecutivosBL: IDisposable
    {
        #region Variables y propiedades
        string CadenaConexion { get; set; }

        #endregion

        public EjecutivosBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;

        }
        public DataTable ObtenerEjecutivos()
        {
            using (var logic=  new EjecutivosDAL(CadenaConexion))
            {
                return logic.ObtenerEjecutivos();
            }
        }

        public bool EjecuivosGuardar_Borrar(int Accion, int idEjecutivo, string NombreEjecutivo, bool idEstatus, string UserId)
        {
            try
            { 
                
                using (var logic = new EjecutivosDAL(CadenaConexion))
                {
                    return logic.EjecutivosCRUD(Accion, idEjecutivo, NombreEjecutivo, idEstatus,UserId);
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
                return false;
            }
        }

        public void Dispose()
        {
            GC.Collect();
        }
    }
}
