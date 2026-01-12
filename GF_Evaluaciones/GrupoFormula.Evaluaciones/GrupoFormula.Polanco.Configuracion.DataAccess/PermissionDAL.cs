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
    public class PermissionDAL : ConexionesBase, IDisposable
    {
        public string Conexion { get; set; }
        public string Error { get; set; }

        internal SqlCommand comando;

        public PermissionDAL(string conexion) : base(conexion)
        {
            Conexion = conexion;
        }


        public List<Permissions> CargaPermisosPorRoles(int idRol)
        {
            Permissions Permisos;
            List<Permissions> _lstPermisos = new List<Permissions>();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {

                    comando.CommandText = "dbo.SP_SeguridadPermisosObtienePermisosPorRol";
                    comando.Parameters.Add("@RoleId", SqlDbType.SmallInt, 30).Value = idRol;
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.CommandTimeout = 600;
                }
                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Permisos = new Permissions
                        {
                            PermissionId = Convert.ToInt16(dr["PermissionId"].ToString()),
                            ModuleId =Convert.ToInt16(dr["ModuleId"].ToString()),
                            LongDescription = dr["LongDescription"].ToString(),
                            DescriptionModulo = dr["Modulo"].ToString(),
                        };

                        _lstPermisos.Add(Permisos);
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

            return _lstPermisos;
        }


        public DataSet CargaPermisosPorModulo(int idModulo)
        {

            DataSet DS = new DataSet();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
                return null;
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.SP_SeguridadPermisosObtienePermisosPorModulo";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@ModuleId", SqlDbType.Int).Value = idModulo;
                    comando.Parameters.Add("@errormsg", SqlDbType.VarChar, 1000).Value = 1;
                    comando.Parameters["@errormsg"].Direction = ParameterDirection.Output;
                    comando.CommandTimeout = 600;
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



        public List<Permissions> CargaPermisosTodos()
        {
            Permissions Permisos;
            List<Permissions> _lstPermisos = new List<Permissions>();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {

                    comando.CommandText = "dbo.SP_SeguridadPermisosObtiene";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.CommandTimeout = 600;
                }
                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Permisos = new Permissions
                        {
                            PermissionId = Convert.ToInt16(dr["PermissionId"].ToString()),
                            ModuleId = Convert.ToInt16(dr["ModuleId"].ToString()),
                            LongDescription = dr["LongDescription"].ToString(),
                            DescriptionModulo = dr["Modulo"].ToString(),
                            Description=dr["Description"].ToString(),
                        };

                        _lstPermisos.Add(Permisos);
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

            return _lstPermisos;
        }


        public bool AsignaPermisosARol(string idRol, string idsPermissions, string Userid)
        {
            if (string.IsNullOrEmpty(idRol))
            {
                Error = "El id del Rol no puede venir nulo o vacio. ";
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
                    comando.CommandText = "dbo.SP_SeguridadPermisosRolesGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@RoleId", SqlDbType.SmallInt, 30).Value = Int16.Parse(idRol);
                    comando.Parameters.Add("@PermissionId", SqlDbType.NVarChar).Value = string.IsNullOrEmpty(idsPermissions) ? "" : idsPermissions;
                    comando.Parameters.Add("@UserUpdate", SqlDbType.NVarChar, 30).Value = Userid;
                    comando.Parameters.Add("@Option", SqlDbType.Int, 50).Value = 1;
                    comando.Parameters.Add("@errormsg", SqlDbType.VarChar, 1000).Value = 1;
                    comando.Parameters["@errormsg"].Direction = ParameterDirection.Output;
                }
                int rowsAffected = comando.ExecuteNonQuery();
                if (!string.IsNullOrEmpty(comando.Parameters["@errormsg"].Value.ToString()))
                {
                    Error = comando.Parameters["@errormsg"].Value.ToString();
                    return false;
                }
                return true;
            }
            catch (SqlException ex)
            {
                Error = ex.Message;
                return false;
            }
        }

    }
}
