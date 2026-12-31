using Mc.Mall.Code;
using Mc.Park.Service.WebApi.Filter;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Park.Service.Open.ContractModel;

namespace Mc.Park.Service.WebApi.Controllers
{
    
    public class ParkOrderController : BaseApiController
    {
        /// <summary>
        /// 获取缴费列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetParkOrderListResponse> List(GetParkOrderListRequest request)
        {
            GetParkOrderListResponse result = new GetParkOrderListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.GetParkOrderList(request.MallID, UID, request.IsCheckInvoice, request.pageIndex, request.pageSize);
            return result;
        }

        /// <summary>
        /// 获取缴费列表,定制部门，开票使用
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetParkOrderListResponse> GetList(GetParkOrderListRequest request)
        {
            GetParkOrderListResponse result = new GetParkOrderListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.GetOrderListForCustom(request.MallID, request.UID, request.pageIndex, request.pageSize);
            return result;
        }

        /// <summary>
        /// 获取缴费详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>       
        [HttpPost]
        [CheckUserToken]
        public async Task<GetParkOrderDetailResponse> Detail(GetParkOrderDetailRequest request)
        {
            GetParkOrderDetailResponse result = new GetParkOrderDetailResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.GetParkFeeOrderDetail(request.MallID, request.OrderID);
            return result;
        }


        /// <summary>
        /// 获取缴费详情,定制部门，开票使用
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>       
        [HttpPost]
        public async Task<GetParkOrderDetailResponse> GetDetail(GetParkOrderDetailRequest request)
        {
            GetParkOrderDetailResponse result = new GetParkOrderDetailResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.GetParkFeeOrderDetail(request.MallID, request.OrderID);
            return result;
        }



        #region  车牌订单查询，按车牌查询最近7天的缴费记录，需要提供该订单的全量信息

        /// <summary>
        /// 车牌订单查询，按车牌查询最近7天的缴费记录，需要提供该订单的全量信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException = false)]
        public async Task<GetParkOrderListLatelyResponse> GetOrderList(GetParkOrderListLatelyRequest request)
        {
            GetParkOrderListLatelyResponse result = new GetParkOrderListLatelyResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.GetOrderList(request.MallID, request.PlateNo);
            return result;
        }

        #endregion


        #region  车牌订单查询，按车牌查询最近7天的缴费记录，需要提供该订单的全量信息

        /// <summary>
        /// 车牌订单查询，按车牌查询最近7天的缴费记录，需要提供该订单的全量信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException = false)]
        public async Task<GetParkOrderListLatelyResponse> GetOrderListByTime(GetParkOrderListLatelyRequest request)
        {
            GetParkOrderListLatelyResponse result = new GetParkOrderListLatelyResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            // 只能查3个月内的信息
            if (!(request.StartTime < request.EndTime && request.StartTime.AddMonths(3) >= request.EndTime))
            {

                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.GetOrderListByTime(request.MallID, request.PlateNo, request.StartTime, request.EndTime);
            return result;
        }

        #endregion

        #region 日志查询接口，针对某笔订单查询缴费日志

        /// <summary>
        /// 日志查询接口，针对某笔订单查询缴费日志
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException = false)]
        public async Task<OrderLogResponse> GetOrderLogList(OrderLogRequest request)
        {
            OrderLogResponse result = new OrderLogResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.GetOrderLogList(request.OrderTradeNo);
            return result;
        }

        #endregion


        #region 获取订单详情

        /// <summary>
        /// 获取订单详情
        /// 添加是否支持开票，订单开票状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException = false)]
        public async Task<GetParkOrderDetailLatelResponse> GetOrderDetail(GetParkOrderDetailLatelyRequest request)
        {
            GetParkOrderDetailLatelResponse result = new GetParkOrderDetailLatelResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.GetOrderDetail(request.MallID, request.PlateNo, request.OrderTradeNo);
            return result;
        }
        #endregion


        /// <summary>
        /// 获取订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>       
        [HttpPost]
        [CheckUserToken(IsThrowException = false)]
        public async Task<GetParkOrderDetailLatelResponse> GetOrderInfo(GetParkOrderDetailRequest request)
        {
            GetParkOrderDetailLatelResponse result = new GetParkOrderDetailLatelResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOrderService.GetParkFeeOrderDetailForDZ(request.MallID, request.OrderID, request.OrderTradeNo);
            return result;
        }


        [HttpPost]
        public async Task<GetOrderStatisticsResponse> GetOrderStatistics(GetOrderStatisticsRequest request)
        {
            var result = await statisticService.GetOrderStatistics(request.Category, request.StartTime, request.EndTime);
            return result;
        }

        /// <summary>
        /// 通过消息总线，订阅的车场订单消息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<OrderNotifyResponse> OrderNotify(PayParkFeeNotifyPubMsgModel request)
        {
            OrderNotifyResponse result = new OrderNotifyResponse();
            if (null == request)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkOrderService.OrderNotify(request);
            return result;
        }

    }
}
