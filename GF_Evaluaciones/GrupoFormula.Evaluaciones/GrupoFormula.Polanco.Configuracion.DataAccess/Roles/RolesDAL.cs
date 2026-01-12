using GrupoFormula.Polanco.Configuracion.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.Roles
{
    public class RolesDAL : ConexionesBase, IDisposable
    {
        public string Conexion { get; set; }
        public string Error { get; set; }

        internal SqlCommand comando;

        /// <summary>
        /// Constructor que hereda del objeto ConexionesBase para inicializar cadena de conexión
        /// </summary>
        /// <param name="conexion"></param>
        public RolesDAL(string conexion) : base(conexion)
        {
            Conexion = conexion;
        }

        /// <summary>
        /// Método que obtiene el catálogo de Roles sin importar algún parámetro como id del usuario o permiso.
        /// </summary>
        /// <param name="idioma"></param>
        /// <param name="catalogoSistema"></param>
        /// <returns></returns>
        public List<RolesEnt> ObtieneRoles()
        {
            RolesEnt Roles;
            List<RolesEnt> _lstRoles = new List<RolesEnt>();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {

                    comando.CommandText = "dbo.SP_SeguridadRolesObtieneCatalogo";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.CommandTimeout = 600;
                }
                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Roles = new RolesEnt
                        {
                            RoleId = int.Parse(dr["Id"].ToString()),
                            Description = dr["Description"].ToString(),
                            Comments = dr["Comments"].ToString(),
                            Menu = dr["Menu"].ToString(),
                            SystemCatalogID = int.Parse(dr["SystemCatalogID"].ToString()),
                        };

                        _lstRoles.Add(Roles);
                    };
                }


            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }
            finally
            {
                Dispose();
            }

            return _lstRoles;
        }

        /// <summary>
        /// carga la información de un Rol con base al id enviado.
        /// </summary>
        /// <param name="idRol">Identificador del rol</param>
        /// <returns></returns>
        public List<RolesEnt> CargaInfoRol(int idRol)
        {
            RolesEnt Roles;
            List<RolesEnt> _lstRoles = new List<RolesEnt>();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {

                    comando.CommandText = "dbo.SP_SeguridadRolesObtieneInfoRol";
                    comando.Parameters.Add("@RoleId", SqlDbType.SmallInt, 30).Value = idRol;
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.CommandTimeout = 600;
                }
                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Roles = new RolesEnt
                        {
                            RoleId = int.Parse(dr["Id"].ToString()),
                            Description = dr["Description"].ToString(),
                            Comments = dr["Comments"].ToString(),
                            Menu = dr["Menu"].ToString(),
                            SystemCatalogID = int.Parse(dr["SystemCatalogID"].ToString()),
                        };

                        _lstRoles.Add(Roles);
                    };
                }


            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }
            finally
            {
                Dispose();
            }

            return _lstRoles;
        }

        /// <summary>
        /// Método para actualizar la información de un registro con base a su Id.
        /// </summary>
        /// <param name="description">Se puede considerar como el nombre del Rol.</param>
        /// <param name="comments">Descripción o características principales del Rol.</param>
        /// <param name="menu"></param>
        /// <param name="systemCatalog"></param>
        /// <param name="opcion">Opción a Insertar-1 ejecutar. 2.-Borrar. 3.-Actualizar</param>
        /// <returns></returns>
        public bool RolesCRUD(int idRol, string description, string comments, string menu, int systemCatalog, int opcion)
        {
            try
            {
                if (!Conectar())
                {
                    Console.Error.WriteLine("Error de conexión");
                    return false;
                }

                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.SP_SeguridadRolesGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@RoleId", SqlDbType.SmallInt, 30).Value = idRol;
                    comando.Parameters.Add("@Description", SqlDbType.NVarChar, 30).Value = string.IsNullOrEmpty(description) ? "" : description;
                    comando.Parameters.Add("@Comments", SqlDbType.NVarChar, 100).Value = string.IsNullOrEmpty(comments) ? "" : comments;
                    comando.Parameters.Add("@SystemCatalogId", SqlDbType.Int, 50).Value = systemCatalog;
                    comando.Parameters.Add("@Menu", SqlDbType.Xml, 50).Value = string.IsNullOrEmpty(menu) ? "" : menu;

                    comando.Parameters.Add("@Option", SqlDbType.Int, 50).Value = opcion;
                    comando.ExecuteNonQuery();
                }
                return true;
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Dispose();
            }
        }


        public bool guardaRolesUsuario(string UserId, string idsRoles)
        {
            if (string.IsNullOrEmpty(UserId))
            {
                Error = "El id del Usuario no puede venir nulo o vacio. ";
                return false;
            }

            try
            {
                if (!Conectar())
                {
                    Console.Error.WriteLine("Error de conexión");
                    return false;
                }

                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.SP_SeguridadRolesUsuariosGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@UserId", SqlDbType.VarChar, 30).Value = UserId;
                    comando.Parameters.Add("@RolesId", SqlDbType.NVarChar, 100).Value = string.IsNullOrEmpty(idsRoles) ? "" : idsRoles;
                    comando.Parameters.Add("@Option", SqlDbType.Int, 50).Value = 1;
                    comando.Parameters.Add("@errormsg", SqlDbType.VarChar, 1000).Value = string.Empty;
                    comando.Parameters["@errormsg"].Direction = ParameterDirection.Output;

                    int resultado = comando.ExecuteNonQuery();
                    if (resultado < 1)
                    {
                        Error = comando.Parameters["@errormsg"].Value.ToString();
                        return false;
                    }
                    return true;
                }
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine(ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Carga todos los módulos existentes en el sistema.
        /// </summary>
        /// <returns></returns>
        public DataSet cargaModulosTodos()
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

                    comando.CommandText = "dbo.SP_SeguridadPermisosCargaModulos";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.CommandTimeout = 600;

                    comando.Parameters.Add("@errormsg", SqlDbType.VarChar, 1000).Value = string.Empty;
                    comando.Parameters["@errormsg"].Direction = ParameterDirection.Output;

                }
                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = comando;
                    if (adapter.Fill(DS) < 0)
                    {
                        Error = comando.Parameters["@errormsg"].Value.ToString();
                    }
                }

            }
            catch (SqlException ex)
            {
                Error = ex.Message;
            }
            finally
            {
                Dispose();
            }

            return DS;
        }

    }
}
