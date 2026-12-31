using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;
using Quartz;

namespace Mc.PayCenter.JobService
{
    /// <summary>
    /// 渠道商户状态更新任务
    /// </summary>
    [DisallowConcurrentExecution]
    public class ChannelMerchantStateRenewTaskJob : DistributeJob
    {

        readonly IChannelMerchantStateRenewTaskRepository _taskRepository;


        readonly IShopPayAccountService _shopPayAccountService;

        readonly IJdaShopApplyMentsInfoRepository _jdaApplyMentInfoRep;

        readonly IJdaShopApplyMentOrderRepository _jdaApplyMentOrderRep;

        readonly IJdaShopApplyMentOrderStateRepository _jdaOrderStateInfoRep;

        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;

        public ChannelMerchantStateRenewTaskJob()
        {
            var _services = GlobalAppContext.ServicesCollection;
            services = _services;
            _taskRepository = ObjectFactory.GetInstance<IChannelMerchantStateRenewTaskRepository>(_services);

            _shopPayAccountService = ObjectFactory.GetInstance<IShopPayAccountService>(_services);

            _jdaApplyMentInfoRep = ObjectFactory.GetInstance<IJdaShopApplyMentsInfoRepository>(_services);

            _jdaApplyMentOrderRep = ObjectFactory.GetInstance<IJdaShopApplyMentOrderRepository>(_services);

            _jdaOrderStateInfoRep = ObjectFactory.GetInstance<IJdaShopApplyMentOrderStateRepository>(_services);
        }

        /// <summary>
        /// 执行失败重试次数
        /// </summary>
        readonly int _retryCount = 1;
        static Log _log = new Log(nameof(ChannelMerchantStateRenewTaskJob));
        const int TaskLimit = 10;
        static bool _running = false;

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                var list = await _taskRepository.GetPreTasks(TaskLimit);
                if (list.Any())
                {
                    Task.WaitAll(list.Select(DoWork).ToArray());
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            finally
            {
                _running = false;
            }
        }

        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        async Task DoWork(ChannelMerchantStateRenewTask task)
        {
            task.ExecuteInTime = DateTime.Now;

            try
            {
                var jdaOrderList = await _jdaApplyMentOrderRep.GetAllApplyMentOrderList(ApplyChannelType.JdaWhiteBill);

                if (jdaOrderList != null && jdaOrderList.Count > 0)
                {
                    ApplyChannelType applyChannel;

                    //判断是否增开查询
                    bool isAddtionApplyQuery = false;
                    //是否包含增开渠道
                    bool isIncludeAddtionApply = false;

                    foreach (var applyOrder in jdaOrderList)
                    {
                        applyChannel = ApplyChannelType.None;
                        isAddtionApplyQuery = false;

                        //判断该进件工单是否包含增开渠道
                        isIncludeAddtionApply = false;
                        if (applyOrder.AddtionalChannels != null && applyOrder.AddtionalChannels.Count > 0)
                        {
                            isIncludeAddtionApply = true;
                        }
                        try
                        {
                            var notAllowQueryStateList = new JdAVerifyState[] { JdAVerifyState.None, JdAVerifyState.WaitApply, JdAVerifyState.Pass };
                            //区分进件工单渠道
                            if (!notAllowQueryStateList.Contains(applyOrder.WhiteBillVerifyState))
                            {
                                applyChannel = ApplyChannelType.JdaWhiteBill;

                                if (isIncludeAddtionApply && applyOrder.AddtionalApplyChannels.Contains(applyChannel))
                                {
                                    isAddtionApplyQuery = true;
                                }
                            }
                            else if ( applyOrder.HeLiQrVerifyState.HasValue && !notAllowQueryStateList.Contains(applyOrder.HeLiQrVerifyState.Value))
                            {
                                applyChannel = ApplyChannelType.JdaHeLiQrPay;
                                if (isIncludeAddtionApply && applyOrder.AddtionalApplyChannels.Contains(applyChannel))
                                {
                                    isAddtionApplyQuery = true;
                                }
                            }
                            else if (applyOrder.HeLiPosVerifyState.HasValue &&!notAllowQueryStateList.Contains(applyOrder.HeLiPosVerifyState.Value))
                            {
                                if (isIncludeAddtionApply && applyOrder.AddtionalApplyChannels.Contains(ApplyChannelType.JdaHeLiPosPay))
                                {
                                    applyChannel = ApplyChannelType.JdaHeLiPosPay;
                                    isAddtionApplyQuery = true;
                                }
                            }

                            if (ApplyChannelType.None == applyChannel)
                            {
                                continue;
                            }
                            //渠道未实现该方法，则终止本次查询，进行下次查询
                            IApplyProvider provider = ObjectFactory.GetInstance<IApplyProvider>(services,applyChannel);
                            if (provider == null)
                            {
                                continue;
                            }
                            //增开申请查询进件状态
                            if (isAddtionApplyQuery)
                            {
                                await provider.QueryAddtionalProductApplyState(applyOrder.ShopAccountId, applyOrder.MallId, applyChannel);
                            }
                            else
                            {
                                var response = await provider.QueryApplyState(applyOrder.ShopAccountId, applyOrder.MallId, applyChannel);
                            }
                        }
                        catch (Exception ex)
                        {

                            _log.Info("进件工单更新异常进件商户号：{0}，异常原因:{1}:", applyOrder.ChannelOrderId, ex);
                        }
                    }

                    task.Desc = "执行成功";
                }
                else
                {
                    task.Desc = "执行成功，没有进件工单:";
                }

                task.Status = ChannelMerchantRenewStatus.Success;
                task.ExecuteEndTime = DateTime.Now;

                await _taskRepository.ExecuteInsertOrUpdateAsync(task, false);
            }
            catch (Exception ex)
            {
                task.RetryCount++;

                _log.Info("更新渠道进件商户状态任务异常：{0}", ex);
                //失败重试次数
                if (task.RetryCount >= _retryCount)
                {
                    task.Status = ChannelMerchantRenewStatus.Failure;
                }
                task.FailReason = ex.Message;
                task.ExecuteEndTime = DateTime.Now;
                task.Desc = "执行异常";
                await _taskRepository.ExecuteInsertOrUpdateAsync(task, false);
            }
        }


        /// <summary>
        /// 获取京东聚合进件商户状态
        /// </summary>
        /// <param name="declareStatus"></param>
        /// <returns></returns>
        private MerchantState GetJdaMerchantState(string declareStatus)
        {
            try
            {
                MerchantState status = (MerchantState)System.Enum.Parse(typeof(MerchantState), declareStatus);

                return status;
            }
            catch
            {
                return MerchantState.JdAuditing;
            }
        }
    }
}
