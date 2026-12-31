using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.WFJ;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public static class WFJService
    {

        public static async Task<ResponseModel<string>> GetUnionId(UnionIdRequest request)
        {
            var UserTokenRes = await OPService.Client.APIClient.GetInstance.GetUserTokenAsync(new OPService.ContractModel.UserTokenPostRequest() { MallID = request.MallID,code= request .Code});
            if (UserTokenRes.Code!= OPService.Code.CodeEnum.Success)
            {
                return new ResponseModel<string>()
                {
                    Code = UserTokenRes.Code.GetValue(),
                    Message = UserTokenRes.Message
                };
            }
            //// 查询微信用户信息
            //var userRes = await OPService.Client.APIClient.GetInstance.GetUserInfoAsync(new OPService.ContractModel.UserInfoRequest
            //{
            //    MallID=request.MallID,
            //    access_token = "",
            //    openid = userAppIDRes.Data,
            //});
            //if (userRes.Code == OPService.Code.CodeEnum.Success)
            //{
            //    return new ResponseModel<string>()
            //    {
            //        Code = userRes.Code.GetValue(),
            //        Message = userRes.Message
            //    };
            //}
            return new ResponseModel<string>()
            {
               Data= UserTokenRes.Data.unionid
            };
        }

        public static async Task<ResponseModel<string>> GetBaseUserInfo(UnionIdRequest request)
        {
            var UserTokenRes = await OPService.Client.APIClient.GetInstance.GetBaseUserInfoAsync(new OPService.ContractModel.BaseUserInfoRequest() { MallID = request.MallID, OpenID = request.Code });
            if (UserTokenRes.Code != OPService.Code.CodeEnum.Success)
            {
                return new ResponseModel<string>()
                {
                    Code = UserTokenRes.Code.GetValue(),
                    Message = UserTokenRes.Message
                };
            }
            //// 查询微信用户信息
            //var userRes = await OPService.Client.APIClient.GetInstance.GetUserInfoAsync(new OPService.ContractModel.UserInfoRequest
            //{
            //    MallID=request.MallID,
            //    access_token = "",
            //    openid = userAppIDRes.Data,
            //});
            //if (userRes.Code == OPService.Code.CodeEnum.Success)
            //{
            //    return new ResponseModel<string>()
            //    {
            //        Code = userRes.Code.GetValue(),
            //        Message = userRes.Message
            //    };
            //}
            return new ResponseModel<string>()
            {
                Data = UserTokenRes.Data.Unionid
            };
        }
    }
}
