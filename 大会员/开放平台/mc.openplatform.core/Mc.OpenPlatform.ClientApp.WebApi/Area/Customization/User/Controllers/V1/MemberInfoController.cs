using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.User.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.User.Param;
using Mc.OpenPlatform.ClientApp.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Customization.User.Controllers.V1
{
    /// <summary>
    /// 基础用户信息接口
    /// </summary>
    [Route("Customization/User/MemberInfo/v1")]
    public class MemberInfoController : BaseController
    {

        #region 初始化

        /// <summary>
        /// 用户服务
        /// </summary>
        private static UserService userService = new UserService();

        /// <summary>
        /// 授权登录服务
        /// </summary>
        //private static OAuthService oauthService = new OAuthService();

        #endregion

        #region 通过手机号获取会员信息接口

        /// <summary>
        /// 通过手机号获取会员信息接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByMobile/")]
        public async Task<APIResponse<GetMemberCardByMobileModel>> GetMemberCardByMobile([FromBody]GetMemberCardByMobileParam param)
        {
            if (string.IsNullOrWhiteSpace(param.Mobile))
                return ResponseBuilder.Create<GetMemberCardByMobileModel>(ClientCode.ParamsError);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<GetMemberCardByMobileModel>(ClientCode.BasicInfoIsNull);

            var user = await userService.GetUser(basicInfo.MallID, 2, param.Mobile);
            if (user == null)
                return ResponseBuilder.Create<GetMemberCardByMobileModel>(ClientCode.UserIsNull);

            //查询用户是否存在
            //var ou = await oauthService.GetOpenUser(user.UserID, basicInfo.ProjectID, basicInfo.DevID);
            //if (ou == null)
            //    return ResponseBuilder.Create<GetMemberByMobileModel>(ClientCode.UserIsNull);

            //获取用户信息
            var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = basicInfo.MallID, UID = user.UserID });
            if (resUser.Code != 1 || resUser.Data == null)
            {
                switch (resUser.Code)
                {
                    case 311:
                        return ResponseBuilder.Create<GetMemberCardByMobileModel>(ClientCode.UserIsNull);
                    case 403:
                        return ResponseBuilder.Create<GetMemberCardByMobileModel>(ClientCode.NotMember);
                    default:
                        return ResponseBuilder.Create<GetMemberCardByMobileModel>(ClientCode.Fail);
                }
            }

            switch (resUser.Data.SyncState)
            {
                case ClientUser.Enum.SyncState.Fail:
                    return ResponseBuilder.Create<GetMemberCardByMobileModel>(ClientCode.UserUpgradeFail);
                case ClientUser.Enum.SyncState.NotExis:
                    return ResponseBuilder.Create<GetMemberCardByMobileModel>(ClientCode.NotMember);
                case ClientUser.Enum.SyncState.Processing:
                    return ResponseBuilder.Create<GetMemberCardByMobileModel>(ClientCode.UserInTheUpgrade);
            }

            var result = ResponseBuilder.Create<GetMemberCardByMobileModel>(ClientCode.Success);
            result.Data = new GetMemberCardByMobileModel();
            result.Data.MallCardName = resUser.Data.CardTitle;
            result.Data.MallCardTypeID = resUser.Data.CardTypeID;

            return result;
        }

    }
    #endregion

}
