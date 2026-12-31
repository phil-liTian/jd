using Mallcoo.Transfer.Protocol;
using Mc.HF.ContractModels;
using Mc.PayCenter.Protocol;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Open.Repository.Mongo;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 分销分账解冻任务
    /// </summary>
    public class DrpSubAccountTaskService
    {
        #region GetInstance
        private static Lazy<DrpSubAccountTaskService> _instance = new Lazy<DrpSubAccountTaskService>(() => new DrpSubAccountTaskService());
        public static DrpSubAccountTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        private static AutoIncrementedRepository autoIncrementedRep => MongoDB.Repository.RepositoryContainer.Resolve<AutoIncrementedRepository>();

        private static DrpSubAmountTaskRepository drpSubAmountTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpSubAmountTaskRepository>();
        private static DrpSubAccountRepository drpSubAccountRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpSubAccountRepository>();
        private static DrpThawTaskRepository drpThawTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpThawTaskRepository>();

        private static DrpSubAccountItemRepository drpSubAccountItemRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpSubAccountItemRepository>();
        #endregion

        /// <summary>
        /// 分账任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> DrpSubAccountJob()
        {
            var result = new JobResponse();
            DrpSubAccountTask task = drpSubAmountTaskRep.GetOne();
            if (task == null)
            {
                return result;
            }
            List<DrpCharge> charges = new List<DrpCharge>();
            List<long> drpOrderItemIds = new List<long>();
            OrderTrade orderTrade = new OrderTrade();
            bool isRefunding = false;
            using (UnitOfWork work = new UnitOfWork())
            {
                var _drpOrder = work.DrpOrderRep.Get(x => x.TradeID == task.OrderTradeID && !x.IsDelete);
                if (_drpOrder == null)
                {
                    //如果正在退款 执行事件往后推迟一天
                    drpSubAmountTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.WaitExecute, "订单数据未生成", DateTime.Now.AddDays(1));
                    return result;
                }
                long count = work.OrderRep.Count(x => x.ID != task.OrderID && x.OrderTradeID == task.OrderTradeID &&!x.IsAllRefund&& x.OrderStatus == Enum.OrderStatus.Payed);
                if (count > 0)
                {
                    //存在相同交易单，存在未拣货得订单
                    drpSubAmountTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.WaitExecute, "相同交易单，存在未拣货得订单", DateTime.Now.AddHours(1));
                    return result;
                }
                List<DrpOrder> drpOrders = work.DrpOrderRep.GetList(x => x.TradeID == task.OrderTradeID && !x.IsDelete && x.MallID == task.MallID
               && x.OrderStatus != DrpOrderStatus.Cancel
               && x.OrderStatus != DrpOrderStatus.Traw
               && x.OrderStatus != DrpOrderStatus.Created
               && x.OrderStatus != DrpOrderStatus.SubAmountFail).ToList();
                var orderIds = drpOrders.Select(x => x.ID).ToList();
                drpOrderItemIds = work.DrpOrderItemRep.GetList(x => !x.IsDelete && orderIds.Contains(x.OrderID)).Select(x => x.ID).ToList();
                charges = work.DrpChargeRep.GetList(x => !x.IsDelete && (orderIds.Contains(x.OrderID) && drpOrderItemIds.Contains(x.OrderItemID))).ToList();
                isRefunding = work.OrderRep.Count(x => x.OrderTradeID == task.OrderTradeID && x.IsRefunding) > 0;
                orderTrade = work.OrderTradeRep.Get(x => x.ID == task.OrderTradeID);
                //判断交易单是否处于 退款中的状态 
                if (isRefunding)
                {
                    //如果正在退款 执行事件往后推迟一天
                    drpSubAmountTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.WaitExecute, "订单正在退款", DateTime.Now.AddDays(1));
                    return result;
                }
                decimal totalAmount = charges.Where(x => x.Side == DrpFinanceType.Income).Sum(x => x.Amount) - charges.Where(x => x.Side != DrpFinanceType.Income).Sum(x => x.Amount);
                if (totalAmount == 0)
                {
                    drpSubAmountTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, "订单无金额");
                    return result;
                }
                decimal bkgeAmount = charges.Where(x => x.Side == DrpFinanceType.Income && x.Type != DrpChargeType.Payment && x.Type != DrpChargeType.StoreServiceFee).Sum(x => x.Amount) - charges.Where(x => x.Side != DrpFinanceType.Income && x.Type != DrpChargeType.Payment && x.Type != DrpChargeType.StoreServiceFee).Sum(x => x.Amount);
                decimal ratio = bkgeAmount / totalAmount;
                var drpSubAccount = drpSubAccountRep.Get(x => x.OrderTradeID == task.OrderTradeID && x.ShopID == task.ShopID);
                if (ratio == 0)
                {
                    drpSubAmountTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, "无佣金");
                    drpSubAccountRep.UpdateOne(x => x.ID == drpSubAccount.ID, x => x.Set(t => t.IsShare, true).Set(t => t.UpdateTime, DateTime.Now));
                    //解冻
                    CreateDrpThawTask(task, drpSubAccount);
                    return result;
                }
                if (ratio > 0.3m)
                {

                    work.DrpOrderRep.UpdateTrawStatus(work, task.OrderTradeID, DrpOrderStatus.SubAmountFail);

                    drpSubAmountTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, "分销金额超过30% 不能分销");
                    return result;
                }
                if (drpSubAccount.IsShare)
                {
                    drpSubAmountTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, "已分账");
                    return result;
                }
                //自用提货不需要分账
                if (drpSubAccount.SelfBuy)
                {
                    //抽佣成功
                    drpSubAmountTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteSuccess, "自用提货不需要分账", DateTime.Now, request: "", response: "");
                    drpSubAccountRep.UpdateOne(x => x.ID == drpSubAccount.ID, x => x.Set(t => t.IsShare, true).Set(t => t.UpdateTime, DateTime.Now));
                    //添加解冻任务
                    CreateDrpThawTask(task, drpSubAccount);
                    return result;
                }

                List<DrpSubAccountItem> drpSubAccountItems = drpSubAccountItemRep.GetList(x => x.DrpSubAccountID == drpSubAccount.ID);

                //抽佣
                await GetSharingDataForDist(task.MallID, charges, DrpChargeType.Brokerage, drpSubAccount, drpSubAccountItems);
                //上级抽佣
                await GetSharingDataForDist(task.MallID, charges, DrpChargeType.SuperiorBkge, drpSubAccount, drpSubAccountItems);
                //平台抽佣
                GetSharingDataForPlatform(task.MallID, task, charges, new List<DrpChargeType> { DrpChargeType.PlatformPkgFee, DrpChargeType.PlatformReBkgeFee, DrpChargeType.PlatformSvcFee }, drpSubAccount, drpSubAccountItems);

                bool isAllSuccess = drpSubAccountItems.All(x => x.SubAccountStatus == SubAccountStatusEnum.Success);
                if (!isAllSuccess)
                {
                    //抽佣失败
                    drpSubAmountTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, $"分销失败：{string.Join(",", drpSubAccountItems.Where(x => x.SubAccountStatus != SubAccountStatusEnum.Success).Select(x => x.Msg).ToList())}", DateTime.Now, request: "", response: "");
                    return result;
                }

                drpSubAccountRep.UpdateOne(x => x.ID == drpSubAccount.ID, x => x.Set(t => t.IsShare, true).Set(t => t.UpdateTime, DateTime.Now));

                foreach (var drpOrder in drpOrders)
                {
                    //分销订单变更记录
                    DrpActivity drpActivity = new DrpActivity(0, drpOrder.ID, (int)drpOrder.OrderStatus, (int)DrpOrderStatus.Paid, drpSubAccount.SelfBuy ? DrpOrderActionType.SelfBuySubAmount : DrpOrderActionType.DrpSubAmount);
                    work.DrpActivityRep.Insert(drpActivity);
                }
                work.Save();
                //解冻
                CreateDrpThawTask(task, drpSubAccount);

                //抽佣成功
                drpSubAmountTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteSuccess, "分销成功", DateTime.Now, request: "", response: "");

                return result;
            }
        }

        private void CreateDrpThawTask(DrpSubAccountTask task, DrpSubAccount drpSubAccount)
        {
            drpThawTaskRep.Insert(new DrpThawTask(task.MallID, task.OrderTradeID, drpSubAccount.ShopID, drpSubAccount.TradeRebateNo));
        }

        /// <summary>
        /// 分销员分账
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="charges"></param>
        /// <param name="drpChargeType"></param>
        /// <param name="sharingData"></param>
        /// <param name="drpSubAccount"></param>
        /// <param name="drpSubAccountItems"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task GetSharingDataForDist(long mallID, List<DrpCharge> charges, DrpChargeType drpChargeType, DrpSubAccount drpSubAccount, List<DrpSubAccountItem> drpSubAccountItems)
        {
            List<DrpCharge> chargeList = charges.Where(x => drpChargeType == x.Type).ToList();

            decimal amount = chargeList.Where(x => x.Side == DrpFinanceType.Income).Sum(t => t.Amount) - chargeList.Where(x => x.Side != DrpFinanceType.Income).Sum(t => t.Amount);
            if (amount <= 0) { return; }
            long mchId = 0;
            long shopId = chargeList.FirstOrDefault().ShopID;
            DrpSubAccountType type = drpChargeType == DrpChargeType.Brokerage ? DrpSubAccountType.Distributor : DrpSubAccountType.SuperiorDist;
            DrpSubAccountItem item = drpSubAccountItems.FirstOrDefault(x => x.Type == type);
            if (item != null && item.SubAccountStatus == SubAccountStatusEnum.Success) { return; }

            string shareOrderNo = autoIncrementedRep.GetDrpShareNo(mallID);
            var request = new TransferOrderCreateRequest();
            long uid = chargeList.FirstOrDefault().UID;

            try
            {
                var res = await Mallcoo.Transfer.Service.Client.TransferAsyncClient.Instance.CreateTransferOrder(new TransferOrderCreateRequest
                {
                    Amount = Convert.ToInt64(amount * 100),
                    SystemBusinessNode = 132,
                    SystemTransferBusiness = 4,
                    UserType = Mallcoo.Transfer.Enum.UserType.LiteUser,
                    MallId = mallID,
                    OrderNo = shareOrderNo,
                    TransferOrderDate = DateTime.Now,
                    LiteUserId = uid,
                });
                item = item ?? new DrpSubAccountItem(drpSubAccount.ID, shopId, mchId, shareOrderNo, type, SubAccountStatusEnum.Created);
                item.ShareOrderNo = shareOrderNo;
                if (res.Code != Mallcoo.Transfer.Enum.ResponseCode.Success)
                {
                    item.Msg = res.Message;
                    item.SubAccountStatus = SubAccountStatusEnum.Fail;
                }
                else
                {
                    item.TransferOrderId = res.Data.TransferOrderId;
                    item.SubAccountStatus = SubAccountStatusEnum.Success;
                };

            }
            catch (Exception ex)
            {

                item = item ?? new DrpSubAccountItem(drpSubAccount.ID, shopId, mchId, shareOrderNo, type, SubAccountStatusEnum.Fail);
                item.Msg = ex.Message;
            }
            if (item.ID > 0) { drpSubAccountItemRep.UpdateOne(x => x.ID == item.ID, item); }
            else
            {
                drpSubAccountItemRep.Insert(item);
                drpSubAccountItems.Add(item);
            }
        }

        /// <summary>
        /// 平台分账信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="task"></param>
        /// <param name="charges"></param>
        /// <param name="drpChargeTypes"></param>
        /// <param name="drpSubAccount"></param>
        /// <param name="drpSubAccountItems"></param>
        /// <returns></returns>
        private void GetSharingDataForPlatform(long mallID, DrpSubAccountTask task, List<DrpCharge> charges, List<DrpChargeType> drpChargeTypes, DrpSubAccount drpSubAccount, List<DrpSubAccountItem> drpSubAccountItems)
        {
            List<DrpCharge> chargeList = charges.Where(x => drpChargeTypes.Contains(x.Type)).ToList();

            decimal amount = chargeList.Where(x => x.Side == DrpFinanceType.Income).Sum(t => t.Amount) - chargeList.Where(x => x.Side != DrpFinanceType.Income).Sum(t => t.Amount);
            if (amount <= 0) { return; }
            long mchId = 0;
            long shopId = chargeList.FirstOrDefault().ShopID;
            DrpSubAccountType type = DrpSubAccountType.Platform;

            string shareOrderNo = autoIncrementedRep.GetDrpShareNo(mallID);
            var info = new SharingData
            {
                Amount = amount,
                Description = "佣金",
                MchId = mchId,
                ShareOrderNo = shareOrderNo,
                ShopId = shopId,
                Type = Mc.PayCenter.Enum.ProfitShareType.Commission
            };

            var item = drpSubAccountItems.FirstOrDefault(x => x.Type == DrpSubAccountType.Platform);

            AsyncShareOrderRequest request = new AsyncShareOrderRequest();
            request.OrderNo = drpSubAccount.TradeRebateNo;
            request.PayTarget = 8;
            request.MallId = task.MallID;
            request.ShopId = task.ShopID;
            request.SharingDataExtend = new AsyncSharingDataExtend();

            request.SharingDataExtend.SharingData = new List<SharingData>();

            item = item ?? new DrpSubAccountItem(drpSubAccount.ID, shopId, mchId, shareOrderNo, type, SubAccountStatusEnum.Created);
            item.ShareOrderNo = shareOrderNo;
            try
            {
                var res = Mc.PayCenter.Client.PayService.Instance.AsyncCreateShareOrder(request);


                if (res.Code != 1 || !(res.Data?.IsSuccess ?? false))
                {
                    item.Msg = res.Message;
                    item.SubAccountStatus = SubAccountStatusEnum.Fail;

                }
                else
                {
                    //保存 SharePayOrderId
                    foreach (var shareOrder in res.Data?.ShareOrderList)
                    {
                        item.PayShareOrderId = shareOrder.PayShareOrderId;
                        item.SubAccountStatus = SubAccountStatusEnum.Success;
                    }
                }
            }
            catch (Exception ex)
            {
                item = item ?? new DrpSubAccountItem(drpSubAccount.ID, shopId, mchId, shareOrderNo, type, SubAccountStatusEnum.Fail);
                item.Msg = ex.Message;
            }
            if (item.ID > 0) { drpSubAccountItemRep.UpdateOne(x => x.ID == item.ID, item); }
            else
            {
                drpSubAccountItemRep.Insert(item);
                drpSubAccountItems.Add(item);
            }
        }
    }
}
