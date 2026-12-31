using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.HostWeb.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class CheckInController : BaseApiController
    {

        /// <summary>
        /// 签到规则基础信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetCheckinRuleBasicInfoResponse> GetCheckinRuleBasicInfo(GetCheckinRuleBasicInfoRequest request)
            => await CheckinService.GetCheckinRuleBasicInfo(request);

        /// <summary>
        /// 签到前验证：集团商场签到限制验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CheckInBeforeResponse> CheckInBefore(CheckInBeforeRequest request)
            => await CheckinService.CheckInBefore(request);

        /// <summary>
        /// 签到
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [BlowMall]
        public async Task<CheckInResponse> CheckIn(CheckInRequest request)
        {
            var res = await CheckinService.CheckIn(request);
            return res;
        }
        /// <summary>
        /// 签到奖励重试
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [BlowMall]
        public async Task<ResponseModel> ReCheckInReward(ReCheckInRewardRequest request)
        {
            var res = await CheckinService.ReCheckInReward(request);
            return res;
        }

        /// <summary>
        /// 签到列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CheckinRecordListResponse> CheckinRecordList(CheckinRecordListRequest request)
        {
            //return await CheckinService.CheckinRecordList(request);
            return null;
        }

        /// <summary>
        ///查询当前匹配的签到类型
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetCheckinTypeResponse> GetCheckinType(GetCheckinTypeRequest request)
        {
            return await CheckinService.GetCheckinType(request);
        }
        /// <summary>
        /// 用户签到详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserCheckinDetailResponse> UserCheckinDetail(UserCheckinDetailRequest request)
        {
            return await CheckinService.UserCheckinDetail(request);
        }

        /// <summary>
        /// 用户签到券奖励列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserCouponCModelResponse> GetUserCouponList(UserCouponCModelRequest request)
        {
            return await CheckinService.GetUserCouponList(request);
        }
        /// <summary>
        /// 获取签到奖励规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CheckinRewardRuleResponse> GetCheckinRewardRuleList(CheckinRewardRuleRequest request)
        {
            return await CheckinService.GetCheckinRewardRuleList(request);
        }
        /// <summary>
        /// 获取签到奖励规则概要
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CheckinRewardRuleSummaryResponse> GetCheckinRewardRuleSummary(CheckinRewardRuleRequest request)
        {
            return await CheckinService.GetCheckinRewardRuleSummary(request);
        }
        /// <summary>
        /// 用户签到奖励列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserRewardCModelResponse> GetCheckinRewardList(UserRewardCModelRequest request)
        {
            return await CheckinService.GetCheckinRewardList(request);
        }
        /// <summary>
        /// 券领取
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetCouponResponse> GetCoupon(GetCouponRequest request)
        {
            return await CheckinService.GetCoupon(request);
        }

        /// <summary>
        /// 验证签到开关是否开启
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IsOpenCheckInResponse> GetIsOpenCheckIn(IsOpenCheckInRequest request)
        {
            return await CheckinService.GetIsOpenCheckIn(request);
        }

        /// <summary>
        /// 获取用户签到信息集合
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserCheckInListResponse> GetUserCheckInList(UserCheckInListRequest request)
        {
            return await CheckinService.GetUserCheckInList(request);
        }

        /// <summary>
        /// 关注企微
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<CheckInWecomFollowedResponse> FollowWecom(CheckInWecomFollowedRequest request)
        {
            return await CheckinService.FollowWecomAsync(request);
        }
    }
}
