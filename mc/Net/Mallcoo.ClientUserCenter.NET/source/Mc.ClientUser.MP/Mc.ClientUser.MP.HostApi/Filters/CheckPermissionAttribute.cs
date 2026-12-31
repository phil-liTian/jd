using Mallcoo.AspNetCore.MP;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.HostApi.Extensions;
using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace Mc.ClientUser.MP.HostApi.Filters
{
    /// <summary>
    /// 权限判断
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckPermissionAttribute : ActionFilterAttribute
    {
        public PermissionList[] Permission { get; set; }
        public string PermissionMsg { get; set; }
        //public string RedirectUrl { get; set; }
        public string RedirectType { get; set; }

        public int SiteID { get; set; }
        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permission">权限</param>
        public CheckPermissionAttribute(params PermissionList[] permission)
            : this()
        {
            this.Permission = permission;
            SiteID = 5;
        }

        public CheckPermissionAttribute(PermissionList permission, int siteID)
          : this()
        {
            this.Permission = new PermissionList[1] { permission };
            this.SiteID = siteID;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permission">权限</param>
        /// <param name="RedirectType"></param>
        public CheckPermissionAttribute(PermissionList[] permission, string redirectType)
            : this()
        {
            this.Permission = permission;
            this.RedirectType = redirectType;
            SiteID = 5;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CheckPermissionAttribute()
        {
            Order = 15;
        }

        #endregion

        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            //CMSUser user = CMSUserBLL.LoginUser();
            //string.Join(",", Permission.to<string>());
            bool hasPermission = Util.CheckLoginUtil.IsHasPermission(Permission, SiteID);

            if (Permission != null && Permission.Length > 0 && !hasPermission)
            {
                var jsonResponse = new ContentResult
                {
                    Content = JsonConvert.SerializeObject(new ResponseModel() { Code= -199 ,Message= "抱歉，您暂无操作权限！" }),
                    ContentType = "application/json",
                    StatusCode = 200
                };
                filterContext.Result = jsonResponse;
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
