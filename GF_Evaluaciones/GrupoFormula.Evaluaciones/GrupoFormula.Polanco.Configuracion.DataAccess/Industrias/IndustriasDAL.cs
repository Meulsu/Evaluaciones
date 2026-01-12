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
   public class IndustriasDAL : ConexionesBase, IDisposable
    {
        internal SqlCommand comando;
        public IndustriasDAL(string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }
        public DataSet ObtieneIndustrias()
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
                    comando.CommandText = "dbo.SP_IndustriasPrincipalObtener";
                    comando.CommandType = CommandType.StoredProcedure;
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



        public DataSet ObtieneIndustriasRegistros(int Industrias)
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
                    comando.CommandText = "dbo.SP_SubIndustriasObtieneRegistros";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@idIndustrias", SqlDbType.SmallInt).Value = Industrias;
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



        public bool IndustriasGuardarRegisto(string Descripcion, int Estatus, string DescripcionEng, int CatalogoidH, int idCatalogo, int borrar, string Alias)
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
                    comando.CommandText = "dbo.SP_IndustriasGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@idCatalogoH", SqlDbType.SmallInt).Value = CatalogoidH;
                    comando.Parameters.Add("@Description", SqlDbType.NVarChar, 50).Value = Descripcion;
                    comando.Parameters.Add("@DescriptionEng", SqlDbType.NVarChar, 50).Value = DescripcionEng;
                    comando.Parameters.Add("@Estatus", SqlDbType.SmallInt).Value = Estatus;
                    comando.Parameters.Add("@IndustryGroups", SqlDbType.SmallInt).Value = idCatalogo;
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


        public bool SubIndustriasGuardarRegisto(string Descripcion, int Estatus, string DescripcionEng, int idSubindustrias, int idIndustrias, int borrar, string Alias)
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
                    comando.CommandText = "dbo.SP_SubIndustriasGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@idSubindustrias", SqlDbType.SmallInt).Value = idSubindustrias;
                    comando.Parameters.Add("@Description", SqlDbType.NVarChar, 50).Value = Descripcion;
                    comando.Parameters.Add("@DescriptionEng", SqlDbType.NVarChar, 50).Value = DescripcionEng;
                    comando.Parameters.Add("@Estatus", SqlDbType.SmallInt).Value = Estatus;
                    comando.Parameters.Add("@IndustryGroups", SqlDbType.SmallInt).Value = idIndustrias;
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

    }
}
