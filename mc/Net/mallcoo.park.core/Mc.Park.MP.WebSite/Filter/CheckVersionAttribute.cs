using Mc.Park.Entity;
using Mc.Park.MP.Repository;
using Mc.Park.MP.WebSite.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Routing;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Park.MP.WebSite.Filter
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class CheckVersionAttribute : ActionFilterAttribute
    {
        private VerSionConfigRepo verSionConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<VerSionConfigRepo>();
            }
        }

        public string ControlName { get; set; }
        public string ActionName { get; set; }

        public CheckVersionAttribute(string cname, string aname)
        {
            ControlName = cname;
            ActionName = aname;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            
            base.OnActionExecuting(filterContext);
        }
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;
            var control = filterContext.Controller as BaseController;
            long mallID = control.Identity.MallID;
            VerSionConfig versionNumber = new VerSionConfig();
            versionNumber = verSionConfigRepo.GetAsync(x => x.MallID == mallID).Result;
            var version = versionNumber != null ? (int)versionNumber.VerSion : 0;//默认为2.0，如果有数据，并且配了3.0则为1

            var data = new { MallID = mallID, GroupID = 6 };
            if (version == 0)
            {
                response.Redirect(control.Url.Action(new UrlActionContext
                {
                    Action = ActionName,
                    Controller = ControlName,
                    Values = data
                }));
                filterContext.Result = new ContentResult
                {
                    Content = nameof(CheckVersionAttribute)
                };
            }
            else
            {
                response.Redirect(control.Url.Action(new UrlActionContext
                {
                    Action = ActionName,
                    Controller = ControlName + "Extend",
                    Values = data
                }));
                filterContext.Result = new ContentResult
                {
                    Content = nameof(CheckVersionAttribute)
                };
            }
            control.ViewBag.version = version;
            base.OnActionExecuted(filterContext);
        }
    }
}