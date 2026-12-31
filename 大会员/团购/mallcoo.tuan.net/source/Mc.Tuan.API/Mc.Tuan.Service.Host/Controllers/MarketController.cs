using Mc.Tuan.API.ContractModel;
using Mc.Tuan.API.ContractModel.Dto;
using Mc.Tuan.API.ContractModel.TuanMarket;
using Mc.Tuan.Entity;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Tuan.Code;

namespace Mc.Tuan.Service.Host.Controllers
{
    /// <summary>
    /// 促销活动
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class MarketController : ControllerBase
    {
        #region 业务
        ITuanMarketService _tuanMarketService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanMarketService>();
        IOrderCommonService _orderCommonService = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderCommonService>();
        #endregion

        #region 获取团购促销列表
        /// <summary>
        /// 获取团购促销列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MarketResponse> GetMarketList(GetMarketRequest request)
        {
            return await _tuanMarketService.GetMarketList(request: request);
        }
        #endregion

        #region 判断是否存在团购
        /// <summary>
        /// 判断是否存在团购
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<HasMarketResponse> GetIsHasMarket(GetIsHasMarketRequest request)
        {
            return await _tuanMarketService.GetIsHasMarket(request: request);
        }
        #endregion

        #region 获取列表
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetConsumeCardListResponse> GetConsumeCardListResponse(GetMarketRequest request)
        {
            return await _tuanMarketService.GetConsumeCardListResponse(request: request);
        }
        #endregion

        #region 获取列表-消费AI后台 名称+类型
        /// <summary>
        /// 获取列表-消费AI后台-通过名称+类型
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetRecommendPageListResponse> GetRecommendList(GetRecommendRequest request)
        {
            return await _tuanMarketService.GetRecommendList(request: request);
        }
        #endregion

        #region 根据类型+Id集合查询
        [HttpPost]
        public async Task<GetMarketListByIdListResponse> GetMarketListByIdList(GetMarketListByIdListRequest request)
        {
            return await _tuanMarketService.GetMarketListByIdList(request);
        }
        #endregion

        #region 获取订单列表
        /// <summary>
        /// 获取订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetOrderListResponse> GetOrderList(GetOrderListRequest request)
        {
            if (request == null)
                return ResponseBuilder.CreateCustomResponse<GetOrderListResponse>(APIResponseCode.UserIdEmpty);

            bool isWxMin = false;
            if (request.DataSource.HasValue && request.DataSource == 10)
            {
                isWxMin = true;
            }

            var res = await _orderCommonService.GetUserOrdersAsync(request.MallId, request.UserId, request.Count, request.CutId, request.OrderStatus, request.PageIndex, isWxMin);
            var response = new GetOrderListResponse
            {
                Code = (int)APIResponseCode.Success,
            };
            if (res != null && res.Count > 0)
                response.Data = res.Select(o => MapToOrderDto(o)).ToList();
            return response;
        }
        #endregion

        #region 私有方法
        /// <summary>
        /// Order实体映射到OrderDto
        /// </summary>
        private OrderDto MapToOrderDto(Order order)
        {
            if (order == null)
                return null;
            return new OrderDto
            {
                Id = order.ID,
                TuanId = order.TuanId,
                TuanVersion = order.TuanVersion,
                TuanBigImage = order.TuanBigImage,
                TuanSmallImage = order.TuanSmallImage,
                TuanName = order.TuanName,
                TuanType = order.TuanType,
                TuanBuyLimit = order.TuanBuyLimit,
                MarketPrice = order.MarketPrice,
                TuanPrice = order.TuanPrice,
                Count = order.BuyCount,
                TotalPrice = order.TotalPrice,
                PayCash = order.PayCash,
                OrderStatus = order.OrderStatus,
                SystemRefundOrderId = order.SystemRefundOrderId,
                CashPayStatus = order.CashPayStatus,
                CreateTimestamp = order.CreateTimestamp,
                ExpireTimestamp = Tuan.Util.Common.ConvertDateTimeInt(order.ExpireTime),
                Channel = order.PayChannel,
                PayOrderCreated = order.PayOrderCreated,
                PayOrderId = order.PayNumber,
                ServiceTimestamp = Tuan.Util.Common.ConvertDateTimeInt(DateTime.Now),
                GroupId = order.GroupId,
                GroupStatus = order.GroupStatus,
                ScorePrice = order.ScorePrice,
                UsedScore = order.UsedScore,
                GroupPrice = order.GroupPrice,
                GroupMasterPrice = order.GroupMasterPrice,
                IsGroupMaster = order.GroupMasterPrice > 0,
                ScoreStatus = order.ScoreStatus,
                IsCompatFullScore = false,
                SendCouponStatus = order.SendCouponStatus,
            };
        }
        #endregion
    }
}
