using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace ShoppingMall.CMS.Service.HostWeb.Filters
{

    /// <summary>
    /// 销控校验
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckPMSAttribute : ActionFilterAttribute, IActionFilter
    {
        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            base.OnActionExecuting(actionContext);
        }


        /// <summary>
        /// 获取是否有加入应用市场
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static bool Check(long mallId)
        {
            var result = Mallcoo.PMS.Client.APIClient.GetInstance.Check(new Mallcoo.PMS.Contract.Request.GetMaintRequest
            {
                MallID = mallId,
                ProdCode = "XTSCShoppingMall"
            }) ;
            if (result.Code == Mallcoo.PMS.Code.CodeEnum.Success && result.Data.BizCode==Mallcoo.PMS.Code.CodeEnum.Success )
            {
                return true;
            }
            else
            {
                return false;
            }

        }

    }
}