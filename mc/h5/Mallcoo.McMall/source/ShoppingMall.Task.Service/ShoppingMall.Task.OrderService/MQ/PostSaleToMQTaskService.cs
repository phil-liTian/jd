using ShoppingMall.Entity.ShopMessage;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SmsHelper;
using ShoppingMall.Entity;
using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using Raven.Message.RabbitMQ.Abstract;
using ShoppingMall.Task.OrderService.Core;
using ShoppingMall.Web.Util;

namespace ShoppingMall.Task.OrderService
{
    public class PostSaleToMQTaskService
    {
        #region 仓储
        private static PostSaleToMQTaskRepository PostSaleToMQTaskRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PostSaleToMQTaskRepository>();
            }
        }

        private static OrderPromotionDetailRepository orderPromotionDetailRep=> MongoDB.Repository.RepositoryContainer.Resolve<OrderPromotionDetailRepository>();
        #endregion

        /// <summary>
        /// 每次获取任务条数
        /// </summary>
        private const int _limit = 20;

        /// <summary>
        /// 任务失败时的重新执行次数
        /// </summary>
        private const int _excuteCount = 2;

        /// <summary>
        /// 获取消息队列客户端
        /// </summary>
        private static readonly IRabbitClient rabbitClient = MQClient.GetClient();

        /// <summary>
        /// 推送订单消息到MQ
        /// </summary>
        public static void PostOrdersToMQ()
        {
            var taskList = PostSaleToMQTaskRep.GetTaskList(_limit, _excuteCount);
            if (taskList == null || taskList.Count == 0)  {return; }
            var orderIds = taskList.Select(x => x.OrderID).Distinct().ToList();
            var orderList = GetOrders(orderIds);
            var orderPromotionDetails = GetOrderPromotion(orderIds);
            var nowTime = DateTime.Now;
            foreach (var item in taskList)
            {
                bool publishResult = false;
                PostSaleToMQTaskModel postSaleToMQTaskModel = null;
                try
                {
                    var order = orderList.Item1.Where(x => x.ID == item.OrderID).FirstOrDefault();
                    var orderDetails = orderList.Item2.Where(x => x.OrderID == item.OrderID).ToList();
                    List<ProductDTO> ProductDTOList = new List<ProductDTO>();

                    orderDetails.ForEach(x =>
                    {
                        ProductDTO pdto = new ProductDTO()
                        {
                            ProductID = x.ProductID,
                            ProductName = x.ProductName,
                            Quantity = x.Quantity,
                            DistributionNo = x.DistributionNo,
                            SubTotalPrice2 = x.SubTotalPrice2
                        };
                        ProductDTOList.Add(pdto);
                    });
                    var promotion = orderPromotionDetails.ContainsKey(item.OrderID) ? orderPromotionDetails[item.OrderID] : 0;
                    postSaleToMQTaskModel = new PostSaleToMQTaskModel()
                    {
                        MallID = order.MallID,
                        ShopID = order.ShopID,
                        OrderID = order.ID,
                        UserID = order.UID,
                        PayTime = order.PayTime,
                        DeliverType = order.DeliverType,
                        PayType = order.PayType,
                        TotalPoints = order.TotalPoints,//支付积分，不含运费转换积分
                        TotalPrice = order.TotalPrice,//支付金额，不含运费
                        ProductDTOList = ProductDTOList,
                        Promotion= promotion,
                        OrderAmount= promotion + order.TotalPrice
                    };

                    publishResult = rabbitClient.Publish<PostSaleToMQTaskModel>(postSaleToMQTaskModel, WebConfig.RabbitMq_ShoppingMall_PostSale_RouteKey, WebConfig.RabbitMq_ShoppingMall_Exchange);
                    item.Response = publishResult ? "成功" : "失败";

                }
                catch (Exception ex)
                {
                    item.Response = ex.ToString();
                }

                #region 处理任务执行结果
                item.Request = Newtonsoft.Json.JsonConvert.SerializeObject(postSaleToMQTaskModel);
                item.IsSuccess = publishResult;
                item.UpdateTime = nowTime;
                item.ExcuteCount += 1;
                PostSaleToMQTaskRep.FinishTask(item);
                #endregion  
            }

            //#region 开始执行下一批
            //if (taskList.Count >= _limit)
            //{
            //    System.Threading.Thread.Sleep(20);
            //    PostOrdersToMQ();
            //}
            //#endregion
        }

        private static Dictionary<long,decimal> GetOrderPromotion(List<long> orderIds)
        {
            var dict = new Dictionary<long, decimal>();
            orderIds = orderIds.Distinct().ToList();
            var orderPromotions= orderPromotionDetailRep.GetList(x => orderIds.Contains(x.OrderID) && x.Type == OrderPromotionDetailType.Order);
            foreach (var orderId in orderIds)
            {
                var _promotionDetail = orderPromotions.FirstOrDefault(x=>x.OrderID == orderId);
                if (_promotionDetail == null) { continue; }
                var orderPromotionItems = orderPromotions.Where(x => x.OrderID == orderId&&x.PromotionItems!=null).SelectMany(x=>x.PromotionItems).ToList();
                decimal _promotionPoints = orderPromotionItems.Where(x => x.Type == PromotionType.Group || x.Type == PromotionType.Seckill).Sum(x => (decimal?)x.PromotionPoints)??0;
                var promotionProintValue = ProductHelper.GetPriceByPoint(_promotionDetail.ProductMoney, _promotionDetail.ProductBonus, _promotionPoints);

                decimal promotion = orderPromotionItems.Sum(x => (decimal?)x.PromotionPrice) ?? 0;
                dict.Add(orderId, promotion + promotionProintValue);
            }
            return dict;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="orderIDs"></param>
        /// <returns></returns>
        private static Tuple<List<Order>, List<OrderDetail>> GetOrders(List<long> orderIDs)
        {
            List<Order> orders = new List<Order>();
            List<OrderDetail> orderDetailList = new List<OrderDetail>();
            using (var work = new ShoppingMall.Repository.EFContext())
            {
                orders = work.Orders.Where(x => orderIDs.Contains(x.ID)).ToList();

                orderDetailList = work.OrderDetails.Where(x => orderIDs.Contains(x.OrderID) && x.OrderMode == OrderMode.Order).ToList();
            }

            return new Tuple<List<Order>, List<OrderDetail>>(orders, orderDetailList);
        }

        /// <summary>
        /// 订单信息推送到MQ的模板
        /// 因先代码结构没有保存model的project，所以暂时放此处，以后需要移到对应的结构中
        /// </summary>
        public class PostSaleToMQTaskModel
        {
            /// <summary>
            /// 商场ID
            /// </summary>
            public long MallID { get; set; }

            /// <summary>
            /// 商户ID
            /// </summary>
            public long ShopID { get; set; }

            /// <summary>
            /// 订单ID
            /// </summary>
            public long OrderID { get; set; }

            /// <summary>
            /// 用户ID
            /// </summary>
            public long UserID { get; set; }

            /// <summary>
            /// 支付时间（事件发生时间）
            /// </summary>
            public DateTime? PayTime { get; set; }

            /// <summary>
            /// 商品详情
            /// </summary>
            public List<ProductDTO> ProductDTOList { get; set; }

            /// <summary>
            /// 物流方式（自提、快递）
            /// </summary>
            public DeliverType DeliverType { get; set; }

            /// <summary>
            /// 支付方式
            /// </summary>
            public PayType PayType { get; set; }

            /// <summary>
            /// 支付积分（订单总金额积分部分）
            /// </summary>
            public decimal? TotalPoints { get; set; }

            /// <summary>
            /// 支付金额（订单总金额现金部分，含运费）
            /// </summary>
            public decimal TotalPrice { get; set; }

            /// <summary>
            /// 应收金额
            /// </summary>
            public decimal OrderAmount { get; set; }

            /// <summary>
            /// 优惠金额
            /// </summary>
            public decimal Promotion { get; set; }
        }

        public class ProductDTO
        {
            /// <summary>
            /// 商品ID
            /// </summary>
            public long ProductID { get; set; }

            /// <summary>
            /// 商品名称
            /// </summary>
            public string ProductName { get; set; }

            /// <summary>
            /// 商品数量
            /// </summary>
            public int Quantity { get; set; }

            /// <summary>
            /// 分销人编码 - 用于新版分销，会存入分销人信息表中生成的唯一码
            /// 每个mp用户只有一个唯一码，用于不直接将mp用户ID暴露在接口中
            /// </summary>
            public string DistributionNo { get; set; }

            /// <summary>
            /// 小计2；SubTotalPrice(小计) - BackPrice(退款金额)
            /// </summary>
            public double SubTotalPrice2 { get; set; }
        }
    }
}
