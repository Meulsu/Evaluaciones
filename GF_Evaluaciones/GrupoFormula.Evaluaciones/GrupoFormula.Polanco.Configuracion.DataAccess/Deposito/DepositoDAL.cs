using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GrupoFormula.Polanco.Configuracion.Entities;
using System.Data;

namespace GrupoFormula.Polanco.Configuracion
{
  public class DepositoDAL : DataAccess.ConexionesBase, IDisposable
    {
        #region Variables y propiedades
        internal SqlCommand comando;
        #endregion

        #region Constructor
        /// <summary>
        /// PaisesEstadosMunicipiosDAL: Constructor de la clase donde se recibe la cadena de conexión
        /// </summary>
        /// <param name="cadenaConexion">Cadena de conexión a base de datos</param>
        public DepositoDAL(string cadenaConexion) : base(cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }
        #endregion
        public List<Deposito> DepositoObtiene(int folio_set , string Cuenta ,string  empresa ,
                                              string fecha_pagoInc, string fecha_pagoFin, string fecha_impInc,
                                              string fecha_impfin, string fecha_expInc, string fecha_expFin,
                                              string estatus,int  totRegistros,int  bloque ,int  CargaInicial)
        {
            Deposito Deposito;
            List<Deposito> lsttDeposito = new List<Deposito>();
            if (!Conectar())
            {
                Console.Error.WriteLine("Error de conexión");
            }
            try
            {
                using (comando = CrearCommand())
                {
                    comando.CommandText = "dbo.SP_zdepositoObtener";
                    comando.CommandType = CommandType.StoredProcedure;

                    comando.Parameters.Add("@folio_set", SqlDbType.Int).Value = folio_set;
                    comando.Parameters.Add("@Cuenta", SqlDbType.VarChar).Value = Cuenta;
                    comando.Parameters.Add("@empresa", SqlDbType.Char, 30).Value = empresa;
                    comando.Parameters.Add("@fecha_pagoInc", SqlDbType.Char, 30).Value = fecha_pagoInc;
                    comando.Parameters.Add("@fecha_pagoFin", SqlDbType.Char, 30).Value = fecha_pagoFin;
                    comando.Parameters.Add("@fecha_impInc", SqlDbType.Char, 30).Value = fecha_impInc;
                    comando.Parameters.Add("@fecha_impfin", SqlDbType.Char, 30).Value = fecha_impfin;
                    comando.Parameters.Add("@fecha_expInc", SqlDbType.Char, 30).Value = fecha_expInc;
                    comando.Parameters.Add("@fecha_expFin", SqlDbType.Char, 30).Value = fecha_expFin;
                    comando.Parameters.Add("@estatus", SqlDbType.Char, 30).Value = estatus;
                    comando.Parameters.Add("@totRegistros", SqlDbType.Int).Value = totRegistros;
                    comando.Parameters.Add("@bloque", SqlDbType.Int).Value = bloque;
                    comando.Parameters.Add("@CargaInicial", SqlDbType.Int).Value = CargaInicial;

                };
                using (SqlDataReader dr = comando.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Deposito = new Deposito
                        {
                            observac = dr["observac"].ToString(),
                            //id_subcodigo = dr["id_subcodigo"].ToString(),
                            //id_codigo = dr["id_codigo"].ToString(),
                            //no_doc_sap = dr["no_doc_sap"].ToString(),
                            //anexo2 = dr["anexo2"].ToString(),
                            //anexo1 = dr["anexo1"].ToString(),
                            //folio_det = Convert.ToInt32( dr["folio_det"]),
                            //secuencia =  Convert.ToInt32(dr["secuencia"]),
                            //ind_dev = dr["ind_dev"].ToString(),
                            //mandante  = dr["mandante"].ToString(),       
                            //causa_rech = dr["causa_rech"].ToString(),
                            //causa_rech = dr["estatus"].ToString(),
                            estatus = ConstruirStatus(dr["estatus"].ToString()),
                            //fecha_imp = dr["fecha_imp"].ToString(),
                            //fecha_exp = dr["fecha_exp"].ToString(),                              
                            //id_tipo_operacion = Convert.ToInt32(dr["id_tipo_operacion"]), 
                            //folio_set = Convert.ToInt32(dr["folio_set"]), 
                            //cliente = dr["cliente"].ToString(),
                            //via_pago = dr["via_pago"].ToString(),
                            //, 
                            //importe = Convert.ToDecimal(dr["importe"]),
                            referencia = dr["referencia"].ToString(),
                            //cheque = dr["cheque"].ToString(),
                            //fecha_pago = dr["fecha_pago"].ToString(),
                            //id_banco = Convert.ToDecimal(dr["id_banco"]),
                            //empresa = dr["empresa"].ToString(),
                            id_divisa = dr["id_divisa"].ToString(),
                            Nacional = dr["Nacional"].ToString(),
                            Plaza = dr["Plaza"].ToString(),
                            DescBanco = dr["DescBanco"].ToString(),                      
                            DescCliente = dr["DescCliente"].ToString(),
                            no_factura = dr["no_factura"].ToString(),
                            fec_fact = dr["fec_fact"].ToString(),
                            imp_solic = dr["imp_solic"].ToString(),
                            fecha_imp = dr["fecha_imp"].ToString(),
                            fecha_exp = dr["fecha_exp"].ToString(),
                            folio_set = Convert.ToInt32(dr["folio_set"]),
                            cta_banco = dr["cta_banco"].ToString(),
                            importe = Convert.ToDecimal(dr["importe"]),
                            tipo_camb = Convert.ToDecimal(dr["tipo_camb"]),
                            fecha_pago = dr["fecha_pago"].ToString(),
                            importeFact = dr["importeFact"].ToString()
                            
                        };

                        lsttDeposito.Add(Deposito);
                    };
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
            }

            return lsttDeposito;
        }

        public string ConstruirStatus(string estatus)
        {
            if (estatus == "N")
            {
                estatus = "Nuevo";
            }
            if (estatus == "I")
            {
                estatus = "Importado";
            }
            if (estatus == "C")
            {
                estatus = "Cancelado";
            }
            if (estatus == "R")
            {
                estatus = "Rechazado";
            }
            if (estatus == "P")
            {
                estatus = "Pendiente";
            }

            return estatus;
        }
        public bool DepositoCRUD(int StatusId, int ParameterId, string Description, int ClientTypeId, int Accion)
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
                    comando.CommandText = "dbo.SP_ConfiguracionClientTypeGuardar_Borrar";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Action", SqlDbType.Int).Value = Accion;
                    comando.Parameters.Add("@ClientTypeId", SqlDbType.TinyInt, 50).Value = ClientTypeId;
                    comando.Parameters.Add("@Description", SqlDbType.Char, 30).Value = Description;
                    comando.Parameters.Add("@ParameterId", SqlDbType.SmallInt, 50).Value = ParameterId;
                    comando.Parameters.Add("@StatusId", SqlDbType.SmallInt).Value = StatusId;
                    comando.ExecuteNonQuery();
                }
                return true;
            }
            catch (SqlException ex)
            {
                Console.Error.WriteLine("SP_ConfiguracionClientTypeGuardar_Borrar: " + ex.Message);
                return false;
            }


        }
    }



}

