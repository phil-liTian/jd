using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Business
{
    /// <summary>
    /// 用户工具类
    /// </summary>
    public class UserTools
    {
        #region 重置会员接口返回的Code[会员专用]

        /// <summary>
        /// 重置会员接口返回的Code[会员专用]
        /// </summary>
        /// <param name="Code"></param>
        /// <param name="Message"></param>
        /// <returns></returns>
        public static APIResponse ResetMemberAPICode(int Code, string Message)
        {
            APIResponse result = new APIResponse();
            switch (Code)
            {
                case 311:
                    result.Code = (int)ClientCode.UserIsNull;
                    result.Message = ClientCode.UserIsNull.Description();
                    break;
                case 403:
                    result.Code = (int)ClientCode.NotMember;
                    result.Message = ClientCode.NotMember.Description();
                    break;
                default:
                    result.Code = (int)ClientCode.Fail;
                    result.Message = Message;
                    break;
            }
            return result;
        }

        #endregion

        #region 重置用户接口返回的Code[用户专用]

        /// <summary>
        /// 重置用户接口返回的Code[用户专用]
        /// </summary>
        /// <param name="Code"></param>
        /// <param name="Message"></param>
        /// <returns></returns>
        public static APIResponse ResetUserAPICode(int Code, string Message)
        {
            APIResponse result = new APIResponse();
            switch (Code)
            {
                case 311:
                    result.Code = (int)ClientCode.UserIsNull;
                    result.Message = ClientCode.UserIsNull.Description();
                    break;
                default:
                    result.Code = (int)ClientCode.Fail;
                    result.Message = Message;
                    break;
            }
            return result;
        }

        #endregion

        #region 重置会员异步开卡状态

        /// <summary>
        /// 重置会员异步开卡状态
        /// </summary>
        /// <param name="Code"></param>
        /// <param name="Message"></param>
        /// <returns></returns>
        public static APIResponse ResetAsyncCreateCardState(int Code, string Message)
        {
            APIResponse result = new APIResponse();

            switch (Code)
            {
                case 3:
                    result.Code = (int)ClientCode.UserUpgradeFail;
                    result.Message = ClientCode.UserUpgradeFail.Description();
                    break;
                case 0:
                    result.Code = (int)ClientCode.NotMember;
                    result.Message = ClientCode.NotMember.Description();
                    break;
                case 1:
                    result.Code = (int)ClientCode.UserInTheUpgrade;
                    result.Message = ClientCode.UserInTheUpgrade.Description();
                    break;
                case 2:
                    result.Code = (int)ClientCode.Success;
                    result.Message = ClientCode.Success.Description();
                    break;
            }

            return result;
        }

        #endregion

        #region 生成外网头像地址

        /// <summary>
        /// 生成外网头像地址
        /// </summary>
        /// <param name="url">内网头像地址</param>
        /// <returns></returns>
        public static string GenerateAnExtranetAvatarAddress(string url)
        {
            var avatar = string.Empty;
            if (string.IsNullOrEmpty(url))
            {
                avatar = null;
            }
            else if (url.IndexOf("http://") > -1 || url.IndexOf("https://") > -1)
            {
                avatar = url;
            }
            else
            {
                avatar = Mc.Web.Util.ImageUtility.GetPhotoByUrl(url);
            }

            return avatar;
        } 

        #endregion
    }
}
