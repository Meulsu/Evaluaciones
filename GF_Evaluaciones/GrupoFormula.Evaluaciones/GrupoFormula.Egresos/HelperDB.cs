using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using GF.ParameterValue.ComputeHash;
using SystemWebHttpContext = System.Web.HttpContext;

namespace GrupoFormula.Evaluaciones
{
    public class HelperDB
    {
        public string GetParameters(string ParameterName)
        {
            string cadena = string.Empty;
            try
            {
                string accessKey = ConfigurationManager.AppSettings["AK"];
                string secretKey = ConfigurationManager.AppSettings["SK"];
                string paramName = ConfigurationManager.AppSettings[ParameterName];

                cadena = ParameterValue.GetParameterValueSystemManager(accessKey, secretKey,paramName);
               

                return cadena;
            }
            catch (Exception ex)
            {

                string error = ex.Message;
                return error;
            }

        }

        public void ObtenerDBEva()
        {
            try
            {
                SystemWebHttpContext.Current.Session["ConexioEval"] = GetParameters("Eval");
                //SystemWebHttpContext.Current.Session["ConexioEval"] = "Data Source=GFDB01;initial catalog=SomosFormula_04_08_2024;persist security info=True;user id=sap;password=SQL*GFAdm1n3121@;MultipleActiveResultSets=False;";

            }
            catch (Exception)
            {

                throw;
            }
        }

        public void ObtenerDBPolanco()
        {
            try
            {
                SystemWebHttpContext.Current.Session["ConexionPolanco"] = GetParameters("Pol");
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}