using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.Cortes
{
    public class CortesDAL : ConexionesBase, IDisposable
    {

        public string Conexion { get; set; }
        public string Error { get; set; }

        internal SqlCommand comando;
        public CortesDAL(string conexion) : base(conexion)
        {
            Conexion = conexion;
        }

        public DataTable ObtenerCortes(int Id_BusinessUnit, int Id_Radio, DateTime FechaIni, DateTime FechaFin, string Estatus)
        {
            DataTable dt = new DataTable();
            if (!Conectar())
            {
                Console.Error.WriteLine("Error de Conexión.");
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "sp_GFGetCortes";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Id_BusinessUnit", SqlDbType.Int).Value = Id_BusinessUnit;
                    comando.Parameters.Add("@Id_Radio", SqlDbType.Int).Value = Id_Radio;
                    comando.Parameters.Add("@Fecha_Ini", SqlDbType.DateTime).Value = FechaIni;
                    comando.Parameters.Add("@Fecha_Fin", SqlDbType.DateTime).Value = FechaFin;
                    comando.Parameters.Add("@Estatus", SqlDbType.VarChar).Value = Estatus;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }
            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("sp_GFGetCortes: " + ex.Message);
            }

            return dt;
        }


        public bool CortesCRUD(int Id_BusinessUnit, int Id_Radio, string Descripcion,DateTime Fecha, TimeSpan HoraInicio, TimeSpan HoraFinal,string UserId)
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
                    comando.CommandText = "sp_GFAgregarCortesSpots";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Id_BusinessUnit", SqlDbType.SmallInt, 50).Value = Id_BusinessUnit;
                    comando.Parameters.Add("@Id_Radio", SqlDbType.SmallInt, 50).Value = Id_Radio;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 250).Value = Descripcion;
                    comando.Parameters.Add("@Fecha", SqlDbType.SmallDateTime).Value = Fecha;
                    comando.Parameters.Add("@HoraInicio", SqlDbType.Time).Value = HoraInicio;
                    comando.Parameters.Add("@HoraFinal", SqlDbType.Time).Value = HoraFinal;
                    comando.Parameters.Add("@UserId", SqlDbType.VarChar, 50).Value = UserId;
                    comando.ExecuteNonQuery();
                }

                return true;


            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("sp_GFAgregarCortesSpots: " + ex.Message);
                return false;
            }

        }
    }
}
