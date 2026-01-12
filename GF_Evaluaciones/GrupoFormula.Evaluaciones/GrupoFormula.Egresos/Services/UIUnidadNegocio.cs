using GrupoFormula.Polanco.Configuracion.BusinessLogic.UnidadDeNegocio;
using GrupoFormula.Testigos.Areas.Testigos.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace GrupoFormula.Testigos.Services
{
    public class UIUnidadNegocio
    {

        string cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionDBTestigos"].ToString();


        public List<UnidadNegocioUIModel> ObtenerUnidadNegocio()
        {
            List<UnidadNegocioUIModel> lstUnidadNegocio = new List<UnidadNegocioUIModel>();
            try
            {
                using (var logic = new UnidadDeNegocioBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();

                    dt = logic.ObtenerUnidadNegocio();

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstUnidadNegocio.Add(new UnidadNegocioUIModel

                        {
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

            return lstUnidadNegocio;
        }

    }
}