using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class UserSNSInfoController : BaseApiController
    {
        /// <summary>
        /// 微信关注
        /// </summary>
        /// <returns></returns>

        [HttpPost]
        public async Task<ResponseModel> WxSubscribe(WxSubRequest request)
        {
            return await UserSNSInfoService.WxSubscribe(request);
        }
        /// <summary>
        /// 微信取消关注
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> CancleWxSub(CancleWxSubRequest request)
        {
            return await UserSNSInfoService.CancleWxSub(request);
        }

        /// <summary>
        /// 微信用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetWxUserInfoResponse> GetWxUserInfo(GetWxUserInfoRequest request)
        {
            return await UserSNSInfoService.GetWxUserInfo(request);
        }
        /// <summary>
        /// 集团商场微信登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> GroupLoginWX(GroupLoginWXRequest request)
        {
            return await UserSNSInfoService.GroupLoginWX(request);
        }

        /// <summary>
        /// 获取 SNS用户OpenID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserSNSInfoResponse> GetUserSNSInfo(GetUserSNSInfoRequest request)
        {
            return await UserSNSInfoService.GetUserSNSInfo(request);
        }

        /// <summary>
        /// 批量获取SNS用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetBatchUserSNSInfoResponse> GetBatchUserSNSInfo(GetBatchUserSNSInfoRequest request)
        {
            return await UserSNSInfoService.GetBatchUserSNSInfo(request);
        }
        /// <summary>
        /// 查询用户多商场SNS用户信息
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserSNSInfoByMallIDResponse> GetUserSNSInfoByMallID(GetUserSNSInfoByMallIDRequest request)
        {
            return await UserSNSInfoService.GetUserSNSInfoByMallID(request);
        }

        /// <summary>
        /// 获取SNS用户OpenID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetNewUserSNSInfoResponse> GetNewUserSNSInfo(GetNewUserSNSInfoRequest request)
        {
            var res = await UserSNSInfoService.GetNewUserSNSInfo(request);
            return res;
        }

        /// <summary>
        /// 根据抖音openID查询抖音来客的用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetDouyinLaikeUserInfoResponse> GetDouyinLaikeUserInfo(GetDouyinLaikeUserInfoRequest request)
        {
            var res = await UserSNSInfoService.GetDouyinLaikeUserInfo(request);
            return res;
        }

        /// <summary>
        /// 解绑SNSInfo关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UnBindUserSNSInfo(UnBindUserSNSInfoRequest request)
        {
            var res = await UserSNSInfoService.UnBindUserSNSInfo(request);
            return res;
        }
    }
}
