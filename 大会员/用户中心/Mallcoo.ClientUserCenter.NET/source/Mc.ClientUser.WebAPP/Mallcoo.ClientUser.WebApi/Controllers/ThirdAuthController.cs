using Mc.ClientUser.API.ContractModel;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;
using OpenServiceModel = Mc.OPService.ContractModel;


namespace Mc.ClientUser.API.HostCore.Controllers
{
    /// <summary>
    /// 第三方授权、认证
    /// </summary>
    public class ThirdAuthController : BaseApiController
    {
        #region 根据mallID获取AppID
        /// <summary>
        /// 根据mallID获取AppID
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        public OpenServiceModel.ResponseModel<string> GetAppID(long MallID, OPService.Enum.PlatForm pf)
        {
            OpenServiceModel.ResponseModel<string> result = new OpenServiceModel.ResponseModel<string>();

            var request = new OpenServiceModel.GetAppIdRequest()
            {
                MallID = MallID,
                PlatForm = pf
            };
            result = Mc.OPService.Client.APIClient.GetInstance.GetAppID(request);
            return result;
        }
        #endregion

        #region 根据code 获取网页授权 access_token 再 根据access_token 获取用户信息
        /// <summary>
        /// 根据code 获取网页授权 access_token 再 根据access_token 获取用户信息
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="code"></param>
        /// <param name="platForm"></param>
        /// <returns></returns>
        [HttpPost]
        public OpenServiceUserTokenAndInfoCModelResponse GetUserTokenAndInfo(long MallID = 0, string code = null, OPService.Enum.PlatForm platForm = OPService.Enum.PlatForm.WeiXin)
        {
            OpenServiceUserTokenAndInfoCModelResponse result = new OpenServiceUserTokenAndInfoCModelResponse();
            result.Data = new OpenServiceUserTokenAndInfoCModel();

            //根据code 获取网页授权 access_token
            OpenServiceModel.UserTokenPostRequest reqToken = new OpenServiceModel.UserTokenPostRequest()
            {
                MallID = MallID,
                PlatForm = platForm,
                code = code,
            };
            var resToken = Mc.OPService.Client.APIClient.GetInstance.GetUserToken(reqToken);

            //根据access_token 获取用户信息
            if (resToken.Code != Mc.OPService.Code.CodeEnum.Success)
            {
                result.Code = resToken.Code.GetValue();
                result.Message = resToken.Message;
                return result;
            }
            result.Data.Access_Token = resToken.Data.access_token;
            result.Data.Expires_In = resToken.Data.expires_in;
            result.Data.OpenID = resToken.Data.openid;
            OpenServiceModel.UserInfoRequest request = new OpenServiceModel.UserInfoRequest()
            {
                MallID = MallID,
                PlatForm = platForm,
                openid = resToken.Data.openid,
                access_token = resToken.Data.access_token
            };
            var resInfo = OPService.Client.APIClient.GetInstance.GetUserInfo(request);
            if (resInfo.Code == Mc.OPService.Code.CodeEnum.Success)
            {
                result.Data.Mobile = !string.IsNullOrWhiteSpace(resInfo.Data.Mobile) ? resInfo.Data.Mobile : null;
                result.Data.Sex = resInfo.Data.Sex.ToString();
                result.Data.UserName = !string.IsNullOrWhiteSpace(resInfo.Data.UserName) ? resInfo.Data.UserName : null;
                result.Data.PersonBirthday = GetPersonBirthdayFromAlipayFormat(resInfo.Data.PersonBirthday);
            }

            return result;
        }

        /// <summary>
        /// 将支付宝的生日日期格式yyyyMMdd转换为yyyy-MM-dd格式
        /// </summary>
        /// <param name="alipayBirthday">支付宝生日日期格式yyyyMMdd</param>
        /// <returns></returns>
        private static string GetPersonBirthdayFromAlipayFormat(string alipayBirthday)
        {
            if (string.IsNullOrWhiteSpace(alipayBirthday))
            {
                return string.Empty;
            }

            try
            {
                var dt = DateTime.ParseExact(alipayBirthday, "yyyyMMdd", System.Globalization.CultureInfo.CurrentCulture);
                return dt.ToString("yyyy-MM-dd");
            }
            catch
            {
                return string.Empty;
            }
        }

        #endregion
    }
}
