using Mc.PayCenter.Entity;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.ProviderEntity.BusinessCircle;
using Mc.PayCenter.SDK.WxPayNew.WxResult;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCircle
{
    /// <summary>
    /// 微信商圈请求帮助类
    /// </summary>
    public static class WxBusinessCircleUtil
    {
        /// <summary>
        /// 商圈积分授权查询
        /// </summary>
        /// <param name="openId"></param>
        /// <param name="appId"></param>
        /// <param name="subMchid"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<QueryUserAuthResult> QueryUserAutHorizations(string openId, string appId, string subMchid, WxMallOfflinePayAccount account)
        {
            string requestParams = openId + "?sub_mchid=" + subMchid + "&appid=" + appId;
            string url = "https://api.mch.weixin.qq.com/v3/businesscircle/user-authorizations/";
            return await WxBusinessCircleClient.GetAsync<QueryUserAuthResult>(url, requestParams, account);
        }


        /// <summary>
        /// 查询用户积分待提交状态
        /// </summary>
        /// <param name="openId"></param>
        /// <param name="appId"></param>
        /// <param name="subMchid"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<WxbcPointCommitStatusResult> QueryUserPointCommitStatus(string openId, string appId, string brandId, string subMchid, WxMallOfflinePayAccount account)
        {
            string requestParams = $"?sub_mchid={subMchid}&brandid={brandId}&appid={appId}";
            string url = $"https://api.mch.weixin.qq.com/v3/businesscircle/users/{openId}/points/commit_status";
            return await WxBusinessCircleClient.GetAsync<WxbcPointCommitStatusResult>(url, requestParams, account);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="openId"></param>
        /// <param name="appId"></param>
        /// <param name="subMchid"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<SyncParkingStateResponse> DoSyncParkingState(SyncParkingStateRequest requestData, WxMallOfflinePayAccount account)
        {
            SyncParkingStateResponse result = new SyncParkingStateResponse();

            WxSyncParkingStateRequest request = new WxSyncParkingStateRequest
            {
                appid = requestData.AppId,
                sub_mchid = requestData.MchId,
                brandid = requestData.BrandId,
                plate_number = requestData.PlateNumber,
                state = requestData.State,
                openid = requestData.OpenId,
                time = requestData.Time
            };
            string url = "https://api.mch.weixin.qq.com/v3/businesscircle/parkings";
            var response= await WxBusinessCircleClient.PostWithNoContentAsync<WxSyncParkingStateRequest, WxSyncParkingStateResult>(url, request, account);

            if (response == null)
            {
                result.IsSuccess = true;
            }
            else
            {
                result.code = response.Code;
                result.message = response.Message;
            }
            return result;
        }
    }
}
