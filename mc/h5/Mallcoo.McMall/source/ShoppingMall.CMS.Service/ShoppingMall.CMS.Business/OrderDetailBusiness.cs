//using CMS.Auth.ServiceModel;
using Mall.Entity;
using Mallcoo.Lib.Enum;
using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Mc.Mall.Service.ContractModel;
using System.Linq.Expressions;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 订单明细
    /// </summary>
    public class OrderDetailBusiness
    {
        #region GetInstance

        private static Lazy<OrderDetailBusiness> _instance = new Lazy<OrderDetailBusiness>(() => new OrderDetailBusiness());
        public static OrderDetailBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion


        #region 仓储初始化

        DeliveryCouponRepository deliveryCouponRep
        {
            get { return RepositoryContainer.Resolve<DeliveryCouponRepository>(); }
        }

        OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        SeckillRepository seckillRep => RepositoryContainer.Resolve<SeckillRepository>();
        #endregion

        private OrderDetailBusiness()
        { }

        /// <summary>
        /// 根据订单主Id获取其对应的所有有效订单明细信息
        /// </summary>
        /// <param name="orderID">订单Id</param>
        /// <returns></returns>
        public List<OrderDetail> GetActiveOrderDetailByOrderID(long orderId)
        {
            var data = GetDetailList(orderId);
            List<OrderDetail> response = new List<OrderDetail>();

            var productIds = data.Select(x => x.ProductID).ToList();

            //获取所有的退单申请
            var returnOrderList = ReturnOrderBusiness.GetInstance.GetListByOrderIds(new List<long>() { orderId });

            var isAllReturned = false;
            foreach (var model in data)
            {
                isAllReturned = false;

                if (returnOrderList != null && returnOrderList.Count > 0)
                {
                    var returnOrder = returnOrderList.Where(x => x.OrderDetailID == model.ID).OrderByDescending(x => x.CreateTime).FirstOrDefault();

                    if (returnOrder != null)
                    {
                        //存在异常退单状态的订单明细，不支持评价
                        if (returnOrder.ReturnOrderStatus != ReturnOrderStatus.Canceled
                            && returnOrder.ReturnOrderStatus != ReturnOrderStatus.Reject
                            && returnOrder.ReturnOrderStatus != ReturnOrderStatus.Returned
                            && returnOrder.ReturnOrderStatus != ReturnOrderStatus.ReturnFail)
                        {
                            isAllReturned = true;
                        }

                        //全部退款完成的订单明细，不支持评价
                        if (returnOrder.ReturnOrderStatus == ReturnOrderStatus.Returned)
                        {
                            var returnOrderDetail = GetDetailByID(returnOrder.ReturnOrderDetailID);

                            if (returnOrderDetail != null)
                            {
                                if (returnOrderDetail.BackQuantity == returnOrderDetail.Quantity)
                                {
                                    isAllReturned = true;
                                }
                                else
                                {
                                    model.Quantity = returnOrderDetail.Quantity - returnOrderDetail.BackQuantity;
                                }
                            }
                        }

                    }
                }

                if (!isAllReturned)
                {
                    response.Add(model);
                }
            }

            return response;
        }

        #region 根据订单ID获取该订单下的订单详情
        /// <summary>
        /// 根据订单ID获取该订单下的订单详情列表
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        public List<OrderDetail> GetDetailList(long oid)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderDetailRep.GetList(oid).ToList();
            }
        }
        #endregion

        #region 获取订单明细

        public OrderDetail GetDetailByID(long orderDetailId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderDetailRep.Get(orderDetailId);
            }
        }
        #endregion

        #region 秒杀有问题的订单数据

        /// <summary>
        /// 秒杀优惠却没有秒杀优惠明细的数据
        /// </summary>
        /// <returns></returns>
        [Obsolete("废弃")]
        public Result FlushOrderSeckillData()
        {
            List<OrderDetail> orderDetail = null;
            var result = new Result();
            var time = Convert.ToDateTime("2021-05-10 22:00:00");
            List<ReturnOrder> returnOrders = new List<ReturnOrder>();
            using (UnitOfWork work = new UnitOfWork())
            {
                orderDetail = work.OrderDetailRep.GetList(x => x.Price > x.SalePrice
                && x.OrlSalePrice > x.SalePrice
                && x.CreateTime > time
                && x.OrderMode==OrderMode.Order
                && x.Status == Status.Normal).ToList();
                var orderDetailIds = orderDetail.Select(x => x.ID).ToList();
                returnOrders = work.ReturnOrderRep.GetList(x => orderDetailIds.Contains(x.OrderDetailID)).ToList();
            }
            if (orderDetail.Count == 0)
            {
                result.Message = "没有知道数据";
                return result;
            }
            
            var mallConfigDict = new Dictionary<long, decimal>();
            var orderIds = orderDetail.Select(x => x.OrderID).Distinct().ToList();
            var orderPromotions = orderPromotionDetailRep.GetList(x => orderIds.Contains(x.OrderID)).ToList();
            var propertyValueIdsList = orderDetail.Select(x => x.PropertyValueIds).ToList();
            var filter = SeckillRepository.Filter.ElemMatch(t => t.Items, s => propertyValueIdsList.Contains(s.PropertyValueIds));
            var allSeckills = seckillRep.GetList(filter: filter);
            //1、纯积分的情况 需要二次计算判断
            //2、有退款的情况
            foreach (var item in orderDetail)
            {
                if (!mallConfigDict.ContainsKey(item.MallID))
                {
                    decimal points = MallConfigBusiness.GetInstance.Get(item.MallID).Data.ProductBonus;
                    mallConfigDict.Add(item.MallID, points);
                }
                decimal orderTotalPrice = item.SubTotalPrice;
                if (item.SubTotalPoints > 0)
                {
                    orderTotalPrice = item.SubTotalPrice + (item.SubTotalPoints / mallConfigDict[item.MallID]);
                }
                //说明可能存在秒杀优惠（也有可能是其它的优惠导致的）
                if (item.Price * item.Quantity > orderTotalPrice)
                {
                    var orderPromotion = orderPromotions.FirstOrDefault(x => x.OrderID == item.OrderID && x.OrderDetailId == item.ID);
                    //TODO 判断是否有优惠明细 无明细表示有表示优惠
                    if (orderPromotion != null)
                    {
                        continue;
                    }
                    result.Message += $"OrderId:{item.OrderID},OrderDetailId:{item.ID}--";
                    OrderPromotionDetail entity = new OrderPromotionDetail
                    {
                        CreateTime = item.CreateTime,
                        MallID = item.MallID,
                        OrderDetailId = item.ID,
                        OrderID = item.OrderID,
                        OrderNo = item.OrderNo,
                        PromotionItems = new List<PromotionItem>(),
                        PropertyValueIds = item.PropertyValueIds,
                        ReturnOrderID = 0,
                        ShopID = item.ShopID,
                        Type = OrderPromotionDetailType.Order,
                        UpdateTime = DateTime.Now,
                        Updator = "系统",
                        UpdatorID = 0,
                        ProductBonus = mallConfigDict[item.MallID],
                        ProductMoney = 1,
                    };
                    var refid = allSeckills.FirstOrDefault(x => x.Items.Exists(t => t.PropertyValueIds == item.PropertyValueIds) && x.BeginTime <= item.CreateTime && x.EndTime > item.CreateTime);
                    var pItem = new PromotionItem
                    {
                        Type = PromotionType.Seckill,
                        PromotionPrice = item.Price * item.Quantity - item.SubTotalPrice,
                        PromotionPoints = -item.SubTotalPoints,
                        SubPromotionPrice = item.Price * item.Quantity - item.SubTotalPrice,
                        SubPromotionPoints = -item.SubTotalPoints,
                        BackPromotionPoints = 0,
                        BackPromotionPrice = 0,
                        RefId = refid?.ID ?? 0
                    };
                    //TODO 判断是否有退款 添加退款明细
                    if (item.BackQuantity > 0)
                    {
                        var backPromotionPrice = Math.Floor(pItem.PromotionPrice * item.BackQuantity * 100 / item.Quantity) / 100;
                        var backPromotionPoints = Math.Floor(pItem.PromotionPoints * item.BackQuantity * 100 / item.Quantity) / 100;
                        pItem.SubPromotionPrice = pItem.SubPromotionPrice - backPromotionPrice;
                        pItem.SubPromotionPoints = pItem.SubPromotionPoints - backPromotionPoints;
                        pItem.BackPromotionPrice = backPromotionPrice;
                        pItem.BackPromotionPoints = backPromotionPoints;

                        var promotionItems=new PromotionItem
                        {
                            BackPromotionPrice = backPromotionPrice,
                            BackPromotionPoints = backPromotionPoints,
                            RefId = pItem.RefId,
                            Type =PromotionType.Seckill,
                        };
                        var info = new OrderPromotionDetail();
                        var returnOrder = returnOrders.FirstOrDefault(x => x.OrderID == item.OrderID && x.OrderDetailID == item.ID );
                        info.CreateTime = returnOrder?.CreateTime?? DateTime.Now;
                        info.Type = OrderPromotionDetailType.OrderBack;
                        info.UpdateTime = DateTime.Now;
                        info.MallID = item.MallID;
                        info.OrderDetailId = item.ID;
                        info.OrderID = item.OrderID;
                        info.OrderNo = item.OrderNo;
                        info.ReturnOrderID = returnOrder?.ID??0;
                        info.PromotionItems = new List<PromotionItem> { promotionItems };

                        //TODO 添加优惠明细
                        orderPromotionDetailRep.Insert(info);
                    }
                    entity.PromotionItems = new List<PromotionItem> { pItem };
                    //TODO 添加优惠明细
                    orderPromotionDetailRep.Insert(entity);
                }
            }

            return result;
        }

        #endregion
    }
}
