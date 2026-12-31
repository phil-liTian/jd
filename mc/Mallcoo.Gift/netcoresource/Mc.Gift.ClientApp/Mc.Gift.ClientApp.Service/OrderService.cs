using Mc.Mall.Service.ContractModel;
using Mc.Gift.ClientApp.ContractModel.order;
using Mc.Gift.Repository;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using Mc.Gift.Entity;
using EmitMapper;

namespace Mc.Gift.ClientApp.Service
{
    public class OrderService
    {
        private GiftOrderRepo giftOrderRepo;
        private GiftRefundOrderRepo giftRefundOrderRepo;
        private GiftOrderItemRepo giftOrderItemRepo;

        public OrderService(GiftOrderRepo _giftOrderRepo, GiftRefundOrderRepo _giftRefundOrderRepo, GiftOrderItemRepo _giftOrderItemRepo)
        {
            giftOrderRepo = _giftOrderRepo;
            giftRefundOrderRepo = _giftRefundOrderRepo;
            giftOrderItemRepo = _giftOrderItemRepo;
        }

        public async Task<OrderListResponse> GetOrderList(OrderListRequest request)
        {
            GetMallInfoListRequest getMallInfoListRequest = new GetMallInfoListRequest();
            getMallInfoListRequest.MainID = request.MainId;
            //根据MainId获取商场数据
            var mallInfoListRes = await Mall.Client.APIClient.GetInstance.GetMallInfoList(getMallInfoListRequest);
            if (mallInfoListRes.Code != 1)
            {
                return new OrderListResponse()
                {
                    Code = mallInfoListRes.Code,
                    Message = mallInfoListRes.Message,
                };
            }
            if (mallInfoListRes.Data == null || mallInfoListRes.Data.Count <= 0)
            {
                return new OrderListResponse()
                {
                    Code = 1,
                    Data = new List<OrderModel>()
                };
            }
            var mall = mallInfoListRes.Data.FirstOrDefault();
            var orders = await giftOrderRepo.GetList(mall.MallID, request.GiftID, request.StartTime, request.EndTime, request.Count, request.PageingID,request.OrderID);
            if (orders==null|| orders.Count<=0) {
                return new OrderListResponse()
                {
                    Code = 1,
                    Data = new List<OrderModel>()
                };
            }
            var orderIds = orders.Where(x => x.IsHasRefund).Select(x => x.ID).ToList();
            List<GiftRefundOrder> allRefundOrders = new List<GiftRefundOrder>();
            List<GiftOrderItem> allOrderItems = await giftOrderItemRepo.GetGiftOrderItems(mall.MallID, orders.Select(x => x.ID).ToList());
            if (orderIds != null && orderIds.Count > 0)
            {
                allRefundOrders = await giftRefundOrderRepo.GetRefundSuccessOrders(mall.MallID, orderIds);
            }
            var ret = new List<OrderModel>();
            foreach (var item in orders)
            {
                var retItem = ObjectMapperManager.DefaultInstance.GetMapper<GiftOrder, OrderModel>().Map(item);
                retItem.GiftId = item.GiftID;
                retItem.OrderId = item.ID;
                var refundOrders = allRefundOrders.Where(x => x.OrderId == item.ID);
                retItem.RefundAmount = (double)allRefundOrders.Where(x => x.OrderId == item.ID).Sum(x => (decimal)x.RefundAmount);
                retItem.RefundBonus = (double)allRefundOrders.Where(x => x.OrderId == item.ID).Sum(x => (decimal)x.RefundBonus);
                if (!item.IsSplitOrder)
                { //未拆单的情况下造一条假的拆单数据
                    OrderItemsModel orderItems = new OrderItemsModel();
                    orderItems.OrderItemNo = item.OrderNo;
                    orderItems.IsRefund = false;
                    orderItems.Amount = item.PayMoney;
                    orderItems.Bonus = item.RealFee;
                    orderItems.Count = item.RealCount;
                    var refundOrder = refundOrders.FirstOrDefault();
                    if (refundOrder != null)
                    { //有退款
                        orderItems.IsRefund = true;
                        orderItems.RefundOrderNo = refundOrder.RefundNo;
                        orderItems.RefundBonus = item.RealFee;
                        orderItems.RefundAmount = item.PayMoney;
                        orderItems.RefundTime = refundOrder.CreateTime;
                    }
                    retItem.OrderItems = new List<OrderItemsModel>()
                    {
                        orderItems
                    };
                }
                else 
                {
                    var orderItems = allOrderItems.Where(x => x.OrderId == item.ID).ToList();
                    retItem.OrderItems = new List<OrderItemsModel>();
                    foreach (var orderItem in orderItems)
                    {
                        OrderItemsModel retOrderItem = new OrderItemsModel();
                        retOrderItem.OrderItemNo = orderItem.OrderItemNo;
                        retOrderItem.Bonus = orderItem.Bonus;
                        retOrderItem.Amount = orderItem.Amount;
                        retOrderItem.Count = 1;
                        var refundOrder = allRefundOrders.Where(x => x.ID == orderItem.RefundId).FirstOrDefault();
                        if (refundOrder != null)
                        {
                            retOrderItem.IsRefund = true;
                            retOrderItem.RefundOrderNo = orderItem.RefundNo;
                            retOrderItem.RefundAmount = orderItem.Amount;
                            retOrderItem.RefundBonus = orderItem.Bonus;
                            retOrderItem.RefundTime= refundOrder.CreateTime;
                        }
                        retItem.OrderItems.Add(retOrderItem);
                    }

                }
                ret.Add(retItem);
            }
            return new OrderListResponse()
            {
                Code = 1,
                Data = ret,
            };
        }
    }
}
