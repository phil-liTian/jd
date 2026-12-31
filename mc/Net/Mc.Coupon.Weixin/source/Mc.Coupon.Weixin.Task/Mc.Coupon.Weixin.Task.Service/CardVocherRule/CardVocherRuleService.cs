using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Task.Repository;
using Mc.Coupon.Weixin.Util;
using System;
using System.Configuration;
using Mc.Util;
using Newtonsoft.Json;
using System.Linq;
using Mc.Coupon.Weixin.Task.Service.Redis;
using Mc.Coupon.Weixin.Entity.Taskz;

namespace Mc.Coupon.Weixin.Task.Service.CardVocherRule
{
    public class CardVocherRuleService
    {
        #region 仓储
        private static CardVoucherRuleRepoAsync ruleRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<CardVoucherRuleRepoAsync>();
            }
        }

        private static OccupyOrderRepoAsync occupyRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<OccupyOrderRepoAsync>();
            }
        }
        private static CouponSuccessRepoAsync couponRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<CouponSuccessRepoAsync>();
            }
        }
        private static ErrorLogRepoAsync errorLogRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ErrorLogRepoAsync>();
            }
        }
        private static DownloadTaskRepoAsync downloadRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<DownloadTaskRepoAsync>();
            }
        }
        private static CouponUseDetailRepoAsync couponUseRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<CouponUseDetailRepoAsync>();
            }
        }

        private static MallRuleAsyncTaskRepoAsync mallRuleAsyncRepoAsync => MongoDB.Repository.RepositoryContainer.Resolve<MallRuleAsyncTaskRepoAsync>();

        #endregion

        private const string KEY_STOCKFULLSYNC_NAME = "CardVocherRuleService_StockFullSync";
        private const string KEY_SHOPFULLSYNC_NAME = "CardVocherRuleService_ShopFullSync";
        private const string KEY_CREATEDOWNLOADTASK_NAME = "CardVocherRuleService_CreateDownloadTask";
        private const string KEY_OVERDUE_NAME = "CardVocherRuleService_Overdue";

        /// <summary>
        /// 券模板数据全量同步加锁
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task StockFullSyncLock()
        {
            await TaskLockRedis.GetInstance.JobLock(KEY_STOCKFULLSYNC_NAME, 1200, StockFullSync);
        }

        /// <summary>
        /// 核销商户数据全量同步加锁
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task ShopFullSyncLock()
        {
            await TaskLockRedis.GetInstance.JobLock(KEY_SHOPFULLSYNC_NAME, 1200, ShopFullSync);
        }

        /// <summary>
        /// 创建券批次明细的下载任务加锁
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task CreateDownloadTaskLock()
        {
            await TaskLockRedis.GetInstance.JobLock(KEY_CREATEDOWNLOADTASK_NAME, 600, CreateDownloadTask);
        }

        /// <summary>
        /// 券模板过期生成退单加锁
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task OverdueLock()
        {
            await TaskLockRedis.GetInstance.JobLock(KEY_OVERDUE_NAME, 600, Overdue);
        }

        /// <summary>
        /// 券模板过期生成退单
        /// </summary>
        /// <returns></returns>
        private async System.Threading.Tasks.Task Overdue()
        {
            var executingIdList = await ruleRepo.GetListExecuting();
            if (executingIdList.Count <= 0)
            {
                return;
            }
            foreach (var id in executingIdList)
            {
                //查询一个执行中的将退的状态改成退还中
                var rule = await ruleRepo.FindOneExecutingAndUpdateOnReturn(id);
                if (rule == null)
                {
                    break;
                }
                var occupyOrders = await occupyRepo.GetOccupyOrder(rule.RuleNo);
                //查询占用总量与微信券批次总额度是否一致，不一致重新生成一笔占用/退还单
                var occupyAmount = occupyOrders.Where(x => x.OccupyType == OccupyType.Occupy).Sum(x => x.ChangeAmount);
                var returnAmount = occupyOrders.Where(x => x.OccupyType == OccupyType.Return).Sum(x => x.ChangeAmount);
                if (rule.MaxAmount != (occupyAmount - returnAmount))
                {
                    var amount = rule.MaxAmount - (occupyAmount - returnAmount);
                    var occupyType = amount > 0 ? OccupyType.Occupy : OccupyType.Return;
                    await CreateOccupyOrder(rule, 0, amount, occupyType);
                    await errorLogRepo.InsertBusinessLogAsync("Mc.Coupon.Weixin.Task.Service.CardVocherRule.CardVocherRuleService.Overdue",
                                "券模板退还失败，当前占用金额与券模板总金额不符，已重新创建相应的占用单，待次日重新执行退单操作",
                                string.Empty,
                                JsonConvert.SerializeObject(new { rule.ID, StockID = rule.RuleNo }),
                                ErrorLogBusinessType.StockOverdueReturn);
                    //还原为上一个状态
                    await ruleRepo.UpdateOverDueStatus(rule.ID, ExecuteStatus.Executing);
                    continue;
                }

                //查询是否有未成功的占用单
                var occupyCount = occupyOrders.Count(x => x.OccupyStatus == OccupyStatus.None || x.OccupyStatus == OccupyStatus.Failed);
                if (occupyCount > 0)
                {
                    await errorLogRepo.InsertBusinessLogAsync("Mc.Coupon.Weixin.Task.Service.CardVocherRule.CardVocherRuleService.Overdue",
                        "券模板退还占用失败，当前存在未成功的占用单",
                        string.Empty,
                        JsonConvert.SerializeObject(new { rule.ID, StockID = rule.RuleNo }),
                        ErrorLogBusinessType.StockOverdueReturn);
                    //还原为上一个状态
                    await ruleRepo.UpdateOverDueStatus(rule.ID, ExecuteStatus.Executing);
                    continue;
                }
                long changeCount = 0;
                long changeAmount = 0;
                if (rule.DistributedCoupons == 0)
                {
                    changeCount = rule.StoreCount;
                    changeAmount = rule.MaxAmount;
                }
                else
                {
                    var downloadTasks = await downloadRepo.GetNewTwoTask(rule.RuleNo);
                    if (downloadTasks.Any(x => x.TaskStatus == DownloadTaskStatus.Initial ||
                    x.TaskStatus == DownloadTaskStatus.Downloading ||
                    x.TaskStatus == DownloadTaskStatus.DownLoadFaild))
                    {
                        //下载未成功不执行
                        await errorLogRepo.InsertBusinessLogAsync("Mc.Coupon.Weixin.Task.Service.CardVocherRule.CardVocherRuleService.Overdue",
                                "券批次退还占用失败，当前存在未成功的下载任务",
                                string.Empty,
                                JsonConvert.SerializeObject(new { rule.ID, StockID = rule.RuleNo }),
                                ErrorLogBusinessType.StockOverdueReturn);
                        //还原为上一个状态
                        await ruleRepo.UpdateOverDueStatus(rule.ID, ExecuteStatus.Executing);
                        continue;
                    }
                    //统计明细表的数据，算出使用的金额
                    var paytask = downloadTasks.FirstOrDefault(x => x.TaskType == DownloadTaskType.StockUseFlow);
                    var refundTask = downloadTasks.FirstOrDefault(x => x.TaskType == DownloadTaskType.StockRefundFlow);
                    if (paytask == null || refundTask == null)
                    {
                        //下载的的任务类型异常
                        await errorLogRepo.InsertBusinessLogAsync("Mc.Coupon.Weixin.Task.Service.CardVocherRule.CardVocherRuleService.Overdue",
                            "券批次退还占用失败，最新的两笔下载的任务类型有误，没有核销下载或者退款下载",
                            string.Empty,
                            JsonConvert.SerializeObject(new { rule.ID, StockID = rule.RuleNo }),
                            ErrorLogBusinessType.StockOverdueReturn);
                        //还原为上一个状态
                        await ruleRepo.UpdateOverDueStatus(rule.ID, ExecuteStatus.Executing);
                        continue;
                    }
                    changeCount = rule.StoreCount - paytask.CouponCount + refundTask.CouponCount;
                    changeAmount = rule.MaxAmount - paytask.Amount + refundTask.Amount;
                }
                if (await CreateOccupyOrder(rule, changeCount, changeAmount, OccupyType.Return))
                {
                    //成功更新状态
                    await ruleRepo.UpdateOverDueStatus(rule.ID, ExecuteStatus.ExecuteSuccess);
                }
                else
                {   //失败还原为上一个状态
                    await ruleRepo.UpdateOverDueStatus(rule.ID, ExecuteStatus.Executing);
                }
            }
        }



        /// <summary>
        /// 券模板数据全量同步
        /// </summary>
        /// <returns></returns>
        private async System.Threading.Tasks.Task StockFullSync()
        {
            //全量同步批次
            await WebApi.Client.V1.WxCouponAPIClient.GetInstance.AsyncStockList(new WebApi.ContractModel.V1.Stocks.AsyncStocksParam { });
        }

        /// <summary>
        /// 核销商户数据全量同步
        /// </summary>
        /// <returns></returns>
        private async System.Threading.Tasks.Task ShopFullSync()
        {
            await WebApi.Client.V1.WxCouponAPIClient.GetInstance.AsyncStockJoinShop(new WebApi.ContractModel.V1.Stocks.AsyncStockJoinShopParam { });
        }

        ///// <summary>
        ///// 券规则同步
        ///// </summary>
        ///// <returns></returns>
        //public static async System.Threading.Tasks.Task StockAsync()
        //{
        //    //全量同步批次
        //    await WebApi.Client.V1.WxCouponAPIClient.GetInstance.AsyncStockList(new WebApi.ContractModel.V1.Stocks.AsyncStocksParam
        //    {
        //    });
        //    Console.WriteLine("批次同步完成");
        //    //全量同步商户
        //    await WebApi.Client.V1.WxCouponAPIClient.GetInstance.AsyncStockJoinShop(new WebApi.ContractModel.V1.Stocks.AsyncStockJoinShopParam
        //    {

        //    });
        //    Console.WriteLine("商户同步完成");
        //}

        /// <summary>
        /// 创建券批次明细的下载任务
        /// </summary>
        /// <returns></returns>
        private async System.Threading.Tasks.Task CreateDownloadTask()
        {
            //定义过期时间为前一天的凌晨零点
            var overdueTime = DateTime.Now.AddDays(-1).Date;
            var overdueCount = await ruleRepo.GetOverDueCount(overdueTime);
            if (overdueCount <= 0)
            {
                return;
            }
            var idList = await ruleRepo.GetOverDueIdList(overdueTime);
            if (idList.Count <= 0)
            {
                return;
            }
            foreach (var id in idList)
            {
                var rule = await ruleRepo.FindOneOverDueAndUpdateExecuting(id);
                //查无数据或者已发券数量为0  不必下载文件
                if (rule == null)
                {
                    continue;
                }
                if (rule.DistributedCoupons == 0)
                {
                    continue;
                }
                try
                {
                    #region 创建批次明细文件的下载任务
                    //创建核销明细的下载任务
                    await downloadRepo.InsertAsync(new DownloadDetail
                    {
                        MallID = rule.MallID,
                        StockId = rule.RuleNo,
                        TaskType = DownloadTaskType.StockUseFlow
                    });
                    //创建退款明细的下载任务
                    await downloadRepo.InsertAsync(new DownloadDetail
                    {
                        MallID = rule.MallID,
                        StockId = rule.RuleNo,
                        TaskType = DownloadTaskType.StockRefundFlow
                    });
                    #endregion
                }
                catch (Exception ex)
                {
                    //更新为初始状态
                    await ruleRepo.UpdateOverDueStatus(rule.ID, ExecuteStatus.None);
                    await errorLogRepo.InsertExceptionLogAsync("Mc.Coupon.Weixin.Task.Service.CardVocherRule.CardVocherRuleService.Overdue",
                        "券模板过期生成下载任务出错", ex,
                        JsonConvert.SerializeObject(new { rule.ID, StockID = rule.RuleNo }));
                }
            }
        }

        private static async System.Threading.Tasks.Task<bool> CreateOccupyOrder(CardVoucherRule rule, long changeCount, long changeAmount, OccupyType type)
        {
            try
            {
                await occupyRepo.InsertAsync(new OccupyOrder
                {
                    MallID = rule.MallID,
                    OrderNo = IdBuilder.CreateOrderId(rule.RuleNo),
                    Rule_Id = rule.ID,
                    RuleID = rule.RuleID,
                    RuleNo = rule.RuleNo,
                    RuleName = rule.RuleName,
                    ChangeAmount = Math.Abs(changeAmount),
                    CouponAmount = Math.Abs(rule.CouponAmount),
                    ChangeCount = changeCount,
                    CreateTime = DateTime.Now,
                    OccupyStatus = OccupyStatus.None,
                    OccupyType = type,
                    Creator = "Task",
                    CreatorID = 0,
                    UpdateTime = DateTime.Now,
                    Updator = "Task",
                    UpdatorID = 0,
                    IsLatestOrder = true
                });
                return true;
            }
            catch (Exception ex)
            {
                await errorLogRepo.InsertExceptionLogAsync("Mc.Coupon.Weixin.Task.Service.CardVocherRule.CardVocherRuleService.Overdue",
                            "券模板过期退生成清结算订单出错",
                            ex,
                            JsonConvert.SerializeObject(new { rule.ID, StockID = rule.RuleNo, changeCount, changeAmount, Type = type.ToString() }));
                return false;
            }
        }



        #region 更新最近在微信新建的券
        /// <summary>
        /// 更新最近在微信新建的券
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task AsyncStockByRecently()
        {
            await WebApi.Client.V1.WxCouponAPIClient.GetInstance.AsyncStockByRecently();
        }
        #endregion

        #region 更新指定商场的所有未停止的券模板
        /// <summary>
        /// 更新指定商场的所有未停止的券模板
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task AsyncStockByMall()
        {
            #region 获取一条指定的任务
            MallRuleAsyncTask task = await mallRuleAsyncRepoAsync.GetWait(3);
            if (task == null)
            {
                return;
            }
            #endregion

            await WebApi.Client.V1.WxCouponAPIClient.GetInstance.AsyncStockByMall(new WebApi.ContractModel.V1.Stocks.AsyncStockByMallParam()
            {
                MallID = task.MallID
            });

            //将任务置为完成
            await mallRuleAsyncRepoAsync.Finish(task.ID);
        }
        #endregion
    }
}