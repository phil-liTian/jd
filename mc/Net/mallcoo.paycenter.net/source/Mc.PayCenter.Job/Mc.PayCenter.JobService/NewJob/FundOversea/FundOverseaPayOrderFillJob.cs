using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Bson.Serialization;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 资金出境单填充任务
    /// </summary>
    [DependencyIoc(typeof(FundOverseaPayOrderFillJob))]
    public class FundOverseaPayOrderFillJob : JobBase<FundOverseaPayOrderFillTask>
    {
        //完结分账处理任务
        private readonly IFundOverseaPayOrderFillTaskRepository _taskRepository;

        private readonly IFundOverseaPayOrderRepository _fundOverseaPayOrderRep;
        //完结分账相关
        protected readonly IFinishSharingOrderRepository _finishSharingOrderRepository;
        private readonly IShopAccountRepository _shopAccountRepository;


        //资金出境金额查询任务
        private readonly IFundOverseaAmountQueryTaskRepository _fundOverseaAmountQueryTaskRep;

        private readonly IShopMallPayChannelConfigRepository _mallShopPayChannelConfigRep;

        public FundOverseaPayOrderFillJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 1, 200, 20)
        {
            _taskRepository = ObjectFactory.GetInstance<IFundOverseaPayOrderFillTaskRepository>(_services);

            _shopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);
            _fundOverseaPayOrderRep = ObjectFactory.GetInstance<IFundOverseaPayOrderRepository>(_services);
            _finishSharingOrderRepository = ObjectFactory.GetInstance<IFinishSharingOrderRepository>(_services);

            _mallShopPayChannelConfigRep = ObjectFactory.GetInstance<IShopMallPayChannelConfigRepository>(_services);

            _fundOverseaAmountQueryTaskRep = ObjectFactory.GetInstance<IFundOverseaAmountQueryTaskRepository>(_services);
        }


        protected override async Task<FundOverseaPayOrderFillTask> GetJobTask(int secons)
        {
            return await _taskRepository.GetOneTask(secons);
        }

        protected override async Task RemoveTask(FundOverseaPayOrderFillTask task)
        {
            await _taskRepository.Remove(task.ID);
        }

        protected override async Task<bool> RunTask(FundOverseaPayOrderFillTask task, CancellationTokenSource token)
        {
            try
            {
                var finishShareOrder = await _finishSharingOrderRepository.GetOrderByPayOrderId(task.ID);
                if (finishShareOrder.SharingStatus != SharingStatus.FINISHED)
                {
                    task.ErrMsg = "状态不正确";
                    await IncreaCompensateTaskCount(task);
                    return true;
                }
                //取商场收款账号信息
                string mallConfigId = $"{task.MallId}_{(int)ApplyCategories.WxBusiness}";
                var wxNewPayConfig = await _mallShopPayChannelConfigRep.GetAsync(mallConfigId);
                WxPayNewBaseExt wxPayNewExt = BsonSerializer.Deserialize<WxPayNewBaseExt>(wxNewPayConfig.Extend);
                var fundOverseaPayOrders = await _fundOverseaPayOrderRep.GetByPayOrderId(task.MallId, task.ID);
                if (fundOverseaPayOrders != null && fundOverseaPayOrders.Count > 0)
                {
                    foreach (var fundOverseaPayOrder in fundOverseaPayOrders)
                    {
                        //获取商户支付账号
                        var shopAccount = await _shopAccountRepository.GetShopAccountById(fundOverseaPayOrder.MchId);

                        if (wxPayNewExt != null && wxPayNewExt.FundOverSeaEnabled && wxPayNewExt.ShopIds.Contains(shopAccount.ShopID))
                        {
                            fundOverseaPayOrder.FinishSharingStatus = SharingStatus.FINISHED;
                            fundOverseaPayOrder.FinishSharingTime = finishShareOrder.FinishSharingTime;
                            fundOverseaPayOrder.UpdateTime = DateTime.Now;
                            fundOverseaPayOrder.RefundExpireTime = DateTime.Now.AddDays(wxPayNewExt.RefundPeriod);
                            await _fundOverseaPayOrderRep.FillFinishSharingStatus(fundOverseaPayOrder);
                        }
                    }
                }
                else
                {
                    await IncreaCompensateTaskCount(task);
                }
            }
            catch (Exception ex)
            {
                _log.Error($"资金出境单填充任务：{task.ID},错误：{ex}");
            }
            return true;
        }

        protected override Task UnLockTask(FundOverseaPayOrderFillTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }



        /// <summary>
        /// 添加补偿重试次数
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task IncreaCompensateTaskCount(FundOverseaPayOrderFillTask task)
        {
            try
            {
                task.Interval *= 2;
                task.RetryCount++;
                if (task.Interval > 3600)
                    task.Interval = 3600;
                task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
                await _taskRepository.InsertOrUpdateAsync(task);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }
    }
}
