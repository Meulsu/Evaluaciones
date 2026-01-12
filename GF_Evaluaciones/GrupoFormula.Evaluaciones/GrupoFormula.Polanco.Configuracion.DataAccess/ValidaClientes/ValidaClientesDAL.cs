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
    public class ValidaClientesDAL : ConexionesBase, IDisposable
    {
        internal SqlCommand comando;
        public ValidaClientesDAL(string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        public DataSet ObtieneNumRegistrosValidaClientes(string NRows, string Estatus)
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
                    comando.CommandText = "dbo.SpNoActivaClientes";
                    comando.CommandType = CommandType.StoredProcedure;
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


        public DataSet ObtieneValidaClientesRegistros(int bloque, int NRows, string Estatus)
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
                    comando.CommandText = "dbo.ValidaClientes";
                    comando.CommandType = CommandType.StoredProcedure;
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



        /// <summary>
        /// /// Método que da de alta el usuario
        /// </summary>
        /// <param name="cliente">Objeto que contiene la información que se va a cambiar</param>
        /// <param name="opcion">Tipo de acción que se ejecuta con respecto al usuario (1=altas, 2=bajas, 3=edicion)</param>
        /// <returns>Valor numérico que indica las cantidad de registros afectados</returns>
        public int ValidaClientesEdita(ValidaClientesUIModel cliente, int opcion)
        {
            int resultado = 0;

            if (!base.Conectar())
            {
                Console.Error.WriteLine("Error en la conexión");
            }

            try
            {
                using (comando = base.CrearCommand())
                {
                    comando.CommandText = "spUpd_ActualizarDatosCliente";
                    comando.CommandType = CommandType.StoredProcedure;

                    comando.Parameters.Add("@IdCliente", SqlDbType.VarChar).Value = cliente.ID;
                    comando.Parameters.Add("@Calle", SqlDbType.VarChar).Value = cliente.Calle == null ? string.Empty : cliente.Calle;
                    comando.Parameters.Add("@NumeroExt", SqlDbType.VarChar).Value = cliente.NumeroExt == null ? string.Empty : cliente.NumeroExt;
                    comando.Parameters.Add("@NumeroInt", SqlDbType.VarChar).Value = cliente.NumeroInt == null ? string.Empty : cliente.NumeroInt;
                    comando.Parameters.Add("@Cp", SqlDbType.VarChar).Value = cliente.CP == null ? string.Empty : cliente.CP;
                    comando.Parameters.Add("@Colonia", SqlDbType.VarChar).Value = cliente.Colonia == null ? string.Empty : cliente.Colonia;
                    comando.Parameters.Add("@Delegacion", SqlDbType.VarChar).Value = cliente.DelegacionMunicipio == null ? string.Empty : cliente.DelegacionMunicipio;
                    comando.Parameters.Add("@Ciudad", SqlDbType.VarChar).Value = cliente.Ciudad == null ? string.Empty : cliente.Ciudad;
                    comando.Parameters.Add("@Estado", SqlDbType.VarChar).Value = cliente.Estado == null ? string.Empty : cliente.Estado;
                    comando.Parameters.Add("@Pais", SqlDbType.VarChar).Value = cliente.Pais == null ? string.Empty : cliente.Pais;
                    comando.Parameters.Add("@Option", SqlDbType.VarChar).Value = opcion;

                    resultado = comando.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return resultado;
        }

    }
}
