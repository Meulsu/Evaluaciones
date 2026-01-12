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
    public class MenuDAL : ConexionesBase, IDisposable
    {

        public string Conexion { get; set; }
        public string Error { get; set; }

        internal SqlCommand comando;

        //List<GrupoMenu> listaGrupoMenu = null;
        //List<ModuloGrupo> listaModuloGrupo = null;
        //List<ProcesoModulo> listaProcesoModulo = null;

        /// <summary>
        /// MenuDAL: Constructor que obtiene la cadena de conexión y las transmite a través de las capas.
        /// </summary>
        /// <param name="cadenaConexion">Variable en la que se guarda el valor de la cadena de conexión</param>
        public MenuDAL(string conexion) : base(conexion)
        {
            Conexion = conexion;
        }


        /// <summary>
        /// ObtieneElementosMenu: Obtiene los elementos del menú
        /// </summary>
        /// <returns>Los objetos colección que contienen los diferenes objetos del menú</returns>
        public DataSet ObtieneElementosMenu(string idioma, string idUsuario,int idApp)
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
                    comando.CommandText = "dbo.SP_MenuObtieneNodos";
                    comando.CommandType = CommandType.StoredProcedure;

                    comando.Parameters.Add("@Idioma", SqlDbType.VarChar).Value = idioma;
                    comando.Parameters.Add("@IdUsuario", SqlDbType.VarChar).Value = idUsuario;
                    comando.Parameters.Add("@IdCatalogoSistema", SqlDbType.Int).Value = idApp;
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


    }
}
