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
  public  class TransmisionDAL : ConexionesBase, IDisposable
    {
        internal SqlCommand comando;
        //List<GrupoMenu> listaGrupoMenu = null;
        //List<ModuloGrupo> listaModuloGrupo = null;
        //List<ProcesoModulo> listaProcesoModulo = null;

        /// <summary>
        /// MenuDAL: Constructor que obtiene la cadena de conexión y las transmite a través de las capas.
        /// </summary>
        /// <param name="cadenaConexion">Variable en la que se guarda el valor de la cadena de conexión</param>
        public TransmisionDAL(string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        /// <summary>
        /// ObtieneElementosMenu: Obtiene los elementos del menú
        /// </summary>
        /// <returns>Los objetos colección que contienen los diferenes objetos del menú</returns>
        public DataSet ObtieneTransmision()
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
                    comando.CommandText = "dbo.SP_TransmisionObtieneRegistros";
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


        public bool TransmisionGuardarRegisto(string Descripcion, int Estatus, string DescripcionEng, int CatalogoidH, int idTransmision, int borrar, string Alias,bool Billable,string Tipo)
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
                    comando.CommandText = "dbo.SP_TransmisionGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Description", SqlDbType.NVarChar, 50).Value = Descripcion;
                    comando.Parameters.Add("@DescriptionEng", SqlDbType.NVarChar, 50).Value = DescripcionEng;
                    comando.Parameters.Add("@Estatus", SqlDbType.SmallInt).Value = Estatus;
                    comando.Parameters.Add("@idTransmision", SqlDbType.SmallInt).Value = idTransmision;
                    comando.Parameters.Add("@Borrar", SqlDbType.SmallInt).Value = borrar;
                    comando.Parameters.Add("@Alias", SqlDbType.NVarChar, 15).Value = Alias;
                    comando.Parameters.Add("@Billable", SqlDbType.Bit).Value = Billable;
                    comando.Parameters.Add("@Types", SqlDbType.SmallInt).Value = Tipo;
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
