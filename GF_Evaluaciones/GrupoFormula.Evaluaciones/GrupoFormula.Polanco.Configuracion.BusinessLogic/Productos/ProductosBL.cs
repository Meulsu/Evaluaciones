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
  public  class ProductosBL : IDisposable
    {
        string CadenaConexion { get; set; }
    
        public ProductosBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        public List<EncabezadoProductosUIModel> ObtenerEncProductoPrincipal()
        {



            List<EncabezadoProductosUIModel> Productos = new List<EncabezadoProductosUIModel>();


            using (var logic = new ProductosDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneProductos();

                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    Productos.Add(new EncabezadoProductosUIModel
                    {
                        idRequisiciones = nodos.Tables[0].Rows[i].ItemArray[0].ToString(),
                        EncabezadoH = nodos.Tables[0].Rows[i].ItemArray[1].ToString(),

                    });
                }


            }
            return Productos;
        }



        public List<EncabezadoProductosUIModel> ObtenerEncComboPrincipal(int idcase,int idcompania, int numRows, int bloque)
        {



            List<EncabezadoProductosUIModel> Productos = new List<EncabezadoProductosUIModel>();


            using (var logic = new ProductosDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneCombosSP(idcase, idcompania, numRows, bloque);

                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    Productos.Add(new EncabezadoProductosUIModel
                    {
                        idRequisiciones = nodos.Tables[0].Rows[i].ItemArray[0].ToString(),
                        EncabezadoH = nodos.Tables[0].Rows[i].ItemArray[1].ToString(),

                    });
                }


            }
            return Productos;
        }


        public List<ProductosUIModel> ObtenerProductoRegistros(int idencabezado)
        {
            List<ProductosUIModel> CatalogosRegistros = new List<ProductosUIModel>();


            using (var logic = new ProductosDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneProductosRegistros(idencabezado);

                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    CatalogosRegistros.Add(new ProductosUIModel
                    {
                        idEncabezadoH = int.Parse(nodos.Tables[0].Rows[i].ItemArray[0].ToString())
                        ,
                        ProductosId = int.Parse(nodos.Tables[0].Rows[i].ItemArray[1].ToString()),
                        Description_Esp = nodos.Tables[0].Rows[i].ItemArray[2].ToString(),
                        Estatus = nodos.Tables[0].Rows[i].ItemArray[3].ToString()
                        ,
                        Fecha_registro = nodos.Tables[0].Rows[i].ItemArray[4].ToString()
                        ,
                        Description_Ing = nodos.Tables[0].Rows[i].ItemArray[5].ToString()
                        , AutorizadoresRequisitorUIModel = ObtenerAUTORIZADORESRegistros(nodos.Tables[0].Rows[i].ItemArray[0].ToString())
                    });
                }


            }
            return CatalogosRegistros;
        }



        public List<ProductosUIModel> ObtenerEgresosRegistros(string from, string to, string idproveedor, string idrequisitor, string idtipodocumento, int idcompania, string num_requisicion, int bloque, int NRows,string Estatus)
        {
            List<ProductosUIModel> CatalogosRegistros = new List<ProductosUIModel>();


            using (var logic = new ProductosDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneegresosRegistros( from,  to,  idproveedor,  idrequisitor,  idtipodocumento,  idcompania, num_requisicion,  bloque,  NRows,Estatus);

                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    CatalogosRegistros.Add(new ProductosUIModel
                    {
                        id_compania = int.Parse(nodos.Tables[0].Rows[i].ItemArray[0].ToString()),
                        compania = nodos.Tables[0].Rows[i].ItemArray[1].ToString(),
                        Requisitor = nodos.Tables[0].Rows[i].ItemArray[2].ToString(),
                        num_requisitor = nodos.Tables[0].Rows[i].ItemArray[3].ToString(),
                        Proveedor = nodos.Tables[0].Rows[i].ItemArray[4].ToString() ,
                        Num_referencia = nodos.Tables[0].Rows[i].ItemArray[5].ToString(),
                        fecha_creacion = nodos.Tables[0].Rows[i].ItemArray[6].ToString(),
                        Estatus = nodos.Tables[0].Rows[i].ItemArray[7].ToString()
                        //,AutorizadoresRequisitorUIModel=ObtenerAUTORIZADORESRegistros(nodos.Tables[0].Rows[i].ItemArray[3].ToString())
                    });
                }


            }
            return CatalogosRegistros;
        }


        
             public List<AutorizadoresRequisitorUIModel> ObtenerAutorizadoresRegistros(string num_requisicion)
        {
            List<AutorizadoresRequisitorUIModel> CatalogosRegistros = new List<AutorizadoresRequisitorUIModel>();


            using (var logic = new ProductosDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneAUTORIZADORESRegistros(num_requisicion);

                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    CatalogosRegistros.Add(new AutorizadoresRequisitorUIModel
                    {
                        Autorizadores = nodos.Tables[0].Rows[i].ItemArray[0].ToString()
                        ,
                        Estatus = nodos.Tables[0].Rows[i].ItemArray[1].ToString()
                        ,
                        FechAut = nodos.Tables[0].Rows[i].ItemArray[2].ToString()


                    });
                }


            }
            return CatalogosRegistros;
        }

        public int ObtenerNumEgresosRegistros(string from, string to, string idproveedor, string idrequisitor, string idtipodocumento, int idcompania, string num_requisicion, int NRows,string Estatus)
        {
            int numregistros = 1;

            using (var logic = new ProductosDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtienerNumEgresosRegistros(from, to, idproveedor, idrequisitor, idtipodocumento, idcompania, num_requisicion, NRows,Estatus);

                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    numregistros = int.Parse(nodos.Tables[0].Rows[i].ItemArray[0].ToString());

                   
                }


            }
            return numregistros;
        }


        public List<ProductosUIModel> ObtenerEgresosDETALLE(int idcompania, int num_requisitor)
        {
            List<ProductosUIModel> CatalogosRegistros = new List<ProductosUIModel>();


            using (var logic = new ProductosDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneegresosRegistros("", "", "0", "0", "0", 0,num_requisitor.ToString(),1, 80,"0");



                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    CatalogosRegistros.Add(new ProductosUIModel
                    {
                        compania = nodos.Tables[0].Rows[i].ItemArray[1].ToString(),
                        Requisitor = nodos.Tables[0].Rows[i].ItemArray[2].ToString(),
                        num_requisitor = nodos.Tables[0].Rows[i].ItemArray[3].ToString(),
                        WEBSET_EXPORT = ObtenerWBEXPORTRegistros(int.Parse(nodos.Tables[0].Rows[i].ItemArray[0].ToString()), num_requisitor)
                        ,
                        WEBSET_IMPORT = ObtenerWBIMPORTRegistros(int.Parse(nodos.Tables[0].Rows[i].ItemArray[0].ToString()), num_requisitor)
                         ,
                        SapBussines = ObtenerSAPBUSINESSRegistros(num_requisitor, int.Parse(nodos.Tables[0].Rows[i].ItemArray[0].ToString()))
                    });
                }


            }
            return CatalogosRegistros;
        }


        public bool ProductoGuardarRegisto(string Descripcion, int Estatus, string DescripcionEng, int CatalogoidH, int idCatalogo, int borrar, string Alias)
        {
            bool nodos = false;
            using (var logic = new ProductosDAL(CadenaConexion))
            {
                nodos = logic.ProductoGuardarRegisto(Descripcion, Estatus, DescripcionEng, CatalogoidH, idCatalogo, borrar, Alias);

                //Crea la estructura de los procesos de toda la aplicación



            }
            return nodos;
        }


        public List<SubProductosUIModel> ObtenerSubProductosRegistros(int idProductoH,int idProductoEncH)
        {

            List<SubProductosUIModel> SubProductosRegistros = new List<SubProductosUIModel>();
            using (var logic = new ProductosDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneSubProductosRegistros(idProductoH, idProductoEncH);

                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    SubProductosRegistros.Add(new SubProductosUIModel
                    {
                       idProductoH = int.Parse(nodos.Tables[0].Rows[i].ItemArray[0].ToString()),
                        IdSubProducto = int.Parse(nodos.Tables[0].Rows[i].ItemArray[1].ToString()),
                        Descripcion = nodos.Tables[0].Rows[i].ItemArray[2].ToString(),
                        DescripcionIng = nodos.Tables[0].Rows[i].ItemArray[3].ToString()
                      ,
                        Estatus = int.Parse(nodos.Tables[0].Rows[i].ItemArray[4].ToString())
                        ,
                        idProductoEncH= int.Parse(nodos.Tables[0].Rows[i].ItemArray[5].ToString())
                    });
                }


            }
            return SubProductosRegistros;
        }

        public List<SubRequisicionesUIModel> ObtieneSubrequisicionesRegistros(int IdRequisicion, int idProductoEncH)
        {

            List<SubRequisicionesUIModel> SubProductosRegistros = new List<SubRequisicionesUIModel>();
            using (var logic = new ProductosDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneSubRequisicionesRegistros(IdRequisicion);

                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    SubProductosRegistros.Add(new SubRequisicionesUIModel
                    {
                        id_Articulo = nodos.Tables[0].Rows[i].ItemArray[0].ToString(),
                        Articulo = nodos.Tables[0].Rows[i].ItemArray[1].ToString(),
                        Cantidad = nodos.Tables[0].Rows[i].ItemArray[2].ToString()
                      ,
                        Precio = nodos.Tables[0].Rows[i].ItemArray[3].ToString()
                        ,
                        IVA =nodos.Tables[0].Rows[i].ItemArray[4].ToString()
                          ,
                        Moneda = nodos.Tables[0].Rows[i].ItemArray[5].ToString()
                          ,
                        Fecha_Pago = nodos.Tables[0].Rows[i].ItemArray[6].ToString()
                      ,
                        Comentario = nodos.Tables[0].Rows[i].ItemArray[7].ToString()
                    });
                }


            }
            return SubProductosRegistros;
        }

        public bool SubProductosGuardarRegisto(string Descripcion, int Estatus, string DescripcionEng,  int idSubproductos, int idProductoH, int borrar, string Alias,int idProductoEncH)
        {
            bool nodos = false;
            using (var logic = new ProductosDAL(CadenaConexion))
            {
                nodos = logic.SubProductosGuardarRegisto(Descripcion, Estatus, DescripcionEng, idSubproductos, idProductoH, borrar, Alias, idProductoEncH);

                //Crea la estructura de los procesos de toda la aplicación



            }
            return nodos;
        }


        public List<WEBSET_IMPORT> ObtenerWBIMPORTRegistros(int idcompania, int num_requisitor)
        {
            List<WEBSET_IMPORT> CatalogosRegistros = new List<WEBSET_IMPORT>();


            using (var logic = new ProductosDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneWBIMPORTRegistros( idcompania, num_requisitor);
                if (nodos != null && nodos.Tables.Count > 0)
                {
                    //Crea la estructura de los procesos de toda la aplicación
                    for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                    {
                        CatalogosRegistros.Add(new WEBSET_IMPORT
                        {

                            dcto_SAP = nodos.Tables[0].Rows[i].ItemArray[0].ToString()
                            ,
                            Fact_proveedor = nodos.Tables[0].Rows[i].ItemArray[1].ToString(),
                            Fecha_Factura = nodos.Tables[0].Rows[i].ItemArray[2].ToString(),

                            Proveedor = nodos.Tables[0].Rows[i].ItemArray[3].ToString()
                            ,
                            Importe = nodos.Tables[0].Rows[i].ItemArray[4].ToString()
                            ,
                            Moneda = nodos.Tables[0].Rows[i].ItemArray[5].ToString()
                            ,
                            Concepto = nodos.Tables[0].Rows[i].ItemArray[6].ToString()
                            ,
                            Tipo_cambio = nodos.Tables[0].Rows[i].ItemArray[7].ToString(),
                            Estatus = nodos.Tables[0].Rows[i].ItemArray[8].ToString()
                            ,
                            Causa_rech = nodos.Tables[0].Rows[i].ItemArray[9].ToString()


                        });
                    }

                }
            }
            return CatalogosRegistros;
        }


        public List<AutorizadoresRequisitorUIModel> ObtenerAUTORIZADORESRegistros(string num_requisicion)
        {
            List<AutorizadoresRequisitorUIModel> CatalogosRegistros = new List<AutorizadoresRequisitorUIModel>();


            using (var logic = new ProductosDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneAUTORIZADORESRegistros(num_requisicion);

                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    CatalogosRegistros.Add(new AutorizadoresRequisitorUIModel
                    {
                        Autorizadores = nodos.Tables[0].Rows[i].ItemArray[0].ToString()
                        ,
                        Estatus = nodos.Tables[0].Rows[i].ItemArray[1].ToString()
                       

                    });
                }


            }
            return CatalogosRegistros;
        }

        public List<WEBSET_EXPORT> ObtenerWBEXPORTRegistros(int idcompania, int num_requisitor)
        {
            List<WEBSET_EXPORT> CatalogosRegistros = new List<WEBSET_EXPORT>();


            using (var logic = new ProductosDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneWBEXPORTRegistros(idcompania, num_requisitor);
                if (nodos != null && nodos.Tables.Count > 0)
                {
                    //Crea la estructura de los procesos de toda la aplicación
                    for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                    {
                        CatalogosRegistros.Add(new WEBSET_EXPORT
                        {
                            dcto_SAP = nodos.Tables[0].Rows[i].ItemArray[0].ToString()
                            ,
                            Folio_SET = nodos.Tables[0].Rows[i].ItemArray[1].ToString(),
                            Factura = nodos.Tables[0].Rows[i].ItemArray[2].ToString(),
                            Fecha_Factura = nodos.Tables[0].Rows[i].ItemArray[3].ToString()
                            ,
                            Origen = nodos.Tables[0].Rows[i].ItemArray[4].ToString()
                            ,
                            Importe = nodos.Tables[0].Rows[i].ItemArray[5].ToString()
                            ,
                            Moneda = nodos.Tables[0].Rows[i].ItemArray[6].ToString()
                            ,
                            Tipo_cambio = nodos.Tables[0].Rows[i].ItemArray[7].ToString(),
                            Banco = nodos.Tables[0].Rows[i].ItemArray[8].ToString(),
                            id_cheque = nodos.Tables[0].Rows[i].ItemArray[9].ToString(),
                            Estatus = nodos.Tables[0].Rows[i].ItemArray[10].ToString(),
                            Causa_rech = nodos.Tables[0].Rows[i].ItemArray[11].ToString(),
                            Concepto = nodos.Tables[0].Rows[i].ItemArray[12].ToString()
                        });
                    }

                }
            }
            return CatalogosRegistros;
        }

        public List<SapBussines> ObtenerSAPBUSINESSRegistros(int idnumerorequisicion,int idcompania)
        {
            List<SapBussines> CatalogosRegistros = new List<SapBussines>();


            using (var logic = new ProductosDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneSAPRegistros(idnumerorequisicion,idcompania);

                if (nodos != null && nodos.Tables.Count > 0)
                {

               
               
                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    CatalogosRegistros.Add(new SapBussines
                    {
                        numRequ = nodos.Tables[0].Rows[i].ItemArray[0].ToString()
                        ,
                        DoctoSAP = nodos.Tables[0].Rows[i].ItemArray[1].ToString(),
                        Proveedor = nodos.Tables[0].Rows[i].ItemArray[2].ToString(),
                        Fecha_factura = nodos.Tables[0].Rows[i].ItemArray[3].ToString()
                        ,
                        Moneda = nodos.Tables[0].Rows[i].ItemArray[4].ToString()
                        ,
                        Referencia = nodos.Tables[0].Rows[i].ItemArray[5].ToString()
                        ,
                        Importe = nodos.Tables[0].Rows[i].ItemArray[6].ToString()
                        ,
                        Comentarios = nodos.Tables[0].Rows[i].ItemArray[7].ToString(),
                        Cancelada = nodos.Tables[0].Rows[i].ItemArray[8].ToString()
                     
    });
                }

                }
            }
            return CatalogosRegistros;
        }


        public int ObtieneNumRegistros(int idcase,int NoRows)
        {
            int numeroregistros = 0;

            using (var logic = new ProductosDAL(CadenaConexion))
            {
                DataSet nodos = logic.ObtieneNumRegistros(idcase, NoRows);

                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    numeroregistros = int.Parse(nodos.Tables[0].Rows[i].ItemArray[0].ToString());
                        
                }


            }
            return  numeroregistros;
            

        }


        public void Dispose()
        {
            GC.Collect();
        }
    }
}
