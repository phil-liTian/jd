using Mallcoo.Lib.Enum;
using Mc.Consume.Service.ContractModel;
using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;

namespace ShoppingMall.Task.OrderService
{
    public class ConsumeTaskService
    {

        #region GetInstance
        private static Lazy<ConsumeTaskService> _instance = new Lazy<ConsumeTaskService>(() => new ConsumeTaskService());
        public static ConsumeTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        /// <summary>
        /// 每条任务最多处理次数
        /// </summary>
        private static int ExcuteCount = 2;

        /// <summary>
        /// 每次处理的任务条数
        /// </summary>
        static int _pageSize = 10;

        #region 仓储
        private static ConsumeTaskRepository ConsumeTaskRep
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeTaskRepository>();
            }
        }

        private static OrderPromotionDetailRepository OrderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();
        #endregion 

        public void StartConsumeJob()
        {
            var ctList = ConsumeTaskRep.GetList(filterExp: x => x.Status == Status.Normal && x.ExcuteCount < ExcuteCount, limit: _pageSize);
            if (ctList == null || ctList.Count == 0)
            {
                return;
            }

            //获取订单表信息
            var orderList = GetProcessingOrderList(ctList.Select(x => x.OrderID).ToList());
            var orderDic = orderList.ToDictionary(x => x.ID);

            //获取订单明细信息
            var orderDetailsList = GetOrderDetailList(ctList.Select(x => x.OrderID).ToList());
            var orderDetailDic = orderDetailsList.GroupBy(x => x.OrderID).ToDictionary(x => x.Key);
            var orderPromotionDetail = GetOrderPromotionDetail(orderDetailsList.Select(o => o.ID).ToList());
            //获取交易记录信息
            var orderTradeIds = orderList.Select(r => r.OrderTradeID).ToList();
            var orderTradeDic = GetOrderTradeList(orderTradeIds).ToDictionary(x => x.ID);
            foreach (var ct in ctList)
            {
                #region 基础数据校验
                if (!orderDic.ContainsKey(ct.OrderID))
                {
                    ConsumeFail(ct.ID, "", "获取订单数据失败，OrderID=" + ct.OrderID, "");
                    continue;
                }
                if (orderDic.ContainsKey(ct.OrderID))
                {
                    if (orderDic[ct.OrderID].IsConsumed)
                    {
                        ConsumeFail(ct.ID, "", "已经被其它任务消费积分成功", "");
                        continue;
                    }
                }
                var order = orderDic[ct.OrderID];

                if (!orderTradeDic.ContainsKey(order.OrderTradeID))
                {
                    ConsumeFail(ct.ID, "", "获取订单交易数据失败，OrderTradeID=" + order.OrderTradeID, "");
                    continue;
                }
                var orderTrade = orderTradeDic[order.OrderTradeID];

                if (!orderDetailDic.ContainsKey(order.ID))
                {
                    ConsumeFail(ct.ID, "", "获取订单明细数据失败，OrderID=" + ct.OrderID, "");
                    continue;
                }
                var orderDetails = orderDetailDic[order.ID].ToList();
                #endregion

                #region 商场会员校验
                var getMallCardRequest = new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    UserID = order.UID,
                    MallID = order.MallID,
                    ISRealBonus = false
                };
                var getMallCardResponse = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCard(getMallCardRequest);

                if (getMallCardResponse.Code != 1 || getMallCardResponse.Data == null)
                {
                    ConsumeFail(ct.ID, "", "未获取到商场会员卡信息，UID：" + order.UID, "");
                    continue;
                }

                #endregion

                //优惠金额
                decimal promotionAmount = GetPromotionAmount(orderDetails, orderPromotionDetail ?? new List<OrderPromotionDetail>());

                //orderDetails.ForEach(x => {
                //    promotionAmount += x.DiscountPrice * (x.Quantity - x.BackQuantity);
                //});
                string tradeSeriaNo = orderTrade.PayOrderID;
                var request = new ConsumeRequestV2()
                {
                    MallID = order.MallID,
                    ShopID = order.ShopID,
                    UserID = order.UID,
                    PayAmount = Convert.ToDouble(order.TotalPrice2),
                    TotalAmount = Convert.ToDouble(promotionAmount) + Convert.ToDouble(order.TotalPrice2),
                    PromotionAmount = Convert.ToDouble(promotionAmount),
                    TradeSerialNo = tradeSeriaNo,
                    TradeTime = orderTrade.PayDateTime,
                    Channel = 10,
                    //TradeNO=order.OrderNo,//积分渠道有多个，存在判重问题
                    IsComplate = true,
                    SubmitTime = orderTrade.PayDateTime,
                    ConsumePromotionList = new List<Mc.Consume.Service.ContractModel.ConsumePromotion>() {
                        new Mc.Consume.Service.ContractModel.ConsumePromotion()
                        {
                            PromotionType=Mc.ClientUser.Enum.PromotionType.Discount,
                            Amount=Convert.ToDouble(promotionAmount)
                        }
                    },
                    ConsumePayList = new List<Mc.Consume.Service.ContractModel.ConsumePay>() {
                        new Mc.Consume.Service.ContractModel.ConsumePay()
                        {
                            PayType=GetPayType(order.PayType),
                            Amount=Convert.ToDouble(order.TotalPrice2),
                            PayNo=orderTrade.PayOrderID
                        }
                    }
                };
                ConsumeResponse response = Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2(request);
                var requestStr = Newtonsoft.Json.JsonConvert.SerializeObject(request);
                var responseStr = Newtonsoft.Json.JsonConvert.SerializeObject(response);
                if (response.Code == 1)
                {
                    ConsumeSuccess(ct.ID, order.TotalPrice2, requestStr, responseStr, tradeSeriaNo);

                    #region 更新订单Order表IsConsumed
                    order.IsConsumed = true;
                    using (var work = new ShoppingMall.Repository.EFContext())
                    {
                        work.Update<Order>(order);
                        work.SaveChanges();
                    }
                    #endregion
                }
                else
                {

                    //返回11是重复提交，目前仅重试2次，直接不添加执行次数,用户中心侧 防重复提交-MallID+UserID+ShopID+Amount   10秒内判重
                    if (response.Code == 11)
                    {
                        ConsumeFail(ct.ID, requestStr, responseStr, tradeSeriaNo, excuteCount: 0);
                    }
                    else
                    {
                        ConsumeFail(ct.ID, requestStr, responseStr, tradeSeriaNo);
                    }
                }
            }
        }

        /// <summary>
        /// 获取新的优惠金额
        /// </summary>
        /// <param name="orderDetails"></param>
        /// <param name="orderPromotionDetails"></param>
        /// <returns></returns>
        private decimal GetPromotionAmount(List<OrderDetail> orderDetails, List<OrderPromotionDetail> orderPromotionDetails)
        {
            decimal promotionAmount = 0;
            orderDetails.ForEach(x =>
            {
                var orderPromotion = orderPromotionDetails.FirstOrDefault(o => o.OrderDetailId == x.ID);
                if (orderPromotion != null && orderPromotion.PromotionItems != null && orderPromotion.PromotionItems.Count > 0)
                {
                    promotionAmount += orderPromotion.PromotionItems.Sum(o => o.SubPromotionPrice);
                }
                else
                {
                    promotionAmount += x.DiscountPrice * (x.Quantity - x.BackQuantity);
                }

            });
            return promotionAmount;
        }

        /// <summary>
        /// 获取支付类型
        /// </summary>
        /// <param name="payType"></param>
        /// <returns></returns>
        public Mc.ClientUser.Enum.PayType GetPayType(PayType payType)
        {
            switch (payType)
            {
                case PayType.Cash:
                    return Mc.ClientUser.Enum.PayType.Cash;
                case PayType.AliPay:
                    return Mc.ClientUser.Enum.PayType.AliPay;
                case PayType.UnionPay:
                    return Mc.ClientUser.Enum.PayType.Unionpay;
                case PayType.MpPay:
                    return Mc.ClientUser.Enum.PayType.WeiXin;
                case PayType.WeixinPay:
                    return Mc.ClientUser.Enum.PayType.WeiXin;
                case PayType.AliPayWap:
                    return Mc.ClientUser.Enum.PayType.AliPay;
                case PayType.UnionPayControl:
                    return Mc.ClientUser.Enum.PayType.Unionpay;
                case PayType.UnionPayAllWay:
                    return Mc.ClientUser.Enum.PayType.Unionpay;
                case PayType.AliAppPay:
                    return Mc.ClientUser.Enum.PayType.AliPay;
                case PayType.AliWapPay:
                    return Mc.ClientUser.Enum.PayType.AliPay;
                case PayType.PaPay:
                    return Mc.ClientUser.Enum.PayType.PaPay;
                case PayType.UmsWxPay:
                    return Mc.ClientUser.Enum.PayType.Unionpay;
                case PayType.AliNoSec:
                    return Mc.ClientUser.Enum.PayType.AliPay;
                case PayType.AliJsPay:
                    return Mc.ClientUser.Enum.PayType.AliPay;
                case PayType.WftWx:
                    return Mc.ClientUser.Enum.PayType.WeiXin;
                case PayType.WxNoSec:
                    return Mc.ClientUser.Enum.PayType.WeiXin;
                case PayType.WxMin:
                    return Mc.ClientUser.Enum.PayType.WeiXin;
                case PayType.CmbPay:
                    return Mc.ClientUser.Enum.PayType.BankCard;
                case PayType.CmbNoSecPay:
                    return Mc.ClientUser.Enum.PayType.BankCard;
                case PayType.UmsMinPay:
                    return Mc.ClientUser.Enum.PayType.WeiXin;
                case PayType.CmbQRPay:
                    return Mc.ClientUser.Enum.PayType.BankCard;
                default:
                    return Mc.ClientUser.Enum.PayType.Other;
            }
        }


        /// <summary>
        /// 获取所有的Order数据
        /// </summary>
        /// <param name="orderIDList"></param>
        /// <returns></returns>
        private List<Order> GetProcessingOrderList(List<long> orderIDList)
        {
            List<Order> orders = new List<Order>();
            using (var work = new ShoppingMall.Repository.EFContext())
            {
                orders = work.Orders.Where(x => orderIDList.Contains(x.ID)).ToList();
            }
            return orders;
        }

        /// <summary>
        /// 获取所有的OrderDetail数据
        /// </summary>
        /// <param name="orderIDList"></param>
        /// <returns></returns>
        private List<OrderDetail> GetOrderDetailList(List<long> orderIDList)
        {
            List<OrderDetail> orderDetails = new List<OrderDetail>();
            using (var work = new ShoppingMall.Repository.EFContext())
            {
                orderDetails = work.OrderDetails.Where(r => orderIDList.Contains(r.OrderID) && r.OrderMode == OrderMode.Order).ToList();
            }
            return orderDetails;
        }

        /// <summary>
        /// 获取所有的OrderPromotionDetail 数据
        /// </summary>
        /// <param name="orderDetailIDList"></param>
        /// <returns></returns>
        private List<OrderPromotionDetail> GetOrderPromotionDetail(List<long> orderDetailIDList)
        {
            return OrderPromotionDetailRep.GetList(o => orderDetailIDList.Contains(o.OrderDetailId) && o.Type == OrderPromotionDetailType.Order);
        }

        /// <summary>
        /// 获取所有的OrderTrade数据
        /// </summary>
        /// <param name="orderIDList"></param>
        /// <returns></returns>
        private List<OrderTrade> GetOrderTradeList(List<long> orderTradeIDs)
        {
            List<OrderTrade> orderTradeList = new List<OrderTrade>();
            using (var work = new ShoppingMall.Repository.EFContext())
            {
                orderTradeList = work.OrderTrades.Where(r => orderTradeIDs.Contains(r.ID)).ToList();
            }
            return orderTradeList;
        }

        /// <summary>
        /// 成功处理
        /// </summary>
        /// <param name="ctID"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        private void ConsumeSuccess(string ctID, decimal totalPrice, string request, string response, string tradeSerialNo)
        {
            ConsumeTaskRep.UpdateOne(x => x.ID == ctID, ConsumeTaskRepository.Update.Set(x => x.Request, request).Set(x => x.Response, response).Set(x => x.TotalPrice, totalPrice).
                Set(x => x.IsProcess, true).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.TradeSerialNo, tradeSerialNo).Set(x => x.Status, Status.Deleted).Inc(x => x.ExcuteCount, 1));
        }

        /// <summary>
        /// 失败处理
        /// </summary>
        /// <param name="brID"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        private void ConsumeFail(string brID, string request, string response, string tradeSerialNo, int excuteCount = 1)
        {
            ConsumeTaskRep.UpdateOne(x => x.ID == brID, ConsumeTaskRepository.Update.Set(x => x.Request, request).Set(x => x.Response, response).
                Set(x => x.UpdateTime, DateTime.Now).Inc(x => x.ExcuteCount, excuteCount).Set(x => x.TradeSerialNo, tradeSerialNo));
        }
    }
}
