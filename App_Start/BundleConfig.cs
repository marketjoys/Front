using System.Web;
using System.Web.Optimization;

namespace InfoJoy.WebUI
{
    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Content/js/jquery-3.3.1.min.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Content/js/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at https://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Content/js/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Content/js/bootstrap.js"));

            bundles.Add(new ScriptBundle("~/bundles/Jsplugins").Include(
                      "~/Content/plugins/metisMenu/jquery.metisMenu.js",
                      "~/Content/plugins/slimscroll/jquery.slimscroll.min.js",

                      "~/Content/plugins/Infojoy-theme/infojoy.js",
                      "~/Content/plugins/Infojoy-theme/pace.min.js",
                      /*"~/Content/plugins/jquery-ui/jquery-ui.min.js",*/

                      //Data Tables
                      "~/Content/plugins/dataTable/jquery.dataTables.min.js",

                      "~/Content/js/info-custom.js"
                      ));

            bundles.Add(new StyleBundle("~/bundle/css").Include(
                      "~/Content/css/bootstrap.min.css", //old bootstrap file
                      /*"~/Content/css/font-awesome.min.css", // old font-awesome.min.css file*/
                      "~/Content/plugins/font-awesome-4.7.0/css/font-awesome.min.css",
                      "~/Content/css/animate.css", //animate.css new file
                      "~/Content/css/style.min.css", //style.css file
                       "~/Content/css/new-style.css" //newstyle.css file
                      ));

            bundles.Add(new StyleBundle("~/bundle/dataTables").Include(                      
                      "~/Content/plugins/dataTable/jquery.dataTables.min.css"
                      )); 
        }
    }
}