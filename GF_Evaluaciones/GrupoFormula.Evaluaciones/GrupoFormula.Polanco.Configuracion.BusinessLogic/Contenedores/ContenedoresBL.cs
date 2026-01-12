using GrupoFormula.Polanco.Configuracion.DataAccess.Catalogos;
using GrupoFormula.Polanco.Configuracion.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.Contenedores
{
   public class ContenedoresBL:IDisposable
    {

        #region Variables y propiedades
        string CadenaConexion { get; set; }
        ContenedorEnt Contenedor = new ContenedorEnt();

        #endregion
        public ContenedoresBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }
        #region Métodos de consulta

        public List<ContenedorEnt> ObtenerContenedores(int accion)
        {
            using (var logic = new ContenedoresDAL(CadenaConexion))
            {
                return logic.ContendorObtener(accion);
                
            }
        }

        #endregion

        #region Metodos de Edición
        public bool ContenedorGuardar_Borrar(int Id_Contenedor, string Descripcion, int Accion, bool Active)
        {
            try
            {
                using (var logic = new ContenedoresDAL(CadenaConexion))
                {
                    return logic.ContenedoresCRUD(Id_Contenedor, Descripcion, Accion, Active);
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
