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
 public   class TransmisionBL : IDisposable
    {
        string CadenaConexion { get; set; }
        List<TransmisionUIModel> Industrias = new List<TransmisionUIModel>();


        public TransmisionBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        public List<TransmisionUIModel> ObtenerTransmisionPrincipal()
        {
            using (var logic = new TransmisionDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneTransmision();

                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    Industrias.Add(new TransmisionUIModel
                    {
                        IdTransmision = int.Parse(nodos.Tables[0].Rows[i].ItemArray[0].ToString())
                       ,Descripcion = nodos.Tables[0].Rows[i].ItemArray[1].ToString()
                       ,DescripcionIng = nodos.Tables[0].Rows[i].ItemArray[2].ToString()
                       ,Estatus = int.Parse(nodos.Tables[0].Rows[i].ItemArray[3].ToString())
                       ,Billable =bool.Parse( nodos.Tables[0].Rows[i].ItemArray[4].ToString())
                       ,Fecha_registro= nodos.Tables[0].Rows[i].ItemArray[5].ToString()
                       ,
                        Types = nodos.Tables[0].Rows[i].ItemArray[6].ToString()
                    });
                }


            }
            return Industrias;
        }



        public List<SubIndustrias> ObtenerIndustriasRegistros(int Industrias)
        {

            List<SubIndustrias> SubIndustriasRegistros = new List<SubIndustrias>();
            using (var logic = new IndustriasDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneIndustriasRegistros(Industrias);

                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    SubIndustriasRegistros.Add(new SubIndustrias
                    {
                        IndustryGroupId = int.Parse(nodos.Tables[0].Rows[i].ItemArray[0].ToString()),
                        IndustryId = int.Parse(nodos.Tables[0].Rows[i].ItemArray[1].ToString()),
                        Description_Esp = nodos.Tables[0].Rows[i].ItemArray[2].ToString(),
                        Description_ing = nodos.Tables[0].Rows[i].ItemArray[3].ToString()
                      ,
                        Estatus = int.Parse(nodos.Tables[0].Rows[i].ItemArray[4].ToString())
                    });
                }


            }
            return SubIndustriasRegistros;
        }


        public bool TransmisionGuardarRegisto(string Descripcion, int Estatus, string DescripcionEng, int CatalogoidH, int idTransmision, int borrar, string Alias,bool Billable,string Tipo)
        {
            bool nodos = false;
            using (var logic = new TransmisionDAL(CadenaConexion))
            {
                nodos = logic.TransmisionGuardarRegisto(Descripcion, Estatus, DescripcionEng, CatalogoidH, idTransmision, borrar, Alias, Billable, Tipo);

                //Crea la estructura de los procesos de toda la aplicación



            }
            return nodos;
        }


      
        public void Dispose()
        {
            GC.Collect();
        }
    }
}
