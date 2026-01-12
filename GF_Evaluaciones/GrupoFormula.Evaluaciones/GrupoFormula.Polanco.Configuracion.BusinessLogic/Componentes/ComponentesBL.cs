using GrupoFormula.Polanco.Configuracion.DataAccess.Componentes;
using GrupoFormula.Polanco.Configuracion.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.Componentes
{
   public class ComponentesBL: IDisposable
    {

        #region Variables y propiedades
        string CadenaConexion { get; set; }
        ComponentesEnt Regiones = new ComponentesEnt();
        #endregion
        public ComponentesBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;

        }

        #region Métodos de consulta
        public List<ComponentesEnt> ObtenerPropiedades(int id_Contenedor)
        {
            using (var logic = new ComponentesDAL(CadenaConexion))
            {
                return logic.ComponentesObtener(id_Contenedor);
            }
        }

        #endregion

        #region Metodos de Edición
        public bool ComponentesGuardarBorrar(int Id_Elemento, int Id_Contenedor, string Descripcion, bool Activo,int Accion)
        {
            try
            {
                using (var logic = new ComponentesDAL(CadenaConexion))
                {
                    return logic.ComponentesCRUD(Id_Elemento, Id_Contenedor, Descripcion, Activo, Accion);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return false;
            }
        }

        #endregion

        #region MetodoSubPropiedades
        public List<SubPropiedadesEnt> ObtenerSubPropiedadesElementos(int Id_Elemento)
        {
            using (var logic = new ComponentesDAL(CadenaConexion))
            {
                return logic.ObtenerSubPropiedadesElementos(Id_Elemento);
            }

        }

        public List<SubPropiedades_ElementosEnt> ObtenerControlesSubpropiedades(int Id_Elemento, int Id_Emisora, int Id_Contenedor)
        {
            using (var logic = new ComponentesDAL(CadenaConexion))
            {
                return logic.ObtenerControlesSubpropiedades(Id_Elemento, Id_Emisora,Id_Contenedor);
            }

        }

        public List<SubPropiedadesEnt> SubPropiedadesElementos(int Id_Elemento)
        {
            using (var logic = new ComponentesDAL(CadenaConexion))
            {
                return logic.SubPropiedadesElementos(Id_Elemento);
            }

        }

        #endregion

        public void Dispose()
        {
            GC.Collect();
        }

    }

}
