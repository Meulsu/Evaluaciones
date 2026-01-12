using GrupoFormula.Polanco.Configuracion.DataAccess.Propiedades;
using GrupoFormula.Polanco.Configuracion.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.Propiedades
{
    public class PropieadesBL : IDisposable
    {
        #region Variables y propiedades
        string CadenaConexion { get; set; }
        PropiedadesEnt Regiones = new PropiedadesEnt();

        #endregion
        public PropieadesBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;

        }

        #region Métodos de consulta

        public List<PropiedadesEnt> ObtenerPropiedades()
        {
            using (var logic = new PropiedadesDAL(CadenaConexion))
            {
                return logic.PropiedadesObtener();
            }

        }

        #endregion

        #region Metodo Para Obtener el Combo de Propiedades por Elemento
        public List<PropiedadesEnt> PropiedadesPorElementoObtener(int id_Elemento)
        {
            using (var logic = new PropiedadesDAL(CadenaConexion))
            {
                return logic.PropiedadesPorElementoObtener(id_Elemento);
            }
        }

        #endregion

        #region Metodos de Edición
        public bool PropiedadesGuardarBorrar(int IdPropiedad, string Description, int Accion, bool Audio, bool Video, bool Imagen, bool Pdf, bool Alerta,bool Activo, bool Texto)
        {
            try
            {
                using (var logic = new PropiedadesDAL(CadenaConexion))
                {
                    return logic.PropiedadesCRUD(IdPropiedad, Description, Accion, Audio, Video, Imagen, Pdf, Alerta, Activo, Texto);
                }

            }
            catch (Exception ex)
            {

                 Console.Error.WriteLine(ex.Message);
                return false;
            }
        }

        #endregion

        #region Metodos de CrudSubPropiedades
        public bool SubPropiedadesCRUD(int id_Elemento, int IdPropiedad, int Action)
        {
            try
            {
                using (var logic = new PropiedadesDAL(CadenaConexion))
                {
                    return logic.SubPropiedadesCRUD(id_Elemento, IdPropiedad, Action);
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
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
