using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Code;
using ShoppingMall.Entity;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Service.Repository.Mongo.Custom.YOD;
using ShoppingMall.Service.Repository.Redis;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Custom.request;
using ShoppingMall.Service.Repository.Mongo.BatchCustom;
using ShoppingMallService.Business.MallShop;
using ShoppingMall.Entity.Other;
using MySql.Data.MySqlClient;
using StackExchange.Redis;

namespace ShoppingMallService.Business.BatchCustom
{
    /// <summary>
    /// 批量定制单相关
    /// </summary>
    public class BatchCustomOrderBussiness
    {
        #region GetInstance
        private static Lazy<BatchCustomOrderBussiness> _instance = new Lazy<BatchCustomOrderBussiness>(() => new BatchCustomOrderBussiness());

        public static BatchCustomOrderBussiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 批量定制未支付过期任务
        /// </summary>
        BatchCustomOrderCancelTaskRepository batchCustomOrderCancelTaskRep => RepositoryContainer.Resolve<BatchCustomOrderCancelTaskRepository>();

        /// <summary>
        /// 订单redis仓储
        /// </summary>
        ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        /// <summary>
        /// 分销库存退还任务
        /// </summary>
        DrpReturnStockTaskRepository drpReturnStockTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpReturnStockTaskRepository>();

        /// <summary>
        /// 自动退还积分任务表
        /// </summary>
        BonusReturnTaskRepository bonusReturnTaskRep => RepositoryContainer.Resolve<BonusReturnTaskRepository>();

        /// <summary>
        /// 批量定制 - 订单优惠明细
        /// </summary>
        BCOrderPromotionDetailRepository bcOrderPromotionDetailRep => RepositoryContainer.Resolve<BCOrderPromotionDetailRepository>();

        /// <summary>
        /// 批量定制  - 分佣明细记录
        /// </summary>
        BatchCustomDrpRepository batchCustomDrpRep => RepositoryContainer.Resolve<BatchCustomDrpRepository>();

        AutoIncrementedRepository AutoIncrementedRep => RepositoryContainer.Resolve<AutoIncrementedRepository>();


        /// <summary>
        /// 批量下单自动退款任务
        /// </summary>
        BCOrderRefundTaskRepository bCOrderRefundTaskRep => RepositoryContainer.Resolve<BCOrderRefundTaskRepository>();


        BatchCustomOrderEventRepository batchCustomOrderEventRep => RepositoryContainer.Resolve<BatchCustomOrderEventRepository>();

        #endregion

        #region 修改商品规格的销售数 SaleCount 以及 商品表上的销售数 SaleCount
        public bool UpdateProductSpecSaleCount(List<BatchCustomOrderDetail> orderDetailList)
        {
            bool res = false;

            #region 销量数值汇总
            //获取其所有需要归还库存的对应规格
            var propertyValueIds = orderDetailList.Select(x => x.PropertyValueIds).ToList();
            var productIds = orderDetailList.Select(x => x.ProductID).ToList();
            var productSpecList = ProductBusiness.GetInstance.GetListByPropertyValueIds(propertyValueIds, productIds).ToList();

            //Tuple<商品规格Id，需要归还的库存数量>
            List<Tuple<long, int>> inventoryList = new List<Tuple<long, int>>();
            Dictionary<long, int> productInventoryDic = new Dictionary<long, int>();
            foreach (var orderDetail in orderDetailList)
            {
                var productSpec = productSpecList.Where(x => x.PropertyValueIds == orderDetail.PropertyValueIds).FirstOrDefault();
                if (productSpec != null)
                {
                    Tuple<long, int> tuple = new Tuple<long, int>(productSpec.ID, orderDetail.Quantity);
                    inventoryList.Add(tuple);

                    #region 汇总Product的销量

                    if (productInventoryDic.ContainsKey(productSpec.ProductID))
                    {
                        productInventoryDic[productSpec.ProductID] += orderDetail.Quantity;
                    }
                    else
                    {
                        productInventoryDic.Add(productSpec.ProductID, orderDetail.Quantity);
                    }

                    #endregion
                }
            }
            #endregion

            //TransactionScope 中不能有多个Context
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var res1 = work.ProductSpecRep.AddSaleCount(inventoryList);

                    var res2 = work.ProductRep.AddSaleCount(productInventoryDic);

                    if (res1 && res2)
                    {
                        scope.Complete();
                        res = true;
                    }
                }
            }

            return res;
        }
        #endregion

        /// <summary>
        /// 根据交易单ID获取批量定制单
        /// </summary>
        /// <param name="orderTradeId"></param>
        /// <returns></returns>
        public List<BatchCustomOrder> GetListByTradeId(long orderTradeId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.BatchCustomOrderRep.GetList(x => x.OrderTradeID == orderTradeId).ToList();
            }
        }

        /// <summary>
        /// 获取批量定制单明细
        /// </summary>
        /// <param name="orderTradeId"></param>
        /// <returns></returns>
        public List<BatchCustomOrderDetail> GetDetailListByOrderIds(List<long> orderIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.BatchCustomOrderDetailRep.GetList(x => orderIds.Contains(x.BCOrderID)).ToList();
            }
        }

        /// <summary>
        /// 修改订单状态
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public int UpdateStatus(BatchCustomOrder order)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.BatchCustomOrderRep.UpdateStatus(order);
            }
        }

        /// <summary>
        /// 订单取消后/订单支付成功后，需要删除任务
        /// </summary>
        /// <param name="orderIds"></param>
        public void DelUnPayOrderCancelTask(List<long> orderIds)
        {
            if (orderIds == null || orderIds.Count == 0)
            {
                return;
            }
            batchCustomOrderCancelTaskRep.DeleteMany(x => orderIds.Contains(x.OrderId));
        }

        /// <summary>
        /// 更新定制单状态
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="payType"></param>
        /// <param name="payTime"></param>
        /// <param name="updatorID"></param>
        /// <param name="updator"></param>
        public void UpdateDrpTransactionIds(long orderTradeId, List<string> transactionIds)
        {
            if (transactionIds == null || transactionIds.Count == 0)
            {
                return;
            }
            batchCustomDrpRep.UpdateOne(x => x.OrderTradeID == orderTradeId, x => x.Set(t => t.TransactionIds, transactionIds));
        }


        #region 订单取消
        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="orderTradeId">订单交易Id</param>
        /// <returns></returns>
        public ResponseModel CancelOrder(long uid, string uName, long mid, long orderTradeId, int bCOrderStatus)
        {
            ResponseModel result = new ResponseModel();
            #region 并发锁
            bool locked = rep_Redis.LockeTake(orderTradeId.ToString(), "CancelOrder");
            if (!locked)
            {
                result.Code = CodeEnum.RepeatSubmit.GetValue();
                result.Message = "订单正在处理中，请勿重复操作";
                return result;
            }
            #endregion 

            #region 基础数据获取及校验
            OrderTrade orderTrade = null;
            BatchCustomOrder order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                orderTrade = work.OrderTradeRep.GetOrderTradeById(orderTradeId, mid);
                if (orderTrade == null)
                {
                    result.Code = CodeEnum.DataIsNull.GetValue();
                    result.Message = "订单不存在[01]";
                    //解除并发锁
                    rep_Redis.LockRelease(orderTradeId.ToString(), "CancelOrder");
                    return result;
                }
                //支付状态
                if (orderTrade.OrderPayStatus != OrderPayStatus.Unpay)
                {
                    result.Code = CodeEnum.Error.GetValue();
                    result.Message = "只能取消未支付订单";
                    rep_Redis.LockRelease(orderTradeId.ToString(), "CancelOrder");
                    return result;
                }


                //获取订单交易对应的所有订单详细
                order = work.BatchCustomOrderRep.GetList(x => x.OrderTradeID == orderTradeId).FirstOrDefault();

                if (order.BCOrderStatus == BCOrderStatus.CancelBySystem || order.BCOrderStatus == BCOrderStatus.CancelByUser)
                {
                    result.Code = CodeEnum.Error.GetValue();
                    result.Message = "订单已取消，请勿重复";
                    rep_Redis.LockRelease(orderTradeId.ToString(), "CancelOrder");
                    return result;
                }
                //退库存，需要退经销商库存，能否使用DrpReturnStockTask
                CustomReturnInventroy(order, work);

                //退积分（如果有使用积分支付的话）
                work.BatchCustomOrderRep.CancelOrder(uid, uName, orderTradeId, bCOrderStatus);
                work.Save();


                //退积分（如果有使用积分支付的话）
                ReturnBonus(orderTrade, order);

                //券回滚 
                orderCancelRollbackCoupon(mid, uid, orderTrade, order);
            }
            #endregion

            DelUnPayOrderCancelTask(order.ID);
            batchCustomOrderEventRep.Insert(new BatchCustomOrderEvent(order.MallID, order.BCOrderNo, BCOrderEvent.Cancel));
            result.Message = "取消订单成功";
            rep_Redis.LockRelease(orderTradeId.ToString(), "CancelOrder");
            return result;
        }

        /// <summary>
        /// 定制单取消
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="work"></param>
        private void CustomReturnInventroy(BatchCustomOrder order, UnitOfWork work)
        {
            var task = new DrpReturnStockTask();
            task.OrderTradeID = order.OrderTradeID;
            task.UID = order.UID;
            task.ReturnType = 3;
            task.MallID = order.MallID;
            drpReturnStockTaskRep.Insert(task);
        }

        /// <summary>
        /// 订单取消后需要删除任务
        /// </summary>
        /// <param name="orderIds"></param>
        public void DelUnPayOrderCancelTask(long orderId)
        {
            batchCustomOrderCancelTaskRep.DeleteMany(x => orderId == x.OrderId);
        }

        /// <summary>
        /// 退还积分
        /// </summary>
        /// <param name="orderTrade"></param>
        private void ReturnBonus(OrderTrade orderTrade, BatchCustomOrder order)
        {
            if (!orderTrade.MemberPay)
            {
                //没有积分支付方式时，无需做积分退还操作
                return;
            }

            #region 将退还积分任务添加到定时任务中
            BonusReturnTask brTaskEntity = new BonusReturnTask()
            {
                Bonus = (double)orderTrade.TotalPoints,
                BonusAction = (int)Mc.ClientUser.Enum.BonusAction.Product_Redu_Return,
                BonusTime = DateTime.Now,
                IdentityID = orderTrade.OrderTradeNo,
                OrderTradeNo = orderTrade.OrderTradeNo,
                MallID = orderTrade.MallID,
                UserID = orderTrade.UID,
                Reason = "批量定制订单取消（用户手动取消）退还酒币"
            };
            bonusReturnTaskRep.Insert(brTaskEntity);
            #endregion

            #region 将退还积分保存在订单交易流水中
            OrderTradeDetail tradeDetail = new OrderTradeDetail()
            {
                MallID = orderTrade.MallID,
                MemberPay = true,
                TradePipelineType = TradePipelineType.ManualRefund,
                OrderTradeID = orderTrade.ID,
                OrderTradeNo = orderTrade.OrderTradeNo,
                UpdateTime = DateTime.Now,
                PayType = Mallcoo.Lib.Enum.PayType.NoSelect,
                TotalPoints = orderTrade.TotalPoints,
                Desc = brTaskEntity.Reason
            };
            using (UnitOfWork work = new UnitOfWork())
            {
                work.OrderTradeDetailRep.Add(tradeDetail);
            }
            #endregion
        }

        /// <summary>
        /// 券回滚
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="orderTrade"></param>
        /// <param name="orderDetailList"></param>
        private void orderCancelRollbackCoupon(long mid, long uid, OrderTrade orderTrade, BatchCustomOrder batchCustomOrder)
        {
            List<BCOrderPromotionDetail> orderPromotionDetail = bcOrderPromotionDetailRep.GetList(o => o.OrderID == batchCustomOrder.ID && o.Type == OrderPromotionDetailType.Order);
            bool isPromotion = false;
            var promotions = orderPromotionDetail.SelectMany(o => o.PromotionItems);
            if (promotions.Where(o => o.Type == PromotionType.DiscountCoupon || o.Type == PromotionType.Vouchers).Count() > 0)
            {
                isPromotion = true;
            }
            if (isPromotion)
            {
                OrderBusiness.GetInstance.OrderRollBack(mid, uid, orderTrade.OrderTradeNo);
            }
        }

        #endregion

        #region 申请退款

        /// <summary>
        /// 申请退款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<BatchCustomReturnOrder> ApplyReturnOrder(BCApplyReturnOrderRequest request) {

            var result = new ResponseModel<BatchCustomReturnOrder>();
            if (string.IsNullOrWhiteSpace(request.ReturnReason))
            {
                result.Code = -1;
                result.Message = "请选择退款原因";
                return result;
            }
            if (!rep_Redis.LockeTake(request.BCOrderID.ToString(), "BCOrderReturn"))
            {
                result.Code = -1;
                result.Message = "正在处理中，请勿重复提交";
                return result;
            }
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            BatchCustomOrder bcOrder = new BatchCustomOrder();
            BatchCustomReturnOrder returnOrder = null;
            List<BatchCustomOrderDetail> bcOrderDetails = new List<BatchCustomOrderDetail>();
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (EFContext context = new EFContext())
                {
                    ResponseModel<BatchCustomReturnOrder> res = CheckData(context, request.MallID, request.BCOrderID, request.UID, out bcOrder, out bcOrderDetails);
                    if (res.Code != 1) {
                        rep_Redis.LockRelease(request.BCOrderID.ToString(), "BCOrderReturn");
                        return res; 
                    }
                    var userName = string.IsNullOrWhiteSpace(request.Operator) ? "" : RepositoryConfig.GetEnCodeParam(request.Operator);
                    returnOrder = CreateReturnOrder(context, bcOrder, request.ReturnNote, request.ReturnReason, request.UID, request.OperatorID, userName);
                    UpdateCustomOrder(context, bcOrder, request.Operator, request.OperatorID);
                    List<BatchCustomReturnOrderDetail> returnOrderDetails = CreateReturnOrderDetail(context, returnOrder, bcOrderDetails, request.UID, userName);
                    context.SaveChanges();
                    scope.Complete();
                }
            }
            rep_Redis.LockRelease(request.BCOrderID.ToString(), "BCOrderReturn");
            CreateAutoRefundTask(returnOrder, request.ForceAutoRefund);
            batchCustomOrderEventRep.Insert(new BatchCustomOrderEvent(bcOrder.MallID, bcOrder.BCOrderNo, BCOrderEvent.Refund));
            result.Data = returnOrder;
            return result;
        }

        private void UpdateCustomOrder(EFContext context, BatchCustomOrder bcOrder, string userName, long uid)
        {
            string sqlUpdate = "update `batch_custom_order` set has_refunding = 1,updator_id = @uid,updator = @updator,update_time = @updateTime where id = @id;";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@uid",uid),
                new MySqlParameter("@updator",userName),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@id",bcOrder.ID)
           };
            context.Database.ExecuteSqlCommand(sqlUpdate, parms);
            context.SaveChanges();
        }

        /// <summary>
        /// 创建自动退款任务
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <param name="forceAutoRefund"></param>
        private void CreateAutoRefundTask(BatchCustomReturnOrder returnOrder, bool forceAutoRefund)
        {
            if (forceAutoRefund)
            {
                bCOrderRefundTaskRep.Insert(new BCOrderRefundTask(returnOrder.MallID, returnOrder.ID));
                return;
            }
            var shopBaseConfig = ShopBaseConfigBusiness.GetInstance.GetByShopId(returnOrder.MallID, returnOrder.ShopID) ?? new ShopBaseConfig();
            //自动退款
            if (shopBaseConfig.AutoRefund)
            {
                bCOrderRefundTaskRep.Insert(new BCOrderRefundTask(returnOrder.MallID, returnOrder.ID));
            }
            return;
        }

        /// <summary>
        /// 生成退单明细
        /// </summary>
        /// <param name="context"></param>
        /// <param name="returnOrder"></param>
        /// <param name="bcOrderDetails"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        private List<BatchCustomReturnOrderDetail> CreateReturnOrderDetail(EFContext context, BatchCustomReturnOrder returnOrder, List<BatchCustomOrderDetail> bcOrderDetails, long uid, string userName)
        {
            List<BatchCustomReturnOrderDetail> list = new List<BatchCustomReturnOrderDetail>();
            foreach (var item in bcOrderDetails)
            {
                var returnOrderDetail = new BatchCustomReturnOrderDetail(returnOrder.RefundNo, returnOrder.ID, item.ID
                    , item.Quantity, item.SubTotalPrice, item.SubTotalPoints, uid, userName);
                context.BatchCustomReturnOrderDetail.Add(returnOrderDetail);
                context.SaveChanges();
                list.Add(returnOrderDetail);
            }
            return list;
        }


        /// <summary>
        /// 生成退单信息
        /// </summary>
        /// <param name="context"></param>
        /// <param name="bcOrder"></param>
        /// <param name="returnNote"></param>
        /// <param name="returnReason"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        private BatchCustomReturnOrder CreateReturnOrder(EFContext context, BatchCustomOrder bcOrder, string returnNote, string returnReason, long uid, long operatorID, string userName)
        {
            var returnOrder = new BatchCustomReturnOrder(bcOrder.MallID, bcOrder.ShopID, uid, bcOrder.ID, bcOrder.BCOrderNo, operatorID, userName);
            returnOrder.PayType = bcOrder.PayType;
            returnOrder.RefundNo = AutoIncrementedRep.GetBCOrderRefundNo(bcOrder.MallID);
            returnOrder.ReturnNote = returnNote;
            returnOrder.ReturnReason = returnReason;
            returnOrder.ReturnAmount = bcOrder.TotalPrice;
            returnOrder.ReturnBonus = bcOrder.TotalPoints;
            context.BatchCustomReturnOrder.Add(returnOrder);
            context.SaveChanges();
            return returnOrder;
        }

        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="work"></param>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<BatchCustomReturnOrder> CheckData(EFContext context, long mallId, long bcOrderId, long uid, out BatchCustomOrder bcOrder, out List<BatchCustomOrderDetail> orderDetails)
        {
            var res = new ResponseModel<BatchCustomReturnOrder>();
            bcOrder = context.BatchCustomOrder.FirstOrDefault(x => x.MallID == mallId && x.UID == uid && x.ID == bcOrderId);
            orderDetails = new List<BatchCustomOrderDetail>();
            if (bcOrder == null)
            {
                res.Code = -1;
                res.Message = "参数错误";
                return res;
            }
            if (bcOrder.HasRefunding)
            {
                res.Code = -1;
                res.Message = "订单正在退款中";
                return res;
            }
            if (bcOrder.AllRefund) {
                res.Code = -1;
                res.Message = "订单已全部退款";
                return res;
            }
            orderDetails = context.BatchCustomOrderDetail.Where(x => x.BCOrderID == bcOrderId && x.Status == Status.Normal).ToList();
            if (bcOrder.BCOrderStatus != BCOrderStatus.Payed || orderDetails.Exists(x => x.RemainQuantity < x.Quantity))
            {
                res.Code = -1;
                res.Message = "已开始定制，暂不支持申请退款";
                return res;
            }
            var returnOrder = context.BatchCustomReturnOrder.FirstOrDefault(x => x.BCOrderID == bcOrderId && x.ReturnStatus != BCReturnStatus.Reject && x.ReturnStatus != BCReturnStatus.Cancel && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (returnOrder != null)
            {
                res.Code = -10;
                res.Message = "已退款，请刷新后重试";
                return res;
            }
            res.Data = returnOrder;
            return res;
        }

        #endregion

        /// <summary>
        /// 根据时间范围获取订单
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public List<BatchCustomOrder> GetOrderByTime(long mallID, long uid, DateTime startTime, DateTime endTime) {
            using (UnitOfWork work=new UnitOfWork())
            {
                return work.BatchCustomOrderRep.GetList(x => x.MallID == mallID&&!x.AllRefund && x.UID == uid && x.Status == Status.Normal && x.CreateTime >= startTime && x.CreateTime <= endTime).ToList();
            }
        }
        /// <summary>
        /// 根据时间范围获取订单
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public List<BatchCustomOrder> GetOrderByIds(long mallID, long uid, List<long> ids) {
            using (UnitOfWork work=new UnitOfWork())
            {
                return work.BatchCustomOrderRep.GetList(x => x.MallID == mallID&&!x.AllRefund && x.UID == uid && x.Status == Status.Normal && ids.Contains(x.ID)).ToList();
            }
        }
    }
}
