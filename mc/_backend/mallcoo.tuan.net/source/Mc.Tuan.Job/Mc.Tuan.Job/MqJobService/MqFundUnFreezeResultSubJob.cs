using Mc.Tuan.Job.core;
using Mc.Tuan.Job.MqJobService.Contract;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using Mc.Tuan.Util.MQ;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace Mc.Tuan.Job.MqJobService
{
    /// <summary>
    /// 资金解冻结果消息队列
    /// </summary>
    [DependencyIoc(typeof(MqFundUnFreezeResultSubJob))]
    public class MqFundUnFreezeResultSubJob
    {

        private string QUNEUE_NAME = "pay.finish.profitsharing.result.notify.tuan";
        private string RouteKey = "1";
        private string Exchange = "pay.finish.profitsharing.result.notify";
        private Log _log = new Log(nameof(MqUseCouponSubJob));



        readonly IOrderRepository _repository;
        readonly IOrderExtendRepository _orderExtendRep;
        readonly ITuanRepository _tuanRep;
        readonly IOrderGoodsInfoRepository orderGoodsInfoRep;
        readonly IOrderItemRepository _orderItemRep;
        readonly ITuanShareDetailRepository _tuanShareDetailRepository;

        FixThreadPoolUtil fixThreadPoolUtil = new FixThreadPoolUtil(10, 1000);
        public MqFundUnFreezeResultSubJob()
        {
            _repository = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderRepository>();
            _orderExtendRep = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderExtendRepository>();
            _tuanRep = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanRepository>();
            orderGoodsInfoRep = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderGoodsInfoRepository>();
            _orderItemRep = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderItemRepository>();

            _tuanShareDetailRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanShareDetailRepository>();
        }

        private bool isRunning;
        /// <summary>
        /// 启动订阅
        /// </summary>
        public void Run()
        {
            isRunning = true;
            _log.Info("团购资金解冻任务开启，开始订阅支付中心完结分账任务");
            try
            {
                //订阅
                PayMQClient.Instance.MqClient.Subscribe(QUNEUE_NAME, Exchange, RouteKey, (mqconsume) =>
                {
                    fixThreadPoolUtil.AddQueue(() =>
                    {
                        TuanUnFreezingFundResultNotify(mqconsume);
                    });
                    return true;
                });
            }
            catch (Exception ex)
            {
                _log.Error("团购资金解冻任务，订阅支付中心完结分账结果任务异常{0}:", ex);
            }

            _log.Info("团购资金解冻任务开启正常");
        }


        /// <summary>
        /// 停止订阅
        /// </summary>
        public void Stop()
        {
            _log.Info("团购资金解冻任务，订阅支付中心分账结果任务停止");
            if (PayMQClient.Instance.MqClient.Available)
            {
                _log.Info("团购资金解冻任务，订阅支付中心分账结果任务关闭Available");
                PayMQClient.Instance.MqClient.Dispose();
                isRunning = false;
            }
        }


        //完结分账结果通知
        private bool TuanUnFreezingFundResultNotify(string mqconsume)
        {
            try
            {
                if (!isRunning)
                {
                    return false;
                }
                var notifyData = JsonConvert.DeserializeObject<PayFinishOrderSharingResultNotify>(mqconsume);
                //资金解冻结果
                if (notifyData != null && notifyData.PayTargetId == 1)
                {
                    return UnFreezingFundResultProcessEvent(notifyData).Result;
                }
            }
            catch (Exception ex)
            {
                _log.Error("团购资金解冻任务消费数据:{0}", mqconsume);
                _log.Error(ex);
                return true;
            }
            return true;
        }



        /// <summary>
        /// 资金解冻结果处理事件
        /// </summary>
        /// <param name="mqconsume"></param>
        /// <returns></returns>
        private async Task<bool> UnFreezingFundResultProcessEvent(PayFinishOrderSharingResultNotify mqconsumeNotify)
        {
            if (mqconsumeNotify == null || string.IsNullOrEmpty(mqconsumeNotify.OrderNo) || mqconsumeNotify.MallId <= 0 || mqconsumeNotify.FinishSharingStatus != 3)
            {
                return true;
            }
            //获取订单扩展表
            var orderExtend = await _orderExtendRep.GetById(mqconsumeNotify.OrderNo);
            //如果已经解冻，则终结
            if (orderExtend == null || orderExtend.EnableShareProfit == false || orderExtend.FreezeStatus== Enum.FundFreezeStatus.UnFreezed)
            {
                return true;
            }

            //变更完结分账状态
            orderExtend.FreezeStatus = Enum.FundFreezeStatus.UnFreezed;
            DateTime finishShareTime = DateTime.Now;
            DateTime.TryParse(mqconsumeNotify.FinishSharingTime, out finishShareTime);
            orderExtend.FinishShareTime = finishShareTime;
            await _orderExtendRep.UpdateUnFreezeSuccessInfo(orderExtend);

            return true;
        }
    }
}
