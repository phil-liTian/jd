using Mc.Incentive.Service.ContractModel.DTO.V1.Order;
using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Mc.Incentive.Service.HostCore.Controllers;
using Mc.Incentive.Service.Record;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.Service.HostCore.Area.Order.Controllers.V1
{
    /// <summary>
    /// 满赠订单相关
    /// </summary>
    public class OrderController : BaseController
    {
        #region 单份赠品领取
        /// <summary>
        /// 领取单份积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetScoreOneResponse> GetScoreOne([FromBody]GetScoreOneParam request)
        {
            var response = await IncentiveOrderService.GetInstance.GetScoreOne(request);
            return response;
        }

        /// <summary>
        /// 领取单条抽奖的所有机会
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetLotteryOneResponse> GetLotteryOne([FromBody]GetLotteryOneParam request)
        {
            var response = await IncentiveOrderService.GetInstance.GetLotteryOne(request);
            return response;
        }

        /// <summary>
        /// 领取单张卡券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetCouponOneResponse> GetCouponOne([FromBody]GetCouponOneParam request)
        {
            var response = await IncentiveOrderService.GetInstance.GetCouponOne(request);
            return response;
        }
        #endregion

        #region 一键补领（领取所有发送失败/待发送的赠品）
        /// <summary>
        /// 领取该订单中（满赠参与记录）所有发送失败/待发送的赠品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetAllBySendResponse> GetAllBySend([FromBody]GetAllBySendParam request)
        {
            var response = await IncentiveOrderService.GetInstance.GetAllBySend(request);
            return response;
        }
        #endregion

        #region { 满赠详情页-立即参与的要求验证 }
        
        /// <summary>
        /// 满赠详情页-立即参与的要求验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ConfirmCheckResponse> ConfirmCheck(ConfirmCheckParam request)
        {
            var response = new ConfirmCheckResponse();
            
            if (!request.IsValid())
            {
                response.SetParamError();
                return response;
            }

            response = await IncentiveOrderService.GetInstance.ConfirmCheck(request);
            return response;
        }

        #endregion

        #region { 满赠详细规则信息（包括具体奖品信息）（满赠确定领取页面） }

        /// <summary>
        /// 满赠详细规则信息（包括具体奖品信息）（满赠确定领取页面）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetIARInfoByIDResponse> GetIARInfoByID(GetIARInfoByIDParam request)
        {
            var response = new GetIARInfoByIDResponse();
            
            if (!request.IsValid())
            {
                response.SetParamError();
                return response;
            }

            response = await IncentiveOrderService.GetInstance.GetIARInfoByID(request);
            return response;
        }

        #endregion

        #region { 满赠领取页的小票列表（分页） }

        /// <summary>
        /// 满赠领取页的小票列表（分页）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetCBHByPageResponse> GetCBHByPage(GetCBHByPageParam request)
        {
            var response = new GetCBHByPageResponse();
            
            if (!request.IsValid())
            {
                response.SetParamError();
                return response;
            }

            response = await IncentiveOrderService.GetInstance.GetCBHByPage(request);
            return response;
        }

        #endregion

        #region { 满赠提交订单 }

        /// <summary>
        /// 满赠提交订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<SubmitOrderResponse> SubmitOrder(SubmitOrderParam request)
        {
            var response = new SubmitOrderResponse();
            
            if (!request.IsValid())
            {
                response.SetParamError();
                return response;
            }

            response = await IncentiveOrderService.GetInstance.SubmitOrder(request);
            return response;
        }

        #endregion
    }
}
