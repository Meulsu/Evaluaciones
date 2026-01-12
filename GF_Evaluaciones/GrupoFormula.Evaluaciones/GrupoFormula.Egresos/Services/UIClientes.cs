using GrupoFormula.Polanco.Configuracion.BusinessLogic.Clientes;
using GrupoFormula.Testigos.Areas.Testigos.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace GrupoFormula.Testigos.Services
{
    public class UIClientes
    {
        string cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionDBTestigos"].ToString();

        public List<ClientesUIModel> ObtenerClientes(int Id_BusinessUnit)
        {
            List<ClientesUIModel> lstClientes = new List<ClientesUIModel>();
            try
            {
                using (var logic = new ClientesBL(cadenaConexion))
                {
                    DataTable dt = new DataTable();

                    dt = logic.ObtenerCliente(Id_BusinessUnit);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        lstClientes.Add(new ClientesUIModel

                        {
                            Id_Client = int.Parse(dt.Rows[i]["Id_Client"].ToString()),
                            //Id_Contract = int.Parse(dt.Rows[i]["Id_Contract"].ToString()),
                            Company = dt.Rows[i]["Company"].ToString()

                        });
                    }

                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return lstClientes;
        }
    }
}