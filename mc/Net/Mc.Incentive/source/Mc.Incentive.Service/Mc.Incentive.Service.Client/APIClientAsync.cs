using Mc.Incentive.Service.ContractModel.DTO.V1;
using Mc.Incentive.Service.ContractModel.DTO.V1.Consume;
using Mc.Incentive.Service.ContractModel.DTO.V1.ExtraChance;
using Mc.Incentive.Service.ContractModel.DTO.V1.Order;
using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.Client
{
    /// <summary>
    /// 满赠接口客户端 - 异步
    /// </summary>
    public partial class APIClient
    {
        #region 初始化

        private static APIClient _instance = null;
        private RpcHttpClient _client;

        #endregion

        #region 获取实例

        /// <summary>
        /// 获取实例
        /// </summary>
        public static APIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行APIClient.Init初始化方法");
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
        private APIClient(RpcHttpClient client)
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
            _instance = new APIClient(client);
        }

        #endregion

        /// <summary>
        /// 领取单份积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetScoreOneResponse> GetScoreOneAsync(GetScoreOneParam request)
        {
            var res = await _client.PostAsync<GetScoreOneParam, GetScoreOneResponse>(APIUrl.GetScoreOne, request);
            return res;
        }

        /// <summary>
        /// 领取单条抽奖的所有机会
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetLotteryOneResponse> GetLotteryOneAsync(GetLotteryOneParam request)
        {
            var res = await _client.PostAsync<GetLotteryOneParam, GetLotteryOneResponse>(APIUrl.GetLotteryOne, request);
            return res;
        }

        /// <summary>
        /// 领取单张卡券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetCouponOneResponse> GetCouponOneAsync(GetCouponOneParam request)
        {
            var res = await _client.PostAsync<GetCouponOneParam, GetCouponOneResponse>(APIUrl.GetCouponOne, request);
            return res;
        }

        /// <summary>
        /// 领取该订单中（满赠参与记录）所有发送失败/待发送的赠品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetAllBySendResponse> GetAllBySendAsync(GetAllBySendParam request)
        {
            var res = await _client.PostAsync<GetAllBySendParam, GetAllBySendResponse>(APIUrl.GetAllBySend, request);
            return res;
        }

        /// <summary>
        /// 上传消费单及对应关系保存（表示已参与满赠）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> SaveForRelationAsync(SaveForRelationParam request)
        {
            return await _client.PostAsync<SaveForRelationParam, ResponseModel>(APIUrl.SaveForRelation, request);
        }

        /// <summary>
        /// 查询消费单是否在线上、线下已参与满赠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<bool>> GetForRelationAsync(GetForRelationParam request)
        {
            return await _client.PostAsync<GetForRelationParam, ResponseModel<bool>>(APIUrl.GetForRelation, request);
        }

        /// <summary>
        /// 获取满赠规则列表，支持分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetRuleInfoListResponse> GetRuleInfoListAsync(GetRuleInfoListRequest request)
        {
            return await _client.PostAsync<GetRuleInfoListRequest, GetRuleInfoListResponse>(APIUrl.GetRuleInfoList, request);
        }

        /// <summary>
        /// 单次发放用户额外参与机会
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SendChanceResponse> SendChanceAsync(SendChanceRequest request)
        {
            return await _client.PostAsync<SendChanceRequest, SendChanceResponse>(APIUrl.SendChance, request);
        }

        /// <summary>
        /// 批量发放用户额外参与机会
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SendChanceBatchResponse> SendChanceBatchAsync(SendChanceBatchRequest request)
        {
            return await _client.PostAsync<SendChanceBatchRequest, SendChanceBatchResponse>(APIUrl.SendChanceBatch, request);
        }
        
        /// <summary>
        /// 获取满赠活动列表，支持分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetIncentiveBaseListResponse> GetIncentiveInfoListAsync(GetIncentiveBaseListParam request)
        {
            return await _client.PostAsync<GetIncentiveBaseListParam, GetIncentiveBaseListResponse>(APIUrl.GetIncentiveInfoList, request);
        }

        /// <summary>
        /// 根据ID满赠活动基本信息展示
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetIncentiveBaseInfoByIDResponse> GetIncentiveBaseInfoByIDAsync(GetIncentiveBaseInfoByIDParam request)
        {
            return await _client.PostAsync<GetIncentiveBaseInfoByIDParam, GetIncentiveBaseInfoByIDResponse>(APIUrl.GetIncentiveBaseInfoByID, request);
        }
        
        /// <summary>
        /// 获取满足满赠活动条件的消费数据（聚合计算值）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMeetConditionByIBRIDResponse> GetMeetConditionByIBRIDAsync(GetMeetConditionByIBRIDParam request)
        {
            return await _client.PostAsync<GetMeetConditionByIBRIDParam, GetMeetConditionByIBRIDResponse>(APIUrl.GetMeetConditionByIBRID, request);
        }
        
        /// <summary>
        /// 获取该满赠对应的活动规则列表（分页展示）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetIARListByIBRIDListResponse> GetIARListByIBRIDAsync(GetIARListByIBRIDParam request)
        {
            return await _client.PostAsync<GetIARListByIBRIDParam, GetIARListByIBRIDListResponse>(APIUrl.GetIARListByIBRID, request);
        }
        
        /// <summary>
        /// 满赠详情页-立即参与的要求验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ConfirmCheckResponse> ConfirmCheckAsync(ConfirmCheckParam request)
        {
            return await _client.PostAsync<ConfirmCheckParam, ConfirmCheckResponse>(APIUrl.ConfirmCheck, request);
        }
        
        /// <summary>
        /// 满赠详细规则信息（包括具体奖品信息）（满赠确定领取页面）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetIARInfoByIDResponse> GetIARInfoByIDAsync(GetIARInfoByIDParam request)
        {
            return await _client.PostAsync<GetIARInfoByIDParam, GetIARInfoByIDResponse>(APIUrl.GetIARInfoByID, request);
        }
        
        /// <summary>
        /// 满赠领取页的小票列表（分页）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetCBHByPageResponse> GetCBHByPageAsync(GetCBHByPageParam request)
        {
            return await _client.PostAsync<GetCBHByPageParam, GetCBHByPageResponse>(APIUrl.GetCBHByPage, request);
        }
        
        /// <summary>
        /// 满赠提交订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SubmitOrderResponse> SubmitOrderAsync(SubmitOrderParam request)
        {
            return await _client.PostAsync<SubmitOrderParam, SubmitOrderResponse>(APIUrl.SubmitOrder, request);
        }
    }
}
