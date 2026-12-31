using Mc.CatCoupon.API.ContractModel;
using Mc.CatCoupon.API.ContractModel.DTO;
using Raven.Rpc.HttpProtocol;
using System;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.Client
{
    /// <summary>
    /// 猫管家发券客户端的client
    /// </summary>
    public partial class CatCouponAPIClient
    {
        #region 初始化

        private static CatCouponAPIClient _instance = null;
        private RpcHttpClient _client;

        #endregion

        #region 获取实例

        /// <summary>
        /// 获取实例
        /// </summary>
        public static CatCouponAPIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行CatCouponAPIClient.Init初始化方法");
                }
                return _instance;
            }
        }

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private CatCouponAPIClient(RpcHttpClient client)
        {
            _client = client;
        }

        #endregion

        #region 初始化方法

        /// <summary>
        /// 初始化方法
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new CatCouponAPIClient(client);
        }

        #endregion

        #region 获取当前用户的猫管家发券列表

        /// <summary>
        /// 获取当前用户的猫管家发券列表（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetCouponListModel> GetCatCouponList(GetCouponListParam request)
        {
            return _client.Post<object, APIResponse<GetCouponListModel>>(APIUrl.CatManager_GetCouponRuleList, request);
        }

        /// <summary>
        /// 获取当前用户的猫管家发券列表（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetCouponListModel>> GetCatCouponListAsync(GetCouponListParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetCouponListModel>>(APIUrl.CatManager_GetCouponRuleList, request);
        }

        #endregion

        #region 生成发券二维码

        /// <summary>
        /// 生成发券二维码（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GenerateCouponQRModel> GenerateCouponQR(GenerateCouponQRParam request)
        {
            return _client.Post<object, APIResponse<GenerateCouponQRModel>>(APIUrl.CatManager_GenerateCouponQR, request);
        }

        /// <summary>
        /// 生成发券二维码（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GenerateCouponQRModel>> GenerateCouponQRAsync(GenerateCouponQRParam request)
        {
            return await _client.PostAsync<object, APIResponse<GenerateCouponQRModel>>(APIUrl.CatManager_GenerateCouponQR, request);
        }

        #endregion

        #region 显示发券二维码中券的详情

        /// <summary>
        /// 显示发券二维码中券的详情（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<GetQRCouponListModel> GetQRCouponList(GetQRCouponListParam request)
        {
            return _client.Post<object, APIResponse<GetQRCouponListModel>>(APIUrl.CatManager_GetQRCouponList, request);
        }

        /// <summary>
        /// 显示发券二维码中券的详情（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetQRCouponListModel>> GetQRCouponListAsync(GetQRCouponListParam request)
        {
            return await _client.PostAsync<object, APIResponse<GetQRCouponListModel>>(APIUrl.CatManager_GetQRCouponList, request);
        }

        #endregion

        #region 通过手机号码或者会员卡号查询用户信息

        /// <summary>
        /// 通过手机号码或者会员卡号查询用户信息（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<QueryUserInfoModel> QueryUserInfo(QueryUserInfoParam request)
        {
            return _client.Post<object, APIResponse<QueryUserInfoModel>>(APIUrl.CatManager_QueryUserInfo, request);
        }

        /// <summary>
        /// 通过手机号码或者会员卡号查询用户信息（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<QueryUserInfoModel>> QueryUserInfoAsync(QueryUserInfoParam request)
        {
            return await _client.PostAsync<object, APIResponse<QueryUserInfoModel>>(APIUrl.CatManager_QueryUserInfo, request);
        }

        #endregion

        #region 确认发券

        /// <summary>
        /// 确认发券（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<SendCatCouponModel> SendCatCoupon(SendCatCouponParam request)
        {
            return _client.Post<object, APIResponse<SendCatCouponModel>>(APIUrl.CatManager_SendCatCoupon, request);
        }

        /// <summary>
        /// 确认发券（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<SendCatCouponModel>> SendCatCouponAsync(SendCatCouponParam request)
        {
            return await _client.PostAsync<object, APIResponse<SendCatCouponModel>>(APIUrl.CatManager_SendCatCoupon, request);
        }

        #endregion

        #region 提供给微信的回调接口

        /// <summary>
        /// 提供给微信的回调接口（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<WXCallbackToSendCouponModel> WXCallbackToCatManager(WXCallbackToCatManagerParam request)
        {
            return _client.Post<object, APIResponse<WXCallbackToSendCouponModel>>(APIUrl.CatManager_WXCallbackToCatManager, request);
        }

        /// <summary>
        /// 提供给微信的回调接口（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<WXCallbackToSendCouponModel>> WXCallbackToCatManagerAsync(WXCallbackToCatManagerParam request)
        {
            return await _client.PostAsync<object, APIResponse<WXCallbackToSendCouponModel>>(APIUrl.CatManager_WXCallbackToCatManager, request);
        }

        #endregion

        #region 释放冻结

        /// <summary>
        /// 释放冻结（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse ReleaseCouponQR(ReleaseCouponQRParam request)
        {
            return _client.Post<object, APIResponse>(APIUrl.CatManager_ReleaseCouponQR, request);
        }

        /// <summary>
        /// 释放冻结（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse> ReleaseCouponQRAsync(ReleaseCouponQRParam request)
        {
            return await _client.PostAsync<object, APIResponse>(APIUrl.CatManager_ReleaseCouponQR, request);
        }

        #endregion

        #region 轻应用端的用户领取的券列表

        /// <summary>
        /// 轻应用端的用户领取的券列表（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<WXReceiveListModel> GetRecieveCatCouponList(GetRecieveCatCouponListParam request)
        {
            return _client.Post<object, APIResponse<WXReceiveListModel>>(APIUrl.CatManager_GetRecieveCatCouponList, request);
        }

        /// <summary>
        /// 轻应用端的用户领取的券列表（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<WXReceiveListModel>> GetRecieveCatCouponListAsync(GetRecieveCatCouponListParam request)
        {
            return await _client.PostAsync<object, APIResponse<WXReceiveListModel>>(APIUrl.CatManager_GetRecieveCatCouponList, request);
        }

        #endregion

        #region 轻应用端的领取全部券

        /// <summary>
        /// 轻应用端的领取全部券（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<SendCatCouponModel> RecieveALLCatCoupon(SendCatCouponParam request)
        {
            return _client.Post<object, APIResponse<SendCatCouponModel>>(APIUrl.CatManager_RecieveALLCatCoupon, request);
        }

        /// <summary>
        /// 轻应用端的领取全部券（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<SendCatCouponModel>> RecieveALLCatCouponAsyn(SendCatCouponParam request)
        {
            return await _client.PostAsync<object, APIResponse<SendCatCouponModel>>(APIUrl.CatManager_RecieveALLCatCoupon, request);
        }

        #endregion

        #region 轻应用端的领取全部券前检查

        /// <summary>
        /// 轻应用端的领取全部券前检查（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<CheckRecieveALLCatCouponModel> CheckRecieveALLCatCoupon(SendCatCouponParam request)
        {
            return _client.Post<object, APIResponse<CheckRecieveALLCatCouponModel>>(APIUrl.CatManager_CheckRecieveALLCatCoupon, request);
        }

        /// <summary>
        /// 轻应用端的领取全部券前检查（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<CheckRecieveALLCatCouponModel>> CheckRecieveALLCatCouponAsync(SendCatCouponParam request)
        {
            return await _client.PostAsync<object, APIResponse<CheckRecieveALLCatCouponModel>>(APIUrl.CatManager_CheckRecieveALLCatCoupon, request);
        }

        #endregion

        #region 商户投放券

        /// <summary>
        /// 商户投放券（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<PutInCouponModel> PutInCoupon(PutInCouponParam request)
        {
            return _client.Post<object, APIResponse<PutInCouponModel>>(APIUrl.PutInCoupon, request);
        }

        /// <summary>
        /// 商户投放券（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<PutInCouponModel>> PutInCouponAsyn(PutInCouponParam request)
        {
            return await _client.PostAsync<object, APIResponse<PutInCouponModel>>(APIUrl.PutInCoupon, request);
        }

        #endregion

        #region 获取所有猫管家菜单列表

        /// <summary>
        /// 获取所有猫管家菜单列表（同步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public APIResponse<MenuListModel> GetMenuList(MenuListParam request)
        {
            return _client.Post<MenuListParam, APIResponse<MenuListModel>>(APIUrl.GetMenuList, request);
        }

        /// <summary>
        /// 获取所有猫管家菜单列表（异步）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<MenuListModel>> GetMenuListAsyn(MenuListParam request)
        {
            return await _client.PostAsync<MenuListParam, APIResponse<MenuListModel>>(APIUrl.GetMenuList, request);
        }

        #endregion

    }
}
