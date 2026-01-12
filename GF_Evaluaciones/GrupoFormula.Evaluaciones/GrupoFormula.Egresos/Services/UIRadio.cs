using GrupoFormula.Polanco.Configuracion.BusinessLogic.Radio;
using GrupoFormula.Testigos.Areas.Testigos.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace GrupoFormula.Testigos.Services
{
    public class UIRadio
    {

        string cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionDBTestigos"].ToString();

        public List<RadioUIModel> ObtenerRadio(int  Id_BusinessUnit)
        {
            List<RadioUIModel> lstRadio = new List<RadioUIModel>();
            try
            {
                using (var logic = new RadioBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();

                    dt = logic.ObtenerRadio(Id_BusinessUnit);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstRadio.Add(new RadioUIModel

                        {
                            Id_Radio = int.Parse(dt.Rows[i]["Id_Radio"].ToString()),
                            Id_BusinessUnit = int.Parse(dt.Rows[i]["Id_BusinessUnit"].ToString()),
                            Name = dt.Rows[i]["Name"].ToString()

                        });
                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstRadio;
        }
    }
}