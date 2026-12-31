using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Web.Util;
using ShoppingMall.Enum;
using ShoppingMall.CMS.BusinessModel.Report;
using ShoppingMall.Entity;
using ShoppingMall.CMS.BusinessModel;
using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.Business.DownLoad;
using NPOI.SS.UserModel;
using System.IO;
using NPOI.HSSF.UserModel;
using ShoppingMall.Entity.Other;

namespace ShoppingMall.CMS.Business.Report
{
    public class OrderStatisticsBusiness
    {

        #region GetInstance

        private static Lazy<OrderStatisticsBusiness> _instance = new Lazy<OrderStatisticsBusiness>(() => new OrderStatisticsBusiness());
        public static OrderStatisticsBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        /// <summary>
        /// 订单优惠明细
        /// </summary>
        OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        DownLoadTaskRepositoryAsync DownLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();

        #endregion



        /// <summary>
        /// 分页导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<OrderStatisticsResponse> GetStatistics(OrderStatisticsRequest request)
        {
            var response = new Result<OrderStatisticsResponse>();
            response.Data = new OrderStatisticsResponse();
            if (request.TimeType == 5)
            {
                if (!request.orderDate.HasValue || !request.completeDate.HasValue)
                {
                    response.SetError("请选择时间");
                    return response;
                }
                else if (request.orderDate.Value > request.completeDate.Value)
                {
                    response.SetError("开始时间不能大于结束时间");
                    return response;
                }
                else if ((request.completeDate.Value - request.orderDate.Value).TotalDays > 90)
                {
                    response.SetError("统计周期仅限30天以内");
                    return response;
                }
            }
            var mallconfig = MallConfigBusiness.GetInstance.Get(request.mallId)?.Data ?? new MallConfig();
            try
            {
                using (var work = new UnitOfWork())
                {

                    var pageShops = MallShopBusiness.GetInstance.GetShopByMallId(request.mallId, request.shopId, request.pageIndex, request.pageSize);
                    var shops = pageShops.Data;
                    response.Data.Count = pageShops.Count;
                    var shopIds = shops.Select(o => o.ShopID).ToList();
                    var predicate = GetPredicate(request, shopIds);

                    var orderQuery = GetOrders(work, predicate);
                    var orders = orderQuery.Select(o => new OrderMv
                    {
                        ID = o.ID,
                        ShopID = o.ShopID,
                        GroupID = o.GroupID,
                        TotalPoints = o.TotalPoints,
                        TotalPoints2 = o.TotalPoints2,
                        TotalPoints3 = o.TotalPoints3,
                        TotalPrice = o.TotalPrice,
                        TotalPrice2 = o.TotalPrice2,
                        TotalPrice3 = o.TotalPrice3,
                        PostFee = o.PostFee,
                        TransportFormType = o.TransportFormType,
                        ProductSource3TP = o.ProductSource3TP,
                        UID = o.UID,
                        BackPostFee = o.BackPostFee,
                        JDSendPostFee = o.JDSendPostFee
                    }).ToList().GroupBy(o => o.ShopID).ToDictionary(o => o.Key);

                    //仅查退款完成的
                    var returnOrder = GetReturenOrderList(work, predicate).Select(o => new ReturnOrderMv
                    {
                        ID = o.ID,
                        GroupID = o.GroupID,
                        ShopID = o.ShopID,
                        ReturnOrderStatus = o.ReturnOrderStatus,
                        ReturnAmount = o.ReturnAmount,
                        ReturnBonus = o.ReturnBonus,
                        UID = o.UID
                    }).ToList().GroupBy(o => o.ShopID).ToDictionary(o => o.Key);

                    var orderIds = orders.SelectMany(o => o.Value).ToList().Select(o => o.ID).ToList();
                    var orderPromotionList = orderPromotionDetailRep.GetListByOrderIds(orderIds);

                    var orderdetailList = (from a in orderQuery
                                           join b in work.OrderDetailRep.GetReadOnlyDbSet().AsNoTracking()
                                           on a.ID equals b.OrderID
                                           where b.OrderMode == OrderMode.Order && b.CostPrice.HasValue
                                           select new
                                           {
                                               ShopID = b.ShopID,
                                               CostPrice = b.CostPrice.Value,
                                               b.Quantity,
                                               b.BackQuantity
                                           }).ToList();

                    Dictionary<long, decimal> shopCostPrice = orderdetailList.GroupBy(o => o.ShopID).ToDictionary(x => x.Key, x => x.Sum(t => t.CostPrice * (t.Quantity - t.BackQuantity)));

                    response.Data.PageList = GetStatistics(request.mallId, shops, orders, returnOrder, orderPromotionList, shopCostPrice);
                }
            }
            catch (Exception e)
            {

                throw;
            }


            return response;

        }

        /// <summary>
        /// 有统计的
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<OrderStatisticsResponse> GetStatisticsForTotal(OrderStatisticsRequest request)
        {
            var response = new Result<OrderStatisticsResponse>();
            response.Data = new OrderStatisticsResponse();
            if (request.TimeType == 5)
            {
                if (!request.orderDate.HasValue || !request.completeDate.HasValue)
                {
                    response.SetError("请选择时间");
                    return response;
                }
                else if (request.orderDate.Value > request.completeDate.Value)
                {
                    response.SetError("开始时间不能大于结束时间");
                    return response;
                }
                else if ((request.completeDate.Value - request.orderDate.Value).TotalDays > 90)
                {
                    response.SetError("统计周期仅限30天以内");
                    return response;
                }
            }

            var mallconfig = MallConfigBusiness.GetInstance.Get(request.mallId)?.Data ?? new MallConfig();
            try
            {
                using (var work = new UnitOfWork())
                {

                    var pageShops = MallShopBusiness.GetInstance.GetShopByMallId(request.mallId, request.shopId, request.pageIndex, request.pageSize);
                    var shops = pageShops.Data;
                    response.Data.Count = pageShops.Count;
                    var shopIds = shops.Select(o => o.ShopID).ToList();
                    //获取所有
                    var predicate = GetPredicate(request, request.shopId > 0 ? new List<long> { request.shopId } : null);
                    var orderQuery = GetOrders(work, predicate);
                    var orderList = orderQuery.Select(o => new OrderMv
                    {
                        ID = o.ID,
                        ShopID = o.ShopID,
                        GroupID = o.GroupID,
                        TotalPoints = o.TotalPoints,
                        TotalPoints2 = o.TotalPoints2,
                        TotalPoints3 = o.TotalPoints3,
                        TotalPrice = o.TotalPrice,
                        TotalPrice2 = o.TotalPrice2,
                        TotalPrice3 = o.TotalPrice3,
                        PostFee = o.PostFee,
                        TransportFormType = o.TransportFormType,
                        ProductSource3TP = o.ProductSource3TP,
                        UID = o.UID,
                        BackPostFee = o.BackPostFee,
                        JDSendPostFee = o.JDSendPostFee
                    }).ToList();


                    //仅查退款完成的
                    var returnOrderList = GetReturenOrderList(work, predicate).Select(o => new ReturnOrderMv
                    {
                        ID = o.ID,
                        ShopID = o.ShopID,
                        GroupID = o.GroupID,
                        ReturnOrderStatus = o.ReturnOrderStatus,
                        ReturnAmount = o.ReturnAmount,
                        ReturnBonus = o.ReturnBonus,
                        UID = o.UID
                    }).ToList();

                    var allOrderIds = orderList.Select(x => x.ID).ToList();
                    var orderPromotionList = orderPromotionDetailRep.GetListByOrderIds(allOrderIds);




                    //分页数据
                    var orders = orderList.Where(o => shopIds.Contains(o.ShopID)).GroupBy(o => o.ShopID).ToDictionary(o => o.Key);
                    var returnOrders = returnOrderList.Where(o => shopIds.Contains(o.ShopID)).GroupBy(o => o.ShopID).ToDictionary(o => o.Key);

                    var orderIds = orders.SelectMany(o => o.Value).ToList().Select(o => o.ID).ToList();
                    var _orderIds = orderList.Select(x => x.ID).ToList();

                    var orderdetailList = (from a in orderQuery
                                           join b in work.OrderDetailRep.GetReadOnlyDbSet().AsNoTracking()
                                           on a.ID equals b.OrderID
                                           where b.OrderMode == OrderMode.Order && b.CostPrice.HasValue
                                           select new
                                           {
                                               ShopID = b.ShopID,
                                               CostPrice = b.CostPrice.Value,
                                               b.Quantity,
                                               b.BackQuantity,
                                               a.GroupID,
                                           }).ToList();

                    Dictionary<long, decimal> shopCostPrice = orderdetailList.GroupBy(o => o.ShopID).ToList().ToDictionary(x => x.Key, x => x.Sum(t => t.CostPrice * (t.Quantity - t.BackQuantity)));
                    //总计数据
                    response.Data.TotalData = GetTotalStatistics(orderList, returnOrderList, orderPromotionList, shopCostPrice);
                    //分页数据
                    response.Data.PageList = GetStatistics(request.mallId, shops, orders, returnOrders, orderPromotionList.Where(x => orderIds.Contains(x.OrderID)).ToList(), shopCostPrice);
                }
            }
            catch (Exception e)
            {

                throw;
            }
            return response;
        }


        /// <summary>
        /// 获订单总的统计
        /// </summary>
        /// <param name="orders"></param>
        /// <param name="returnOrders"></param>
        /// <param name="orderPromotionList"></param>
        /// <returns></returns>
        public OrderStatistics GetTotalStatistics(List<OrderMv> orders, List<ReturnOrderMv> returnOrders, List<OrderPromotionDetail> orderPromotionList, Dictionary<long, decimal> shopCostPrice)
        {
            var pageData = new OrderStatistics();

            decimal orderPrice = orders.Select(t => t.TotalPrice3).DefaultIfEmpty().Sum();//订单总额（下单实际支付金额，不包含退款，含运费）
            decimal orderPoints = orders.Where(t => t.TotalPoints3.HasValue).Select(t => t.TotalPoints3.Value).DefaultIfEmpty().Sum();//订单积分（下单实际支付积分，不包含退款，含运费）
            decimal shopTotalPrice = orders.Select(t => t.TotalPrice + t.PostFee).DefaultIfEmpty().Sum();//商户实收（商户账户实收金额）
            decimal platformPostFee = orders.Where(o => o.TransportFormType == TransportFormType.JDSend || o.ProductSource3TP == ProductSource3TP.JD).Select(t => t.PostFee - t.BackPostFee).DefaultIfEmpty().Sum();
            var orderPromotions = orderPromotionList.Where(o => o.Type == OrderPromotionDetailType.Order);
            var promotionItems = orderPromotions.SelectMany(o => o.PromotionItems).ToList();
            decimal returnTotalPrice = returnOrders.Select(t => t.ReturnAmount).DefaultIfEmpty().Sum();//退款金额（仅限退款 完成的金额）
            decimal returnTotalPoints = returnOrders.Select(t => t.ReturnBonus).DefaultIfEmpty().Sum();//退款积分（仅限退款 完成的积分）

            var returnOrderPromotions = orderPromotionList.Where(o => o.Type == OrderPromotionDetailType.OrderBack);
            var returnPromotions = returnOrderPromotions.SelectMany(o => o.PromotionItems).ToList();

            var GourpPromotions = orderPromotions.Where(o => o.PromotionItems.Exists(t => t.Type == PromotionType.Group)).Select(o => new
            {
                o.ProductBonus,
                o.ProductMoney,
                price = o.PromotionItems.FirstOrDefault(t => t.Type == PromotionType.Group).SubPromotionPrice,
                point = o.PromotionItems.FirstOrDefault(t => t.Type == PromotionType.Group).SubPromotionPoints
            });
            //var GroupReturnPromotion = returnOrderPromotions.Where(o => o.PromotionItems.Exists(t => t.Type == PromotionType.Group)).Select(o => new
            //{
            //    o.ProductBonus,
            //    o.ProductMoney,
            //    price = o.PromotionItems.FirstOrDefault(t => t.Type == PromotionType.Group).BackPromotionPrice,
            //    point = o.PromotionItems.FirstOrDefault(t => t.Type == PromotionType.Group).BackPromotionPoints
            //});
            var groupPromotion_Price = GourpPromotions.Select(o => o.price + (o.ProductBonus == 0 ? 0 : o.point * o.ProductMoney / o.ProductBonus)).Sum();
            pageData = (new OrderStatistics
            {
                TotalPrice = orders.Select(t => t.TotalPrice + t.PostFee).DefaultIfEmpty().Sum(),//订单应付金额（下单实际支付金额，包含退款，含运费）,
                TotalPoints = orders.Select(t => t.TotalPoints).Sum(),//订单应付积分（下单实际支付积分，包含退款，含运费）
                OrderPerson = orders.Select(t => t.UID).Distinct().Count(),//订单人数（去重且不包含取消订单与超时订单）
                OrderCount = orders.Select(t => t.ID).Count(),//订单笔数（不包含取消订单和超时自动关闭订单）
                OrderPrice = orderPrice - returnTotalPrice,
                OrderPoints = orderPoints - returnTotalPoints,

                #region 退款内容
                ReturnTotalPrice = returnTotalPrice,
                ReturnTotalPoints = returnTotalPoints,
                ReturnOrderPerson = returnOrders.Distinct(x => x.UID).Count(),//退款人数（去重仅限退款成功）,
                ReturnOrderCount = returnOrders.Count(),//退单笔数（仅限退款成功的订单）
                #endregion
                ShopTotalPrice = shopTotalPrice - returnTotalPrice - platformPostFee,

                #region 运费内容
                JDPostFee = orders.Where(o => o.TransportFormType == Enum.TransportFormType.JDSend || o.ProductSource3TP == ProductSource3TP.JD).Select(o => o.JDSendPostFee).DefaultIfEmpty().Sum(),//京东速配运费——应付金额,
                JDPaidPostFee = orders.Where(o => o.TransportFormType == Enum.TransportFormType.JDSend || o.ProductSource3TP == ProductSource3TP.JD).Select(t => t.PostFee).DefaultIfEmpty().Sum(),//京东速配运费——用户实付运费
                PostFee = orders.Where(o => o.TransportFormType != Enum.TransportFormType.JDSend).Select(t => t.PostFee).DefaultIfEmpty().Sum(),//普通运费——应付
                ReturnPostFee = orders.Sum(o => o.BackPostFee),
                #endregion
                #region 优惠内容
                MemberPromotion_Price = promotionItems.Where(o => o.Type == PromotionType.Member).Select(o => o.SubPromotionPrice).DefaultIfEmpty().Sum(),
                MemberPromotion_Ponts = promotionItems.Where(o => o.Type == PromotionType.Member).Select(o => o.SubPromotionPoints).DefaultIfEmpty().Sum(),
                CouponPromotion_Price = promotionItems.Where(o => o.Type == PromotionType.DiscountCoupon || o.Type == PromotionType.Vouchers).Select(o => o.SubPromotionPrice).DefaultIfEmpty().Sum(),
                SC_Price = promotionItems.Select(o => o.SubSCAmount).DefaultIfEmpty().Sum(),
                MoneyOffPromotion_Price = promotionItems.Where(o => o.Type == PromotionType.FullMoney || o.Type == PromotionType.FullQuantity).Select(o => o.SubPromotionPrice).DefaultIfEmpty().Sum(),
                TiktokPromotion_Price = promotionItems.Where(o => o.Type == PromotionType.TiktokAcitvityDiscount).Select(o => o.SubPromotionPrice).DefaultIfEmpty().Sum(),
                MedalPromotion_Price = promotionItems.Where(o => o.Type == PromotionType.Medal).Select(o => o.SubPromotionPrice).DefaultIfEmpty().Sum(),
                SeckillPromotion_Price = promotionItems.Where(o => o.Type == PromotionType.Seckill).Select(o => o.SubPromotionPrice).DefaultIfEmpty().Sum(),
                PointsCashPromotion_Price = promotionItems.Where(o => o.Type == PromotionType.PointsCash).Select(o => o.SubPromotionPrice).DefaultIfEmpty().Sum(),
                GroupPromotion_Price = groupPromotion_Price,
                #endregion
                //成本价
                CostPrice = shopCostPrice.Sum(x => x.Value),
            });
            pageData.TotalPrmotionPrice = pageData.MemberPromotion_Price + pageData.CouponPromotion_Price + pageData.MoneyOffPromotion_Price + pageData.SeckillPromotion_Price + pageData.GroupPromotion_Price + pageData.TiktokPromotion_Price + pageData.MedalPromotion_Price + pageData.PointsCashPromotion_Price;
            return pageData;
        }

        /// <summary>
        /// 获取分页数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shops"></param>
        /// <param name="orders"></param>
        /// <param name="returnOrders"></param>
        /// <param name="orderPromotionList"></param>
        /// <returns></returns>
        public List<OrderStatistics> GetStatistics(long mallID, List<Mc.Mall.Service.ContractModel.ShopInfoModel> shops, Dictionary<long, IGrouping<long, OrderMv>> orders, Dictionary<long, IGrouping<long, ReturnOrderMv>> returnOrders, List<OrderPromotionDetail> orderPromotionList, Dictionary<long, decimal> shopCostPrice)
        {

            var dataList = new List<OrderStatistics>();
            var virtulShopName = ShopShowConfigBusiness.GetInstance.GetVirtulShopName(mallID);
            foreach (var item in shops)
            {
                if (!orders.ContainsKey(item.ShopID))
                {
                    dataList.Add(new OrderStatistics
                    {
                        MallID = mallID,
                        ShopID = item.ShopID,
                        ShopName = item.ShopID == BusinessConfig.VirtulShopID ? virtulShopName : item.ShopName,

                    });
                    continue;
                }
                var shopOrders = orders[item.ShopID].ToList();
                var shopOrderIds = shopOrders.Where(o => o.ShopID == item.ShopID).Select(o => o.ID).ToList();
                decimal orderPrice = shopOrders.Select(t => t.TotalPrice3).DefaultIfEmpty().Sum();//订单总额（下单实际支付金额，不包含退款，含运费）
                decimal orderPoints = shopOrders.Where(t => t.TotalPoints3.HasValue).Select(t => t.TotalPoints3.Value).DefaultIfEmpty().Sum();//订单积分（下单实际支付积分，不包含退款，含运费）
                decimal shopTotalPrice = shopOrders.Select(t => t.TotalPrice + t.PostFee).DefaultIfEmpty().Sum();//商户实收（商户账户实收金额）
                decimal platformPostFee = shopOrders.Where(o => o.TransportFormType == TransportFormType.JDSend || o.ProductSource3TP == ProductSource3TP.JD).Select(t => t.PostFee - t.BackPostFee).DefaultIfEmpty().Sum();
                var orderPromotions = orderPromotionList.Where(o => shopOrderIds.Contains(o.OrderID) && o.Type == OrderPromotionDetailType.Order);
                var promotionItems = orderPromotions.SelectMany(o => o.PromotionItems).ToList();
                var queryreturns = returnOrders.ContainsKey(item.ShopID) ? returnOrders[item.ShopID].ToList() : null;
                decimal returnTotalPrice = 0;
                decimal returnTotalPoints = 0;
                var returnOrderIds = new List<long>();
                if (queryreturns != null)
                {
                    returnOrderIds = queryreturns.Select(o => o.ID).ToList();
                    returnTotalPrice = queryreturns.Select(t => t.ReturnAmount).DefaultIfEmpty().Sum();//退款金额（仅限退款 完成的金额）
                    returnTotalPoints = queryreturns.Select(t => t.ReturnBonus).DefaultIfEmpty().Sum();//退款积分（仅限退款 完成的积分）
                }
                var returnOrderPromotions = orderPromotionList.Where(o => returnOrderIds.Contains(o.OrderID) && o.Type == OrderPromotionDetailType.OrderBack);
                var returnPromotions = returnOrderPromotions.SelectMany(o => o.PromotionItems).ToList();

                var GourpPromotions = orderPromotions.Where(o => o.PromotionItems.Exists(t => t.Type == PromotionType.Group)).Select(o => new
                {
                    o.ProductBonus,
                    o.ProductMoney,
                    price = o.PromotionItems.FirstOrDefault(t => t.Type == PromotionType.Group).SubPromotionPrice,
                    point = o.PromotionItems.FirstOrDefault(t => t.Type == PromotionType.Group).SubPromotionPoints
                });
                //var GroupReturnPromotion = returnOrderPromotions.Where(o => o.PromotionItems.Exists(t => t.Type == PromotionType.Group)).Select(o => new
                //{
                //    o.ProductBonus,
                //    o.ProductMoney,
                //    price = o.PromotionItems.FirstOrDefault(t => t.Type == PromotionType.Group).BackPromotionPrice,
                //    point = o.PromotionItems.FirstOrDefault(t => t.Type == PromotionType.Group).BackPromotionPoints
                //});
                var groupPromotion_Price = GourpPromotions.Select(o => o.price + (o.ProductBonus == 0 ? 0 : o.point * o.ProductMoney / o.ProductBonus)).Sum();
                dataList.Add(new OrderStatistics
                {
                    MallID = mallID,
                    ShopID = item.ShopID,
                    ShopName = item.ShopID == BusinessConfig.VirtulShopID ? virtulShopName : item.ShopName,

                    TotalPrice = shopOrders.Select(t => t.TotalPrice + t.PostFee).DefaultIfEmpty().Sum(),//订单应付金额（下单实际支付金额，包含退款，含运费）,
                    TotalPoints = shopOrders.Select(t => t.TotalPoints).Sum(),//订单应付积分（下单实际支付积分，包含退款，含运费）
                    OrderPerson = shopOrders.Select(t => t.UID).Distinct().Count(),//订单人数（去重且不包含取消订单与超时订单）
                    OrderCount = shopOrders.Select(t => t.ID).Count(),//订单笔数（不包含取消订单和超时自动关闭订单）
                    OrderPrice = orderPrice - returnTotalPrice,
                    OrderPoints = orderPoints - returnTotalPoints,

                    #region 退款内容
                    ReturnTotalPrice = returnTotalPrice,
                    ReturnTotalPoints = returnTotalPoints,
                    ReturnOrderPerson = queryreturns == null ? 0 : queryreturns.Distinct(x => x.UID).Count(),//退款人数（去重仅限退款成功）,
                    ReturnOrderCount = queryreturns == null ? 0 : queryreturns.Count(),//退单笔数（仅限退款成功的订单）
                    #endregion
                    ShopTotalPrice = shopTotalPrice - returnTotalPrice - platformPostFee,

                    #region 运费内容
                    JDPostFee = shopOrders.Where(o => o.TransportFormType == Enum.TransportFormType.JDSend || o.ProductSource3TP == ProductSource3TP.JD).Select(o => o.JDSendPostFee).DefaultIfEmpty().Sum(),//京东速配运费——应付金额,
                    JDPaidPostFee = shopOrders.Where(o => o.TransportFormType == Enum.TransportFormType.JDSend || o.ProductSource3TP == ProductSource3TP.JD).Select(t => t.PostFee).DefaultIfEmpty().Sum(),//京东速配运费——用户实付运费
                    PostFee = shopOrders.Where(o => o.TransportFormType != Enum.TransportFormType.JDSend).Select(t => t.PostFee).DefaultIfEmpty().Sum(),//普通运费——应付
                                                                                                                                                        //PaidPostFee = PostFee,
                    ReturnPostFee = shopOrders.Sum(o => o.BackPostFee),
                    #endregion

                    #region 优惠内容
                    MemberPromotion_Price = promotionItems.Where(o => o.Type == PromotionType.Member).Select(o => o.SubPromotionPrice).DefaultIfEmpty().Sum(),
                    MemberPromotion_Ponts = promotionItems.Where(o => o.Type == PromotionType.Member).Select(o => o.SubPromotionPoints).DefaultIfEmpty().Sum(),
                    CouponPromotion_Price = promotionItems.Where(o => o.Type == PromotionType.DiscountCoupon || o.Type == PromotionType.Vouchers).Select(o => o.SubPromotionPrice).DefaultIfEmpty().Sum(),
                    SC_Price = promotionItems.Select(o => o.SubSCAmount).DefaultIfEmpty().Sum(),
                    MoneyOffPromotion_Price = promotionItems.Where(o => o.Type == PromotionType.FullMoney || o.Type == PromotionType.FullQuantity).Select(o => o.SubPromotionPrice).DefaultIfEmpty().Sum(),
                    TiktokPromotion_Price = promotionItems.Where(o => o.Type == PromotionType.TiktokAcitvityDiscount).Select(o => o.SubPromotionPrice).DefaultIfEmpty().Sum(),
                    MedalPromotion_Price = promotionItems.Where(o => o.Type == PromotionType.Medal).Select(o => o.SubPromotionPrice).DefaultIfEmpty().Sum(),
                    SeckillPromotion_Price = promotionItems.Where(o => o.Type == PromotionType.Seckill).Select(o => o.SubPromotionPrice).DefaultIfEmpty().Sum(),
                    PointsCashPromotion_Price = promotionItems.Where(o => o.Type == PromotionType.PointsCash).Select(o => o.SubPromotionPrice).DefaultIfEmpty().Sum(),
                    GroupPromotion_Price = groupPromotion_Price,
                    #endregion
                    //成本价
                    CostPrice = shopCostPrice.ContainsKey(item.ShopID) ? shopCostPrice[item.ShopID] : 0,
                });
            }
            return dataList;
        }

        /// <summary>
        /// 获取订单集合
        /// </summary>
        /// <param name="work"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        private IQueryable<Order> GetOrders(UnitOfWork work, System.Linq.Expressions.Expression<Func<Order, bool>> predicate)
        {
            return work.OrderRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate);
        }

        /// <summary>
        /// 筛选条件
        /// </summary>
        /// <param name="request"></param>
        /// <param name="shopids"></param>
        /// <returns></returns>
        private System.Linq.Expressions.Expression<Func<Order, bool>> GetPredicate(OrderStatisticsRequest request, List<long> shopids)
        {
            var predicate = PredicateBuilder.True<Order>();
            predicate = predicate.And(o => (o.MallID == request.mallId || o.SourceMallID == request.mallId) && o.Status == Mc.Mall.Enum.Status.Normal && o.OrderStatus != Enum.OrderStatus.Unpay && o.OrderStatus != Enum.OrderStatus.SystemClose);

            //自然日
            if (request.TimeType == 4 & request.orderDate.HasValue)
            {
                var tuple = GetWholeDay(request.orderDate.Value);
                predicate = predicate.And(t => t.CreateTime >= tuple.Item1 && t.CreateTime <= tuple.Item2);
            }
            //自然月
            else if (request.TimeType == 3 & request.orderDate.HasValue)
            {
                var tuple = GetWholeMouth(request.orderDate.Value);
                predicate = predicate.And(t => t.CreateTime >= tuple.Item1 && t.CreateTime <= tuple.Item2);
            }
            //近30天
            else if (request.TimeType == 2)
            {
                var tuple = GetTime(30);
                predicate = predicate.And(t => t.CreateTime >= tuple.Item1 && t.CreateTime <= tuple.Item2);
            }
            //近7天
            else if (request.TimeType == 1)
            {
                var tuple = GetTime(7);
                predicate = predicate.And(t => t.CreateTime >= tuple.Item1 && t.CreateTime <= tuple.Item2);
            }
            //自定义时间（限制30天）
            else if (request.TimeType == 5)
            {
                var startTuple = GetWholeDay(request.orderDate.Value);
                var endTuple = GetWholeDay(request.completeDate.Value);
                predicate = predicate.And(t => t.CreateTime >= startTuple.Item1 && t.CreateTime <= endTuple.Item2);
            }
            //if (request.completeDate.HasValue)
            //{
            //    var tuple = GetWholeMouth(request.completeDate.Value);
            //    predicate = predicate.And(t => t.ReceiptTime.HasValue && t.ReceiptTime.Value >= tuple.Item1 && t.ReceiptTime.Value <= tuple.Item2);
            //}

            if (request.orderStatus != 0)
            {
                predicate = predicate.And(t => t.OrderStatus == request.orderStatus);
            }
            if (shopids != null && shopids.Count > 0)
            {
                predicate = predicate.And(t => shopids.Contains(t.ShopID));
            }
            return predicate;
        }

        /// <summary>
        /// 获取退款列表
        /// </summary>
        /// <param name="work"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        private IQueryable<ReturnOrder> GetReturenOrderList(UnitOfWork work, System.Linq.Expressions.Expression<Func<Order, bool>> predicate)
        {
            var query = from a in work.OrderRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate)
                        join b in work.ReturnOrderRep.GetReadOnlyDbSet() on a.ID equals b.OrderID
                        where b.ReturnOrderStatus == ReturnOrderStatus.Returned
                        select b;

            return query;
        }
        /// <summary>
        /// 获取整月的时间区间
        /// </summary>
        /// <param name="now"></param>
        /// <returns></returns>
        private Tuple<DateTime, DateTime> GetWholeMouth(DateTime now)
        {
            var start = now.AddDays(1 - now.Day).Date;
            var end = now.AddDays(1 - now.Day).Date.AddMonths(1).AddSeconds(-1);
            return new Tuple<DateTime, DateTime>(start, end);
        }

        /// <summary>
        /// 获取整天时间区间
        /// </summary>
        /// <param name="now"></param>
        /// <returns></returns>
        public Tuple<DateTime, DateTime> GetWholeDay(DateTime now)
        {
            var start = Convert.ToDateTime(now.ToString("yyyy-MM-dd 00:00:00"));

            return new Tuple<DateTime, DateTime>(start, start.AddDays(1).AddMilliseconds(-1));
        }

        /// <summary>
        /// 获取时间区间
        /// </summary>
        /// <param name="days"></param>
        /// <returns></returns>
        private Tuple<DateTime, DateTime> GetTime(int days)
        {
            var now = DateTime.Now;
            var start = Convert.ToDateTime(now.ToString("yyyy-MM-dd 00:00:00")).AddDays(-days);
            return new Tuple<DateTime, DateTime>(start, start.AddDays(days).AddMilliseconds(-1));
        }


        /// <summary>
        /// 订单统计导出 - 添加异步导出任务
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <returns></returns>
        public async Task<Result> OrderStatisticsExportTask(OrderStatisticsRequest request, CMSUserSModel user, int search_Minute)
        {
            Result result = new Result();

            //创建一条导出任务
            var downloadType = DownLoadType.OrderStatistics;

            #region 刚刚是否已经导出过
            bool exportFlag = await DownLoadBusiness.GetInstance.GetByTimeSlot(user.ID, DownLoadBusiness.GetInstance.GetDownLoadTaskFilterExp(request), search_Minute, DownLoadType.OrderStatistics);
            if (exportFlag)
            {
                result.SetError(search_Minute + "分钟内已导出过");
                return result;
            }
            #endregion

            //添加一条排队中的导出任务
            await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.mallId, request.shopId, user.ID, user.Name, downloadType, DownLoadStatus.Queue, request);

            return new Result() { Code = CodeEnum.Success, Message = "请等待一段时间后去下载页面下载" };
        }


        /// <summary>
        /// 订单统计导出 - 导出excel
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <returns></returns>
        public async Task<Result> OrderStatisticsExportExcel(DownLoadTask exportExcel)
        {
            Result result = new Result();

            DateTime nowTime = DateTime.Now;

            OrderStatisticsRequest request = Newtonsoft.Json.JsonConvert.DeserializeObject<OrderStatisticsRequest>(exportExcel.FilterExp);

            #region 获取需要导出的数量
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/order/" + exportExcel.UID + "/" + Guid.NewGuid().ToString("N") + "/";
            using (var work = new OrderUnitOfWork())
            {
                try
                {
                    #region 获取需要导出的数据总数量
                    int totalCount = 0;
                    if (request.shopId > 0)
                    {
                        totalCount = 1;
                    }
                    else
                    {
                        var pageShops = MallShopBusiness.GetInstance.GetShopByMallId(request.mallId, request.shopId, 0, request.pageSize);
                        totalCount = pageShops.Data.Count;
                    }

                    if (totalCount <= 0)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "暂无数据，无法导出Excel";
                        await DownLoadTaskRep.ExportFail(exportExcel.ID, result.Message, exportExcel.DownLoadType);
                        return result;
                    }

                    #endregion


                    //临时目录，导出完成后会删除
                    string fileName = string.Empty;

                    #region 按批次循环导出
                    int batchCount = (int)totalCount / BusinessConfig.Export_MaxCount + 1;

                    for (int i = 0; i < batchCount; i++)
                    {
                        fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                        request.pageIndex = i + 1;
                        request.pageSize = BusinessConfig.Export_MaxCount;

                        var searchResult = this.GetStatistics(request);

                        if (searchResult.Code != CodeEnum.Success)
                        {
                            throw new Exception("获取订单数据异常");
                        }

                        if (searchResult == null || searchResult.Data.Count == 0)
                        {
                            continue;
                        }

                        OrderStatisticsToExcel(searchResult.Data.PageList, tempFilePath, fileName);
                    }
                    //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                    var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(BusinessConfig.UploadUrl, exportExcel.UID, tempFilePath, BusinessConfig.UploadBaseKey, nowTime, "orderStatistics");
                    //var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUpload(user.ID, tempFilePath,uploadUrl, uploadBaseKey, nowTime, "orderStatistics");
                    //将导出任务置为成功
                    await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, exportExcel.DownLoadType);

                    //删除临时目录
                    Core.FileUtil.Delete(tempFilePath);
                    #endregion
                }
                catch (Exception ex)
                {
                    //将导出任务置为失败
                    await DownLoadTaskRep.ExportFail(exportExcel.ID, ex.Message.ToString(), exportExcel.DownLoadType);
                    result.SetException(ex);
                    //删除临时目录
                    Core.FileUtil.Delete(tempFilePath);
                    return result;
                }
            }

            #endregion

            return result;
        }

        private void OrderStatisticsToExcel(List<OrderStatistics> Data, string path, string fileName, string tableName = "Sheet1")
        {

            var workbook = new HSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet();

            #region 设置Excel表格标题
            int headrow = 0;
            IRow headerRow = worksheet.CreateRow(0);
            headerRow.CreateCell(headrow).SetCellValue("商户名称");
            headerRow.CreateCell(++headrow).SetCellValue("订单应付总额");
            headerRow.CreateCell(++headrow).SetCellValue("订单应付总积分");
            headerRow.CreateCell(++headrow).SetCellValue("订单实付总额");
            headerRow.CreateCell(++headrow).SetCellValue("订单实付总积分");
            headerRow.CreateCell(++headrow).SetCellValue("订单笔数");
            headerRow.CreateCell(++headrow).SetCellValue("订单人数");
            headerRow.CreateCell(++headrow).SetCellValue("成功退款金额");
            headerRow.CreateCell(++headrow).SetCellValue("成功退款积分");
            headerRow.CreateCell(++headrow).SetCellValue("成功退单笔数");
            headerRow.CreateCell(++headrow).SetCellValue("成功退单人数");
            headerRow.CreateCell(++headrow).SetCellValue("优惠券优惠");
            headerRow.CreateCell(++headrow).SetCellValue("秒杀优惠");
            headerRow.CreateCell(++headrow).SetCellValue("满减优惠");
            headerRow.CreateCell(++headrow).SetCellValue("拼团优惠");
            headerRow.CreateCell(++headrow).SetCellValue("会员卡等级折扣(金额)");
            headerRow.CreateCell(++headrow).SetCellValue("会员卡等级折扣(积分)");
            headerRow.CreateCell(++headrow).SetCellValue("勋章优惠");
            headerRow.CreateCell(++headrow).SetCellValue("抖音活动优惠");
            headerRow.CreateCell(++headrow).SetCellValue("积分抵现优惠");
            headerRow.CreateCell(++headrow).SetCellValue("优惠总额");
            headerRow.CreateCell(++headrow).SetCellValue("补差总额");
            headerRow.CreateCell(++headrow).SetCellValue("商户实收");
            headerRow.CreateCell(++headrow).SetCellValue("京东速配运费(应付)");
            headerRow.CreateCell(++headrow).SetCellValue("京东速配运费(实付)");
            headerRow.CreateCell(++headrow).SetCellValue("普通运费(应付)");
            headerRow.CreateCell(++headrow).SetCellValue("普通运费(实付)");
            headerRow.CreateCell(++headrow).SetCellValue("运费退款");
            headerRow.CreateCell(++headrow).SetCellValue("成本总价");
            #endregion
            var index = 1;
            foreach (var item in Data)
            {
                var dataRow = worksheet.CreateRow(index);

                var cellColumn = 0;
                try
                {
                    dataRow.CreateCell(cellColumn).SetCellValue(item.ShopName);
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.TotalPrice + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.TotalPoints + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue((item.TotalPrice - item.ReturnTotalPrice) + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue((item.TotalPoints - item.ReturnTotalPoints) + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.OrderCount + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.OrderPerson + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.ReturnTotalPrice + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.ReturnTotalPoints + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.ReturnOrderCount + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.ReturnOrderPerson + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.CouponPromotion_Price + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.SeckillPromotion_Price + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.MoneyOffPromotion_Price + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.GroupPromotion_Price + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.MemberPromotion_Price + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.MemberPromotion_Ponts + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.MedalPromotion_Price + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.TiktokPromotion_Price + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.PointsCashPromotion_Price + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue((item.CouponPromotion_Price + item.SeckillPromotion_Price + item.MoneyOffPromotion_Price + item.GroupPromotion_Price + item.MemberPromotion_Price + item.TiktokPromotion_Price + item.MedalPromotion_Price + item.PointsCashPromotion_Price) + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.SC_Price + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.ShopTotalPrice + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.JDPostFee + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.JDPaidPostFee + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.PostFee + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.PostFee + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.ReturnPostFee + "");
                    dataRow.CreateCell(++cellColumn).SetCellValue(item.CostPrice + "");
                    ++index;
                }
                catch (Exception ex)
                {
                    dataRow.CreateCell(1).SetCellValue(ex.Message);
                }
            }

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            FileStream fileStream = new FileStream(path + fileName, FileMode.OpenOrCreate);
            workbook.Write(fileStream);
            fileStream.Flush();
            fileStream.Close();
        }


        /// <summary>
        /// 含有积分优惠 计算
        /// </summary>
        /// <param name="orderPromotions"></param>
        /// <param name="returnOrderPromotions"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private decimal GetPromotionPrice(IEnumerable<OrderPromotionDetail> orderPromotions, IEnumerable<OrderPromotionDetail> returnOrderPromotions, PromotionType type)
        {
            var GourpPromotions = orderPromotions.Where(o => o.PromotionItems.Exists(t => t.Type == type)).Select(o => new
            {
                o.ProductBonus,
                o.ProductMoney,
                price = o.PromotionItems.FirstOrDefault(t => t.Type == PromotionType.Group).PromotionPrice,
                point = o.PromotionItems.FirstOrDefault(t => t.Type == PromotionType.Group).PromotionPoints
            });
            var GroupReturnPromotion = returnOrderPromotions.Where(o => o.PromotionItems.Exists(t => t.Type == type)).Select(o => new
            {
                o.ProductBonus,
                o.ProductMoney,
                price = o.PromotionItems.FirstOrDefault(t => t.Type == PromotionType.Group).BackPromotionPrice,
                point = o.PromotionItems.FirstOrDefault(t => t.Type == PromotionType.Group).BackPromotionPoints
            });
            var groupPromotion_Price = GourpPromotions.Select(o => o.price + (o.point * o.ProductMoney / o.ProductBonus)).Sum() - GroupReturnPromotion.Select(o => o.price + (o.point * o.ProductMoney / o.ProductBonus)).Sum();
            return groupPromotion_Price;
        }


        /// <summary>
        /// 获取订单明细
        /// </summary>
        /// <param name="work"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        private IQueryable<OrderDetail> GetOrderDetaliss(UnitOfWork work, System.Linq.Expressions.Expression<Func<OrderDetail, bool>> predicate)
        {
            return work.OrderDetailRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate);
        }
    }
}
