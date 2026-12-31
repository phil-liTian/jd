using Mc.MPUserIdentity.Code;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.PayCenter.MP.Filters
{
    /// <summary>
    /// 权限判断
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CheckPermissionWebApiAttribute : ActionFilterAttribute, IActionFilter
    {

        /// <summary>
        /// 权限
        /// </summary>
        public PayCenterPermissionList? Permission { get; set; }

        /// <summary>
        /// 信息
        /// </summary>
        public string PermissionMsg { get; set; }

        /// <summary>
        /// 跳转地址
        /// </summary>
        public string RedirectUrl { get; set; }

        /// <summary>
        /// 跳转类型
        /// </summary>
        public string RedirectType { get; set; }


        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permission">权限</param>
        public CheckPermissionWebApiAttribute(PayCenterPermissionList permission)
        {
            this.Permission = permission;
        }


        public CheckPermissionWebApiAttribute(PayCenterPermissionList permission, string redirectType)
        {
            this.Permission = permission;
            this.RedirectType = redirectType;
        }

        #endregion
        /// <summary>
        /// 判断权限
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnActionExecuting(ActionExecutingContext actionContext)
        {
            //if (Permission != null && !(CheckLoginUtil.IsHasPermission(Permission) || CheckLoginUtil.IsPermissionList(Permission)))
            if (Permission != null && !(Util.CheckLoginUtil.IsHasPermission(Permission.Value)))
            {
                ResponseModel result = new ResponseModel();
                result.Code = (int)CodeEnum.PermissionDenied;
                result.Message = string.IsNullOrEmpty(PermissionMsg) ? "无权限访问" : PermissionMsg;
                actionContext.Result = new JsonResult(result);
                return;
            }
            base.OnActionExecuting(actionContext);
        }
    }
}