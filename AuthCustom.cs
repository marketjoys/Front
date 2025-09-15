using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Security;

namespace InfoJoy.WebUI
{
    public class AuthCustomAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);
            OnAuthorizationHelp(filterContext);

        }
        internal void OnAuthorizationHelp(AuthorizationContext filterContext)
        {
            if (filterContext.Result is HttpUnauthorizedResult)
            {
                if (filterContext.HttpContext.Request.IsAjaxRequest())
                {
                    filterContext.HttpContext.Response.StatusCode = 401;
                    filterContext.HttpContext.Response.End();
                }
            }
        }

    }
    public class NoAccess : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx.Session["IsAdmin"].Equals("True"))
            {
                return true;
            }
            else
                httpContext.Response.Redirect("~/Error/Error");
            return false;
        }
    }
    public class SessionTimeOutAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {

            Controller controller = filterContext.Controller as Controller;


            HttpContext httpContext = HttpContext.Current;
            var rd = httpContext.Request.RequestContext.RouteData;
            string currentAction = rd.GetRequiredString("action");
            string currentController = rd.GetRequiredString("controller");

            if (HttpContext.Current.Session["UserId"] == null)
            {
                filterContext.Result = new RedirectResult("~/Account/Login?ReturnUrl=" + currentController + "/" + currentAction);
                return;
            }
            base.OnActionExecuting(filterContext);
        }
    }

    public class CheckRoleAuthorizationAttribute : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            var userrole = HttpContext.Current.Session["UserRole"].ToString();

            if (userrole == "Admin")
            {
                return false;
            }
            else if (userrole == "SuperAdmin")
            {
                httpContext.Response.Redirect("~/Error/Error");
                return false;
            }
            else
            {
                return true;
            }

        }
    }
    public class AdminRoleAttribute : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {          
            if (HttpContext.Current.Session["UserRole"] != null)
            {
                var UserRole = HttpContext.Current.Session["UserRole"];
                if (UserRole.Equals("SuperAdmin"))
                {
                    return true;
                }
                else
                {
                    httpContext.Response.Redirect("~/Error/AccessDenied");
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
    }
    public class TenantRoleAttribute : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            if (HttpContext.Current.Session["UserRole"] != null)
            {
                var UserRole = HttpContext.Current.Session["UserRole"].ToString();

                if (UserRole.Equals("Admin") || UserRole.Equals("User"))
                {
                    return true;
                }
                else
                {
                    httpContext.Response.Redirect("~/Error/AccessDenied");
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
    }
    public class CheckRolesAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);
            var UserRole = filterContext.HttpContext.User.IsInRole("SuperAdmin");
            // Redirect to the login page if necessary
            if (!filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                filterContext.Result = new RedirectResult(System.Web.Security.FormsAuthentication.LoginUrl + "?returnUrl=" + filterContext.HttpContext.Request.Url);
                return;
            }

            // Redirect to your "access denied" view here
            if (filterContext.Result is HttpUnauthorizedResult)
            {
                filterContext.Result = new RedirectResult("~/Account/Denied");
            }
        }
    }
}