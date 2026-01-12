using GrupoFormula.Polanco.Configuracion.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess
{
   public class ProductosDAL : ConexionesBase, IDisposable
    {

        internal SqlCommand comando;
        public ProductosDAL(string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }
        public DataSet ObtieneProductos()
        {
            DataSet DS = new DataSet();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.SP_CatalogoPrincipalObtener";
                    comando.CommandType = CommandType.StoredProcedure;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(DS);
                }

                
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return DS;
        }


        public DataSet ObtieneCombosSP(int idcase,int idcompania, int numRows, int bloque)
        {
            DataSet DS = new DataSet();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.CATFILTRO";

                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@idOPC", SqlDbType.SmallInt).Value = idcase;
                    comando.Parameters.Add("@idCompany", SqlDbType.SmallInt).Value = idcompania;
                    comando.Parameters.Add("@TamañoBloque", SqlDbType.SmallInt).Value = numRows;
                    comando.Parameters.Add("@NumeroBloque", SqlDbType.SmallInt).Value = bloque;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(DS);
                }


            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return DS;
        }

        public DataSet ObtieneProductosRegistros(int idencabezado)
        {
            DataSet DS = new DataSet();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.Requisiciones";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@idencabezado", SqlDbType.SmallInt).Value = idencabezado;

                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(DS);
                }

              
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return DS;
        }



        public DataSet ObtieneegresosRegistros(string from, string to, string idproveedor, string idrequisitor, string idtipodocumento, int idcompania, string num_requisicion,int bloque, int NRows,string Estatus)
        {
            DataSet DS = new DataSet();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.Requisiciones";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@DFecIni", SqlDbType.VarChar).Value = from ;
                    comando.Parameters.Add("@DFecFin", SqlDbType.VarChar).Value = to;
                    comando.Parameters.Add("@IdProveedor", SqlDbType.VarChar).Value = idproveedor;
                    comando.Parameters.Add("@IdRequisitor", SqlDbType.VarChar).Value = idrequisitor;
                    comando.Parameters.Add("@IdTipDoc", SqlDbType.SmallInt).Value = idtipodocumento;
                    comando.Parameters.Add("@IdCompania", SqlDbType.SmallInt).Value = idcompania;
                    comando.Parameters.Add("@NoRequisicion", SqlDbType.SmallInt).Value = num_requisicion;
                    comando.Parameters.Add("@NumeroBloque", SqlDbType.VarChar).Value = bloque;

                    comando.Parameters.Add("@TamañoBloque", SqlDbType.VarChar).Value = NRows;
                    comando.Parameters.Add("@Estatus", SqlDbType.VarChar).Value = Estatus;
                    
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(DS);
                }


            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return DS;
        }

        public DataSet ObtienerNumEgresosRegistros(string from, string to, string idproveedor, string idrequisitor, string idtipodocumento, int idcompania, string num_requisicion, int NRows,string Estatus)
        {
            DataSet DS = new DataSet();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.SPNoPagRequi";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@DFecIni", SqlDbType.VarChar).Value = from;
                    comando.Parameters.Add("@DFecFin", SqlDbType.VarChar).Value = to;
                    comando.Parameters.Add("@IdProveedor", SqlDbType.VarChar).Value = idproveedor;
                    comando.Parameters.Add("@IdRequisitor", SqlDbType.VarChar).Value = idrequisitor;
                    comando.Parameters.Add("@IdTipDoc", SqlDbType.SmallInt).Value = idtipodocumento;
                    comando.Parameters.Add("@IdCompania", SqlDbType.SmallInt).Value = idcompania;
                    comando.Parameters.Add("@NoRequisicion", SqlDbType.SmallInt).Value = num_requisicion;
                    comando.Parameters.Add("@NoRows", SqlDbType.VarChar).Value = NRows;
                    comando.Parameters.Add("@Estatus", SqlDbType.VarChar).Value = Estatus;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(DS);
                }


            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return DS;
        }



        public DataSet ObtieneNumRegistros(int idcase,int NoRows)
        {
            DataSet DS = new DataSet();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    if (idcase==2)
                    {
                        comando.CommandText = "dbo.SPNoPagProv";
                    }
                    else
                    {

                        comando.CommandText = "dbo.SPNoPagRequisitor";

                    }

                    
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NoRows", SqlDbType.VarChar).Value = NoRows;
                

                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(DS);
                }


            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return DS;
        }


        public DataSet ObtieneegresosDetalle( int idrequisicion = 0)
        {
            DataSet DS = new DataSet();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.SP_EgresosObtieneDetalle";
                    comando.CommandType = CommandType.StoredProcedure;
                     comando.Parameters.Add("@idcompania", SqlDbType.SmallInt).Value = idrequisicion;


                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(DS);
                }


            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return DS;
        }



        public DataSet ObtieneSubProductosRegistros(int idProductoH,int idProductoEncH)
        {
            DataSet DS = new DataSet();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.SP_SubProductosObtieneRegistros";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@idProductoH", SqlDbType.SmallInt).Value = idProductoH;
                    comando.Parameters.Add("@idProductoEncH", SqlDbType.SmallInt).Value = idProductoEncH;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(DS);
                }

                //using (SqlDataReader dr = comando.ExecuteReader())
                //{
                //    listaGrupoMenu = new List<GrupoMenu>();

                //    while (dr.Read())
                //    {
                //        //grupoMenu = new GrupoMenu()
                //        //{
                //        //    IdGrupoMenu = int.Parse(dr["IdGrupoMenu"].ToString()),
                //        //    Nombre = dr["IdGrupoMenu"].ToString(),
                //        //    Predeterminado = int.Parse(dr["IdGrupoMenu"].ToString())
                //        //}


                //    }
                //}
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return DS;
        }


        public DataSet ObtieneSubRequisicionesRegistros(int IdRequisicion)
        {
            DataSet DS = new DataSet();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.DetRequisiciones";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@IdRequisicion", SqlDbType.SmallInt).Value = IdRequisicion;
                   
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(DS);
                }

                //using (SqlDataReader dr = comando.ExecuteReader())
                //{
                //    listaGrupoMenu = new List<GrupoMenu>();

                //    while (dr.Read())
                //    {
                //        //grupoMenu = new GrupoMenu()
                //        //{
                //        //    IdGrupoMenu = int.Parse(dr["IdGrupoMenu"].ToString()),
                //        //    Nombre = dr["IdGrupoMenu"].ToString(),
                //        //    Predeterminado = int.Parse(dr["IdGrupoMenu"].ToString())
                //        //}


                //    }
                //}
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return DS;
        }

        public bool ProductoGuardarRegisto(string Descripcion, int Estatus, string DescripcionEng, int ProductoEncidH, int ProductoId, int borrar, string Alias)
        {


            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
                return false;
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.SP_ProductoGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@ProductoEncidH", SqlDbType.SmallInt).Value = ProductoEncidH;
                    comando.Parameters.Add("@Description", SqlDbType.NVarChar, 50).Value = Descripcion;
                    comando.Parameters.Add("@DescriptionEng", SqlDbType.NVarChar, 50).Value = DescripcionEng;
                    comando.Parameters.Add("@Estatus", SqlDbType.SmallInt).Value = Estatus;
                    comando.Parameters.Add("@ProductoId", SqlDbType.SmallInt).Value = ProductoId;
                    comando.Parameters.Add("@Borrar", SqlDbType.SmallInt).Value = borrar;
                    comando.Parameters.Add("@Alias", SqlDbType.NVarChar, 15).Value = Alias;

                    comando.ExecuteNonQuery();
                }



                return true;
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
                return false;
            }


        }


        public bool SubProductosGuardarRegisto(string Descripcion, int Estatus, string DescripcionEng, int idSubproductos, int idProductoH, int borrar, string Alias,int idProductoEncH)
        {


            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
                return false;
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.SP_SubProductosGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@idSubproductos", SqlDbType.SmallInt).Value = idSubproductos;
                    comando.Parameters.Add("@Description", SqlDbType.NVarChar, 50).Value = Descripcion;
                    comando.Parameters.Add("@DescriptionEng", SqlDbType.NVarChar, 50).Value = DescripcionEng;
                    comando.Parameters.Add("@Estatus", SqlDbType.SmallInt).Value = Estatus;
                    comando.Parameters.Add("@idProductoH", SqlDbType.SmallInt).Value = idProductoH;
                    comando.Parameters.Add("@Borrar", SqlDbType.SmallInt).Value = borrar;
                    comando.Parameters.Add("@Alias", SqlDbType.NVarChar, 15).Value = Alias;
                    comando.Parameters.Add("@idProductoEncH", SqlDbType.SmallInt).Value = idProductoEncH;
                    comando.ExecuteNonQuery();
                }



                return true;
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
                return false;
            }


        }



        public DataSet ObtieneSAPRegistros(int idrequisicion,int idcompania)
        {
            DataSet DS = new DataSet();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.RequiSAP";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@IdRequisicion", SqlDbType.SmallInt).Value = idrequisicion;
                    comando.Parameters.Add("@IdCompania", SqlDbType.SmallInt).Value = idcompania;
                    
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(DS);
                }


            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return DS;
        }


        public DataSet ObtieneWBIMPORTRegistros(int idcompania, int num_requisitor)
        {
            DataSet DS = new DataSet();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.ReqPropPagSet";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@IdCompania", SqlDbType.SmallInt).Value = idcompania;
                    comando.Parameters.Add("@IdRequisicion", SqlDbType.SmallInt).Value = num_requisitor;

                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(DS);
                }


            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return DS;
        }


        public DataSet ObtieneAUTORIZADORESRegistros(string num_requisicion)
        {
            DataSet DS = new DataSet();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.Autorizadores";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@idRequisicion", SqlDbType.SmallInt).Value = num_requisicion;

                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(DS);
                }


            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return DS;
        }

        public DataSet ObtieneWBEXPORTRegistros(int idcompania,int  num_requisitor)
        {
            DataSet DS = new DataSet();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.ReqPagosSET";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@IdCompania", SqlDbType.SmallInt).Value = idcompania;
                    comando.Parameters.Add("@IdRequisicion", SqlDbType.SmallInt).Value = num_requisitor;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(DS);
                }


            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return DS;
        }

    }
}
