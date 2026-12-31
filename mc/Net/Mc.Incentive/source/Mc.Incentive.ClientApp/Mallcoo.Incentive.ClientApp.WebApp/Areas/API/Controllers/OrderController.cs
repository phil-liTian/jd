using Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Order;
using Mc.Incentive.ClientApp.Service.Record;
using Mc.Incentive.Service.ContractModel.DTO.V1.Order;
using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 满赠订单相关
    /// </summary>
    public class OrderController : BaseApiController
    {
        /// <summary>
        /// 满赠详情页-立即参与的要求验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ConfirmCheckResponse> ConfirmCheck(ConfirmCheckParam request)
        {
            request.UserID = UID;
            var response = await IncentiveOrderService.GetInstance.ConfirmCheck(request);
            return response;
        }

        /// <summary>
        /// 满赠详细规则信息（包括具体奖品信息）（满赠确定领取页面）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetIARInfoByIDResponse> GetIARInfoByID(GetIARInfoByIDParam request)
        {
            request.UserID = UID;
            var response = await IncentiveOrderService.GetInstance.GetIARInfoByID(request);
            return response;
        }

        /// <summary>
        /// 满赠领取页的小票列表（分页）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetCBHByPageResponse> GetCBHByPage(GetCBHByPageParam request)
        {
            request.UserID = UID;
            var response = await IncentiveOrderService.GetInstance.GetCBHByPage(request);
            return response;
        }

        /// <summary>
        /// 满赠提交订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<SubmitOrderResponse> SubmitOrder(SubmitOrderParam request)
        {
            request.UserID = UID;
            var response = await IncentiveOrderService.GetInstance.SubmitOrder(request);
            return response;
        }

        /// <summary>
        /// 满赠参与记录（分页）
        /// </summary>
        /// <param name="mid">MallID</param>
        /// <param name="uid">UserID</param>
        /// <param name="pageSize">每页显示条数</param>
        /// <param name="pageIndex">当前页码</param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetOrderListResponse> GetOrderList(GetOrderListParam request)
        {
            request.UserID = UID;
            var response = await IncentiveOrderService.GetInstance.GetOrderList(request);
            return response;
        }

        /// <summary>
        /// 满赠参与记录详情基本信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetOrderBaseInfoResponse> GetOrderBaseInfo(GetOrderBaseInfoParam request)
        {
            request.UserID = UID;
            var response = await IncentiveOrderService.GetInstance.GetOrderBaseInfo(request);
            return response;
        }

        /// <summary>
        /// 满赠参与记录-获取用户参与该满赠的所有消费记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetOrderSMTListResponse> GetOrderSMTList(GetOrderSMTListParam request)
        {
            request.UserID = UID;
            var response = await IncentiveOrderService.GetInstance.GetOrderSMTList(request);
            return response;
        }

        #region 满赠手动补领

        /// <summary>
        /// 手动领取单份赠品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetSendOneFailResponse> GetSendOneFail(GetSendOneFailParam request)
        {
            request.UserID = UID;
            var response = await IncentiveOrderService.GetInstance.GetSendOneFail(request);
            return response;
        }

        /// <summary>
        /// 一键补领
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetSendAllFailResponse> GetSendAllFail(GetSendAllFailParam request)
        {
            request.UserID = UID;
            var response = await IncentiveOrderService.GetInstance.GetSendAllFail(request);
            return response;
        }

        #endregion

        #region 获取当前订单处理状态
        /// <summary>
        /// 获取当前订单处理状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetOrderStateByIDResponse> GetOrderStateByID(GetOrderStateByIDParam request)
        {
            request.UserID = UID;
            var response = await IncentiveOrderService.GetInstance.GetOrderStateByID(request);
            return response;
        }
        #endregion
    }
}