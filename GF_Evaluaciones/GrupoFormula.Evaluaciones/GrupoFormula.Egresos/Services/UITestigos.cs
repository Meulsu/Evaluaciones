
using GrupoFormula.Polanco.Configuracion.BusinessLogic.Testigos;
using GrupoFormula.Testigos.Areas.Testigos.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace GrupoFormula.Testigos.Services
{
    public class UITestigos
    {
        string cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionDBTestigos"].ToString();


        public List<TestigosUIModel> ObtenerTestigos(int Id_BusinessUnit, int Id_Radio, int Id_Order, int Id_Client, int Id_Contract, int Id_Material, DateTime From_Date, DateTime To_Date, string Estatus,string Cte_Reference)
        {
            List<TestigosUIModel> lstTestigos = new List<TestigosUIModel>();
            try
            {
                using (var logic = new TestigosBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();

                    dt = logic.ObtenerTestigos(Id_BusinessUnit,Id_Radio,Id_Order,Id_Client,Id_Contract,Id_Material,From_Date,To_Date, Estatus, Cte_Reference);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstTestigos.Add(new TestigosUIModel

                        {
                            Id_BusinessUnit = int.Parse(dt.Rows[i]["Id_BusinessUnit"].ToString()),
                            Id_Order = dt.Rows[i]["Id_Order"].ToString(),
                            Id_Client = int.Parse(dt.Rows[i]["Id_Client"].ToString()),
                            Id_Contract= dt.Rows[i]["Contract"].ToString(),
                            Cte_Reference= dt.Rows[i]["Cte_Reference"].ToString(),
                            ShortNameCom = dt.Rows[i]["ShortNameCom"].ToString(),
                            Company = dt.Rows[i]["Company"].ToString(),
                            Sigles = dt.Rows[i]["Sigles"].ToString(),
                            Radio = dt.Rows[i]["Radio"].ToString(),
                            Id_Radio =int.Parse(dt.Rows[i]["Id_Radio"].ToString()),
                            Client_Ref = dt.Rows[i]["Client_Ref"].ToString(),
                            Tx_Date =DateTime.Parse(dt.Rows[i]["Tx_Date"].ToString()),
                            Tx_Time = DateTime.Parse(dt.Rows[i]["Tx_Time"].ToString()),
                            Time1= DateTime.Parse(dt.Rows[i]["Time1"].ToString()),
                            Id_Material = int.Parse(dt.Rows[i]["Id_Material"].ToString()),
                            MaterialCode = dt.Rows[i]["MaterialCode"].ToString(),
                            MaterialRef = dt.Rows[i]["MaterialRef"].ToString(),
                            MaterialOther = dt.Rows[i]["MaterialOther"].ToString(),
                            Material = dt.Rows[i]["Material"].ToString(),
                            Product = dt.Rows[i]["Product"].ToString(),
                            Id_Spot = int.Parse(dt.Rows[i]["Id_Spot"].ToString()),
                            Estatus = dt.Rows[i]["Estatus"].ToString(),
                            Directorio = dt.Rows[i]["Directorio"].ToString(),
                            Directorio_Fisico = dt.Rows[i]["DirectorioFisico"].ToString(),
                            NombreArchivo = dt.Rows[i]["NombreArchivo"].ToString(),
                        });
                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstTestigos;
        }


        public bool SpotsDetalleCRUD(int Id_BusinessUnit, int Id_Radio, int Id_Contract, int Id_Order, int Id_Client, int Id_Material, DateTime From_Date, DateTime To_Date, string UserId, string Spots)
        {
            using (var logic = new TestigosBL(cadenaConexion))
            {
                return logic.SpotsDetalleCRUD(Id_BusinessUnit,Id_Radio,Id_Contract,Id_Order,Id_Client,Id_Material,From_Date,To_Date,UserId,Spots);
            }

        }
    }
}