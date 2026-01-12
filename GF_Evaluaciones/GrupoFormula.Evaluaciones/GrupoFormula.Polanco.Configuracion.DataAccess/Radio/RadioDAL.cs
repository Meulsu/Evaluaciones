using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.Radio
{
    public class RadioDAL : ConexionesBase, IDisposable
    {
        #region Variables y Propiedades
        internal SqlCommand comando;
        #endregion
        public RadioDAL(string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }


        public DataTable ObtenerRadio(int Id_BusinessUnit)
        {
            DataTable dt = new DataTable();
            if (!Conectar())
            {
                Console.Error.WriteLine("Error de Conexión");
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "SP_GetRadioById_BusinessUnit";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Id_BusinessUnit", SqlDbType.Int).Value = Id_BusinessUnit;
                };

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }

            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("SP_GetById_BusinessUnit: " + ex.Message);
            }

            return dt;

        }

    }
}
