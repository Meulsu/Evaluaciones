using GrupoFormula.Polanco.Configuracion.BusinessLogic.HorariosReales;
using GrupoFormula.Testigos.Areas.Testigos.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace GrupoFormula.Testigos.Services
{
    public class UIHorariosReales
    {
        string cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionDBTestigos"].ToString();


        public List<HorariosRealesUIModel> ObtenerHorariosBitacora(int Id_BusinessUnit, DateTime From_Date, DateTime To_Date)
        {
            List<HorariosRealesUIModel> lstHorariosHorarios = new List<HorariosRealesUIModel>();
            try
            {
                using (var logic = new HorariosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();

                    dt = logic.ObtenerHorariosBitacora(Id_BusinessUnit, From_Date, To_Date);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        lstHorariosHorarios.Add(new HorariosRealesUIModel
                        {
                            Id_BusinessUnit = int.Parse(dt.Rows[i]["Id_BusinessUnit"].ToString()),
                            NombreUnidad= dt.Rows[i]["NombreUnidad"].ToString(),
                            Fecha = DateTime.Parse(dt.Rows[i]["FechaBitacora"].ToString()),
                            Estatus = dt.Rows[i]["Estatus"].ToString(),

                        });

                        }
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstHorariosHorarios;

        }


        public string HorariosCRUD(int Id_BusinessUnit, DateTime FechaIni, DateTime FechaFin, string UserId)
        {
            using (var logic = new HorariosBL(cadenaConexion))
            {
                return logic.HorariosCRUD(Id_BusinessUnit, FechaIni,FechaFin, UserId);
            }

        }

    }
}