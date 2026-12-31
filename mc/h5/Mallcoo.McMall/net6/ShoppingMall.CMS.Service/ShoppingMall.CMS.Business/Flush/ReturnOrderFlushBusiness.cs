using Mc.Mall.Enum;
using RabbitMQ.Client.Framing.Impl;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Flush
{
    public class ReturnOrderFlushBusiness
    {
        #region GetInstance
        private static Lazy<ReturnOrderFlushBusiness> _lazy = new Lazy<ReturnOrderFlushBusiness>(() => { return new ReturnOrderFlushBusiness(); });
        public static ReturnOrderFlushBusiness GetInstance => _lazy.Value;
        private ReturnOrderFlushBusiness() { }
        #endregion

        OrderPromotionDetailRepository orderPromotionDetailRep=> RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        public void Flush(long orderId,long returnOrderId) {
            ShoppingMall.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient("http://shopping.service.mallcoo.cn/"));
           string returOrderNo = "";
            using (OrderUnitOfWork work =new OrderUnitOfWork())
            {
                var order=work.OrderRep.Get(orderId);
                order.BackTotalPrice = 10;
                order.TotalPrice2 = 0;
                order.TotalPrice3 = 0;
                order.IsRefunding = true;
               
                var refundOrder = work.ReturnOrderRep.Get(x => x.ID == returnOrderId);
                refundOrder.ReturnOrderStatus = Enum.ReturnOrderStatus.WaitReturn;
               
                var orderDetails = work.OrderDetailRep.GetList(x => x.OrderID == orderId).ToList();
                var orderDetail = orderDetails.FirstOrDefault(x => x.OrderMode == Enum.OrderMode.Order);

                var refundOrderDetail= orderDetails.FirstOrDefault(x => x.OrderMode == Enum.OrderMode.ReplenishOrder);
                refundOrderDetail.Status = Mc.Mall.Enum.Status.Normal;
                refundOrderDetail.OrderDetailStatus = Enum.OrderDetailStatus.RefundAudited;
                orderDetail.BackPrice = refundOrderDetail.BackPrice;
                orderDetail.BackQuantity = refundOrderDetail.BackQuantity;
                //work.OrderRep.Update(order);
                Console.WriteLine("更新订单表");
                //work.ReturnOrderRep.Update(refundOrder);
                Console.WriteLine("更新退单表");
               // work.OrderDetailRep.Update(orderDetail);
                Console.WriteLine("更新订单明细表");
               // work.OrderDetailRep.Update(refundOrderDetail);
                Console.WriteLine("更新退单明细表");
                //work.Save();
                returOrderNo = refundOrder.RefundNo;
            }

            //var orderPromotion= orderPromotionDetailRep.Get(x => x.OrderID == orderId && x.Type == Enum.OrderPromotionDetailType.Order);
            //foreach (var item in orderPromotion.PromotionItems)
            //{
            //    item.BackPromotionPrice = item.SubPromotionPrice;
            //    item.SubPromotionPrice = 0;
            //}
            //orderPromotionDetailRep.UpdateOne(x => x.ID == orderPromotion.ID,x=>x.Set(t=>t.PromotionItems, orderPromotion.PromotionItems));
            Console.WriteLine("更新订单优惠数据");
            //todo 调用退款回调接口
            var request = new ContractModel.ShoppingService.Refund.RefundNotifyRequest
            {
                RefundNo = returOrderNo,
                RefundTime = DateTime.Now,
                Timestamp = DateTime.UtcNow.ToString(),
                TransactionId = "4200001125202110238453633945",
                RefundId= "ROtde202110260800400001932210",
                Success = true
            };
            request.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");
           var res= ShoppingMall.Service.Client.APIClient.GetInstance.RefundNotifySigned(request);
            if (res.Code == 1)
            {
                Console.WriteLine("回调成功");
            }
            else {
                Console.WriteLine("回调失败");
            }
            Console.WriteLine("刷数据结束");

        }

        /// <summary>
        /// 更新订单明细状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="orderId"></param>
        /// <param name="orderDetailStatus"></param>
        public void UpdateOrderDetailStatus(long id,long orderId,OrderDetailStatus orderDetailStatus) {
            using (UnitOfWork work=new UnitOfWork())
            {
                var order= work.OrderRep.Get(x => x.ID == orderId);
                order.IsAllRefund = false;
                order.IsRefund=false;
                order.OrderPayStatus = OrderPayStatus.Payed;
                var orderDetail = work.OrderDetailRep.Get(x =>  x.OrderID == orderId && x.OrderMode==OrderMode.Order);
                orderDetail.IsAllRefund = false;
                orderDetail.IsRefund = false;
                work.OrderRep.Update(order);
                work.OrderDetailRep.Update(orderDetail);
                work.Save();
            }
        
        }

        public void updateOrder(long mallid, long orderId) {
            using (UnitOfWork work=new UnitOfWork())
            {
               var order= work.OrderRep.Get(x => x.MallID == mallid && x.ID == orderId);
                order.IsRefunding = false;
                order.UpdateTime = DateTime.Now;
                work.OrderRep.Update(order);
                work.Save();
            }
        }

        public string ReturnConsume(long orderId,long orderDetailId) {

            using (UnitOfWork work=new UnitOfWork())
            {
                var order=work.OrderRep.Get(x => x.ID == orderId);
                var orderReturn = work.ReturnOrderRep.GetList(x => x.OrderDetailID == orderDetailId && x.OrderID == orderId).OrderByDescending(x => x.ID).FirstOrDefault();
                var orderTrade= work.orderTradeRep.Get(x => x.ID == order.OrderTradeID);
                try
                {
                    ReturnOrderBusiness.GetInstance.ReturnConsume(true, order, orderReturn, orderTrade);
                    return "Ok";
                }
                catch (Exception ex)
                {

                    return $"orderId:{orderId}-orderDetailId:{orderDetailId}:{ex.Message}";
                }
              
            }


        }


        public string ReturnConsume(long mallId, int index, int size = 50)
        {
            string errorMsg = "";
            int count = 0;
            using (UnitOfWork work = new UnitOfWork())
            {
                var orders = work.OrderRep.GetList(x => x.MallID == mallId && x.PayType == PayType.TiktokPay && x.OrderStatus == OrderStatus.Accomplished).OrderByDescending(x => x.ID).Skip((index - 1) * size).Take(size).ToList();
                var orderIds = orders.Select(x => x.ID).ToList();
                var orderReturnList = work.ReturnOrderRep.GetList(x => orderIds.Contains(x.OrderID) && x.MallID == mallId && x.ReturnOrderStatus == ReturnOrderStatus.Returned && x.CheckReturnTime == null).ToList();
                foreach (var returnOrder in orderReturnList)
                {
                    var order = orders.FirstOrDefault(x => x.ID == returnOrder.OrderID);
                    var orderTrade = work.orderTradeRep.Get(x => x.ID == order.OrderTradeID);
                    try
                    {
                        ReturnOrderBusiness.GetInstance.ReturnConsume(false, order, returnOrder, orderTrade);
                        count++;
                    }
                    catch (Exception ex)
                    {

                        errorMsg += $"积分已使用:{ex.Message}";
                    }

                }
            }
            return $"成功处理：{count}，失败:{errorMsg}";
        }
    }
}
