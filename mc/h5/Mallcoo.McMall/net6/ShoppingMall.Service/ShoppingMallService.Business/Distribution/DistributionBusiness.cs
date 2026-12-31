using ShoppingMall.Entity;
using System;
using System.Linq;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Repository;
using ShoppingMall.Enum;
using MongoDB.Driver;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using Mallcoo.Transfer.Protocol;
using Mallcoo.Transfer.Enum;
using System.Collections.Generic;
using Mc.Mall.Enum;

namespace ShoppingMallService.Business
{
    public class DistributionBusiness
    {
        #region GetInstance
        private static Lazy<DistributionBusiness> _instance = new Lazy<DistributionBusiness>(() => new DistributionBusiness());

        public static DistributionBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 分销数据创建任务 仓储
        /// </summary>
        DistributionCreateTaskRepository disCreateTaskRepo => RepositoryContainer.Resolve<DistributionCreateTaskRepository>();

        /// <summary>
        /// 分销佣金调整任务
        /// </summary>
        DistributionAdjustTaskRepository disAdjustTaskRepo => RepositoryContainer.Resolve<DistributionAdjustTaskRepository>();

        /// <summary>
        /// 分销佣金解冻任务
        /// </summary>
        DistributionReleaseTaskRepository disReleaseTaskRepo => RepositoryContainer.Resolve<DistributionReleaseTaskRepository>();

        /// <summary>
        /// 分销订单
        /// </summary>
        DistributionOrderRepository disOrderRepo => RepositoryContainer.Resolve<DistributionOrderRepository>();

        /// <summary>
        /// 分销交易
        /// </summary>
        DistributionTradeRepository disTradeRepo => RepositoryContainer.Resolve<DistributionTradeRepository>();

        /// <summary>
        /// 分销交易明细
        /// </summary>
        DistributionOrderDetailRepository disOrderDetailRepo => RepositoryContainer.Resolve<DistributionOrderDetailRepository>();

        /// <summary>
        /// 分销活动
        /// </summary>
        DistributionActivityRepository disActivityRepo => RepositoryContainer.Resolve<DistributionActivityRepository>();

        /// <summary>
        /// 个人分销奖励上线
        /// </summary>
        UserCapLimitRepository ucLimitRep => RepositoryContainer.Resolve<UserCapLimitRepository>();

        /// <summary>
        /// 分销员
        /// </summary>
        DistributerRepository distributerRep => RepositoryContainer.Resolve<DistributerRepository>();

        /// <summary>
        /// 分销活动内容
        /// </summary>
        DistributionItemRepository disItemRepo => RepositoryContainer.Resolve<DistributionItemRepository>();
        #endregion

        #region 后台任务

        /// <summary>
        /// 新增一条分销数据创建任务 
        /// </summary>
        /// <param name="orderID"></param>
        public void AddCreateTask(long orderID)
        {
            DistributionCreateTask task = new DistributionCreateTask()
            {
                OrderID = orderID
            };

            disCreateTaskRepo.Insert(task);
        }

        /// <summary>
        /// 新增一条佣金调整任务
        /// </summary>
        /// <param name="orderDetailID"></param>
        /// <param name="backQuantity"></param>
        public void AddAdjustTask(long orderDetailID, int backQuantity)
        {
            //仅当分销交易单为待发放时，可以调整佣金
            var dOrderDetail = disOrderDetailRepo.Get(x => x.OrderDetailID == orderDetailID && x.DOrderDetailType == DOrderDetailType.Order && x.DOrderDetailStatus == DOrderDetailStatus.UnRelease);
            if (dOrderDetail != null)
            {
                var returnDisAmount = backQuantity * dOrderDetail.PerDisAmount;//退款数量 * 单sku佣金

                #region 生成一条退款类型的分佣退还明细

                DistributionOrderDetail returnDOrderDetail = new DistributionOrderDetail()
                {
                    OrderID = dOrderDetail.OrderID,
                    OrderDetailID = dOrderDetail.OrderDetailID,
                    DOrderDetailType = DOrderDetailType.Refund,
                    DistributerNo = dOrderDetail.DistributerNo,
                    DOrderNo = dOrderDetail.DOrderNo,
                    DTradeNo = dOrderDetail.DTradeNo,
                    IsOpenUserCap = dOrderDetail.IsOpenUserCap,
                    DAID = dOrderDetail.DAID,
                    DItemID = dOrderDetail.DItemID,
                    CommissionType = dOrderDetail.CommissionType,
                    DItemRate = dOrderDetail.DItemRate,
                    DItemAmount = dOrderDetail.DItemAmount,
                    PerDisAmount = dOrderDetail.PerDisAmount,
                    IsValid = dOrderDetail.IsValid,
                    TotalDisAmount = 0,
                    SubDisAmount = 0,
                    BackDisAmount = returnDisAmount
                };
                disOrderDetailRepo.Insert(returnDOrderDetail);

                #endregion

                #region 更新原下单时的分销订单明细

                dOrderDetail.SubDisAmount -= returnDisAmount;
                dOrderDetail.BackDisAmount += returnDisAmount;
                if (dOrderDetail.SubDisAmount <= 0)
                {
                    dOrderDetail.DOrderDetailStatus = DOrderDetailStatus.Canceled;
                    dOrderDetail.Comment = "全部申请售后";
                }
                else
                {
                    dOrderDetail.Comment = "部分申请退款";
                }

                disOrderDetailRepo.UpdateOne(x => x.ID == dOrderDetail.ID, dOrderDetail);

                #endregion

                #region 更新分销交易单
                var dTrade = disTradeRepo.Get(x => x.DTradeNo == dOrderDetail.DTradeNo);
                if (dTrade != null)
                {
                    dTrade.SubDisAmount -= returnDisAmount;
                    dTrade.BackDisAmount += returnDisAmount;
                    dTrade.Version += 1;
                    if (dTrade.SubDisAmount <= 0)
                    {
                        dTrade.DTradeStatus = DTradeStatus.Canceled;
                    }
                    disTradeRepo.UpdateOne(x => x.ID == dTrade.ID, dTrade);
                }

                #endregion

                #region 更新分销活动上的总分销奖金

                disActivityRepo.DeduceTotalIncome(dOrderDetail.DAID, -returnDisAmount);

                #endregion

                #region 更新分销员上的待结算佣金

                var distributer = distributerRep.Get(x => x.DistributerNo == dOrderDetail.DistributerNo);
                if (distributer != null)
                {
                    distributer.UnSettledIncome -= returnDisAmount;
                    distributerRep.FindOneAndUpdate(x => x.ID == distributer.ID, u => u
                                 .Set(x => x.UpdateTime, DateTime.Now)
                                 .Set(x => x.UnSettledIncome, distributer.UnSettledIncome));
                }

                #endregion

                if (dOrderDetail.IsOpenUserCap)
                {
                    //更新单人分销奖励中的总佣金
                    ucLimitRep.DeduceTotalIncome(dOrderDetail.DAID, dTrade.DistributerNo, -returnDisAmount);
                }

                #region 生成一条佣金调整任务
                if (dOrderDetail.IsValid)
                {
                    DistributionAdjustTask task = new DistributionAdjustTask()
                    {
                        DTradeID = dTrade.ID,
                    };

                    disAdjustTaskRepo.Insert(task);
                }

                #endregion
            }
        }


        /// <summary>
        /// 售后回调成功后，如果还未创建佣金解冻任务，则创建一条
        /// 一般用于自动退款时，不会生成佣金解冻任务的情况
        /// </summary>
        /// <param name="order"></param>
        public void AddDisReleaseTasks(Order order)
        {
            //订单已经完成（确认收货、全部核销、部分核销）
            if (order.OrderStatus == OrderStatus.Accomplished && order.ReceiptTime.HasValue && order.LogisticsStatus == LogisticsStatus.Received)
            {
                //获取该订单下，待发放的分销订单
                var dOrder = disOrderRepo.Get(x => x.OrderID == order.ID);
                if (dOrder == null)
                {
                    return;//不存在，则说明无须解冻
                }

                var dTradeList = disTradeRepo.GetList(x => x.DOrderNo == dOrder.DOrderNo && x.DTradeStatus == DTradeStatus.UnRelease);
                if (dTradeList.Count == 0)
                {
                    return;//不存在，则说明无须解冻
                }

                var dTradeIDs = dTradeList.Select(x => x.ID).ToList();
                var dReleaseTasks = disReleaseTaskRepo.GetList(x => dTradeIDs.Contains(x.DTradeID));

                foreach (var dTrade in dTradeList)
                {
                    var dReleaseTask = dReleaseTasks.FirstOrDefault(x => x.DTradeID == dTrade.ID);
                    if (dReleaseTask != null)
                    {
                        //已经添加解冻任务，则不再更新
                        //dReleaseTask.IsSuccess = false;
                        //dReleaseTask.ExcuteCount = 0;
                        //dReleaseTask.UpdateTime = DateTime.Now;
                        //dReleaseTask.FreeTime = order.ReceiptTime.Value.AddDays(15);//取收货时间+15天（维权时间）
                        //disReleaseTaskRepo.UpdateOne(x => x.ID == dReleaseTask.ID, dReleaseTask);
                    }
                    else
                    {
                        dReleaseTask = new DistributionReleaseTask()
                        {
                            DTradeID = dTrade.ID,
                            FreeTime = order.ReceiptTime.Value.AddDays(15)//取收货时间+15天（维权时间）
                        };
                        disReleaseTaskRepo.Insert(dReleaseTask);
                    }
                }
            }
        }

        #endregion

        #region 分销佣金提现回调

        /// <summary>
        /// 分销佣金提现回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<CodeEnum> WithDrawCallBack(WithDrawSuccessNotifyParam request)
        {
            ResponseModel<CodeEnum> result = new ResponseModel<CodeEnum>();
            if (request == null || request.TransferOrderList == null || request.TransferOrderList.Count <= 0)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = "回调参数数据异常";
                return result;
            }

            try
            {
                if (request.WithdrawState != WithdrawState.Success)
                {
                    result.Code = CodeEnum.Error.GetValue();
                    result.Message = "目前只接受提现成功的回调";
                    return result;
                }

                var TransferOrderIDs = request.TransferOrderList.Select(x => x.TransferOrderID).ToList();

                var disTradeList = disTradeRepo.GetList(x => TransferOrderIDs.Contains(x.TransferOrderId) && x.DTradeStatus == DTradeStatus.Released);

                var disTradeNos = disTradeList.Select(x => x.DTradeNo).Distinct().ToList();
                var disOrderDetailList = disOrderDetailRepo.GetList(x => disTradeNos.Contains(x.DTradeNo)
                && x.IsValid && x.DOrderDetailStatus == DOrderDetailStatus.Released
                && x.DOrderDetailType == DOrderDetailType.Order);
                if (disTradeList.Count <= 0 || disOrderDetailList.Count <= 0)
                {
                    result.Code = CodeEnum.Error.GetValue();
                    result.Message = "未查询到有效的分销交易或分销明细数据";
                    return result;
                }

                foreach (var disTrade in disTradeList)
                {
                    //更新分销交易单状态为已提现
                    disTrade.DTradeStatus = DTradeStatus.WithDrawed;//已提现
                    disTrade.WithdrawTime = request.CompleteTime;//提现时间
                    disTrade.UpdateTime = DateTime.Now;
                    disTrade.Updator = request.CreateUserName;
                    disTrade.UpdatorID = request.CreateUserId;
                    disTradeRepo.UpdateOne(x => x.ID == disTrade.ID, disTrade);

                    //更新分销订单明细状态为已提现
                    var disOrderDetailIds = disOrderDetailList.Where(x => x.DTradeNo == disTrade.DTradeNo).Select(x => x.ID).ToList();
                    disOrderDetailRepo.UpdateMany(x => disOrderDetailIds.Contains(x.ID), u => u
                    .Set(x => x.DOrderDetailStatus, DOrderDetailStatus.WithDrawed)
                    .Set(x => x.UpdateTime, DateTime.Now)
                    .Set(x => x.Updator, request.CreateUserName)
                    .Set(x => x.UpdatorID, request.CreateUserId)
                    );
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = ex.ToString();
            }
            return result;
        }

        #endregion

        /// <summary>
        /// 根据商品IDs 判断商品是否有分销 并获取分销内容数据
        /// </summary>
        /// <param name="pids"></param>
        /// <returns></returns>
        public List<DistributionItem> GetValidDisItemsByPIDs(List<long> pids)
        {
            var dItems = disItemRepo.GetList(x => pids.Contains(x.ProductID)
            && x.DisActivityType == DisActivityType.Client && x.IsOnLine && x.Status == Status.Normal
            && x.STime < DateTime.Now && x.ETime > DateTime.Now).ToList();//仅获取有效期内的分销内容

            return dItems;
        }

        public List<DistributionOrderDetail> GetDisOrderDetailByOrderDetailIds(List<long> orderDetailIds)
        {
            return disOrderDetailRepo.GetList(x => orderDetailIds.Contains(x.OrderDetailID));
        }

        /// <summary>
        /// 分销佣金解冻
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="receiptTime"></param>
        public void AddDisReleaseTasks(long orderID, DateTime receiptTime)
        {
            //获取该订单下，待发放的分销订单
            var dOrder = disOrderRepo.Get(x => x.OrderID == orderID);
            if (dOrder == null)
            {
                return;//不存在，则说明无须解冻
            }

            var dTradeList = disTradeRepo.GetList(x => x.DOrderNo == dOrder.DOrderNo && x.DTradeStatus == DTradeStatus.UnRelease);
            if (dTradeList.Count == 0)
            {
                return;//不存在，则说明无须解冻
            }

            foreach (var dTrade in dTradeList)
            {
                disReleaseTaskRepo.AddTask(dTrade.ID, receiptTime);
            }
        }
    }
}
