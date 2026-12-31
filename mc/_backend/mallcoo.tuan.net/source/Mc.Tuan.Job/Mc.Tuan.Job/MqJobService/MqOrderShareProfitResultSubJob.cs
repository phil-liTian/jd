using Mc.Tuan.Entity;
using Mc.Tuan.Entity.Tuan;
using Mc.Tuan.Enum;
using Mc.Tuan.Job.core;
using Mc.Tuan.Job.MqJobService.Contract;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.TaskLib;
using Mc.Tuan.Util;
using Mc.Tuan.Util.MQ;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System.Collections;

namespace Mc.Tuan.Job.MqJobService
{
    [DependencyIoc(typeof(MqOrderShareProfitResultSubJob))]
    public class MqOrderShareProfitResultSubJob
    {

        private string QUNEUE_NAME = "pay.profitsharing.result.notify.tuan";
        private string RouteKey = "1";
        private string Exchange = "pay.profitsharing.result.notify";
        private Log _log = new Log(nameof(MqUseCouponSubJob));


        ITuanShareOrderRepository _tuanShareOrderRepository;
        readonly IOrderRepository _repository;
        readonly IOrderExtendRepository _orderExtendRep;
        readonly ITuanRepository _tuanRep;
        readonly IOrderGoodsInfoRepository orderGoodsInfoRep;
        readonly IOrderItemRepository _orderItemRep;

        ITuanShareDetailRepository _tuanShareDetailRepository = null;

        TaskCenter _taskCenter = null;

        FixThreadPoolUtil fixThreadPoolUtil = new FixThreadPoolUtil(10, 1000);
        public MqOrderShareProfitResultSubJob()
        {
            _repository = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderRepository>();
            _orderExtendRep = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderExtendRepository>();
            _tuanRep = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanRepository>();
            orderGoodsInfoRep = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderGoodsInfoRepository>();
            _orderItemRep = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderItemRepository>();

            _tuanShareDetailRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanShareDetailRepository>();

            _tuanShareOrderRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanShareOrderRepository>();
            _taskCenter = GlobalAppContext.ServiceProvider.GetRequiredService<TaskCenter>();
        }

        private bool isRunning;
        /// <summary>
        /// 启动订阅
        /// </summary>
        public void Run()
        {
            isRunning = true;
            _log.Info("团购分账结果任务开启，开始订阅支付中心分账结果队列");
            try
            {
                //订阅
                PayMQClient.Instance.MqClient.Subscribe(QUNEUE_NAME, Exchange, RouteKey, (mqconsume) =>
                {
                    fixThreadPoolUtil.AddQueue(() =>
                    {
                        TuanProfitSharingResultNotify(mqconsume);
                    });
                    return true;
                });
            }
            catch (Exception ex)
            {
                _log.Error("订阅支付中心分账结果任务异常{0}:", ex);
            }

            _log.Info("团购分账结果任务，订阅支付中心分账结果开启正常");
        }


        /// <summary>
        /// 停止订阅
        /// </summary>
        public void Stop()
        {
            _log.Info("团购分账结果任务停止");
            if (PayMQClient.Instance.MqClient.Available)
            {
                _log.Info("团购分账结果任务关闭Available");
                PayMQClient.Instance.MqClient.Dispose();
                isRunning = false;
            }
        }


        //分账结果通知
        private bool TuanProfitSharingResultNotify(string mqconsume)
        {
            try
            {
                if (!isRunning)
                {
                    return false;
                }
                var nofityData = JsonConvert.DeserializeObject<PayOrderSharingResultNotify>(mqconsume);
                //卡券核销
                if (nofityData != null && nofityData.PayTargetId == 1)
                {
                    //_log.Info("卡券核销任务:{0}", mqconsume);
                    return ProfitSharingResultProcessEvent(nofityData).Result;
                }
            }
            catch (Exception ex)
            {
                _log.Error("支付中心分账结果消费数据:{0}", mqconsume);
                _log.Error(ex);
                return true;
            }
            return true;
        }



        /// <summary>
        /// 分账结果处理事件
        /// </summary>
        /// <param name="mqconsume"></param>
        /// <returns></returns>
        private async Task<bool> ProfitSharingResultProcessEvent(PayOrderSharingResultNotify mqconsume)
        {

            if (mqconsume == null || string.IsNullOrEmpty(mqconsume.ShareOrderNo) || mqconsume.MallId <= 0)
            {
                return true;
            }

            var shareOrder = await _tuanShareOrderRepository.GetByShareOrderId(mqconsume.ShareOrderNo);
            if (shareOrder == null || shareOrder.ShareStatus == TuanShareStatus.Success)
            {
                return true;
            }

            shareOrder.ShareStatus = TuanShareStatus.Success;
            shareOrder.PayShareFlowId = mqconsume.PayShareFlowId;
            shareOrder.ChannelShareOrderId=mqconsume?.ChannelShareOrderId;
            DateTime shareSuccessTime = DateTime.Now;
            if (!string.IsNullOrEmpty(mqconsume.ShareCompletedTime) && DateTime.TryParse(mqconsume.ShareCompletedTime, out shareSuccessTime))
            {
                shareOrder.ShareSuccessTime = shareSuccessTime;
            }
            await _tuanShareOrderRepository.InsertOrUpdate(shareOrder);
            //设置分账状态
            await _orderExtendRep.UpdateOrderShareStatus(shareOrder.TuanOrderId, TuanShareStatus.PartialShared);

            if (shareOrder.ShareType != TuanShareType.Commission)
            {
                TuanShareDetail tuanShareDetail = await _tuanShareDetailRepository.GetByTuanShareOrderIdAsync(mqconsume.MallId, mqconsume.ShareOrderNo);
                if (tuanShareDetail != null && tuanShareDetail.ShareStatus != Enum.TuanShareStatus.Success)
                {
                    tuanShareDetail.ShareStatus = TuanShareStatus.Success;
                    tuanShareDetail.ShareSuccessTime = shareSuccessTime;
                    tuanShareDetail.ChannelShareOrderId = mqconsume?.ChannelShareOrderId;
                    tuanShareDetail.WithdrawStatus = TuanWithdrawStatus.Withdrawable;
                    await _tuanShareDetailRepository.InsertOrUpdateAsync(tuanShareDetail);
                }
            }

            try
            {
                Hashtable context = new Hashtable();
                context.Add("orderid", mqconsume.OrderNo);

                //创建分账明细券使用状态查询任务
                _taskCenter.CreateTask(new TaskInfo
                {
                    Id = mqconsume.ShareOrderNo,
                    Key = TaskConstant.OrderShareDetailCouponStatusTaskKey,
                    Context = context,
                    CustomRunTime = DateTime.Now.AddSeconds(10),
                    IsNeedGuid = true,
                });
            }
            catch{}
            return true;
        }
    }
}
