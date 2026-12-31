using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.HostCore.Controllers;
using Mc.ClientUser.Service.HostCore.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostCore.Areas.Standard.Controllers
{
    [Area("Standard")]
    [Route("[area]/[controller]/[action]")]
    public class StandardController : BaseApiController
    {
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }

        /// <summary>
        /// Get会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserGetResponse> GetUser(UserGetRequest request)
        {
            var res = await UserService.GetUser(request);
            return res;
        }
        /// <summary>
        /// Get会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallCardGetResponse> GetMallCard(MallCardGetRequest request)
        {
            return await MallCardService.GetMallCard(request);
        }
        /// <summary>
        /// 修改积分接口
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="sid">商户ID</param>
        /// <param name="uid">用户ID</param>  
        /// <param name="p">积分</param>
        /// <param name="r">描述</param>
        /// <param name="refid">关联订单唯一编号</param>
        /// <param name="co">消费金额</param>
        /// <param name="bac">积分操作行为</param>
        /// <param name="pwd">会员密码</param>
        /// <param name="_s">调用来源</param>
        /// <returns></returns>
        [HttpPost]
        [BlowMall]
        public async Task<BonusPostResponse> ModifyVipBonus(BonusPostRequest request)
        {
            var res = await BonusService.ModifyVipBonus(request);
            return res;
        }
        /// <summary>
        /// 积分回滚接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BonusRollbackResponse> BonusRollback(BonusRollbackRequest request)
        {
            var res = await BonusService.BonusRollback(request);
            return res;
        }
        /// <summary>
        /// 获取lightuid
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetLightUIDResponse> GetLightUID(GetLightUIDRequest request)
        {
            return await UserService.GetLightUID(request);
        }
        /// <summary>
        /// 获取消费积分记录详情（提供给开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetConsumeBonusModelResponse> GetConsumeBonusList(GetConsumeBonusModelRequest request)
        {
            return await ConsumeService.GetConsumeBonusList(request);
        }

        /// <summary>
        /// 获取用户信息For 开放接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserForOpenResponse> GetUserForOpen(GetUserForOpenRequest request)
        {
            return await UserService.GetUserForOpen(request);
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
        /// 积分回滚
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ModifyVipBonusRevokeResponse> ModifyVipBonusRevoke(ModifyVipBonusRevokeRequest request)
        {
            return await BonusService.ModifyVipBonusRevoke(request);
        }
    }
}
