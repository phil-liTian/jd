using Mc.Incentive.Service.ContractModel.DTO.V1;
using Mc.Incentive.Service.ContractModel.DTO.V1.Consume;
using Mc.Incentive.Service.ContractModel.DTO.V1.ExtraChance;
using Mc.Incentive.Service.ContractModel.DTO.V1.Order;
using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.Client
{
    /// <summary>
    /// 满赠接口客户端 - 同步
    /// </summary>
    public partial class APIClient
    {
        /// <summary>
        /// 领取单份积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetScoreOneResponse GetScoreOne(GetScoreOneParam request)
        {
            var res = _client.Post<GetScoreOneParam, GetScoreOneResponse>(APIUrl.GetScoreOne, request);
            return res;
        }

        /// <summary>
        /// 领取单条抽奖的所有机会
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetLotteryOneResponse GetLotteryOne(GetLotteryOneParam request)
        {
            var res = _client.Post<GetLotteryOneParam, GetLotteryOneResponse>(APIUrl.GetLotteryOne, request);
            return res;
        }

        /// <summary>
        /// 领取单张卡券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetCouponOneResponse GetCouponOne(GetCouponOneParam request)
        {
            var res = _client.Post<GetCouponOneParam, GetCouponOneResponse>(APIUrl.GetCouponOne, request);
            return res;
        }

        /// <summary>
        /// 领取该订单中（满赠参与记录）所有发送失败/待发送的赠品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetAllBySendResponse GetAllBySend(GetAllBySendParam request)
        {
            var res = _client.Post<GetAllBySendParam, GetAllBySendResponse>(APIUrl.GetAllBySend, request);
            return res;
        }

        /// <summary>
        /// 上传消费单及对应关系保存（表示已参与满赠）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel SaveForRelation(SaveForRelationParam request)
        {
            return _client.Post<SaveForRelationParam, ResponseModel>(APIUrl.SaveForRelation, request);
        }

        /// <summary>
        /// 查询消费单是否在线上、线下已参与满赠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<bool> GetForRelation(GetForRelationParam request)
        {
            return _client.Post<GetForRelationParam, ResponseModel<bool>>(APIUrl.GetForRelation, request);
        }

        /// <summary>
        /// 获取满赠规则列表，支持分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetRuleInfoListResponse GetRuleInfoList(GetRuleInfoListRequest request)
        {
            return _client.Post<GetRuleInfoListRequest, GetRuleInfoListResponse>(APIUrl.GetRuleInfoList, request);
        }

        /// <summary>
        /// 单次发放用户额外参与机会
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public SendChanceResponse SendChance(SendChanceRequest request)
        {
            return _client.Post<SendChanceRequest, SendChanceResponse>(APIUrl.SendChance, request);
        }

        /// <summary>
        /// 批量发放用户额外参与机会
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public SendChanceBatchResponse SendChanceBatch(SendChanceBatchRequest request)
        {
            return _client.Post<SendChanceBatchRequest, SendChanceBatchResponse>(APIUrl.SendChanceBatch, request);
        }
        
        /// <summary>
        /// 获取满赠活动列表，支持分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetIncentiveBaseListResponse GetIncentiveInfoList(GetIncentiveBaseListParam request)
        {
            return _client.Post<GetIncentiveBaseListParam, GetIncentiveBaseListResponse>(APIUrl.GetIncentiveInfoList, request);
        }

        /// <summary>
        /// 根据ID满赠活动基本信息展示
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetIncentiveBaseInfoByIDResponse GetIncentiveBaseInfoByID(GetIncentiveBaseInfoByIDParam request)
        {
            return _client.Post<GetIncentiveBaseInfoByIDParam, GetIncentiveBaseInfoByIDResponse>(APIUrl.GetIncentiveBaseInfoByID, request);
        }
        
        /// <summary>
        /// 获取满足满赠活动条件的消费数据（聚合计算值）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetMeetConditionByIBRIDResponse GetMeetConditionByIBRID(GetMeetConditionByIBRIDParam request)
        {
            return _client.Post<GetMeetConditionByIBRIDParam, GetMeetConditionByIBRIDResponse>(APIUrl.GetMeetConditionByIBRID, request);
        }
        
        /// <summary>
        /// 获取该满赠对应的活动规则列表（分页展示）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetIARListByIBRIDListResponse GetIARListByIBRID(GetIARListByIBRIDParam request)
        {
            return _client.Post<GetIARListByIBRIDParam, GetIARListByIBRIDListResponse>(APIUrl.GetIARListByIBRID, request);
        }

        /// <summary>
        /// 满赠详情页-立即参与的要求验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ConfirmCheckResponse ConfirmCheck(ConfirmCheckParam request)
        {
            return _client.Post<ConfirmCheckParam, ConfirmCheckResponse>(APIUrl.ConfirmCheck, request);
        }
        
        /// <summary>
        /// 满赠详细规则信息（包括具体奖品信息）（满赠确定领取页面）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetIARInfoByIDResponse GetIARInfoByID(GetIARInfoByIDParam request)
        {
            return _client.Post<GetIARInfoByIDParam, GetIARInfoByIDResponse>(APIUrl.GetIARInfoByID, request);
        }
        
        /// <summary>
        /// 满赠领取页的小票列表（分页）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetCBHByPageResponse GetCBHByPage(GetCBHByPageParam request)
        {
            return _client.Post<GetCBHByPageParam, GetCBHByPageResponse>(APIUrl.GetCBHByPage, request);
        }
        
        /// <summary>
        /// 满赠提交订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public SubmitOrderResponse SubmitOrder(SubmitOrderParam request)
        {
            return _client.Post<SubmitOrderParam, SubmitOrderResponse>(APIUrl.SubmitOrder, request);
        }
    }
}
