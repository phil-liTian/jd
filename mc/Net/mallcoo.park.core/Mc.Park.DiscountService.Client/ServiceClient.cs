using Mc.Park.DiscountService.ContractModel;
using Mc.Park.DiscountService.ContractModel.DiscountCore;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.Client
{
    public class ServiceClient
    {
        private static ServiceClient _instance = null;
        private RpcHttpClient _client;
        private Func<string> tokenFunc;

        public static ServiceClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行ServiceClient.Init初始化方法");
                }
                return _instance;
            }
        }

        private ServiceClient(RpcHttpClient client)
        {
            _client = client;
            _client.RequestContentDataHandler += ServiceClient_RequestContentDataHandler;
            _client.OnRequest += _client_OnRequest;
            _client.OnResponse += _client_OnResponse;
            _client.OnError += _client_OnError;
        }

        private void _client_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, RpcContext rpcContext)
        {
            ;
        }

        private void _client_OnResponse(System.Net.Http.HttpResponseMessage response, RpcContext rpcContext)
        {
            ;
        }

        private void _client_OnRequest(System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private void ServiceClient_RequestContentDataHandler(ref object data)
        {
            if (tokenFunc != null)
            {
                var reqModel = (data as RequestModel);
                if (reqModel != null)
                {
                    reqModel.Header.Token = tokenFunc();
                }
            }
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new ServiceClient(client);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tokenFunc"></param>
        public void RegisterTokenFunc(Func<string> tokenFunc)
        {
            this.tokenFunc = tokenFunc;
        }

        /// <summary>
        /// 获取抵扣优惠列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetDiscountInitResponse> GetDiscounts(GetDiscountRequest request)
        {
            var res = await _client.PostAsync<GetDiscountRequest, GetDiscountInitResponse>(ServiceUrl.GetDiscounts, request);
            return res;
        }

        /// <summary>
        /// 核销抵扣优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductDiscountResponse> DeductDiscounts(DeductDiscountRequest request)
        {
            var res = await _client.PostAsync<DeductDiscountRequest, DeductDiscountResponse>(ServiceUrl.DeductDiscounts, request);
            return res;
        }

        /// <summary>
        /// 回滚抵扣优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollBackDiscountResponse> RollBackDiscounts(RollBackDiscountRequest request)
        {
            var res = await _client.PostAsync<RollBackDiscountRequest, RollBackDiscountResponse>(ServiceUrl.RollBackDiscounts, request);
            return res;
        }

        /// <summary>
        /// 获取核销信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductDiscountResponse> GetDeductInfo(DeductDiscountRequest request)
        {
            var res = await _client.PostAsync<DeductDiscountRequest, DeductDiscountResponse>(ServiceUrl.GetDeductInfo, request);
            return res;
        }

        /// <summary>
        /// 获取优惠配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetDiscountSettingListResponse> GetDiscountSettingList(GetDiscountSettingListRequest request)
        {
            var res = await _client.PostAsync<GetDiscountSettingListRequest, GetDiscountSettingListResponse>(ServiceUrl.GetDiscountSettingList, request);
            return res;
        }

        /// <summary>
        /// 获取可用优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetDiscountSettingListResponse> GetMallRightsDiscountList(GetDiscountSettingListRequest request)
        {
            var res = await _client.PostAsync<GetDiscountSettingListRequest, GetDiscountSettingListResponse>(ServiceUrl.GetMallRightsDiscountList, request);
            return res;
        }

        /// <summary>
        /// 设置标准优惠规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DiscountDicResponse> SetDiscountDic(SetDiscountDicRequest request)
        {
            var res = await _client.PostAsync<SetDiscountDicRequest, DiscountDicResponse>(ServiceUrl.SetDiscountDic, request);
            return res;
        }

        /// <summary>
        /// 设置标准优惠规则互斥
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DiscountDicResponse> SetDiscountDicMulti(SetDiscountDicRequest request)
        {
            var res = await _client.PostAsync<SetDiscountDicRequest, DiscountDicResponse>(ServiceUrl.SetDiscountDicMulti, request);
            return res;
        }

        /// <summary>
        /// 获取按钮
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetDSInfoResponse> GetDSInfo(GetDiscountSettingListRequest request)
        {
            var res = await _client.PostAsync<GetDiscountSettingListRequest, GetDSInfoResponse>(ServiceUrl.GetDSInfo, request);
            return res;
        }

        /// <summary>
        ///  设置按钮信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SetDSInfoResponse> SetDSInfo(SetDSInfoRequest request)
        {
            var res = await _client.PostAsync<SetDSInfoRequest, SetDSInfoResponse>(ServiceUrl.SetDSInfo, request);
            return res;
        }

        /// <summary>
        /// 获取核销回滚信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DiscountUseResponse> GetDiscountUseInfo(DeductDiscountRequest request)
        {
            var res = await _client.PostAsync<DeductDiscountRequest, DiscountUseResponse>(ServiceUrl.GetDiscountUseInfo, request);
            return res;
        }

        #region 资格型

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<QueryResponse> DiscountQuery(QueryRequest request)
        {
            var res = await _client.PostAsync<QueryRequest, QueryResponse>(ServiceUrl.DiscountQuery, request);
            return res;
        }

        /// <summary>
        /// 核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductResponse> DiscountDeduct(DeductRequest request)
        {
            var res = await _client.PostAsync<DeductRequest, DeductResponse>(ServiceUrl.DiscountDeduct, request);
            return res;
        }

        /// <summary>
        /// 回滚
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackResponse> DiscountRollBack(RollbackRequest request)
        {
            var res = await _client.PostAsync<RollbackRequest, RollbackResponse>(ServiceUrl.DiscountRollBack, request);
            return res;
        }

        /// <summary>
        /// 设置规则信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseConfigInfoResponse> DiscountSetInfo(BaseConfigInfoRequest request)
        {
            var res = await _client.PostAsync<BaseConfigInfoRequest, BaseConfigInfoResponse>(ServiceUrl.DiscountSetInfo, request);
            return res;
        }

        #endregion
    }
}
