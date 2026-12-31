using Mc.Park.DiscountService.ContractModel;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;


namespace Mc.Park.ClientApp.WebApi.Filter
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CheckRequestAttribute : ActionFilterAttribute, IActionFilter
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext actionContext, ActionExecutionDelegate next)
        {
            try
            {
                bool hasToken = false;
                Regex re = new Regex(@"/\d{5}/");
                var referrer = actionContext.HttpContext.Request.Headers["Referrer"];
                var Uri = actionContext.HttpContext.Request.GetDisplayUrl();
                //var properties = actionContext.Request.Properties;
                //var temp = actionContext.Request.GetRouteData();
                string MallID_Refer = string.Empty;
                string MallID_Uri = string.Empty;
                var mc = re.Matches(referrer + "/");
                foreach (Match item in mc)
                {
                    MallID_Refer = item.Value;
                    break;
                }
                mc = re.Matches(Uri + "/");
                foreach (Match item in mc)
                {
                    MallID_Uri = item.Value;
                    break;
                }
                string MallIDKey = "MallID";
                string key = "Header";
                string FieldName = "Token";
                var actionArguments = actionContext.ActionArguments["request"];
                if (actionArguments != null)
                {
                    var valType = actionArguments.GetType();
                    try
                    {
                        var pro = valType.GetProperty(MallIDKey);
                        if (pro != null)
                        {
                            object value = pro.GetValue(actionArguments);
                            if (value != null)
                            {
                                MallID_Uri = value.ToString();
                            }
                        }
                    }
                    catch { }
                }

                //if (((!string.IsNullOrWhiteSpace(MallID_Refer) && MallID_Refer.Trim('/') != MallID_Uri)))
                //{
                //    actionContext.Response = actionContext.Request.CreateResponse();
                //}

                if ((!string.IsNullOrWhiteSpace(MallID_Refer) && MallID_Refer.Trim('/') != MallID_Uri))
                {
                    //actionContext.Response = actionContext.Request.CreateResponse(System.Net.HttpStatusCode.OK);
                    actionContext.Result = new JsonResult(new ResponseModel()
                    {
                        Code = 1110,
                        Message = $"车辆不在场内"
                    });
                }
            }
            catch (Exception ex)
            {
            }
            
            await base.OnActionExecutionAsync(actionContext, next);
        }
    }
}
