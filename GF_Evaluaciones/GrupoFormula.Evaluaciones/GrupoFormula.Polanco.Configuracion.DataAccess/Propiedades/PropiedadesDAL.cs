using GrupoFormula.Polanco.Configuracion.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.Propiedades
{
    public class PropiedadesDAL : ConexionesBase, IDisposable
    {
        #region Variables y Propiedades
        internal SqlCommand comando;
        #endregion

        #region Constructor
        public PropiedadesDAL(string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }
        #endregion

        public List<PropiedadesEnt> PropiedadesObtener()
        {
            PropiedadesEnt Propiedad;
            List<PropiedadesEnt> _LstPropiedad = new List<PropiedadesEnt>();
            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "SP_PropiedadesObtener";
                    comando.CommandType = CommandType.StoredProcedure;

                };

                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Propiedad = new PropiedadesEnt
                        {
                            IdPropiedad = int.Parse(dr["Id_Propiedad"].ToString()),
                            Description = dr["Descripcion"].ToString(),
                            Audio = bool.Parse(dr["Audio"].ToString()),
                            Video = bool.Parse(dr["Video"].ToString()),
                            Imagen =bool.Parse(dr["Imagen"].ToString()),
                            Pdf = bool.Parse(dr["Pdf"].ToString()),
                            Alerta = bool.Parse(dr["Alerta"].ToString()),
                            Activo = bool.Parse(dr["Activo"].ToString()),
                            ActiveDes = dr["ActiveDes"].ToString(),
                            Texto= bool.Parse(dr["Texto"].ToString()),
                        };

                        _LstPropiedad.Add(Propiedad);

                    };
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return _LstPropiedad;


        }


        public bool PropiedadesCRUD(int IdPropiedad, string Description, int Accion, bool Audio, bool Video, bool Imagen, bool Pdf, bool Alerta, bool Activo, bool Texto)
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
                    comando.CommandText = "SP_PropiedadesGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Accion;
                    comando.Parameters.Add("@Id_Propiedad", SqlDbType.SmallInt, 50).Value = IdPropiedad;
                    comando.Parameters.Add("@Description", SqlDbType.Char, 200).Value = Description;
                    comando.Parameters.Add("@Audio", SqlDbType.Bit).Value = Audio;
                    comando.Parameters.Add("@Video", SqlDbType.Bit).Value = Video;
                    comando.Parameters.Add("@Imagen", SqlDbType.Bit).Value = Imagen;
                    comando.Parameters.Add("@Pdf", SqlDbType.Bit).Value = Pdf;
                    comando.Parameters.Add("@Alerta", SqlDbType.Bit).Value = Alerta;
                    comando.Parameters.Add("@Activo", SqlDbType.Bit).Value = Activo;
                    comando.Parameters.Add("@Texto", SqlDbType.Bit).Value = Texto;
                    comando.ExecuteNonQuery();
                }

                return true;


            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("SP_PropiedadesGuardar_Borrar: " + ex.Message);
                return false;
            }

        }



        public List<PropiedadesEnt> PropiedadesPorElementoObtener(int id_Elemento)
        {
            PropiedadesEnt Propiedad;
            List<PropiedadesEnt> _LstPropiedad = new List<PropiedadesEnt>();
            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "sp_Propiedades_Elementos_Obtener";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Id_Elemento", SqlDbType.SmallInt, 50).Value = id_Elemento;
                };

                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Propiedad = new PropiedadesEnt
                        {
                            IdPropiedad = int.Parse(dr["Id_Propiedad"].ToString()),
                            Description = dr["Descripcion"].ToString(),
                            Audio = bool.Parse(dr["Audio"].ToString()),
                            Activo = bool.Parse(dr["Activo"].ToString()),
                            Video = bool.Parse(dr["Video"].ToString()),
                            Imagen = bool.Parse(dr["Imagen"].ToString()),
                            Pdf = bool.Parse(dr["Pdf"].ToString()),
                            Alerta = bool.Parse(dr["Alerta"].ToString()),
                        };

                        _LstPropiedad.Add(Propiedad);

                    };
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return _LstPropiedad;


        }



        public bool SubPropiedadesCRUD(int id_Elemento, int IdPropiedad, int Action)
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
                    comando.CommandText = "sp_AgregarEditarPropiedades";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Id_Elemento", SqlDbType.SmallInt, 50).Value = id_Elemento;
                    comando.Parameters.Add("@Id_Propiedad", SqlDbType.SmallInt, 50).Value = IdPropiedad;
                    comando.Parameters.Add("@Action", SqlDbType.SmallInt, 50).Value = Action;
                    comando.ExecuteNonQuery();
                }

                return true;


            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("sp_AgregarEditarPropiedades: " + ex.Message);
                return false;
            }

        }



    }
}
