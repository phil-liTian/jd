using Mallcoo.Lib.Enum;
using Mc.PayCenter.Protocol;
using MySql.Data.MySqlClient;
using ShoppingMall.ContractModel;
using ShoppingMall.Entity;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Enum;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Service.Repository.Mongo.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ShoppingMallService.Business.BatchCustom
{
    /// <summary>
    /// 批量下单退单
    /// </summary>
    public class BatchCustomReturnOrderBussiness
    {
        #region GetInstance
        private static Lazy<BatchCustomReturnOrderBussiness> _instance = new Lazy<BatchCustomReturnOrderBussiness>(() => new BatchCustomReturnOrderBussiness());

        public static BatchCustomReturnOrderBussiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        private BatchCustomDrpRepository batchCustomDrpRep => MongoDB.Repository.RepositoryContainer.Resolve<BatchCustomDrpRepository>();

        private DrpReturnStockTaskRepository drpReturnStockTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpReturnStockTaskRepository>();

        /// <summary>
        ///积分退还任务 仓储
        /// </summary>
        private BonusReturnTaskRepository bonusReturnTaskRep => RepositoryContainer.Resolve<BonusReturnTaskRepository>();

        /// <summary>
        /// 批量定制 - 订单优惠明细
        /// </summary>
        BCOrderPromotionDetailRepository bcOrderPromotionDetailRep => RepositoryContainer.Resolve<BCOrderPromotionDetailRepository>();

        /// <summary>
        /// 优惠券回滚任务表
        /// </summary>
        CouponRollbackTaskRepository couponRollbackTaskRep => RepositoryContainer.Resolve<CouponRollbackTaskRepository>();
        #endregion

        /// <summary>
        /// 退款成功回调
        /// </summary>
        /// <param name="refundNotify"></param>
        /// <param name="updator"></param>
        /// <param name="updatorId"></param>
        /// <returns></returns>
        public ResponseModel RefundCallBack(AppRefundNotify refundNotify, string updator, int updatorId)
        {
            var result = new ResponseModel();
            if (refundNotify == null || string.IsNullOrWhiteSpace(refundNotify.RefundNo))
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }

            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (EFContext context = new EFContext())
                {
                    result = RefundOrderComplete(context, refundNotify, updator, updatorId);
                    if (result.Code != 1)
                    {
                        return result;
                    }

                    scope.Complete();

                }
            }
            return result;
        }

        public ResponseModel RefundOrderComplete(EFContext context, AppRefundNotify refundNotify, string updator, long updatorId)
        {
            var result = new ResponseModel();
            var returnOrder = context.BatchCustomReturnOrder.FirstOrDefault(x => x.RefundNo == refundNotify.RefundNo);
            if (returnOrder == null)
            {
                result.Code = -1;
                result.Message = "未查询到有效退单";
                return result;
            }
            if (returnOrder.ReturnStatus == BCReturnStatus.Returned)
            {
                result.Message = "退单已完成";
                return result;
            }
            var bcOrder = context.BatchCustomOrder.FirstOrDefault(x => x.ID == returnOrder.BCOrderID);
            returnOrder.ReturnStatus = BCReturnStatus.Returned;
            returnOrder.TransactionId = refundNotify.TransactionId;
            returnOrder.PayRefundID = returnOrder.PayRefundID;
            returnOrder.CompleteTime = refundNotify.RefundTime;
            returnOrder.UpdateTime = DateTime.Now;
            returnOrder.Updator = updator;
            returnOrder.UpdatorID = updatorId;
            UpdateReturnOrderComplete(context, returnOrder);
            UpdateOrderDetail(context, returnOrder.BCOrderID, updator, updatorId);
            UpdateCustomOrder(context, bcOrder, updator, updatorId);
            // 退积分
            ReturnBonus(context, returnOrder, bcOrder);
            context.SaveChanges();
            //退还库存
            SaveReturnStockTask(context, bcOrder);

            //添加优惠券回滚记录 当前只能整笔订单退款的情况
            SaveCouponRollbackTask(bcOrder);
            return result;
        }

        private void SaveCouponRollbackTask(BatchCustomOrder bcOrder)
        {
            var promotionDetails = bcOrderPromotionDetailRep.GetList(x => x.OrderID == bcOrder.ID);
            if (promotionDetails.Count == 0) { return; }
            int count = promotionDetails.Where(x => x.PromotionItems != null).SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.DiscountCoupon || x.Type == PromotionType.Vouchers).Count();
            if (count == 0) { return; }
            var task = new CouponRollbackTask();
            task.MallID = bcOrder.MallID;
            task.OrderTradNo = bcOrder.OrderTradeNo;
            couponRollbackTaskRep.Insert(task);
        }

        private void UpdateCustomOrder(EFContext context, BatchCustomOrder bcOrder, string updator, long updatorId)
        {
            string sqlUpdate = "update `batch_custom_order` set has_refunding = 0,all_refund=1,updator_id = @uid,updator = @updator,update_time = @updateTime where id = @id;";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@uid",updatorId),
                new MySqlParameter("@updator",updator),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@id",bcOrder.ID)
           };
            context.Database.ExecuteSqlCommand(sqlUpdate, parms);
            context.SaveChanges();
        }

        /// <summary>
        /// 退还积分
        /// </summary>
        /// <param name="orderTrade"></param>
        private void ReturnBonus(EFContext context, BatchCustomReturnOrder returnOrder, BatchCustomOrder order)
        {
            //没有积分支付方式时，无需做积分退还操作
            if (returnOrder.ReturnBonus <= 0) { return; }

            // 将退还积分任务添加到定时任务中
            BonusReturnTask brTask = new BonusReturnTask()
            {
                Bonus = (double)returnOrder.ReturnBonus,
                BonusAction = (int)Mc.ClientUser.Enum.BonusAction.Product_Redu_Return,
                BonusTime = DateTime.Now,
                IdentityID = returnOrder.RefundNo,
                OrderTradeNo = order.OrderTradeNo,
                MallID = order.MallID,
                UserID = order.UID,
                Reason = "用户申请退款退还抵扣酒币"
            };
            bonusReturnTaskRep.Insert(brTask);

            // 将退还积分保存在订单交易流水中
            OrderTradeDetail tradeDetail = new OrderTradeDetail()
            {
                MallID = returnOrder.MallID,
                MemberPay = true,
                TradePipelineType = TradePipelineType.ManualRefund,
                OrderTradeID = order.OrderTradeID,
                OrderTradeNo = order.OrderTradeNo,
                UpdateTime = DateTime.Now,
                PayType = PayType.NoSelect,
                TotalPoints = returnOrder.ReturnBonus,
                Desc = brTask.Reason
            };
            context.OrderTradeDetails.Add(tradeDetail);
            context.SaveChanges();
        }

        /// <summary>
        /// 退还库存
        /// </summary>
        /// <param name="context"></param>
        /// <param name="bcOrder"></param>
        private void SaveReturnStockTask(EFContext context, BatchCustomOrder bcOrder)
        {
            var bcDrps = batchCustomDrpRep.GetList(x => x.OrderTradeID == bcOrder.OrderTradeID);
            List<DrpOrderCreateTaskItem> items = new List<DrpOrderCreateTaskItem>();
            foreach (var bcDrp in bcDrps)
            {
                items.AddRange(bcDrp.Items);
            }
            List<string> refSkuIds = items.Select(x => x.RefSkuID).Distinct().ToList();
            var productSpecs = context.ProductSpecDB.Where(x => x.MallID == bcOrder.MallID && refSkuIds.Contains(x.PropertyValueIds));

            List<DrpReturnStockTask> tasks = new List<DrpReturnStockTask>();
            var orderItems = (from a in items
                              group a by a.StockItemID into gp
                              select new
                              {
                                  MallID = bcDrps.FirstOrDefault().MallID,
                                  StockItemID = gp.Key,
                                  SkuID = gp.FirstOrDefault().SkuID,
                                  Quantity = gp.Sum(x => x.Quantity),
                                  RefSkuID = gp.FirstOrDefault().RefSkuID
                              }).ToList();
            foreach (var drpOrderItem in orderItems)
            {
                var spec = productSpecs.Where(x => x.PropertyValueIds.Equals(drpOrderItem.RefSkuID)).FirstOrDefault();
                tasks.Add(new DrpReturnStockTask(drpOrderItem.MallID, bcOrder.OrderTradeID, bcOrder.UID, drpOrderItem.StockItemID > 0 ? 2 : 1
                , spec.ProductID, drpOrderItem.SkuID, drpOrderItem.StockItemID, 0, drpOrderItem.RefSkuID, drpOrderItem.Quantity, true));
            }
            drpReturnStockTaskRep.InsertBatch(tasks);
        }

        /// <summary>
        /// 更新订单的退单状态
        /// </summary>
        /// <param name="context"></param>
        /// <param name="bCOrderID"></param>
        /// <param name="updator"></param>
        /// <param name="updatorId"></param>
        private void UpdateOrderDetail(EFContext context, long bCOrderID, string updator, long updatorId)
        {
            string sqlUpdate = "update `batch_custom_order_detail` set back_quantity = quantity,remain_quantity=0," +
                 "updator_id = @uid,updator = @updator,update_time = @updateTime where bc_oid = @bcOrderId";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@bcOrderId",bCOrderID),
                new MySqlParameter("@uid",updatorId),
                new MySqlParameter("@updator",updator),
                new MySqlParameter("@updateTime",DateTime.Now),
           };
            context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }

        /// <summary>
        /// 更新退单状态
        /// </summary>
        /// <param name="context"></param>
        /// <param name="returnOrder"></param>
        private void UpdateReturnOrderComplete(EFContext context, BatchCustomReturnOrder returnOrder)
        {
            string sqlUpdate = "update `batch_custom_return_order` set return_status = @returnStatus,complete_time=@completeTime,transaction_id=@transactionId,pay_refund_id=@payRefundId," +
                "updator_id = @uid,updator = @updator,update_time = @updateTime where id = @id";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@returnStatus",(int)returnOrder.ReturnStatus),
                new MySqlParameter("@uid",returnOrder.UpdatorID),
                new MySqlParameter("@completeTime",returnOrder.CompleteTime),
                new MySqlParameter("@transactionId",returnOrder.TransactionId),
                new MySqlParameter("@payRefundId",returnOrder.PayRefundID),
                new MySqlParameter("@updator",returnOrder.Updator),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@id",returnOrder.ID)
           };
            context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }
    }
}
