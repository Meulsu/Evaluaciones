using GrupoFormula.Polanco.Configuracion.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.Catalogos
{
    public class ContenedoresDAL : ConexionesBase, IDisposable
    {
        #region Variables y Propiedades
        internal SqlCommand comando;
        #endregion

        #region Constructor
        public ContenedoresDAL(string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;

        }
        #endregion

        public List<ContenedorEnt> ContendorObtener(int accion)
        {
            ContenedorEnt Contenedor;
            List<ContenedorEnt> _LstContenedores = new List<ContenedorEnt>();
            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "SP_CatalogoContenedoresObtener";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = accion;

                };

                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Contenedor = new ContenedorEnt
                        {
                            Id_Contenedor = int.Parse(dr["Id_Contenedor"].ToString()),
                            Descripcion = dr["Descripcion"].ToString(),
                            Active = bool.Parse(dr["Active"].ToString()),
                            Active_Descripcion =dr["ActiveDes"].ToString(),

                        };

                        _LstContenedores.Add(Contenedor);

                    };
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return _LstContenedores;
        }

        public bool ContenedoresCRUD(int Id_Contenedor, string Descripcion, int Accion, bool Active)
        {
            string error = string.Empty;

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
                return false;
            }

            try
            {
                using (comando = CrearCommand())
                {
                    SqlParameter parameterOut = new SqlParameter();
                    comando.CommandText = "SP_CatalogoContenedoresGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Accion;
                    comando.Parameters.Add("@Id_Contenedor", SqlDbType.SmallInt, 50).Value = Id_Contenedor;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 100).Value = Descripcion;
                    comando.Parameters.Add("@Active", SqlDbType.Bit).Value = Active;
                    comando.ExecuteNonQuery();
                }

                return true;


            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("SP_CatalogoContenedoresGuardar_Borrar: " + ex.Message);
                return false;
            }

        }

    }
}
