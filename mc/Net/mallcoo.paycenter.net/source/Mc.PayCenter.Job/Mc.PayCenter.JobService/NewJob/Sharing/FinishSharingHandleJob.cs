using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Bson.Serialization;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 分账完结处理任务
    /// </summary>
    [DependencyIoc(typeof(FinishSharingHandleJob))]
    public class FinishSharingHandleJob : JobBase<FinishSharingHandleTask>
    {


        //完结分账处理任务
        private readonly IFinishSharingHandleTaskRepository _taskRepository;

        private readonly IShopMallPayChannelConfigRepository _mallShopPayChannelConfigRep;

        private readonly IPayOrderExtendRepository _payOrderExtendRepository;

        private readonly IShopAccountRepository _shopAccountRepository;

        private readonly IFundOverseaPayOrderFillTaskRepository  _fundOverseaPayOrderFillTaskRep;
        


        public FinishSharingHandleJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 1, 200, 20)
        {
            _taskRepository = ObjectFactory.GetInstance<IFinishSharingHandleTaskRepository>(_services);
            _mallShopPayChannelConfigRep = ObjectFactory.GetInstance<IShopMallPayChannelConfigRepository>(_services);
            _payOrderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _shopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);
            _fundOverseaPayOrderFillTaskRep = ObjectFactory.GetInstance<IFundOverseaPayOrderFillTaskRepository>(_services);
        }



        protected override async Task<FinishSharingHandleTask> GetJobTask(int secons)
        {
            return await _taskRepository.GetOneTask(secons);
        }

        protected override async Task RemoveTask(FinishSharingHandleTask task)
        {
            await _taskRepository.Remove(task.ID);
        }

        protected override async Task<bool> RunTask(FinishSharingHandleTask task, CancellationTokenSource token)
        {
            task.ErrMsg = "";
            //获取支付单扩展表
            var payOrderExtend = await _payOrderExtendRepository.GetAsync(task.PayOrderId);
            try
            {

                if (payOrderExtend!=null && payOrderExtend.SharingExtend!=null)
                {
                    //取商场收款账号信息
                    string mallConfigId = $"{task.MallId}_{(int)ApplyCategories.WxBusiness}";
                    var wxNewPayConfig = await _mallShopPayChannelConfigRep.GetAsync(mallConfigId);
                    WxPayNewBaseExt wxPayNewExt = BsonSerializer.Deserialize<WxPayNewBaseExt>(wxNewPayConfig.Extend);
                    //开通资金出境
                    if (wxPayNewExt != null && wxPayNewExt.FundOverSeaEnabled)
                    {
                        //获取商户支付账号
                        var shopAccount = await _shopAccountRepository.GetAccountByShopId(payOrderExtend.SharingExtend.MchId, payOrderExtend.SharingExtend.ShopId);
                        if (shopAccount != null && shopAccount.PayBusinessStatus == PayBusinessStatus.Normal && shopAccount.ShopID <= 0)
                        {
                            if (wxPayNewExt.ShopIds.Contains(shopAccount.ShopID))
                            {
                                // 转换成任务
                                FundOverseaPayOrderFillTask fillTask = new FundOverseaPayOrderFillTask()
                                {
                                    ID = task.ID,
                                    CreateTime = DateTime.Now,
                                    Interval = 10,
                                    MallId = task.MallId,
                                    NextExeTime = DateTime.Now.AddSeconds(10),
                                };
                                await _fundOverseaPayOrderFillTaskRep.InsertAsync(fillTask);
                            }
                            task.ErrMsg += ResponseCode.ShopNotSetFundOversea.Description();
                        }
                        else
                        {
                            task.ErrMsg += ResponseCode.ShopAccountIsNotExist.Description();
                       
                        }
                    }
                    else
                    {
                        task.ErrMsg += ResponseCode.NotAllowFundOversea.Description();
                    }

                    await IncreaCompensateTaskCount(task);
                }
            }
            catch (Exception ex)
            {
                _log.Error($"自动解冻业务：{task.ID},错误：{ex}");
            }
            return true;
        }

        protected override Task UnLockTask(FinishSharingHandleTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }



        /// <summary>
        /// 添加补偿重试次数
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task IncreaCompensateTaskCount(FinishSharingHandleTask task)
        {
            try
            {
                task.RetryCount++;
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
