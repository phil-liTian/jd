using Mc.Invite.MP.Areas.OAM.Filter;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.MPUserIdentity.Enum;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.Invite.MP.Areas.OAM.Controllers
{
    [BasicOA]
    [CheckOALogin]
    public class BaseOAController : Controller, IAuthorize
    {
        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            Formatting = Formatting.None,
            NullValueHandling = NullValueHandling.Ignore
        };

        /// <summary>
        /// 用户身份信息
        /// </summary>
        public IdentityContext Identity { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID
        {
            get { return Identity.MallID > 0 ? Identity.MallID : Identity.CMSUser.MallIDList[0]; }
        }

        public string MallName
        {
            get { return !string.IsNullOrWhiteSpace(Identity.MallName) ? Identity.MallName : Identity.CMSUser.MallName; }
        }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID
        {
            get { return Identity.ShopID; }
        }

        /// <summary>
        /// 商户名
        /// </summary>
        public string ShopName
        {
            get { return !string.IsNullOrWhiteSpace(Identity.ShopName) ? Identity.ShopName : Identity.CMSUser.ShopName; }
        }



        public long UserID
        {
            get { return Identity.CMSUser.ID; }
        }


        public string UserName
        {
            get { return Identity.CMSUser.Name; }
        }

        public string Mobile
        {
            get { return Identity.CMSUser.Mobile; }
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
    }
}
