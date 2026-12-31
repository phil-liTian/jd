using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;
using Quartz;

namespace Mc.PayCenter.JobService
{
    /// <summary>
    /// 京东更新进件工单状态任务
    /// </summary>
    public class JdaApplyMentOrderStateGetJob : DistributeJob
    {
        readonly Log _log;
        protected readonly IJdaShopApplyMentsInfoRepository _jdaApplyMentInfoRep;

        protected readonly IJdaShopAttachRecordRepository _jdaShopAttachRecordRep;

        protected IJdaShopApplyMentOrderRepository _jdaApplyMentOrderRep;


        readonly IApplyBusinessService _applyBusinessService;

        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;

        public JdaApplyMentOrderStateGetJob()
        {

            var _services = GlobalAppContext.ServicesCollection;
            _log = new Log(nameof(JdaApplyMentOrderStateGetJob));
            _jdaApplyMentInfoRep = ObjectFactory.GetInstance<IJdaShopApplyMentsInfoRepository>(_services);
            _jdaShopAttachRecordRep = ObjectFactory.GetInstance<IJdaShopAttachRecordRepository>(_services);
            _jdaApplyMentOrderRep = ObjectFactory.GetInstance<IJdaShopApplyMentOrderRepository>(_services);
            _applyBusinessService = ObjectFactory.GetInstance<IApplyBusinessService>(_services);
            services = _services;
        }

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            _log.Info("京东进件工单状态更新任务开启:" + DateTime.Now.ToString());
            try
            {

                //获取进件工单
                var jdaOrderList = await _jdaApplyMentOrderRep.GetUnFinishedOrderList();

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
                        if (applyOrder.AddtionalApplyChannels != null && applyOrder.AddtionalApplyChannels.Count > 0)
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
                            else if (applyOrder.HeLiQrVerifyState.HasValue && !notAllowQueryStateList.Contains(applyOrder.HeLiQrVerifyState.Value))
                            {
                                applyChannel = ApplyChannelType.JdaHeLiQrPay;
                                if (isIncludeAddtionApply && applyOrder.AddtionalApplyChannels.Contains(applyChannel))
                                {
                                    isAddtionApplyQuery = true;
                                }
                            }
                            else if (applyOrder.HeLiPosVerifyState.HasValue && !notAllowQueryStateList.Contains(applyOrder.HeLiPosVerifyState.Value))
                            {
                                if (isIncludeAddtionApply && applyOrder.AddtionalApplyChannels.Contains(ApplyChannelType.JdaHeLiPosPay))
                                {
                                    applyChannel = ApplyChannelType.JdaHeLiPosPay;
                                    isAddtionApplyQuery = true;
                                }
                            }

                            if (applyChannel == ApplyChannelType.None)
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
                }
                _log.Info("京东进件工单状态更新任务结束:{0}", DateTime.Now.ToString());
            }
            catch (Exception ex)
            {
                _log.Info("京东进件工单状态更新异常:{0}", ex);
            }
        }
    }
}
