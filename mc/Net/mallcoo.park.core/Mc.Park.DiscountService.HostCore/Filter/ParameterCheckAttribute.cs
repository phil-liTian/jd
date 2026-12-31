using Mc.Park.DiscountService.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using Newtonsoft.Json;
using System.Net.Http;
using Mc.Park.DiscountService.HostCore.Controllers;
using Mc.Mall.Code;

namespace Mc.Park.DiscountService.HostCore.Filter
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class ParameterCheckAttribute : ActionFilterAttribute, IActionFilter
    {
        public bool IsCheck { get; set; }

        public List<string> CheckItem { get; set; } = new List<string>();

        public ParameterCheckAttribute()
        {
            IsCheck = true;
            this.CheckItem.Add("UID");
        }

        public ParameterCheckAttribute(bool IsCheck)
        {
            this.IsCheck = IsCheck;
            this.CheckItem.Add("UID");
        }

        public ParameterCheckAttribute(bool IsCheck, string itemString)
        {
            this.IsCheck = IsCheck;
            this.CheckItem = (string.IsNullOrWhiteSpace(itemString) ? new List<string>() : itemString.Split(',').ToList());
        }

        public override async Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
        {
            if (IsCheck)
            {
                bool isRight = true;
                var t = actionContext;
                if(t != null && t.ActionArguments != null && t.ActionArguments.Count > 0)
                {
                    if (t.ActionArguments.Keys.Contains("request"))
                    {
                        var val = t.ActionArguments["request"];
                        if (val != null)
                        {
                            var valType = val.GetType();
                            #region 不同返回类型返回默认 （现阶段检查UID为0的直接返回默认）
                            if (CheckItem.Count > 0)
                            {
                                foreach (var item in CheckItem)
                                {
                                    try
                                    {
                                        var pro = valType.GetProperty(item);
                                        if (pro != null)
                                        {
                                            object value = pro.GetValue(val);
                                            if ((pro.PropertyType.IsValueType && (decimal.Parse(value.ToString()) == 0)) ||
                                                (pro.PropertyType.IsClass && (value == null || (pro.PropertyType.Name.ToLower() == "string" && string.IsNullOrWhiteSpace(value.ToString())))))
                                            {
                                                isRight = false;
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            isRight = false;
                                            break;
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        isRight = false;
                                        break;
                                    }
                                }
                            }
                            if (!isRight)
                            {
                                if (val is GetStandardRightsRequest)
                                {
                                    actionContext.Response = actionContext.Request.CreateResponse(new GetStandardRightsResponse()
                                    {
                                        Data = new RightsRuleModel() { IsShow = false }
                                    });
                                }
                                else if (val is DeductStandardRightsRequest)
                                {
                                    actionContext.Response = actionContext.Request.CreateResponse(new DeductStandardRightsResponse()
                                    {
                                        Code = Code.CodeEnum.PermissionDenied.GetValue(),
                                        Message = Code.CodeEnum.PermissionDenied.GetDesc(),
                                        Data = new DeductRightsModel() { }
                                    });
                                }
                                else if (val is RollbackStandardRightsRequest)
                                {
                                    actionContext.Response = actionContext.Request.CreateResponse(new RollbackStandardRightsResponse()
                                    {
                                        Code = Code.CodeEnum.PermissionDenied.GetValue(),
                                        Message = Code.CodeEnum.PermissionDenied.GetDesc(),
                                        Data = new RollbackRightsModel() { }
                                    });
                                }
                            }
                            //if (val is GetStandardRightsRequest res)
                            //{
                            //    if (res.UID == 0)
                            //    {
                            //        actionContext.Response = actionContext.Request.CreateResponse(new GetStandardRightsResponse()
                            //        {
                            //            Data = new RightsRuleModel() { IsShow = false }
                            //        });
                            //    }
                            //}
                            //else if (val is DeductStandardRightsRequest res1)
                            //{
                            //    if (res1.UID == 0)
                            //    {
                            //        actionContext.Response = actionContext.Request.CreateResponse(new DeductStandardRightsResponse()
                            //        {
                            //            Code = Code.CodeEnum.PermissionDenied.GetValue(),
                            //            Message = Code.CodeEnum.PermissionDenied.GetDesc(),
                            //            Data = new DeductRightsModel() { }
                            //        });
                            //    }
                            //}
                            //else if (val is RollbackStandardRightsRequest res2)
                            //{
                            //    if (res2.UID == 0)
                            //    {
                            //        actionContext.Response = actionContext.Request.CreateResponse(new RollbackStandardRightsResponse()
                            //        {
                            //            Code = Code.CodeEnum.PermissionDenied.GetValue(),
                            //            Message = Code.CodeEnum.PermissionDenied.GetDesc(),
                            //            Data = new RollbackRightsModel() { }
                            //        });
                            //    }
                            //}
                            #endregion
                        }
                    }
                }
            }

            await base.OnActionExecutingAsync(actionContext, cancellationToken);
        }

    }
}
