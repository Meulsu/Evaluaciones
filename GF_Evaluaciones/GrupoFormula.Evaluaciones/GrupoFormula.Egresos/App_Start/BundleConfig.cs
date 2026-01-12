using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Optimization;

namespace GrupoFormula.Evaluaciones
{
    public class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            //--------------------------------------------------------------------------------------------
            //SCRIPTS
            //--------------------------------------------------------------------------------------------
            //Referencias predeterminadas

            bundles.Add(new ScriptBundle("~/bundles/Polanco/default-js").Include(
                                                                            "~/Content/Polanco/Global/Plugins/jquery.min.js",
                                                                            "~/Scripts/modernizr-2.8.3.js",
                                                                            "~/Scripts/bootstrap.min.js"
                                                                            ));

            bundles.Add(new ScriptBundle("~/bundles/Polanco/default-rtl-js").Include(
                                                                            "~/Content/Polanco/Global/Plugins/jquery.min.js",
                                                                            "~/Scripts/modernizr-2.8.3.js",
                                                                            "~/Scripts/bootstrap-rtl.js"
                                                                            ));


            bundles.Add(new ScriptBundle("~/Scripts/Polanco/Global-js").Include(
                                                                            "~/Scripts/Polanco/Global/Plugins/js.cookie.min.js",
                                                                            "~/Scripts/Polanco/Global/Plugins/jquery-slimscroll/jquery.slimscroll.min.js",
                                                                            "~/Scripts/Polanco/Global/Plugins/jquery.blockui.min.js",
                                                                            "~/Scripts/Polanco/Global/Plugins/bootstrap-switch/js/bootstrap-switch.min.js",
                                                                            "~/Content/Polanco/Global/Plugins/datatables/datatables.min.js",
                                                                            "~/Content/Polanco/Global/Plugins/datatables/datatables.all.min.js",
                                                                            "~/Content/Polanco/Global/Plugins/datatables/plugins/bootstrap/datatables.bootstrap.js",
                                                                            "~/Scripts/Polanco/Global/scripts/app.min.js"
                                                                            ));

            bundles.Add(new ScriptBundle("~/Scripts/Polanco/Layout-js").Include(

                                                                            "~/Scripts/Polanco/Layout/Scripts/layout.min.js",
                                                                            "~/Scripts/Polanco/Layout/Scripts/demo.js",
                                                                            "~/Scripts/Polanco/Layout/global/scripts/quick-sidebar.js",
                                                                            "~/Scripts/Polanco/Layout/global/scripts/quick-nav.min.js",
                                                                            "~/Scripts/Polanco/Layout/global/scripts/quick-sidebar.min.js",
                                                                            "~/Scripts/jquery.unobtrusive-ajax.js",
                                                                            "~/Scripts/Polanco/Layout/Scripts/layout.min.js",



                                                                            "~/assets/global/plugins/typeahead/handlebars.min.js",//26092017 MM
                                                                            "~/assets/global/plugins/typeahead/typeahead.bundle.min.js",//26092017 MM
                                                                            //"~/assets/pages/scripts/components-typeahead.js",//26092017 MM


                                                                            "~/Content/bootstrap-toastr/toastr.min.js", // 20170911 MC
                                                                            "~/Content/bootstrap-datepicker/js/bootstrap-datepicker.min.js", // 20170911 MC
                                                                            "~/Content/Otros/todo-2.min.js", // 20170911 MC
                                                                          

                                                                            //"~/Content/bootstrap-typeahead/components-typeahead.js", // 20170925 MC
                                                                            //"~/Content/typeahead/typeahead.bundle.min.js", // 20170925 MC
                                                                            //"~/Content/typeahead/handlebars.min.js", // 20170925 MC

                                                                            //"~/assets/pages/scripts/components-select2.min.js", // 20170925 MC                                                                            
                                                                            //"~/assets/global/plugins/select2/js/select2.js", // 20171017 MC
                                                                            //"~/Scripts/Polanco/pages/scripts/components-select2.min.js", // 20170925 MC


                                                                            "~/Content/Polanco/Pages/Plugins/bootstrap-fileinput/bootstrap-fileinput.js",
                                                                            "~/Content/Polanco/Global/Plugins/bootstrap-select/js/bootstrap-select.min.js", /* Jjav multiselect */
                                                                            "~/Content/Polanco/Global/Plugins/jquery-multi-select/js/jquery.multi-select.js", /* Jjav multiselect */
                                                                            "~/Content/Polanco/Global/Plugins/select2/js/select2.full.min.js" /* Jjav multiselect */
                                                                        ));

            //--------------------------------------------------------------------------------------------
            //ESTILOS
            //--------------------------------------------------------------------------------------------
            //Referencias Polanco

            bundles.Add(new StyleBundle("~/Content/Polanco/GlobalMandatory-css").Include(
                                                                                    "~/Content/Polanco/Global/Plugins/font-awesome/css/font-awesome.min.css",
                                                                                    "~/Content/Polanco/Global/plugins/simple-line-icons/simple-line-icons.min.css",
                                                                                    "~/Content/Polanco/Global/plugins/bootstrap-switch/css/bootstrap-switch.min.css",
                                                                                    "~/Content/Polanco/Global/Plugins/datatables/datatables.min.css",
                                                                                    "~/Content/Polanco/Global/css/components-rounded.min.css",
                                                                                    "~/Content/Polanco/Global/css/components.min.css",
                                                                                    "~/Content/Polanco/Global/css/plugins-md.min.css",

                                                                                    "~/assets/global/plugins/typeahead/typeahead.css",//26092017 MM


                                                                                    "~/Content/bootstrap-toastr/toastr.css", // 20170911 MC
                                                                                    "~/Content/bootstrap-datepicker/css/bootstrap-datepicker3.min.css", // 20170921 MC

                                                                                    //"~/Content/typeahead/typeahead.css", // 20170925 MC
                                                                                    "~/assets/global/plugins/select2/css/select2-bootstrap.min.css", // 20170925 MC
                                                                                    "~/assets/global/plugins/select2/css/select2.css", // 20171017 MC



                                                                                    "~/Content/Polanco/Global/css/plugins.min.css",
                                                                                    "~/Content/Polanco/Global/Plugins/datatables/plugins/bootstrap/datatables.bootstrap.css",
                                                                                    "~/Content/Polanco/Global/css/plugins-md.min.css",
                                                                                   // "~/Content/Polanco/Global/Plugins/bootstrap-modal/css/bootstrap-modal-bs3patch.css",
                                                                                   //  "~/Content/Polanco/Global/Plugins/bootstrap-modal/css/bootstrap-modal.css",
                                                                                   "~/Content/Polanco/Global/Plugins/bootstrap/css/bootstrap.min.css",
                                                                                    "~/Content/Polanco/Global/Plugins/bootstrap-select/css/bootstrap-select.css", /* Jjav multiselect */
                                                                                    "~/Content/Polanco/Global/Plugins/jquery-multi-select/css/multi-select.css", /* Jjav multiselect */
                                                                                    "~/Content/Polanco/Global/Plugins/select2/css/select2.min.css",
                                                                                    "~/Content/Polanco/Global/Plugins/select2/css/select2-bootstrap.min.css",
                                                                                    //"~/Content/Polanco/Global/Plugins/bootstrap-datepicker/css/bootstrap-datepicker3.css",
                                                                                    "~/Content/Polanco/Global/Plugins/bootstrap-wysihtml5/bootstrap-wysihtml5.css",
                                                                                    "~/Content/Polanco/Global/Plugins/bootstrap-markdown/css/bootstrap-markdown.min.css"
                                                                                ));

            bundles.Add(new StyleBundle("~/Content/Polanco/PageLevel-css").Include(
                                                                                    "~/Content/Polanco/Pages/Plugins/bootstrap-datetimepicker/css/daterangepicker.min.css",
                                                                                    "~/Content/Polanco/Pages/Plugins/morris/morris.css",
                                                                                    "~/Content/Polanco/Pages/Plugins/fullcalendar/fullcalendar.min.css",
                                                                                    "~/Content/Polanco/Pages/Plugins/jqvmap/jqvmap/jqvmap.css",
                                                                                    "~/Content/Polanco/Pages/Plugins/bootstrap-fileinput/bootstrap-fileinput.css"
                                                                                ));

            bundles.Add(new StyleBundle("~/Content/Polanco/ThemeGlobal-css").Include(
                                                                                    "~/Content/Polanco/Theme/css/components.min.css",
                                                                                    "~/Content/Polanco/Theme/css/plugins.min.css"
                                                                                ));

            bundles.Add(new StyleBundle("~/Content/Polanco/ThemeLayout-css").Include(
                                                                                    "~/Content/Polanco/Layout/layout.css",
                                                                                    "~/Content/Polanco/Layout/themes/darkblue.min.css",
                                                                                    "~/Content/Polanco/Layout/custom.min.css"



                                                                                ));

            //--------------------------------------------------------------------------------------------
            //LENGUAJES
            //--------------------------------------------------------------------------------------------
            //Selección de idiomas
            bundles.Add(new StyleBundle("~/Idioma/css-css").Include(
                                                                    "~/Content/Polanco/Global/Plugins/bootstrap/css/bootstrap.css",
                                                                    "~/Content/site.css"
                                                                ));

            bundles.Add(new StyleBundle("~/Idioma/css-rtl-css").Include(
                                                                      "~/Content/Polanco/Global/Plugins/bootstrap/css/bootstrap-rtl.css",
                                                                      "~/Content/site.css"
                                                                    ));

            //bundles.Add(new StyleBundle("~/Content/Default").Include("~/Content/bootstrap.css", "~/Content/site.css"));
        }
    }
}