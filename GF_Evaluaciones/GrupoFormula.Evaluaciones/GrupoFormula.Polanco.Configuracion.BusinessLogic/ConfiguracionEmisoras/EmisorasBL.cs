using GrupoFormula.Polanco.Configuracion.DataAccess.ConfiguracionEmisoras;
using GrupoFormula.Polanco.Configuracion.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.ConfiguracionEmisoras
{
    public class EmisorasBL : IDisposable
    {

        public string CadenaConexion { get; set; }
        List<CombosUnidadEnt> Unidades = new List<CombosUnidadEnt>();
        List<CombosRegionEnt> Regiones = new List<CombosRegionEnt>();
        List<CombosTipoConsEnt> Concesionaria = new List<CombosTipoConsEnt>();
        List<BandaTipoConsEnt> Banda = new List<BandaTipoConsEnt>();
        public EmisorasBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        public List<CombosUnidadEnt> ObtenerCatalogoUnidades()
        {

            using (var logic = new EmisoraDAL(CadenaConexion))
            {
                DataSet nodos = logic.LLenarCombos();
                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    Unidades.Add(new CombosUnidadEnt

                    {
                        Id_Unidad = int.Parse(nodos.Tables[0].Rows[i].ItemArray[0].ToString()),
                        Descripcion = nodos.Tables[0].Rows[i].ItemArray[1].ToString(),

                    });

                }

                return Unidades;

            }

        }

        public List<CombosRegionEnt> ObtenerCatalogoRegiones()
        {

            using (var logic = new EmisoraDAL(CadenaConexion))
            {
                DataSet nodos = logic.LLenarCombos();
                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[1].Rows.Count; i++)
                {
                    Regiones.Add(new CombosRegionEnt

                    {
                        Id_Region = int.Parse(nodos.Tables[1].Rows[i].ItemArray[0].ToString()),
                        Descripcion = nodos.Tables[1].Rows[i].ItemArray[1].ToString(),

                    });

                }

                return Regiones;

            }

        }


        public List<CombosTipoConsEnt> ObtenerCatalogoTipoConcesionaria()
        {

            using (var logic = new EmisoraDAL(CadenaConexion))
            {
                DataSet nodos = logic.LLenarCombos_TipoBanda();
                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[0].Rows.Count; i++)
                {
                    Concesionaria.Add(new CombosTipoConsEnt

                    {
                        Id_Tipo = int.Parse(nodos.Tables[0].Rows[i].ItemArray[0].ToString()),
                        Descripcion = nodos.Tables[0].Rows[i].ItemArray[1].ToString(),

                    });

                }

                return Concesionaria;

            }

        }

        public List<BandaTipoConsEnt> ObtenerCatalogoTipoBanda()
        {

            using (var logic = new EmisoraDAL(CadenaConexion))
            {
                DataSet nodos = logic.LLenarCombos_TipoBanda();
                //Crea la estructura de los procesos de toda la aplicación
                for (int i = 0; i < nodos.Tables[1].Rows.Count; i++)
                {
                    Banda.Add(new BandaTipoConsEnt

                    {
                        Id_Banda = int.Parse(nodos.Tables[1].Rows[i].ItemArray[0].ToString()),
                        DescripcionBanda = nodos.Tables[1].Rows[i].ItemArray[1].ToString(),

                    });

                }

                return Banda;

            }

        }

       

        public List<EmisoraConfiguracionEnt> ObtenerEmisoraConfiguracion(int Id_Unidad, int Id_Region)
        {
            using (var logic = new EmisoraDAL(CadenaConexion))
            {
                return logic.ObtenerEmisoraConfiguracion(Id_Unidad, Id_Region);
            }
        }


        
        public List<EmisoraConfiguracionEnt> ObtenerUbicacionContenedores()
        {
            using (var logic = new EmisoraDAL(CadenaConexion))
            {
                return logic.ObtenerUbicacionContenedores();
            }
        }

        public List<SubPropiedades_ElementosEnt> ObtenerPropiedadesControles(int Id_Emisora, int Id_Contendor, int Id_Elemento, int Id_Propiedad)
        {
            using (var logic = new EmisoraDAL(CadenaConexion))
            {
                return logic.ObtenerPropiedadesControles(Id_Emisora, Id_Contendor,Id_Elemento,Id_Propiedad);
            }
        }
        public string EmisorasGuardarBorrar(int Action, int Id_ConcesionVig, int Id_Emisora, int Id_Conces, int Id_Unidad, int Id_Region, string Nombre_Emisora, bool EstatusProp, bool EstatusRent, string PDF_ConsVig, string NombrePDFConcesion
                                  , string PDF_MemoriaTecninca, string NombrePDFMemoriaTecnica, DateTime FechaIni_ConsVig, DateTime FechaFin_ConsVig, bool Estatus_AlertaVig, string Nombre_Concesionaria, int Id_TipoCon, int Id_Banda, string PotenciaAutorz
                                  , string PotenciaNominal, string PotenciaAparante_Rad, string Frecuencia, bool Brick, bool RadioEnlace, string Userid)
        {
            string id_emisora = string.Empty;

            try
            {
                using (var logic = new EmisoraDAL(CadenaConexion))
                {
                    return logic.EmisorasCRUD(Action, Id_ConcesionVig, Id_Emisora, Id_Conces, Id_Unidad, Id_Region, Nombre_Emisora, EstatusProp, EstatusRent, PDF_ConsVig, NombrePDFConcesion,PDF_MemoriaTecninca, NombrePDFMemoriaTecnica,
                                               FechaIni_ConsVig, FechaFin_ConsVig, Estatus_AlertaVig, Nombre_Concesionaria, Id_TipoCon,Id_Banda, PotenciaAutorz, PotenciaNominal, PotenciaAparante_Rad,Frecuencia, Brick, RadioEnlace, Userid);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);

            }

            return id_emisora;
        }

        public bool EmisorasDireccionCRUD(int Action, int Id_Emisora, int Id_DirEmisora, int Id_TipoDi, string Ciudad, string Estado, string Telefono, string NombreDir, string CelularDir, string NombreIng, string CelularIng
                                          , string Latitud, string Longitud, string JPG_DirEmisora, string PDF_DirEmisora, string Direccion_Coordenadas, string NombreDir_Jpg, string NombreDir_Pdf, string Userid, string Calle
                                         , string Colonia, string CodigoPostal, string Numero, string Correo_electronico)
        {
            try
            {
                using (var logic = new EmisoraDAL(CadenaConexion))
                {
                    return logic.EmisorasDireccionCRUD(Action, Id_Emisora, Id_DirEmisora, Id_TipoDi, Ciudad, Estado, Telefono, NombreDir, CelularDir, NombreIng, CelularIng, Latitud, Longitud
                                              , JPG_DirEmisora, PDF_DirEmisora,Direccion_Coordenadas,NombreDir_Jpg,NombreDir_Pdf, Userid, Calle,Colonia,CodigoPostal,Numero, Correo_electronico);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return false;
            }

        }

        public bool PropiedadesControlesCRUD(int Action, int Id_Emisora, int Id_Contendor, int Id_Elemento, int Id_Propiedad, string Descripcion, string Audio, string Video,string Archivo_JPG
                                            , string Archivo_Pdf,DateTime Fecha_AlertaIni,string Nombre_Audio, string Nombre_Video, string Nombre_Pdf, string Nombre_Jpg,
                                              string Texto, string userid)
        {
            try
            {
                using (var logic = new EmisoraDAL(CadenaConexion))
                {
                    return logic.PropiedadesControlesCRUD(Action, Id_Emisora, Id_Contendor, Id_Elemento, Id_Propiedad, Descripcion, Audio, Video,Archivo_JPG, Archivo_Pdf
                                                          ,Fecha_AlertaIni,Nombre_Audio,Nombre_Video,Nombre_Pdf,Nombre_Jpg,Texto, userid);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return false;
            }

        }


        public bool BorrarArchivos_Controles(int Action, int Id_Emisora, int Id_Contendor, int Id_Elemento, int Id_Propiedad, int Id_Direccion, string tipo)
        {
            try
            {
                using (var logic = new EmisoraDAL(CadenaConexion))
                {
                    return logic.BorrarArchivos_Controles(Action, Id_Emisora, Id_Contendor, Id_Elemento, Id_Propiedad,Id_Direccion, tipo);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return false;
            }
        }

        public bool BorrarEmisoras(int Id_Emisora, int Id_DirEmisora)
        {
            try
            {
                using (var logic = new EmisoraDAL(CadenaConexion))
                {
                    return logic.BorrarEmisoras(Id_Emisora, Id_DirEmisora);
                }

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return false;
            }
        }

        

        public void Dispose()
        {
            GC.Collect();
        }
    }
}
