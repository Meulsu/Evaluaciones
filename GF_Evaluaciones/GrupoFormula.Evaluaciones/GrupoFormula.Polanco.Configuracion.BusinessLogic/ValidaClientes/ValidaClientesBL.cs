using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GrupoFormula.Polanco.Utilities;
using GrupoFormula.Polanco.Configuracion.Entities;
using GrupoFormula.Polanco.Configuracion.DataAccess;

using System.Data.SqlClient;
using System.Data;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic
{
    public class ValidaClientesBL : IDisposable
    {

        string CadenaConexion { get; set; }

        public ValidaClientesBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        public void Dispose()
        {
            GC.Collect();
        }

        public int ObtieneNumRegistrosValidaClientes(int NRows, string Estatus)
        {
            int numregistros = 1;

            using (var logic = new ValidaClientesDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneNumRegistrosValidaClientes(NRows.ToString(), Estatus);

                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    numregistros = int.Parse(nodos.Tables[0].Rows[i].ItemArray[0].ToString());


                }


            }
            return numregistros;
        }


        public List<ValidaClientesUIModel> ObtenerValidaClientesRegistros(int bloque, int NRows, string Estatus)
        {
            List<ValidaClientesUIModel> CatalogosRegistros = new List<ValidaClientesUIModel>();


            using (var logic = new ValidaClientesDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneValidaClientesRegistros(bloque, NRows, Estatus);

                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    CatalogosRegistros.Add(new ValidaClientesUIModel
                    {
                        //int.Parse(
                        NombreComercial = nodos.Tables[0].Rows[i].ItemArray[0].ToString(),
                        NombreFiscal = nodos.Tables[0].Rows[i].ItemArray[1].ToString(),
                        RFC = nodos.Tables[0].Rows[i].ItemArray[2].ToString(),
                        Calle = nodos.Tables[0].Rows[i].ItemArray[3].ToString(),
                        NumeroExt = nodos.Tables[0].Rows[i].ItemArray[4].ToString(),
                        NumeroInt = nodos.Tables[0].Rows[i].ItemArray[5].ToString(),
                        Colonia = nodos.Tables[0].Rows[i].ItemArray[6].ToString(),
                        CP = nodos.Tables[0].Rows[i].ItemArray[7].ToString(),
                        DelegacionMunicipio = nodos.Tables[0].Rows[i].ItemArray[8].ToString(),
                        CodigoCliente = nodos.Tables[0].Rows[i].ItemArray[9].ToString(),
                        Ciudad = nodos.Tables[0].Rows[i].ItemArray[10].ToString(),
                        Estado = nodos.Tables[0].Rows[i].ItemArray[11].ToString(),
                        Pais = nodos.Tables[0].Rows[i].ItemArray[12].ToString(),
                        Estatus = nodos.Tables[0].Rows[i].ItemArray[13].ToString(),
                        ID = int.Parse(nodos.Tables[0].Rows[i].ItemArray[14].ToString())
                        //,AutorizadoresRequisitorUIModel=ObtenerAUTORIZADORESRegistros(nodos.Tables[0].Rows[i].ItemArray[3].ToString())
                    });
                }


            }
            return CatalogosRegistros;
        }


        /// <summary>
        /// Modifica la información del cliente
        /// </summary>
        /// <param name="cliente">Objeto que contiene la información que se va a cambiar</param>
        /// <param name="opcion">Tipo de acción que se ejecuta con respecto al usuario (1=altas, 2=bajas, 3=edicion)</param>
        /// <returns>Valor numérico que indica las cantidad de registros afectados</returns>
        public int ValidaClientesEdita(ValidaClientesUIModel cliente, int opcion)
        {
            int resultado = 0;

            using (var logic = new ValidaClientesDAL(CadenaConexion))
            {
                resultado = logic.ValidaClientesEdita(cliente, opcion);
            }

            return resultado;
        }


    }
}
