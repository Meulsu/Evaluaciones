using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GrupoFormula.Polanco.Utilities;
//using GrupoFormula.Polanco.Configuracion.Entities;
//using GrupoFormula.Polanco.Configuracion.DataAccess;


using System.Data.SqlClient;
using System.Data;
using static GrupoFormula.Polanco.Configuracion.Entities.BusinessUnit;
using GrupoFormula.Polanco.Configuracion.Entities;
using GrupoFormula.Polanco.Configuracion.DataAccess;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic
{
   public class CatalogosBL : IDisposable
    {
        string CadenaConexion { get; set; }
        List<CatalogosPrincipal> Catalogos = new List<CatalogosPrincipal>();
        List<CatalogosEnt> CatalogosRegistros = new List<CatalogosEnt>();
     

        public CatalogosBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        public List<CatalogosPrincipal> ObtenerCatalogoPrincipal()
        {
            using (var logic = new CatalogosDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneCatalogos();

                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    Catalogos.Add(new CatalogosPrincipal
                    {
                       idCatalogoP   = int.Parse(nodos.Tables[0].Rows[i].ItemArray[0].ToString()),
                       CatalogoH   = nodos.Tables[0].Rows[i].ItemArray[1].ToString(),
                       
                    });
                }


            }
            return Catalogos;
        }



        public List<CatalogosEnt> ObtenerCatalogoRegistros()
        {
            using (var logic = new CatalogosDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneCatalogosRegistros();

                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    CatalogosRegistros.Add(new CatalogosEnt
                    {
                        idCatalogoH= int.Parse(nodos.Tables[0].Rows[i].ItemArray[0].ToString())
                        ,
                        IdCatalogo = int.Parse(nodos.Tables[0].Rows[i].ItemArray[1].ToString()),
                        Descripcion= nodos.Tables[0].Rows[i].ItemArray[2].ToString(),
                        Estatus = int.Parse(nodos.Tables[0].Rows[i].ItemArray[3].ToString())
                        ,Fecha_registro = nodos.Tables[0].Rows[i].ItemArray[4].ToString()
                        ,
                        DescripcionIng= nodos.Tables[0].Rows[i].ItemArray[5].ToString()
                    });
                }


            }
            return CatalogosRegistros;
        }


        public bool CatalogoGuardarRegisto(string Descripcion, int Estatus, string DescripcionEng, int CatalogoidH,int idCatalogo, int borrar,string Alias)
        {
            bool nodos = false;
            using (var logic = new CatalogosDAL(CadenaConexion))
            {
                 nodos = logic.CatalogoGuardarRegisto( Descripcion,  Estatus,  DescripcionEng,  CatalogoidH, idCatalogo,  borrar,Alias);

                //Crea la estructura de los procesos de toda la aplicación

            }
            return nodos;
        }

        public List<BusinessUnitCompanies> ObtenerCatalogoUnidadesC()
        {
            List<BusinessUnitCompanies> Companies = new List<BusinessUnitCompanies>();

            using (var logic = new CatalogosDAL(CadenaConexion))
            {
                DataSet nodos = logic.UnidadCompanias();

                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    Companies.Add(new BusinessUnitCompanies
                    {
                        CompanyID = int.Parse(nodos.Tables[0].Rows[i].ItemArray[0].ToString()),
                        Description = nodos.Tables[0].Rows[i].ItemArray[1].ToString()


                    });
                }
            }
            return Companies;
        }

        public void Dispose()
        {
            GC.Collect();
        }
    }
}
