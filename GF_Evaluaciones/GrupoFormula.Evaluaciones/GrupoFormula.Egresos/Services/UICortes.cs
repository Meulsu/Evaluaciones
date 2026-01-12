using GrupoFormula.Polanco.Configuracion.BusinessLogic.Cortes;
using GrupoFormula.Testigos.Areas.Testigos.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace GrupoFormula.Testigos.Services
{
    public class UICortes
    {
        string cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionDBTestigos"].ToString();

        public List<CortesUIModel> ObtenerCortes(int Id_BusinessUnit, int Id_Radio, DateTime FechaIni, DateTime FechaFin, string Estatus)
        {
            List<CortesUIModel> lstCortes = new List<CortesUIModel>();
            try
            {
                using (var logic = new CortesBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();

                    dt = logic.ObtenerCortes(Id_BusinessUnit, Id_Radio, FechaIni, FechaFin, Estatus);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstCortes.Add(new CortesUIModel

                        {
                            IdCortes = int.Parse(dt.Rows[i]["IdCortes"].ToString()),
                            Id_BusinessUnit = int.Parse(dt.Rows[i]["Id_BusinessUnit"].ToString()),
                            Id_Radio = int.Parse(dt.Rows[i]["Id_Radio"].ToString()),
                            Directorio= dt.Rows[i]["Directorio"].ToString(),
                            DirectorioFisico = dt.Rows[i]["DirectorioFisico"].ToString(),
                            Descripcion = dt.Rows[i]["Descripcion"].ToString(),
                            NombreUnidad= dt.Rows[i]["NombreUnidad"].ToString(),
                            NombreEmpresa= dt.Rows[i]["NombreEmpresa"].ToString(),
                            NombreArchivo= dt.Rows[i]["NombreArchivo"].ToString(),
                            From_Date = DateTime.Parse(dt.Rows[i]["Fecha"].ToString()),
                            Horario_inicial = TimeSpan.Parse(dt.Rows[i]["HoraInicio"].ToString()),
                            Horario_final = TimeSpan.Parse(dt.Rows[i]["HoraFinal"].ToString()),
                            Estatus = dt.Rows[i]["Estatus"].ToString(),
                        });
                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstCortes;
        }

        public bool CortesCRUD(int Id_BusinessUnit, int Id_Radio, string Descripcion, DateTime Fecha, TimeSpan HoraInicio, TimeSpan HoraFinal, string UserId)
        {
            using (var logic = new CortesBL(cadenaConexion))
            {
                return logic.CortesCRUD(Id_BusinessUnit, Id_Radio, Descripcion, Fecha, HoraInicio, HoraFinal, UserId);
            }

        }

    }
}