using Mallcoo.LiteApp.Enum;
using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.ContractModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mallcoo.LiteApp.MP.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CheckPermisssionWebApiAttribute : ActionFilterAttribute
    {
        public static int SiteID = 33;

        public string[] Permission { get; set; }
        public string PermissionMsg { get; set; }
        public string RedirectUrl { get; set; }


        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permission">权限</param>
        public CheckPermisssionWebApiAttribute(params string[] permission)
        {
            this.Permission = permission;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permission">权限</param>
        public CheckPermisssionWebApiAttribute(params LiteAppPermissionList[] permission)
        {
            this.Permission = permission?.Select(l => l.ToString()).ToArray();
        }

        #endregion

        public override void OnActionExecuting(ActionExecutingContext actionContext)
        {
            if (Permission != null && !(IsPermissionList(Permission)))
            {
                ResponseModel result = new ResponseModel();
                result.Code = Mc.MPUserIdentity.Code.CodeEnum.PermissionDenied;
                result.Message = string.IsNullOrEmpty(PermissionMsg) ? "无权限访问" : PermissionMsg;
                actionContext.Result = new JsonResult(result);
                return;
            }
            base.OnActionExecuting(actionContext);
        }

        public static bool IsPermissionList(params string[] permissionName)
        {
            //权限相关
            List<PermissionParam> perParamList = new List<PermissionParam>();
            List<Tuple<int, string>> permissionNameList = new List<Tuple<int, string>>();
            if (permissionName != null && permissionName.Count() > 0)
            {
                for (int j = 0; j < permissionName.Count(); j++)
                {
                    permissionNameList.Add(new Tuple<int, string>(SiteID, permissionName[j]));
                }
            }

            permissionNameList.GroupBy(l => l.Item1).ToList().ForEach(l =>
            {
                PermissionParam permission = new PermissionParam()
                {
                    SiteID = l.Key,
                    PermissionNameList = l.Select(m => m.Item2).ToList()
                };
                perParamList.Add(permission);
            });
            AuthorityParam authorityParam = new AuthorityParam()
            {
                PerParamList = perParamList
            };
            var userPermissionList = AuthAPIClient.GetInstance.GetAuthorityList(authorityParam);
            if (userPermissionList.Code == Mc.MPUserIdentity.Code.CodeEnum.Success && userPermissionList.Data != null && userPermissionList.Data.Count > 0)
            {
                return true;
            }
            return false;
        }

    }
}