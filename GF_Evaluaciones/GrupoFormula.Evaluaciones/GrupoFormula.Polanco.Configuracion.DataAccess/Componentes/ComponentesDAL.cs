using GrupoFormula.Polanco.Configuracion.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.Componentes
{

    public class ComponentesDAL : ConexionesBase, IDisposable
    {
        #region Variables y Propiedades
        internal SqlCommand comando;
        #endregion

        public ComponentesDAL(string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        public List<ComponentesEnt> ComponentesObtener( int id_Contenedor)
        {
            ComponentesEnt Componentes;
            List<ComponentesEnt> _lstComponentes = new List<ComponentesEnt>();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "SP_ElementosObtener";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@id_Contenedor", SqlDbType.SmallInt, 50).Value = id_Contenedor;
                }

                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Componentes = new ComponentesEnt
                        {
                            Id_Elemento = int.Parse(dr["Id_Elemento"].ToString()),
                            Descripcion = dr["Descripcion"].ToString(),
                            Activo= bool.Parse(dr["Activo"].ToString()),
                            ActiveDes= dr["ActiveDes"].ToString()                           
                        };

                        _lstComponentes.Add(Componentes);
                    };
                }

            }
            catch (Exception ex )
            {

                Console.Error.WriteLine(ex.Message);
            }

            return _lstComponentes;
        }

        public bool ComponentesCRUD(int Id_Elemento, int Id_Contenedor, string Descripcion,bool Activo, int Accion)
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
                    comando.CommandText = "SP_ElementosGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Accion;
                    comando.Parameters.Add("@Id_Elemento", SqlDbType.SmallInt, 50).Value = Id_Elemento;
                    comando.Parameters.Add("@Id_Contenedor", SqlDbType.SmallInt, 50).Value = Id_Contenedor;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 100).Value = Descripcion;
                    comando.Parameters.Add("@Activo", SqlDbType.Bit).Value = Activo;
                    comando.ExecuteNonQuery();
                }

                return true;


            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("SP_ElementosGuardar_Borrar: " + ex.Message);
                return false;
            }

        }


        public List<SubPropiedadesEnt> SubPropiedadesElementos(int Id_Elemento)//Cambio de Nombre
        {
            SubPropiedadesEnt SubPropiedad;
            List<SubPropiedadesEnt> _LstSubPropiedad = new List<SubPropiedadesEnt>();
            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "SP_SubPropiedades/Elementos";//cambio de nombre de SP
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Id_Elemento", SqlDbType.SmallInt, 50).Value = Id_Elemento;

                };

                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        SubPropiedad = new SubPropiedadesEnt
                        {
                            IdPropiedad = int.Parse(dr["Id_Propiedad"].ToString()),
                            Description = dr["Descripcion"].ToString(),
                            Audio = bool.Parse(dr["Audio"].ToString()),
                            Activo = bool.Parse(dr["Activo"].ToString()),
                            Video = bool.Parse(dr["Video"].ToString()),
                            Ubicacion = bool.Parse(dr["Ubicacion"].ToString()),
                            Imagen = bool.Parse(dr["Imagen"].ToString()),
                            Pdf = bool.Parse(dr["Pdf"].ToString()),
                            Fecha = bool.Parse(dr["Fecha"].ToString()),
                            Alerta = bool.Parse(dr["Alerta"].ToString()),
                            //Alerta = DateTime.Parse(dr["Alerta"].ToString()),
                        };

                        _LstSubPropiedad.Add(SubPropiedad);

                    };
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return _LstSubPropiedad;


        }


        public List<SubPropiedadesEnt> ObtenerSubPropiedadesElementos(int Id_Elemento)
        {
            SubPropiedadesEnt SubPropiedad;
            List<SubPropiedadesEnt> _LstSubPropiedad = new List<SubPropiedadesEnt>();
            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "SP_SubPropiedades/Elementos";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Id_Elemento", SqlDbType.SmallInt, 50).Value = Id_Elemento;

                };

                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        SubPropiedad = new SubPropiedadesEnt
                        {
                            IdPropiedad = int.Parse(dr["Id_Propiedad"].ToString()),
                            IdElemento = int.Parse(dr["Id_Elemento"].ToString()),
                            Description= dr["Descripcion"].ToString(),
                            Audio = bool.Parse(dr["Audio"].ToString()),
                            Activo = bool.Parse(dr["Activo"].ToString()),
                            Video = bool.Parse(dr["Video"].ToString()),
                            Imagen = bool.Parse(dr["Imagen"].ToString()),
                            Pdf = bool.Parse(dr["Pdf"].ToString()),
                            Alerta = bool.Parse(dr["Alerta"].ToString()),
                        };

                        _LstSubPropiedad.Add(SubPropiedad);

                    };
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return _LstSubPropiedad;


        }

        public List<SubPropiedades_ElementosEnt> ObtenerControlesSubpropiedades(int Id_Elemento, int Id_Emisora, int Id_Contenedor)
        {
            SubPropiedades_ElementosEnt SubPropiedad;
            List<SubPropiedades_ElementosEnt> _LstSubPropiedad = new List<SubPropiedades_ElementosEnt>();
            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "Sp_ObtenerInformacionControles";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Id_Elemento", SqlDbType.SmallInt, 50).Value = Id_Elemento;
                    comando.Parameters.Add("@Id_Emisora", SqlDbType.SmallInt, 50).Value = Id_Emisora;
                    comando.Parameters.Add("@Id_Contenedor", SqlDbType.SmallInt, 50).Value = Id_Contenedor;

                };

                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        SubPropiedad = new SubPropiedades_ElementosEnt
                        {
                            IdPropiedad = int.Parse(dr["Id_Propiedad"].ToString()),
                            IdElemento = int.Parse(dr["Id_Elemento"].ToString()),
                            Description = dr["Descripcion"].ToString(),
                            Audio = dr["Audio"].ToString(),
                            Nombre_Audio = dr["Nombre_Audio"].ToString(),
                            Video = dr["Video"].ToString(),
                            Nombre_Video = dr["Nombre_Video"].ToString(),
                            JPG_Propiedades =dr["Archivo_JPG"].ToString(),
                            Nombre_Jpg =dr["Nombre_Jpg"].ToString(),
                            PDF_Propiedades=dr["Archivo_PDF"].ToString(),
                            Nombre_Pdf = dr["Nombre_Pdf"].ToString(),
                            Texto = dr["Texto"].ToString(),
                            Fecha_AlertaIn = DateTime.Parse(dr["Fecha_AlertaIni"].ToString())
                        };

                        _LstSubPropiedad.Add(SubPropiedad);

                    };
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return _LstSubPropiedad;


        }

    }
}
