using Mallcoo.AspNetCore.Tracing.Filters;
using Mc.Gift.MP.API.HostWeb.Filters;
using Mc.Gift.MP.API.HostWeb.Util;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Gift.MP.API.HostWeb.Controller
{
    [Route("[controller]/[action]")]
    [ApiController]
    [CheckLogin]
    [Basic]
    [Tracing]
    public class BaseController : ControllerBase, IAuthorize
    {
        /// <summary>
        /// 用户身份
        /// </summary>
        public IdentityContext? Identity { get; set; }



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
    }
}
