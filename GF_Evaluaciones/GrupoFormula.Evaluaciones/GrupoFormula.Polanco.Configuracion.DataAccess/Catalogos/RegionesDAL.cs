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
   public class RegionesDAL: ConexionesBase , IDisposable
    {
        #region Variables y Propiedades
        internal SqlCommand comando;
        #endregion

        #region Constructor
        public RegionesDAL(string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;

        }
        #endregion

        public List<Regiones> RegionesObtener()
        {
            Regiones Regiones;
            List<Regiones> _LstRegiones = new List<Regiones>();
            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando= CrearCommand())
                {
                    comando.CommandText = "SP_CatalogoRegionesObtener";
                    comando.CommandType = CommandType.StoredProcedure;

                };

                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Regiones = new Regiones
                        {
                            RegionId = int.Parse(dr["RegionId"].ToString()),
                            Description = dr["Description"].ToString(),
                           
                        };

                        _LstRegiones.Add(Regiones);

                    };
                }

            }
            catch (Exception ex )
            {

                Console.Error.WriteLine(ex.Message);
            }

            return _LstRegiones;
        }

        public bool RegionesCRUD(int RegionId, string Description, int Accion)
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
                    comando.CommandText = "SP_CatalogoRegionesGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value= Accion;
                    comando.Parameters.Add("@RegionId", SqlDbType.SmallInt, 50).Value = RegionId;
                    comando.Parameters.Add("@Description", SqlDbType.Char, 30).Value = Description;
                    comando.ExecuteNonQuery();
                }

                return true;


            }
            catch (SqlException ex )
            {

                Console.Error.WriteLine("SP_CatalogoRegionesGuardar_Borrar: " + ex.Message);
                return false;
            }

        }

    }
}
