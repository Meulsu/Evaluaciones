using GrupoFormula.Polanco.Configuracion.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.DataAccess.Reportes
{
    public class ReportesDAL : ConexionesBase, IDisposable
    {
        public string Conexion { get; set; }
        public string Error { get; set; }

        internal SqlCommand comando;
        /// <summary>
        /// Constructor que hereda del objeto ConexionesBase para inicializar cadena de conexión
        /// </summary>
        /// <param name="conexion"></param>

        public ReportesDAL(string conexion) : base(conexion)
        {
            Conexion = conexion;
        }


        public List<ReportesEnt> ObtieneConsultaReporte(string id_emisora, string id_Contenedor,string id_elemento,string id_Propiedad)
        {
            ReportesEnt Reporte;
            List<ReportesEnt> _lstReporte = new List<ReportesEnt>();

            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }

            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.Sp_ReporteEmisora";
                    comando.CommandType = CommandType.StoredProcedure;
                    if (id_emisora != "" && id_emisora != "0")
                    {
                        comando.Parameters.Add("@id_emisora", SqlDbType.NVarChar, 10).Value = id_emisora;
                    }
                    else
                    {
                        comando.Parameters.Add("@id_emisora", SqlDbType.NVarChar, 10).Value = DBNull.Value;
                    }
                    if (id_Contenedor != "0" && id_Contenedor != "")
                    {
                        comando.Parameters.Add("@id_Contenedor", SqlDbType.NVarChar, 10).Value = id_Contenedor;
                    }
                    else
                    {
                        comando.Parameters.Add("@id_Contenedor", SqlDbType.NVarChar, 10).Value = DBNull.Value;

                    }
                    if (id_elemento != "" && id_elemento != "0")
                    {
                        comando.Parameters.Add("@id_elemento", SqlDbType.NVarChar, 10).Value = id_elemento;
                    }
                    else
                    {
                        comando.Parameters.Add("@id_elemento", SqlDbType.NVarChar, 10).Value = DBNull.Value;

                    }
                    if (id_Propiedad != "" && id_Propiedad != "0")
                    {
                        comando.Parameters.Add("@id_Propiedad", SqlDbType.NVarChar, 10).Value = id_Propiedad;
                    }
                    else
                    {
                        comando.Parameters.Add("@id_Propiedad", SqlDbType.NVarChar, 10).Value = DBNull.Value;

                    }
                    comando.CommandTimeout = 600;
                }
                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Reporte = new ReportesEnt
                        {
                            DescripcionPropiedad = dr["Descricpion"].ToString(),
                            Contenedor = dr["Contenedor"].ToString(),
                            Emisora = dr["Emisora"].ToString(),
                            Elemento = dr["Elemento"].ToString(),
                            Propiedad =dr["Propiedad"].ToString(),
                            Audio= dr["Audio"].ToString(),
                            Video = dr["Video"].ToString(),
                            Imagen = dr["Archivo_Imagen"].ToString(),
                            Pdf = dr["Nombre_Pdf"].ToString(),
                            Fechas_alerta = dr["Fecha_AlertaIni"].ToString(),
                            Nombre_Audio= dr["Nombre_Audio"].ToString(),
                            Nombre_Video= dr["Nombre_Video"].ToString(),
                            Nombre_Pdf= dr["Nombre_Pdf"].ToString(),
                            Nombre_Jpg= dr["Nombre_Jpg"].ToString()
                        };

                        _lstReporte.Add(Reporte);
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

            return _lstReporte;
        }

    }
}
