using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess
{
    public class ConexionesBase : IDisposable
    {
        private SqlConnection sqlConexion = null;
        public string CadenaConexion { get; internal set; }

        internal SqlTransaction TransaccionActiva = null;

        /// <summary>
        /// ConexionBase: Obtiene del Web.config el la cadena de conexion a la base de datos
        /// Autor: Alejandro Navarrete L.
        /// Fecha: 21/06/2017
        /// </summary>
        /// <param name="cadenaConexion">Valor de la cadena de conexion</param>
        public ConexionesBase(string cadenaConexion)
        {
            try
            {
                CadenaConexion = cadenaConexion;
            }
            catch (ConfigurationException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }
        }

        /// <summary>
        /// Conectar: Valida el estatus de la conexión activa y/o la crea
        /// Autor: Alejandro Navarrete L.
        /// Fecha: 21/06/2017
        /// </summary>
        /// <returns>Devuelve cierto o falso</returns>
        protected bool Conectar()
        {
            var boolResultado = false;

            if (sqlConexion != null && sqlConexion.State.Equals(ConnectionState.Open))
            {
                return true;
            }

            try
            {
                if (sqlConexion == null)
                {
                    sqlConexion = new SqlConnection();
                    sqlConexion.ConnectionString = CadenaConexion;
                }

                sqlConexion.Open();
                boolResultado = true;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                boolResultado = false;
            }

            return boolResultado;
        }

        /// <summary>
        /// CrearCommand: Crea la intancia del comando
        /// Autor: Alejandro Navarrete L.
        /// Fecha: 21/06/2017
        /// </summary>
        /// <returns>El objeto "Command" y toda su coleccion interna</returns>
        protected SqlCommand CrearCommand()
        {
            var comando = sqlConexion.CreateCommand();

            if (TransaccionActiva != null)
            {
                comando.Transaction = TransaccionActiva;
            }

            return comando;
        }

        /// <summary>
        /// Dispose: Método IDisposable que limpia las referencias de los objetos de 
        /// conexión de base de datos
        /// </summary>
        public void Dispose()
        {
            if (sqlConexion != null)
            {
                if (TransaccionActiva != null)
                {
                    TransaccionActiva.Dispose();
                }

                sqlConexion.Close();
                sqlConexion.Dispose();
            }
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Dispose: Método sobrecargado que invoca el heredado de IDispose
        /// </summary>
        /// <param name="disposing"></param>
        private void Dispose(bool disposing)
        {
            if (disposing)
            {
            }
        }

    }
}
