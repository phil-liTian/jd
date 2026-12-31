using Mc.Mall.Entity;
using Mc.Promotion.MPAPI.ContractModel;
using Mc.Promotion.MPAPI.ContractModel.Request_Model;
using Mc.Promotion.MPAPI.ContractModel.Response_Model;
using Mc.Promotion.MPAPI.ContractModel.Response_Model.Model;
using Mc.Promotion.MPAPI.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.Service
{
    /// <summary>
    /// 活动订单
    /// </summary>
    public class ActivityOrderService
    {
        #region 构造
        private readonly ActivityOrderRepo activityOrderRepo;
        public ActivityOrderService(ActivityOrderRepo activityOrderRepo)
        {
            this.activityOrderRepo = activityOrderRepo;
        }
        #endregion


        #region 活动订单列表
        /// <summary>
        /// 活动订单列表
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<MPResponse<GetOrderListResponse>> GetOrderList(GetOrderListRequest request)
        {
            var result = new MPResponse<GetOrderListResponse>();
            var responseModel = new GetOrderListResponse();
            if(request == null || string.IsNullOrEmpty(request.StartTime) || string.IsNullOrEmpty(request.EndTime))
            {
                result.Code = 8088;
                result.Message = "参数错误";
                return result;
            }
            DateTime startTime = DateTime.Now;
            DateTime endTime = DateTime.Now;
            if (!string.IsNullOrEmpty(request.StartTime))
            {
                if(!DateTime.TryParse(request.StartTime, out startTime))
                {
                    result.Code = 8088;
                    result.Message = "传入开始时间错误";
                    return result;
                }
            }
            if (!string.IsNullOrEmpty(request.EndTime))
            {
                if (!DateTime.TryParse(request.EndTime, out endTime))
                {
                    result.Code = 8088;
                    result.Message = "传入结束时间错误";
                    return result;
                }
            }
            // 时间最大区间为1年
            if (startTime.AddYears(1) < endTime)
            {
                result.Code = 8088;
                result.Message = "时间跨度区间最大为1年";
                return result;
            }

            var tupleItem = await activityOrderRepo.GetOrderList(request);
            responseModel.TotalCount = tupleItem.Item2;
            responseModel.DataList = new List<GetOrderListModel>();
            if(tupleItem.Item1 != null && tupleItem.Item1.Count > 0)
            {
                foreach(var item in tupleItem.Item1)
                {
                    responseModel.DataList.Add(ChangeOrder(item));
                }
                result.Data = responseModel;
            }
            return result;
        }
        #endregion

        #region 数据转换
        private GetOrderListModel ChangeOrder(PromotionOrder order)
        {
            var model = new GetOrderListModel()
            {
                ActID = order.PromotionID,
                Name = order.PromotionName,
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                //OrderStatus = order.OrderStatus
                OrderTime = order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                NickName = order.UserName,
                Mobile = ServiceUtil.GetShowMobile(order.Mobile),
                PayType = (int)order.PayType,
                Bonus = order.Bonus,
                Amount = order.Amount,
                ActualPayAmount = order.ActualPayAmount
            };
            if(order.OrderStatus == Mall.Enum.PromotionOrderStatus.Unpay)
            {
                model.OrderStatus = 1;
            }else if(order.OrderStatus == Mall.Enum.PromotionOrderStatus.AuditSuccess)
            {
                model.OrderStatus = 5;
            }
            else if (order.OrderStatus == Mall.Enum.PromotionOrderStatus.Payed)
            {
                model.OrderStatus = 2;
            }
            else if (order.OrderStatus == Mall.Enum.PromotionOrderStatus.Expired)
            {
                model.OrderStatus = 6;
            }
            if (order.RefundStatus == Mall.Enum.PromotionRefundStatus.RefundAudit)
            {
                model.OrderStatus = 3;
            }else if (order.RefundStatus == Mall.Enum.PromotionRefundStatus.Refunding ||
                      order.RefundStatus == Mall.Enum.PromotionRefundStatus.Refunded)
            {
                model.OrderStatus = 4;
            }

                return model;
        }
        #endregion

    }
}
