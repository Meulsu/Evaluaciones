using GrupoFormula.Polanco.Configuracion.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.ConfiguracionEmisoras
{
    public class EmisoraDAL : ConexionesBase, IDisposable
    {
        internal SqlCommand comando;

        public EmisoraDAL(string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;

        }


        public List<EmisoraConfiguracionEnt> ObtenerEmisoraConfiguracion(int Id_Unidad, int Id_Region)
        {
            EmisoraConfiguracionEnt EmisoraConfig;
            List<EmisoraConfiguracionEnt> _LstEmisoraConfig = new List<EmisoraConfiguracionEnt>();
            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "SP_ObtenerEmisorasListado";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Id_Unidad", SqlDbType.SmallInt, 50).Value = Id_Unidad;
                    comando.Parameters.Add("@Id_Region", SqlDbType.SmallInt, 50).Value = Id_Region;

                };

                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        EmisoraConfig = new EmisoraConfiguracionEnt
                        {

                            Id_Emisora = int.Parse(dr["Id_Emisora"].ToString()),
                            Id_Unidad = int.Parse(dr["Id_Unidad"].ToString()),
                            Id_Region = int.Parse(dr["Id_Region"].ToString()),
                            Id_ConcesionVig = int.Parse(dr["Id_ConcesionVig"].ToString()),
                            Id_Conces = int.Parse(dr["Id_Conces"].ToString()),
                            Id_DirEmisora = int.Parse(dr["Id_DirEmisora"].ToString()),
                            Id_DirEmisoraEstudio = int.Parse(dr["Id_DirEmisoraEstudio"].ToString()),
                            Id_DirEmisoraPlanta = int.Parse(dr["Id_DirEmisoraPlanta"].ToString()),
                            Id_EmisoraRow = int.Parse(dr["Row"].ToString()),
                            Nombre_Emisora = dr["Nombre_Emisora"].ToString(),
                            EstatusProp = bool.Parse(dr["EstatusProp"].ToString()),
                            EstatusRent = bool.Parse(dr["EstatusRent"].ToString()),
                            NomPropia = dr["NomPropia"].ToString(),
                            NomRentada = dr["NomRentada"].ToString(),
                            //Latitud_Emisora = dr["LatitudEmisora"].ToString(),
                            //Longitud_Emisora = dr["LongitudEmisora"].ToString(),
                            //PDF_Emisora = dr["PDFEmisora"].ToString(),
                            //JPG_Emisora = dr["JPGEmisora"].ToString(),

                            //Datos de la Direccion de Emisora,Estudio o Planta 
                            Id_Direccion = int.Parse(dr["Id_TipoDireccion"].ToString()),
                            Ciudad = dr["Ciudad"].ToString(),
                            Estado = dr["Estado"].ToString(),
                            Telefono = dr["Telefono"].ToString(),
                            NombreDir = dr["NombreDir"].ToString(),
                            CelularDir = dr["CelularDir"].ToString(),
                            NombreIng = dr["NombreIng"].ToString(),
                            CelularIng = dr["CelularIng"].ToString(),
                            Latitud_DirEmisora = dr["LatitudDirEmisora"].ToString(),
                            Longitud_DirEmisora = dr["LongitudDirEmisora"].ToString(),
                            JPG_DirEmisora = dr["JPGDirEmisora"].ToString(),
                            PDF_DirEmisora = dr["PDFDirEmisora"].ToString(),
                            NombreDir_Jpg = dr["NombreDirJpg"].ToString(),
                            NombreDir_Pdf = dr["NombreDirPdf"].ToString(),
                            Direccion_Coordenadas = dr["DireccionCoordenadas"].ToString(),
                            //FechaIni_Emisora = DateTime.Parse(dr["FechaIniEmisora"].ToString()),
                            //FechaFin_Emisora = DateTime.Parse(dr["FechaFinEmisora"].ToString()),
                            //FechaAlertaEmisora = DateTime.Parse(dr["AlertaEmisora"].ToString()),
                            //Concesion_Vigencia
                            PDF_ConsVig = dr["PDFConsVig"].ToString(),
                            NombrePDFConcesion = dr["NombrePDFConcesion"].ToString(),
                            PDF_MemoriaTec = dr["PDFMemoriaTec"].ToString(),
                            NombrePDFMemoriaTec = dr["NombrePDFMemoriaTec"].ToString(),
                            FechaIni_ConsVig = DateTime.Parse(dr["FechaIniConsVig"].ToString()),
                            FechaFin_ConsVig = DateTime.Parse(dr["FechaFinConsVig"].ToString()),
                            Estatus_AlertaVig = bool.Parse(dr["EstatusAlertaVig"].ToString()),
                            //Concesionaria
                            Nombre_Concesionaria = dr["NombreConcesionaria"].ToString(),
                            PotenciaAutorz = dr["PotenciaAutorz"].ToString(),
                            PotenciaNominal = dr["PotenciaNominal"].ToString(),
                            PotenciaAparanteRad = dr["PotenciaAparanteRad"].ToString(),
                            Descripcion_TipoCon = dr["Descripcion_TipoCon"].ToString(),
                            Frecuencia = dr["Frecuencia"].ToString(),
                            Id_TipoCon = int.Parse(dr["IdTipoCon"].ToString()),
                            Id_Banda = int.Parse(dr["IdBanda"].ToString()),
                            Brick = bool.Parse(dr["Brick"].ToString()),
                            RadioEnlace = bool.Parse(dr["RadioEnlace"].ToString()),
                            //Direcciones de Contonedores
                            DirEmisora = dr["DirEmisora"].ToString(),
                            DirEstudio = dr["DirEstudio"].ToString(),
                            DirPlanta = dr["DirPlanta"].ToString(),
                        };

                        _LstEmisoraConfig.Add(EmisoraConfig);

                    };
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return _LstEmisoraConfig;


        }


        public List<EmisoraConfiguracionEnt> ObtenerUbicacionContenedores()
        {
            EmisoraConfiguracionEnt EmisoraConfig;
            List<EmisoraConfiguracionEnt> _LstEmisoraConfig = new List<EmisoraConfiguracionEnt>();
            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "Sp_ObtenerUbicacion_Contenedor";
                    comando.CommandType = CommandType.StoredProcedure;

                };

                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        EmisoraConfig = new EmisoraConfiguracionEnt
                        {

                            Id_Emisora = int.Parse(dr["Id_Emisora"].ToString()),
                            Id_Region=  int.Parse(dr["RegionId"].ToString()),
                            Id_Unidad= int.Parse(dr["BusinessUnitId"].ToString()),
                            Id_DirEmisora = int.Parse(dr["Id_DirEmisora"].ToString()),
                            
                            //Datos de la Direccion de Emisora,Estudio o Planta 
                            Id_Direccion = int.Parse(dr["Id_Direccion"].ToString()),
                            Calle=dr["Calle"].ToString(),
                            Colonia =dr["Colonia"].ToString(),
                            CodigoPostal= dr["CodigoPostal"].ToString(),
                            Numero= dr["Numero"].ToString(),
                            Ciudad = dr["Ciudad"].ToString(),
                            Estado = dr["Estado"].ToString(),
                            Telefono = dr["Telefono"].ToString(),
                            NombreDir = dr["NombreDir"].ToString(),
                            CelularDir = dr["CelularDir"].ToString(),
                            NombreIng = dr["NombreIng"].ToString(),
                            CelularIng = dr["CelularIng"].ToString(),
                            Latitud_DirEmisora = dr["Latitud"].ToString(),
                            Longitud_DirEmisora = dr["Longitud"].ToString(),
                            JPG_DirEmisora = dr["JPG_DirEmisora"].ToString(),
                            PDF_DirEmisora = dr["PDF_DirEmisora"].ToString(),
                            NombreDir_Jpg = dr["NombreDir_Jpg"].ToString(),
                            NombreDir_Pdf = dr["NombreDir_Pdf"].ToString(),
                            Direccion_Coordenadas = dr["DireccionCoordenadas"].ToString(),
                            User_ID = dr["UserId"].ToString(),
                            Fecha_Movto= DateTime.Parse(dr["Fecha_Movto"].ToString()),
                            Correo_Electronico= dr["CorreoElectronico"].ToString()
                        };

                        _LstEmisoraConfig.Add(EmisoraConfig);

                    };
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return _LstEmisoraConfig;


        }


        public string EmisorasCRUD(int Action, int Id_ConcesionVig, int Id_Emisora, int Id_Conces, int Id_Unidad, int Id_Region, string Nombre_Emisora, bool EstatusProp, bool EstatusRent, string PDF_ConsVig, string NombrePDFConcesion
                                  ,string PDF_MemoriaTecninca,string NombrePDFMemoriaTecnica, DateTime FechaIni_ConsVig, DateTime FechaFin_ConsVig, bool Estatus_AlertaVig, string Nombre_Concesionaria, int Id_TipoCon, int Id_Banda, string PotenciaAutorz
                                  ,string PotenciaNominal,string PotenciaAparante_Rad, string Frecuencia, bool Brick, bool RadioEnlace, string Userid)
        {
            string id_emisora = string.Empty;
            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");

            }

            try
            {
                using (comando = CrearCommand())
                {
                    SqlParameter parameterOut = new SqlParameter();
                    comando.CommandText = "SP_EmisoraGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Action;
                    comando.Parameters.Add("@RegionId", SqlDbType.SmallInt, 50).Value = Id_Region;
                    comando.Parameters.Add("@BusinessUnitId", SqlDbType.SmallInt, 50).Value = Id_Unidad;
                    comando.Parameters.Add("@Id_ConcesionVig", SqlDbType.SmallInt, 50).Value = Id_ConcesionVig;
                    comando.Parameters.Add("@Id_Emisora", SqlDbType.SmallInt, 50).Value = Id_Emisora;
                    comando.Parameters.Add("@Id_Conces", SqlDbType.SmallInt, 50).Value = Id_Conces;
                    comando.Parameters.Add("@Descripcion", SqlDbType.Char, 100).Value = Nombre_Emisora;
                    comando.Parameters.Add("@Propia", SqlDbType.Bit).Value = EstatusProp;
                    comando.Parameters.Add("@Rentada", SqlDbType.Bit).Value = EstatusRent;
                    comando.Parameters.Add("@PDFConsVig", SqlDbType.Char, 250).Value = PDF_ConsVig;
                    comando.Parameters.Add("@NombrePDFConcesion", SqlDbType.Char, 200).Value = NombrePDFConcesion;
                    comando.Parameters.Add("@PDF_MemoriaTecninca", SqlDbType.Char, 250).Value = PDF_MemoriaTecninca;
                    comando.Parameters.Add("@NombrePDFMemoriaTecnica", SqlDbType.Char, 200).Value = NombrePDFMemoriaTecnica;
                    comando.Parameters.Add("@FechaIniConsVig", SqlDbType.DateTime).Value = FechaIni_ConsVig;
                    comando.Parameters.Add("@FechaFinConsVig", SqlDbType.DateTime).Value = FechaFin_ConsVig;
                    comando.Parameters.Add("@EstatusAlertaVig", SqlDbType.Bit).Value = Estatus_AlertaVig;
                    comando.Parameters.Add("@Nombre_Concesionaria", SqlDbType.Char, 100).Value = Nombre_Concesionaria;
                    comando.Parameters.Add("@PotenciaAutorz", SqlDbType.Char, 100).Value = PotenciaAutorz;
                    comando.Parameters.Add("@PotenciaNominal", SqlDbType.Char, 100).Value = PotenciaNominal;
                    comando.Parameters.Add("@PotenciaAparante_Rad", SqlDbType.Char, 100).Value = PotenciaAparante_Rad;
                    comando.Parameters.Add("@Frecuencia", SqlDbType.Char, 100).Value = Frecuencia;
                    comando.Parameters.Add("@Id_Tipo", SqlDbType.SmallInt, 50).Value = Id_TipoCon;
                    comando.Parameters.Add("@Id_Banda", SqlDbType.SmallInt, 50).Value = Id_Banda;
                    comando.Parameters.Add("@Brick", SqlDbType.Bit).Value = Brick;
                    comando.Parameters.Add("@RadioEnlace", SqlDbType.Bit).Value = RadioEnlace;
                    comando.Parameters.Add("@userid", SqlDbType.Char,50).Value = Userid;

                }

                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                       {

                            id_emisora = dr["Id_Emisora"].ToString();

                        }

                    };
                }
            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("SP_EmisoraGuardar_Borrar: " + ex.Message);

            }

            return id_emisora;


        }



        public bool EmisorasDireccionCRUD(int Action, int Id_Emisora, int Id_DirEmisora, int Id_TipoDi, string Ciudad, string Estado, string Telefono, string NombreDir, string CelularDir, string NombreIng, string CelularIng
                                         , string Latitud, string Longitud, string JPG_DirEmisora, string PDF_DirEmisora, string Direccion_Coordenadas, string NombreDir_Jpg, string NombreDir_Pdf, string userid, string Calle
                                         , string Colonia, string CodigoPostal, string Numero, string Correo_electronico)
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
                    comando.CommandText = "SP_EmisoraDireccionGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Action;
                    comando.Parameters.Add("@Id_Emisora", SqlDbType.SmallInt, 50).Value = Id_Emisora;
                    comando.Parameters.Add("@Id_DirEmisora", SqlDbType.SmallInt, 50).Value = Id_DirEmisora;
                    comando.Parameters.Add("@Id_TipoDir", SqlDbType.SmallInt,50).Value = Id_TipoDi;
                    comando.Parameters.Add("@Ciudad", SqlDbType.Char, 200).Value = Ciudad;
                    comando.Parameters.Add("@Estado", SqlDbType.Char, 100).Value = Estado;
                    comando.Parameters.Add("@Telefono", SqlDbType.Char, 20).Value = Telefono;
                    comando.Parameters.Add("@NombreDir", SqlDbType.Char, 100).Value = NombreDir;
                    comando.Parameters.Add("@CelularDir", SqlDbType.Char, 200).Value = CelularDir;
                    comando.Parameters.Add("@NombreIng", SqlDbType.Char, 100).Value = NombreIng;
                    comando.Parameters.Add("@CelularIng", SqlDbType.Char, 20).Value = CelularIng;
                    comando.Parameters.Add("@Latitud", SqlDbType.Char, 50).Value = Latitud;
                    comando.Parameters.Add("@Longitud", SqlDbType.Char, 50).Value = Longitud;
                    comando.Parameters.Add("@JPG_DirEmisora", SqlDbType.Char, 200).Value = JPG_DirEmisora;
                    comando.Parameters.Add("@PDF_DirEmisora", SqlDbType.Char, 200).Value = PDF_DirEmisora;
                    comando.Parameters.Add("@Direccion_Coordenadas", SqlDbType.Char, 200).Value = Direccion_Coordenadas;
                    comando.Parameters.Add("@NombreDir_Jpg", SqlDbType.Char, 200).Value = NombreDir_Jpg;
                    comando.Parameters.Add("@NombreDir_Pdf", SqlDbType.Char, 200).Value = NombreDir_Pdf;
                    comando.Parameters.Add("@userid", SqlDbType.Char,50).Value = userid;
                    comando.Parameters.Add("@Calle", SqlDbType.Char, 100).Value = Calle;
                    comando.Parameters.Add("@Colonia", SqlDbType.Char, 100).Value = Colonia;
                    comando.Parameters.Add("@CodigoPostal", SqlDbType.Char, 100).Value = CodigoPostal;
                    comando.Parameters.Add("@Numero", SqlDbType.Char, 50).Value = Numero;
                    comando.Parameters.Add("@Correo_Electronico", SqlDbType.Char, 100).Value = Correo_electronico;
                    comando.ExecuteNonQuery();
                }

                return true;


            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("SP_EmisoraDireccionGuardar_Borrar: " + ex.Message);
                return false;
            }


        }


        public bool PropiedadesControlesCRUD(int Action, int Id_Emisora, int Id_Contendor, int Id_Elemento, int Id_Propiedad, string Descripcion, string Audio, string Video,string Archivo_JPG
                                            , string Archivo_Pdf,DateTime Fecha_AlertaIni, string Nombre_Audio, string Nombre_Video, string Nombre_Pdf, string Nombre_Jpg
                                            , string Texto, string userid)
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
                    comando.CommandText = "Sp_Propiedades_Controles_AgregarEditar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Action;
                    comando.Parameters.Add("@Id_Emisora", SqlDbType.SmallInt, 50).Value = Id_Emisora;
                    comando.Parameters.Add("@Id_Contendor", SqlDbType.SmallInt, 50).Value = Id_Contendor;
                    comando.Parameters.Add("@Id_Elemento", SqlDbType.SmallInt, 50).Value = Id_Elemento;
                    comando.Parameters.Add("@Id_Propiedad", SqlDbType.SmallInt, 50).Value = Id_Propiedad;
                    comando.Parameters.Add("@Descripcion", SqlDbType.Char, 200).Value = Descripcion;
                    comando.Parameters.Add("@Audio", SqlDbType.Char, 200).Value = Audio;
                    comando.Parameters.Add("@Video", SqlDbType.Char, 200).Value = Video;
                    comando.Parameters.Add("@Archivo_JPG", SqlDbType.Char, 200).Value = Archivo_JPG;
                    comando.Parameters.Add("@Archivo_Pdf", SqlDbType.Char, 200).Value = Archivo_Pdf;
                    comando.Parameters.Add("@Fecha_AlertaIni", SqlDbType.DateTime).Value = Fecha_AlertaIni;
                    comando.Parameters.Add("@Nombre_Audio", SqlDbType.Char, 200).Value = Nombre_Audio;
                    comando.Parameters.Add("@Nombre_Video", SqlDbType.Char, 200).Value = Nombre_Video;
                    comando.Parameters.Add("@Nombre_Pdf", SqlDbType.Char, 200).Value = Nombre_Pdf;
                    comando.Parameters.Add("@Nombre_Jpg", SqlDbType.Char, 200).Value = Nombre_Jpg;
                    comando.Parameters.Add("@Texto", SqlDbType.Char, 200).Value = Texto;
                    comando.Parameters.Add("@UserId", SqlDbType.Char, 200).Value = userid;
                    comando.ExecuteNonQuery();
                }

                return true;


            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("Sp_Propiedades_Controles_AgregarEditar: " + ex.Message);
                return false;
            }


        }

        public bool BorrarArchivos_Controles(int Action, int Id_Emisora, int Id_Contendor, int Id_Elemento, int Id_Propiedad, int Id_Direccion, string tipo)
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
                    comando.CommandText = "SP_Borrar_Archivos";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Action;
                    comando.Parameters.Add("@Id_Emisora", SqlDbType.SmallInt, 50).Value = Id_Emisora;
                    comando.Parameters.Add("@Id_Contendor", SqlDbType.SmallInt, 50).Value = Id_Contendor;
                    comando.Parameters.Add("@Id_Elemento", SqlDbType.SmallInt, 50).Value = Id_Elemento;
                    comando.Parameters.Add("@Id_Propiedad", SqlDbType.SmallInt, 50).Value = Id_Propiedad;
                    comando.Parameters.Add("@Id_Direccion", SqlDbType.SmallInt, 50).Value = Id_Direccion;
                    comando.Parameters.Add("@tipo", SqlDbType.Char, 50).Value = tipo;
                    comando.ExecuteNonQuery();
                }

                return true;


            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("SP_Borrar_Archivos: " + ex.Message);
                return false;
            }
        }


        public bool BorrarEmisoras(int Id_Emisora, int Id_DirEmisora)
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
                    comando.CommandText = "SP_BorrarEmiosra_Direcciones";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Id_Emisora", SqlDbType.SmallInt, 50).Value = Id_Emisora;
                    comando.Parameters.Add("@Id_DirEmisora", SqlDbType.SmallInt, 50).Value = Id_DirEmisora;
                    comando.ExecuteNonQuery();
                }

                return true;


            }
            catch (SqlException ex)
            {

                Console.Error.WriteLine("SP_BorrarEmiosra_Direcciones: " + ex.Message);
                return false;
            }
        }

        public DataSet LLenarCombos()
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
                    comando.CommandText = "dbo.SP_ObtenerComboUnidad_Region";
                    comando.CommandType = CommandType.StoredProcedure;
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

        public DataSet LLenarCombos_TipoBanda()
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
                    comando.CommandText = "dbo.SP_ObtenerComboTipo";
                    comando.CommandType = CommandType.StoredProcedure;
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



        public List<SubPropiedades_ElementosEnt> ObtenerPropiedadesControles(int Id_Emisora, int Id_Contendor, int Id_Elemento, int Id_Propiedad)
        {
            SubPropiedades_ElementosEnt PropiedadesCont;
            List<SubPropiedades_ElementosEnt> _lstPropiedadesCont = new List<SubPropiedades_ElementosEnt>();
            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "SP_ObtenerPropiedadesControles";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Id_Emisora", SqlDbType.SmallInt, 50).Value = Id_Emisora;
                    comando.Parameters.Add("@Id_Contendor", SqlDbType.SmallInt, 50).Value = Id_Contendor;
                    comando.Parameters.Add("@Id_Elemento", SqlDbType.SmallInt, 50).Value = Id_Elemento;
                    comando.Parameters.Add("@Id_Propiedad", SqlDbType.SmallInt, 50).Value = Id_Propiedad;

                };

                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        PropiedadesCont = new SubPropiedades_ElementosEnt
                        {

                            Id_Emisora = int.Parse(dr["Id_Emisora"].ToString()),
                            Id_Contenedor = int.Parse(dr["Id_Contenedor"].ToString()),
                            IdElemento = int.Parse(dr["Id_Elemento"].ToString()),
                            IdPropiedad = int.Parse(dr["Id_Propiedad"].ToString()),
                            Description = dr["Descripcion"].ToString(),
                            Audio = dr["Audio"].ToString(),
                            Video = dr["Video"].ToString(),
                            Latitud = dr["Latitud"].ToString(),
                            Longitud = dr["Longitud"].ToString(),
                            PDF_Propiedades = dr["Archivo_PDF"].ToString(),
                            JPG_Propiedades = dr["Archivo_JPG"].ToString(),
                            Fecha_AlertaIn = DateTime.Parse(dr["Fecha_AlertaIni"].ToString()),
                            Direccion_Coordenadas = dr["Direccion_Coordenadas"].ToString(),
                            Nombre_Audio = dr["Nombre_Audio"].ToString(),
                            Nombre_Video = dr["Nombre_Video"].ToString(),
                            Nombre_Pdf = dr["Nombre_Pdf"].ToString(),
                            Nombre_Jpg = dr["Nombre_Jpg"].ToString(),
                            Texto = dr["Texto"].ToString(),
                        };

                        _lstPropiedadesCont.Add(PropiedadesCont);

                    };
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return _lstPropiedadesCont;


        }



    }
}
