using Mallcoo.AspNetCore.MP;
using Mc.Invite.MP.Models;
using Mc.Invite.MP.WebSite.Filters;
using Mc.Invite.MP.WebSite.Util;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.MPUserIdentity.Enum;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using System.Text.Encodings.Web;
using System.Web;

namespace Mc.Invite.MP.WebSite.Controllers
{
    [CheckLogin]
    [Basic]
    public class BaseController : Controller, IAuthorize
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public string its { get; set; }

        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        /// <summary>
        /// 用户身份信息
        /// </summary>
        public IdentityContext Identity { get; set; }

        public override Task OnActionExecutionAsync(ActionExecutingContext filterContext, ActionExecutionDelegate next)
        {
            var request = filterContext.HttpContext.Request;
            MallID = request.TryGetValue("mallID") != null ? Convert.ToInt64(request.TryGetValue("mallID", "0").Trim()) : 0;
            if(MallID == 0)
            {
                MallID = request.TryGetValue("mallid") != null ? Convert.ToInt64(request.TryGetValue("mallid", "0").Trim()) : 0;
            }
            ShopID = request.TryGetValue("shopID") != null ? Convert.ToInt64(request.TryGetValue("shopID", "0").Trim()) : 0;
            ViewBag.mallID = MallID;
            ViewBag.MallID = MallID;
            ViewBag.shopID = ShopID;
            #region 全局过滤AntiXss
            var htmlEncoder = filterContext.HttpContext.RequestServices.GetService<HtmlEncoder>();
            Dictionary<string, string> paraDic = new Dictionary<string, string>();
            foreach (var item in filterContext.ActionArguments)
            {
                if (item.Value is System.String)
                {
                    paraDic.Add(item.Key, (string.IsNullOrEmpty(item.Value as string) ? string.Empty : System.Web.HttpUtility.HtmlDecode(htmlEncoder.Encode(System.Web.HttpUtility.HtmlDecode(System.Web.HttpUtility.UrlDecode(item.Value as string))))));
                }
            }
            foreach (var item in paraDic)
            {
                filterContext.ActionArguments.Remove(item.Key);
                filterContext.ActionArguments.Add(item.Key, item.Value);
            }
            #endregion
            //获得当前URL的Controller和Action
            string controller = filterContext.RouteData.Values["controller"].ToString().Trim();
            string action = filterContext.RouteData.Values["action"].ToString().Trim();
            string __its = request.Query["__its"];


            ViewBag.appID = MallID > 0 ? 5 : 4;
            ViewBag.GroupID = MallID > 0 ? 1 : 0;


            ViewBag.currentPagesUrl = string.Format("{0}/{1}", controller, action);
            //处理同一路由不同页面的问题
            if (__its != null)
            {
                its = __its;
                ViewBag.currentPagesUrl = string.Format("{0}/{1}?__its={2}", controller, action, Convert.ToInt32(__its));
            }

            return base.OnActionExecutionAsync(filterContext, next);
        }

        /// <summary>
        /// 返回JsonResult
        /// </summary>
        /// <param name="data"></param>
        /// <param name="behavior"></param>
        /// <returns></returns>
        protected JsonResult JsonResult(object data)
        {
            return Json(data);
        }

        /// <summary>
        /// 判断当前用户是否有权限操作相应商场
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public bool CheckMallPermission(long? mallID)
        {
            var flag = false;

            if (mallID.HasValue)
            {
                flag = Identity.CMSUser.IdentityType == CMSUserType.InnerUser
                    || Identity.CMSUser.MallIDList.Contains(mallID.Value);
            }

            return flag;
        }



        /// <summary>
        /// 判断隐私字段权限
        /// </summary>
        /// <param name="permission"></param>
        /// <param name="type">1：列表，2导出</param>
        /// <returns></returns>
        public bool CheckDataPermission(DataPermissionList permission, int? type = 1)
        {
            if (Identity.CMSUser.ID > 0
        && Identity.CMSUser.DataPermission != null
        && Identity.CMSUser.DataPermission.IsSensitiveFieldControl
        && Identity.CMSUser.DataPermission.SensitiveFieldNameList != null && Identity.CMSUser.DataPermission.SensitiveFieldNameList.Count > 0)
            {
                if ((type == 1 && Identity.CMSUser.DataPermission.IsSensitiveFieldQuery) || (type == 2 && Identity.CMSUser.DataPermission.IsSensitiveFieldExport))
                {
                    if (Identity.CMSUser.DataPermission.SensitiveFieldNameList.Contains(permission.ToString()))
                    {
                        return true;
                    }
                }

            }
            return false;
        }

        /// <summary>
        /// 字符串指定位置替换成*
        /// </summary>
        /// <param name="value"></param>
        /// <param name="startLen"></param>
        /// <param name="endLen"></param>
        /// <param name="specialChar"></param>
        /// 手机号：ReplaceWithSpecialChars(sc.Mobile,3,4,isReplace:true)
        // 姓名： ReplaceWithSpecialChars(userinfo.UserName, 1, 0, isReplace: true)
        //身份证号：ReplaceWithSpecialChars(userinfo.IDNum, 3, 4, isReplace: true)
        //地址：ReplaceWithSpecialChars(userinfo.Address, 3, 0, isReplace: true)
        //Email：ReplaceWithSpecialChars(userinfo.Email, 3, endEmailIndex, isReplace: true)
        //车牌号：ReplaceWithSpecialChars(userinfo.CarNO, 3, 1, isReplace: true)
        //：ReplaceWithSpecialChars(userinfo.NickName, 1, 0, isReplace: true)

        /// <returns></returns>
        public string ReplaceWithSpecialChars(string value, int startLen = 4, int endLen = 4, char specialChar = '*', bool isReplace = true)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(value) || !isReplace)
                {
                    return value;
                }
                int lenth = value.Length - startLen - endLen;
                if (lenth <= 0)
                {
                    return value;
                }
                string replaceStr = value.Substring(startLen, lenth);
                string specialStr = string.Empty;
                for (int i = 0; i < replaceStr.Length; i++)
                {
                    specialStr += specialChar;
                }
                value = value.Substring(0, startLen) + specialStr + value.Substring(startLen + lenth, endLen);
            }
            catch (Exception)
            {
                throw;
            }
            return value;
        }

        /// <summary>
        /// 异常页面
        /// </summary>
        /// <returns></returns>
        public ActionResult RedirectError(int? id, string msg="")
        {
            string err = null;
            if (id.HasValue)
            {
                switch (id.Value)
                {
                    case 1:
                        err = "你无权访问该页面！";
                        break;
                    case 2:
                        err = "参数错误！";
                        break;
                    case 3:
                        err = "暂未开通该功能，请联系客服人员开通！";
                        break;
                    default:
                        break;
                }
            }
            return new RedirectResult(string.Format("/Home/Error?msg={0}", HttpUtility.UrlEncode(!string.IsNullOrEmpty(msg) ? msg : err)));
        }

        /// <summary>
        /// 查询指定商场下的商场信息
        /// </summary>
        /// <param name="mallids"></param>
        /// <returns></returns>
        public static async Task<List<SimpleMallModel>> GetMallList(List<long> mallids)
        {
            var mallList = await Mc.Mall.Client.APIClient.GetInstance.GetAllMallListAsync(new Mall.Service.ContractModel.GetAllMallListRequest
            {
            });
            if (mallList.Code != 1)
            {
                return new List<SimpleMallModel>();
            }
            var allMallList = mallList.Data.Select(e => new SimpleMallModel
            {
                ID = e.MallID,
                Name = e.MallName,
            }).ToList();
            if (mallids != null && mallids.Count > 0)
            {
                allMallList = allMallList.Where(e => mallids.Contains(e.ID)).ToList();
            }
            return allMallList;
        }
    }
}