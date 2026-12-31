using Mc.ClientUser.API.Business;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.ClientUser.API.HostCore.Controllers
{
    public class IdentityController : BaseApiController
    {
        private UserBusiness userBusiness = new UserBusiness();

        // [HttpPost]
        // public async Task<UserLoginCModelResponse> Login(ContractModel.UserRegisterAndLoginRequest request)
        // {
        //     UserLoginCModelResponse result = new UserLoginCModelResponse();
        //     if (request.MallID <= 0)
        //     {
        //         result.Code = CodeEnum.ParamsError.GetValue();
        //         result.Message = CodeEnum.ParamsError.GetDesc();
        //         return result;
        //     }
        //     //是否是有mobile的user
        //     bool isMobileUser = false;
        //     long mobileUserID = 0;
        //     if (!string.IsNullOrWhiteSpace(request.Mobile))
        //     {
        //         var user = await userBusiness.Get(request.MallID, request.Mobile);
        //         if (user != null && user.Data != null)
        //         {
        //             mobileUserID = user.Data.ID;
        //             isMobileUser = true;
        //         }
        //     }
        //     //是否是有WeChat openid的user
        //     bool isWeChatUser = false;
        //     long wechatUserID = 0;
        //     if (request.SNSType == SNSType.WeiXin && !string.IsNullOrWhiteSpace(request.WeChatOpenID))
        //     {
        //         GetUserSNSInfoRequest reqWeChat = new GetUserSNSInfoRequest()
        //         {
        //             MallID = request.MallID,
        //             OpenID = request.WeChatOpenID,
        //             SNSType = SNSType.WeiXin
        //         };
        //         var userWeChat = Service.Client.APIClient.GetInstance.GetUserSNSInfo(reqWeChat);
        //         if (userWeChat != null && userWeChat.Data != null)
        //         {
        //             wechatUserID = userWeChat.Data.UserID;
        //             isWeChatUser = true;
        //         }
        //     }
        //
        //     //已经存在一个有 openid 但没有手机号的user（完善手机号）
        //     //已经存在一个有手机号但没有openid 的user（完善openid）
        //     //手机号user一个，openid user一个（合并openid user 到有mobile user上）
        //     if ((!isMobileUser && isWeChatUser) || (isMobileUser && !isWeChatUser) || (isMobileUser && isWeChatUser && (mobileUserID != wechatUserID)))
        //     {
        //         UserPostRequestV2 reqUser = new UserPostRequestV2()
        //         {
        //             UserPostCModel = new UserPostCModel()
        //             {
        //                 MallID = request.MallID,
        //                 SNSType = SNSType.WeiXin,
        //                 OpenID = request.WeChatOpenID,
        //                 Mobile = request.Mobile
        //             }
        //         };
        //         var resUser = Service.Client.APIClient.GetInstance.PostUser(reqUser);
        //         if (resUser.Code != CodeEnum.Success.GetValue())
        //         {
        //             result.Code = resUser.Code;
        //             result.Message = resUser.Message;
        //             return result;
        //         }
        //     }
        //
        //     //登录
        //     LoginForThirdRequest reqLogin = new LoginForThirdRequest()
        //     {
        //         MallID = request.MallID,
        //         Mobile = request.Mobile,
        //         OpenID = request.WeChatMiniProgramOpenID,
        //         SNSType = SNSType.WeChatMiniProgram
        //     };
        //     var resLogin = await Service.Client.APIClient.GetInstance.LoginForThirdAsync(reqLogin);
        //     if (resLogin.Code != CodeEnum.Success.GetValue())
        //     {
        //         result.Code = resLogin.Code;
        //         result.Message = resLogin.Message;
        //         return result;
        //     }
        //     result.Data = ModelConverter.ConvertObject<UserLoginCModel, UserLoginCModel>(resLogin.Data);
        //     return result;
        //
        //
        //     ////手机号、openid 关联的user都没有（注册新user）
        //     //if(!isMobileUser && !isWeChatUser)
        //     //{
        //     //    LoginForThirdRequest reqThird = new LoginForThirdRequest()
        //     //    {
        //     //        MallID=request.MallID,
        //     //        m
        //     //    };
        //     //    Service.Client.APIClient.GetInstance.LoginForThird()
        //     //}
        //
        //
        //
        //     //return await ClientUser.Service.Client.APIClient.GetInstance.LoginAsync(request);
        // }
    }
}
