using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class CommonController : BaseApiController
    {


        [HttpPost]
        [CheckUserToken]
        public async Task<MallCardGetResponse> GetMallCard(GetMallCardRequest request)
        {
            request.UID = UID;
            return await CommonService.GetMallCard(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<UserGetResponse> GetUserInfo(UserGetRequest request)
        {
            request.UID = UID;
            return await CommonService.GetUserinfo(request);
        }


        /// <summary>
        ///  获取用户信息及卡数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetUserAndMallCardResponse> GetUserAndMallCard(CommonRequest request)
        {
            request.UID = UID;
            return await CommonService.GetUserAndMallCard(request);
        }

        /// <summary>
        ///  获取用户信息，根据手机号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserGetResponse> GetUserInfoByMobile(UserGetRequest request)
        {
            return await CommonService.GetUserInfoByMobile(request);
        }

        /// <summary>
        ///  获取用户信息，根据卡号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallCardGetResponse> GetUserInfoByCardNo(CommonRequest request)
        {
            return await CommonService.GetUserInfoByCardNo(request);
        }
        /// <summary>
        /// 获取用户手机号，根据入参
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetUserMobileByParam(CommonRequest request)
        {
            return await CommonService.GetUserMobileByParam(request);
        }

        /// <summary>
        ///  获取用户手机号-带星号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetUserMobileHide(UserGetRequest request)
        {
            request.UID = UID;
            return await CommonService.GetUserMobileHide(request);
        }
      
        /// <summary>
        /// 获取商场卡等级配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MemberCardConfigResponse> GetMemberCardConfig(MemberCardConfigRequest request)
        {
            return await CommonService.GetMemberCardConfig(request);
        }
 
    }
}
