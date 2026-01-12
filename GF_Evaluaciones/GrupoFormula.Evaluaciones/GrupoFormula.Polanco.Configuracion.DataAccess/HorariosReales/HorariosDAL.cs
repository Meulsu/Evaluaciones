using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.HorariosReales
{
    public class HorariosDAL : ConexionesBase, IDisposable
    {

        public string Conexion { get; set; }
        public string Error { get; set; }

        internal SqlCommand comando;


        public HorariosDAL(string conexion) : base(conexion)
        {
            Conexion = conexion;

        }
        public DataTable ObtenerHorariosBitacora(int Id_BusinessUnit,DateTime From_Date, DateTime To_Date)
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
                    comando.CommandText = "SP_GFGetBitacoraAuditoria";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Id_BusinessUnit", SqlDbType.Int).Value = Id_BusinessUnit;
                    comando.Parameters.Add("@From_Date", SqlDbType.DateTime).Value = From_Date;
                    comando.Parameters.Add("@To_Date", SqlDbType.DateTime).Value = To_Date;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }
            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("SP_GFGetBitacoraAuditoria: " + ex.Message);
            }

            return dt;
        }

        public string HorariosCRUD(int Id_BusinessUnit, DateTime FechaIni, DateTime FechaFin, string UserId )
        {
            string error = string.Empty;
            string Result = string.Empty;

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
           
            }

            try
            {
                using (comando = CrearCommand())
                {
                    SqlParameter parameterOut = new SqlParameter();
                    comando.CommandText = "SP_GFAgregarHorarioBitacora";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Id_BusinessUnit", SqlDbType.SmallInt, 50).Value = Id_BusinessUnit;
                    comando.Parameters.Add("@FechaIni", SqlDbType.DateTime).Value = FechaIni;
                    comando.Parameters.Add("@FechaFin", SqlDbType.DateTime).Value = FechaFin;
                    comando.Parameters.Add("@UserId", SqlDbType.VarChar).Value = UserId;
                    //comando.ExecuteNonQuery();
                }

                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        {

                            Result = dr["Result"].ToString();

                        }

                    };
                }

                return Result;

            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("SP_GFAgregarHorarioBitacora: " + ex.Message);
                return Result;
            }

        }

    }
}
