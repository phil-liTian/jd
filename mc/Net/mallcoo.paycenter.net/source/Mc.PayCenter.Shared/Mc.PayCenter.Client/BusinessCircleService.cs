using Mc.PayCenter.Protocol;
using Raven.Rpc.HttpProtocol;
using System;
using System.Threading.Tasks;

namespace Mc.PayCenter.Client
{
    public class BusinessCircleService
    {
        private static RpcHttpClient _client;
        /// <summary>
        /// 初始化支付中心
        /// </summary>
        public static void Init(RpcHttpClient client)
        {
            _instance = new BusinessCircleService(client);
        }

        private BusinessCircleService(RpcHttpClient client)
        {
            _client = client;
        }

        private static BusinessCircleService _instance;
        /// <summary>
        /// 单例
        /// </summary>
        public static BusinessCircleService Instance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行PayService.Init()初始化");
                }
                return _instance;
            }
        }

        /// <summary>
        /// 异步方法商圈进入
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<BusinessCircleEntranceResponse>> BusinessCircleEntranceAsync(BusinessCircleEntranceRequest request)
        {
            return await _client.PostAsync<BusinessCircleEntranceRequest, PayResponse<BusinessCircleEntranceResponse>>(Resource.BusinessCircleEntrance, request);
        }

        /// <summary>
        /// 商圈进入
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<BusinessCircleEntranceResponse> BusinessCircleEntrance(BusinessCircleEntranceRequest request)
        {
            return _client.Post<BusinessCircleEntranceRequest, PayResponse<BusinessCircleEntranceResponse>>(Resource.BusinessCircleEntrance, request);
        }

        #region 标记用户签约

        /// <summary>
        /// 标记用户签约，需要验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<SignUserAuthResponse>> SignUserAuthAsync(SignUserAuthRequest request)
        {
            return await _client.PostAsync<SignUserAuthRequest, PayResponse<SignUserAuthResponse>>(Resource.OfflineAccountSignUserAuth, request);
        }

        /// <summary>
        /// 标记用户签约，需要验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<SignUserAuthResponse> SignUserAuth(SignUserAuthRequest request)
        {
            return _client.Post<SignUserAuthRequest, PayResponse<SignUserAuthResponse>>(Resource.OfflineAccountSignUserAuth, request);
        }

        #endregion

        #region 查询用户授权状态

        /// <summary>
        /// 查询用户授权状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<QueryUserAuthStatusResponse>> QueryUserAuthStatusAsync(QueryUserAuthStatusRequest request)
        {
            return await _client.PostAsync<QueryUserAuthStatusRequest, PayResponse<QueryUserAuthStatusResponse>>(Resource.OfflineAccountQueryUserAuthStatus, request);
        }

        /// <summary>
        /// 查询用户授权状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<QueryUserAuthStatusResponse> QueryUserAuthStatus(QueryUserAuthStatusRequest request)
        {
            return _client.Post<QueryUserAuthStatusRequest, PayResponse<QueryUserAuthStatusResponse>>(Resource.OfflineAccountQueryUserAuthStatus, request);
        }

        #endregion

        #region  查询用户待提交积分状态

        /// <summary>
        /// 同步查询用户待提交积分状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<QueryUserPointCommitStatusResponse> QueryUserPointCommitStatus(QueryUserPointCommitStatusRequest request)
        {
            return _client.Post<QueryUserPointCommitStatusRequest, PayResponse<QueryUserPointCommitStatusResponse>>(Resource.OfflineAccountQueryUserPointCommitStatus, request);
        }

        /// <summary>
        /// 异步查询用户待提交积分状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<QueryUserPointCommitStatusResponse>> QueryUserPointCommitStatusAsync(QueryUserPointCommitStatusRequest request)
        {
            return await _client.PostAsync<QueryUserPointCommitStatusRequest, PayResponse<QueryUserPointCommitStatusResponse>>(Resource.OfflineAccountQueryUserPointCommitStatus, request);
        }
        #endregion
    }
}
