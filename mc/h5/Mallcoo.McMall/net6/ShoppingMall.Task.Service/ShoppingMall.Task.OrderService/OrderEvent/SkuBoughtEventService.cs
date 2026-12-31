using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.OrderEvent.MqBody;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Model;

namespace ShoppingMall.Task.OrderService.OrderEvent
{
    /// <summary>
    /// 电商sku维度购买事件 MQ推送
    /// </summary>
    public class SkuBoughtEventService
    {
        #region GetInstance
        private static Lazy<SkuBoughtEventService> _lazy = new Lazy<SkuBoughtEventService>(() => { return new SkuBoughtEventService(); });
        public static SkuBoughtEventService GetInstance => _lazy.Value;
        private SkuBoughtEventService() { }
        #endregion

        #region Init
        private ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();
        private ProductCategoryMapRepository productCategoryMapRep => RepositoryContainer.Resolve<ProductCategoryMapRepository>();
        private CustomerCategoryRepository customerCategoryRep => RepositoryContainer.Resolve<CustomerCategoryRepository>();
        private OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();
        #endregion

        /// <summary>
        /// 订单支付成功 MQ queue 
        /// </summary>
        private readonly string _QUEUE = WebConfig.ShoppingMall_OrderPaid_SkuBoughtTask;

        /// <summary>
        /// 订阅订单支付成功事件 bindkey
        /// </summary>
        private readonly string _BINDKEY = WebConfig.RabbitMq_ShoppingMall_OrderPaid_RouteKey;

        /// <summary>
        /// sku购买事件发布 Routekey
        /// </summary>
        private readonly string _RouteKey = WebConfig.RabbitMq_ShoppingMall_OrderSkuBought_RouteKey;
      

        private static bool isSubscribe = false;
        public void SkuBoughtSubscribe()
        {
            if (!isSubscribe)
            {
                try
                {
                    isSubscribe = MQHelper.Subscribe<OrderPaidMqBody>(_QUEUE, _BINDKEY, (x) =>
                    {
                        return Received(x);
                    });
                }
                catch (Exception ex)
                {

                    isSubscribe = false;
                    Loger.GetInstance.LogError($"SkuBoughtSubscribe--订阅异常", ex);
                    return;
                }
            }

            if (!isSubscribe)
            {
                Loger.GetInstance.LogError($"SkuBoughtSubscribe--电商支付订阅失败");
            }
        }

        public bool Received(string str)
        {

            OrderPaidMqBody m = null;
            try
            {
                m = JsonConvert.DeserializeObject<OrderPaidMqBody>(str, new JsonSerializerSettings()
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo($"SkuBoughtSubscribe--电商支付订阅序列化失败:{str}");
                return true;
            }
            var traceId = Guid.NewGuid().ToString("n");
            List<OrderForSkuBoughtEventRepModel> orders = new List<OrderForSkuBoughtEventRepModel>();
            List<OrderDetailForSkuBoughtEventRepModel> orderDetails = new List<OrderDetailForSkuBoughtEventRepModel>();
            List<long> orderIds = new List<long>();
            List<long> shopIds = new List<long>();
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    orders = work.OrderRep.GetOrders(x => x.MallID == m.MallId && x.OrderTradeID == m.TargetId).ToList();
                    orderIds = orders.Select(x => x.Id).ToList();
                    orderDetails = work.OrderDetailRep.GetOrderDetails(x => orderIds.Contains(x.OrderID) && x.OrderMode == Enum.OrderMode.Order).ToList();
                }
                shopIds = orders.Select(x => x.ShopId).Distinct().ToList();
                var shopDict = shopShowConfigRep.GetListByShopIds(m.MallId, shopIds).ToDictionary(x => x.ShopID, t => t.ShopName);

                var productIds = orderDetails.Select(x => x.ProductId).Distinct().ToList();

                var productCategories = productCategoryMapRep.GetListByProductIDs(m.MallId, productIds);
                var productCategoryDict = productCategories.ToDictionary(x => x.ProductID, x => x.CustomerCategoryIDList);

                var categoryIds = productCategories.SelectMany(x => x.CustomerCategoryIDList).Distinct().ToList();
                var cagetories = customerCategoryRep.GetListByIds(m.MallId, categoryIds);

                var orderDict = orders.ToDictionary(x => x.Id);
                var orderPromtionDetails = orderPromotionDetailRep.GetList(x => orderIds.Contains(x.OrderID) && x.Type == Enum.OrderPromotionDetailType.Order).ToList();

                //Loger.GetInstance.LogInfo($"SkuBoughtEventService-当前执行数据:{JsonConvert.SerializeObject(m)}", traceId);

                foreach (var item in orderDetails)
                {
                    var body = GetMqBody(item, shopDict, orderDict, cagetories, productCategoryDict, orderPromtionDetails);
                    //推送到mq 
                    var isOk = MQHelper.Publish<SkuBoughtEventMqBody>(body, _RouteKey);
                    //如果不成功 就返回false 等待下次推送
                    if (!isOk)
                    {
                        Loger.GetInstance.LogError($"SkuBoughtEventService-发布失败:orderId:{m.TargetId},OrderDetail:{JsonConvert.SerializeObject(item)}", traceId);
                        return false;
                    }
                    //Loger.GetInstance.LogInfo($"SkuBoughtEventService-SkuBoughtEvent推送成功:orderId:{m.TargetId},OrderDetail:{JsonConvert.SerializeObject(item)}", traceId);
                }
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"SkuBoughtEventService-异常:orderId:{m.TargetId}", ex, traceId);
                return false;
            }

            return true;
        }

        /// <summary>
        /// 组装mq推送数据
        /// </summary>
        /// <param name="item"></param>
        /// <param name="shopDict"></param>
        /// <param name="orderDict"></param>
        /// <param name="cagetories"></param>
        /// <param name="productCategoryDict"></param>
        /// <param name="orderPromtionDetails"></param>
        /// <returns></returns>
        private SkuBoughtEventMqBody GetMqBody(OrderDetailForSkuBoughtEventRepModel item, Dictionary<long, string> shopDict,
            Dictionary<long, OrderForSkuBoughtEventRepModel> orderDict,
            List<CustomerCategory> cagetories, Dictionary<long, List<long>> productCategoryDict,
            List<OrderPromotionDetail> orderPromtionDetails)
        {
            var body = new SkuBoughtEventMqBody();
            var order = orderDict[item.OrderId];
            body.MallId = order.MallId;
            body.OrderNo = order.OrderNo;
            body.PaidTime = order.PayTime.HasValue?order.PayTime.Value:order.CreateTime;
            body.ShopId = order.ShopId;
            body.ShopName = shopDict[order.ShopId];
            body.Categories = new List<string>(); //TODO;
            if (productCategoryDict.ContainsKey(item.ProductId))
            {
                body.Categories = cagetories.Where(x => productCategoryDict[item.ProductId].Contains(x.ID)).Select(x => x.Name).ToList();
            }
            body.ProductId = item.ProductId;
            body.ProductPropertyId = item.PropertyValueIds;
            body.ProductPropertyNames = item.PropertyValueNames;
            body.Quantity = item.Quantity;
            body.Price = item.SubTotalPrice;
            body.Points = item.SubTotalPoints;
            var promotionDetail = orderPromtionDetails.FirstOrDefault(x => x.OrderDetailId == item.Id);
            body.DiscountPrice = 0;
            body.DiscountPoints = 0;//积分优惠暂时无 只有秒杀和拼团优惠有只值 但是为负数 需要转成金额
            if (promotionDetail != null && promotionDetail.ProductBonus != 0)
            {
                body.DiscountPrice = promotionDetail.PromotionItems.Sum(x => x.PromotionPrice + (x.PromotionPoints / promotionDetail.ProductBonus));
            }
            body.UniqueID = item.OrderNo + item.ProductId + item.PropertyValueIds;

            return body;

        }

    }
}
