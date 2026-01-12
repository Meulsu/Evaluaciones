using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.Testigos
{
    public class TestigosDAL : ConexionesBase, IDisposable
    {
        public string Conexion { get; set; }
        public string Error { get; set; }

        internal SqlCommand comando;

        public TestigosDAL(string conexion) : base(conexion)
        {
            Conexion = conexion;
        }

        public DataTable ObtenerTestigos(int Id_BusinessUnit, int Id_Radio, int Id_Order, int Id_Client, int Id_Contract,int Id_Material, DateTime From_Date,DateTime To_Date, string Estatus,string Cte_Reference)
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
                    comando.CommandText = "sp_GFHorariosReales";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Id_BusinessUnit", SqlDbType.Int).Value = Id_BusinessUnit;
                    comando.Parameters.Add("@Id_Radio", SqlDbType.Int).Value = Id_Radio;
                    comando.Parameters.Add("@Id_Contract", SqlDbType.Int).Value = Id_Contract;
                    comando.Parameters.Add("@Id_Order", SqlDbType.Int).Value = Id_Order;
                    comando.Parameters.Add("@Id_Client", SqlDbType.Int).Value = Id_Client;
                    comando.Parameters.Add("@Id_Material", SqlDbType.Int).Value = Id_Material;
                    comando.Parameters.Add("@From_Date", SqlDbType.DateTime).Value = From_Date;
                    comando.Parameters.Add("@To_Date", SqlDbType.DateTime).Value = To_Date;
                    comando.Parameters.Add("@Estatus", SqlDbType.VarChar).Value = Estatus;
                    comando.Parameters.Add("@Cte_Reference", SqlDbType.VarChar).Value = Cte_Reference;
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    adapter.Fill(dt);
                }
            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("sp_GFHorariosReales: " + ex.Message);
            }

            return dt;
        }


        public bool SpotsDetalleCRUD(int Id_BusinessUnit, int Id_Radio, int Id_Contract, int Id_Order, int Id_Client,int Id_Material,DateTime From_Date, DateTime To_Date, string UserId, string Spots)
        {
            if (!Conectar())
            {
                Console.Error.WriteLine("Error de Conexión");
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "SP_GFSpotsDetailAdd";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Id_BusinessUnit", SqlDbType.Int).Value = Id_BusinessUnit;
                    comando.Parameters.Add("@Id_Radio", SqlDbType.Int).Value = Id_Radio;
                    comando.Parameters.Add("@Id_Contract", SqlDbType.Int).Value = Id_Contract;
                    comando.Parameters.Add("@Id_Order", SqlDbType.Int).Value = Id_Order;
                    comando.Parameters.Add("@Id_Client", SqlDbType.Int).Value = Id_Client;
                    comando.Parameters.Add("@Id_Material", SqlDbType.Int).Value = Id_Material;
                    comando.Parameters.Add("@From_Date", SqlDbType.DateTime).Value = From_Date;
                    comando.Parameters.Add("@To_Date", SqlDbType.DateTime).Value = To_Date;
                    comando.Parameters.Add("@Id_Usuario", SqlDbType.VarChar, 30).Value = UserId;
                    comando.Parameters.Add("@Spots", SqlDbType.NVarChar).Value = Spots;
                    comando.ExecuteNonQuery();
                }

                return true;
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine("SP_SpotsDetailAdd: " + ex.Message);
                return false;
            }

        }


    }
}
