using Mc.PayCenter.Entity;

namespace Mc.PayCenter.Data
{
    public interface IUserCenterClientWrap
    {

        /// <summary>
        /// 获取微信小程序openId
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<string> GetWxMiniOpenId(long mallID, long userId);


        /// <summary>
        /// 获取微信openId
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<string> GetWxOpenId(long mallID, long userId);


        /// <summary>
        /// 获取品牌方信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        Task<string> GetBrandId(long mallID);

        /// <summary>
        /// 用户开卡通知
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="code"></param>
        /// <param name="openId"></param>
        /// <param name="eventTIme"></param>
        /// <param name="activityId"></param>
        /// <param name="rewardPoints"></param>
        /// <returns></returns>
        Task<Tuple<bool, string>> UserOpenCardNotify(long mallID, string code, string openId, DateTime eventTIme, string activityId, int rewardPoints);

        /// <summary>
        /// 会员卡激活通知
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="code"></param>
        /// <param name="openId"></param>
        /// <param name="appId"></param>
        /// <param name="eventTIme"></param>
        /// <returns></returns>
        Task<Tuple<bool, string>> MemberCardActivateNotify(long mallID, string code, string openId, string appId, DateTime eventTIme);

        /// <summary>
        /// 获取微信会员卡业务配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        Task<ClientWrapResponse<WxMemberBusConfigResponse>> GetWxMemberBusConfigAsync(long mallID);
    }
}
