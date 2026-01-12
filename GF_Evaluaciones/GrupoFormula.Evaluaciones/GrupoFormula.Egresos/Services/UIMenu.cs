using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using GrupoFormula.Testigos.Models;
using SystemWebHttpContext = System.Web.HttpContext;



namespace GrupoFormula.Testigos
{
    public class UIMenu
    {
        public List<Menu> _PermisosPorUsuario(string Usuario, int aplicacionId)
        {
           
          
            Procesos oProceso;
            List<Procesos> lstProcesos = new List<Procesos>();
      
            List<Menu> lstMenu = new List<Menu>();
            List<Procesos> lstprocesos = new List<Procesos>();
            #region -- Obtener Productos --
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new SqlConnection(ConfigurationManager.ConnectionStrings["ConexionDBIntercambio"].ConnectionString))
                {

                    using (SqlCommand cmd = new SqlCommand("Sp_PermisosIntercambios", logic))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@usuario", Usuario);
                        cmd.Parameters.AddWithValue("@idCatalogo", aplicacionId);

                        using (SqlDataAdapter adapter = new SqlDataAdapter())
                        {
                            adapter.SelectCommand = cmd;
                            adapter.Fill(dt);
                        }

                        for (int i = 0; i <= dt.Rows.Count - 1; i++)
                        {
                            Menu oMenu = new Menu();
                      
                            List<Modulos> lstModulos = new List<Modulos>();

                            if (int.Parse(dt.Rows[i]["GrandParentId"].ToString()) == 0)
                            {
                             
                                oMenu.IdGrupo = dt.Rows[i]["ParentId"].ToString();
                                oMenu.Icono = dt.Rows[i]["Icon"].ToString();
                                oMenu.NombreGrupo = dt.Rows[i]["Description"].ToString();
                                oMenu.MenuType= dt.Rows[i]["MenuType"].ToString();
                                oMenu.Controlador = dt.Rows[i]["Controller"].ToString();
                                oMenu.Accion = dt.Rows[i]["Action"].ToString();
                                oMenu.Area = dt.Rows[i]["Area"].ToString();

                                lstMenu.Add(oMenu);

                                foreach (DataRow r in dt.Rows)
                                {

                                    Modulos oModulo = new Modulos();

                                    if (oMenu.IdGrupo == r["GrandParentId"].ToString())
                                    {

                                        oModulo.IdModulo = r["ParentId"].ToString();
                                        oModulo.NombreModulo = r["Description"].ToString();
                                        oModulo.Icono = r["Icon"].ToString();
                                        oModulo.Controlador = r["Controller"].ToString();
                                        oModulo.Accion = r["Action"].ToString();
                                        oModulo.Area = r["Area"].ToString();
                                     
                                        lstModulos.Add(oModulo);

                                        /// Validamos que los modulos no tengan procesos
                                        DataRow[] drProcesos = dt.Select("GrandParentId=" + oModulo.IdModulo);

                                        if (drProcesos.Count() > 0)
                                        {
                                            foreach (DataRow row in drProcesos)
                                            {
                                                oProceso = new Procesos();

                                                oProceso.IdModulo = row["ParentId"].ToString();
                                                oProceso.NombreModulo = row["Description"].ToString();
                                                oProceso.Icono = row["Icon"].ToString();
                                                oProceso.Controlador = row["Controller"].ToString();
                                                oProceso.Accion = row["Action"].ToString();
                                                oProceso.Area = row["Area"].ToString();

                                                lstProcesos.Add(oProceso);
                                            }

                                            oModulo.Procesos = lstProcesos;
                                        }


                                    }

                              

                                }
                                oMenu.Modulos = lstModulos;

                            }



                        }


                    }

                }
            }
            catch (Exception ex)
            {

            }

            #endregion

            return lstMenu;
        }

        public List<Menu> MenuUsuario(string Usuario, int aplicacionId)
        {
            Procesos oProceso;
            List<Procesos> lstProcesos = new List<Procesos>();
      
            List<Menu> lstMenu = new List<Menu>();
            List<Procesos> lstprocesos = new List<Procesos>();
            #region -- Obtener Productos --
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new SqlConnection(SystemWebHttpContext.Current.Session["ConexionPolanco"].ToString()))
                {

                    using (SqlCommand cmd = new SqlCommand("Sp_PermisosEvaluaciones", logic))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@usuario", Usuario);
                        cmd.Parameters.AddWithValue("@idCatalogo", aplicacionId);

                        using (SqlDataAdapter adapter = new SqlDataAdapter())
                        {
                            adapter.SelectCommand = cmd;
                            adapter.Fill(dt);
                        }

                        for (int i = 0; i <= dt.Rows.Count - 1; i++)
                        {
                            Menu oMenu = new Menu();
                      
                            List<Modulos> lstModulos = new List<Modulos>();

                            if (int.Parse(dt.Rows[i]["GrandParentId"].ToString()) == 0)
                            {
                             
                                oMenu.IdGrupo = dt.Rows[i]["ParentId"].ToString();
                                oMenu.Icono = dt.Rows[i]["Icon"].ToString();
                                oMenu.NombreGrupo = dt.Rows[i]["Description"].ToString();
                                oMenu.MenuType= dt.Rows[i]["MenuType"].ToString();
                                oMenu.Controlador = dt.Rows[i]["Controller"].ToString();
                                oMenu.Accion = dt.Rows[i]["Action"].ToString();
                                oMenu.Area = dt.Rows[i]["Area"].ToString();
                                oMenu.ModuleKey = dt.Rows[i]["ModuleKey"].ToString();

                                lstMenu.Add(oMenu);

                                foreach (DataRow r in dt.Rows)
                                {

                                    Modulos oModulo = new Modulos();

                                    if (oMenu.IdGrupo == r["GrandParentId"].ToString())
                                    {

                                        oModulo.IdModulo = r["ParentId"].ToString();
                                        oModulo.NombreModulo = r["Description"].ToString();
                                        oModulo.Icono = r["Icon"].ToString();
                                        oModulo.Controlador = r["Controller"].ToString();
                                        oModulo.Accion = r["Action"].ToString();
                                        oModulo.Area = r["Area"].ToString();
                                        oModulo.ModuleKey = r["ModuleKey"].ToString();


                                        lstModulos.Add(oModulo);

                                        /// Validamos que los modulos no tengan procesos
                                        DataRow[] drProcesos = dt.Select("GrandParentId=" + oModulo.IdModulo);

                                        if (drProcesos.Count() > 0)
                                        {
                                            foreach (DataRow row in drProcesos)
                                            {
                                                oProceso = new Procesos();

                                                oProceso.IdModulo = row["ParentId"].ToString();
                                                oProceso.NombreModulo = row["Description"].ToString();
                                                oProceso.Icono = row["Icon"].ToString();
                                                oProceso.Controlador = row["Controller"].ToString();
                                                oProceso.Accion = row["Action"].ToString();
                                                oProceso.Area = row["Area"].ToString();

                                                lstProcesos.Add(oProceso);
                                            }

                                            oModulo.Procesos = lstProcesos;
                                        }


                                    }

                              

                                }
                                oMenu.Modulos = lstModulos;

                            }



                        }


                    }

                }
            }
            catch (Exception ex)
            {

            }

            #endregion

            return lstMenu;
        }
        
       public string ObtenerNumEmpleado (string Usuario)
        {
            string NumEmpleado = string.Empty;
            DataTable dt = new DataTable();
            try
            {
                using (var logic = new SqlConnection(SystemWebHttpContext.Current.Session["ConexioEval"].ToString()))
                {

                    using (SqlCommand cmd = new SqlCommand("SP_ObtenerNumEmpleado", logic))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@usuario", Usuario);

                        using (SqlDataAdapter adapter = new SqlDataAdapter())
                        {
                            adapter.SelectCommand = cmd;
                            adapter.Fill(dt);
                        }


                        for (int i = 0; i <= dt.Rows.Count - 1; i++)
                        {
                            NumEmpleado = dt.Rows[i]["NumEmpleado"].ToString();

                        }

                    }

                }
            }
            catch (Exception ex)
            {

            }

            return NumEmpleado;

        }

    }
}