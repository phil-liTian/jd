using Mc.CouponCenter.Enum;
using Mc.PayCenter.Enum.Std;
using Mc.Tuan.Entity;
using Mc.Tuan.Job.core;
using Mc.Tuan.Job.MqJobService.Contract;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.TaskLib;
using Mc.Tuan.Util;
using Mc.Tuan.Util.MQ;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace Mc.Tuan.Job.MqJobService
{
    [DependencyIoc(typeof(MqUseCouponSubJob))]
    public class MqUseCouponSubJob
    {


        private string QUNEUE_NAME = "Coupon.UseStatus.Tuan";
        private string RouteKey = "Coupon.UseStatus";
        private string Exchange = "Coupon.Notify";
        private Log _log = new Log(nameof(MqUseCouponSubJob));


        TaskCenter _taskCenter = null;
        readonly IOrderRepository _repository;
        readonly IOrderExtendRepository _orderExtendRep;
        readonly ITuanRepository _tuanRep;
        readonly IOrderGoodsInfoRepository orderGoodsInfoRep;
        readonly IOrderItemRepository _orderItemRep;

        ITuanShareDetailRepository _tuanShareDetailRepository = null;


        IGlobalConfigRepository _globalConfigRepository = null;
        FixThreadPoolUtil fixThreadPoolUtil = new FixThreadPoolUtil(10, 1000);
        public MqUseCouponSubJob()
        {
            _repository = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderRepository>();
            _orderExtendRep = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderExtendRepository>();
            _tuanRep = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanRepository>();
            orderGoodsInfoRep = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderGoodsInfoRepository>();
            _orderItemRep = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderItemRepository>();
            _tuanShareDetailRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanShareDetailRepository>();
            _globalConfigRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IGlobalConfigRepository>();

            _taskCenter = GlobalAppContext.ServiceProvider.GetRequiredService<TaskCenter>();
        }

        private bool isRunning;
        /// <summary>
        /// 启动订阅
        /// </summary>
        public void Run()
        {
            isRunning = true;
            _log.Info("订阅卡券核销任务开启");
            try
            {
                //订阅
                CouponMQClient.Instance.MqClient.Subscribe(QUNEUE_NAME, Exchange, RouteKey, (mqconsume) =>
                {
                    fixThreadPoolUtil.AddQueue(() =>
                    {
                        TuanCouponUseNotify(mqconsume);
                    });
                    return true;
                });
            }
            catch (Exception ex)
            {
                _log.Error("订阅用卡券核销任务异常{0}:", ex);
            }

            _log.Info("订阅卡券核销任务开启正常");
        }


        /// <summary>
        /// 停止订阅
        /// </summary>
        public void Stop()
        {
            _log.Info("订阅卡券核销任务停止");
            if (CouponMQClient.Instance.MqClient.Available)
            {
                _log.Info("订阅卡券核销任务关闭Available");
                CouponMQClient.Instance.MqClient.Dispose();
                isRunning = false;
            }
        }


        //团购卡券核销
        private bool TuanCouponUseNotify(string mqconsume)
        {
            try
            {
                if (!isRunning)
                {
                    return false;
                }
                var couponUseData = JsonConvert.DeserializeObject<CouponUseNotifyInfo>(mqconsume);
                //卡券核销
                if (couponUseData != null && couponUseData.ChannelEnumValue == CouponChangeChannelV2.Groupbuy && (couponUseData.Verification == VerificationType.MallVerification || couponUseData.Verification == VerificationType.ShopVerification))
                {
                    //_log.Info("卡券核销任务:{0}", mqconsume);
                    return UseCouponProcessEvent(couponUseData).Result;
                }
            }
            catch (Exception ex)
            {
                _log.Error("卡券核销任务消费数据:{0}", mqconsume);
                _log.Error(ex);
                return true;
            }
            return true;
        }



        /// <summary>
        /// 卡券核销
        /// </summary>
        /// <param name="mqconsume"></param>
        /// <returns></returns>
        private async Task<bool> UseCouponProcessEvent(CouponUseNotifyInfo mqconsume)
        {
            long tuanId = 0;

            if (mqconsume == null || string.IsNullOrEmpty(mqconsume.ThirdPartyID) || long.TryParse(mqconsume.ThirdPartyID, out tuanId) == false)
            {
                return true;
            }
            TuanOffer tuan = await _tuanRep.GetTuanAsync(tuanId);
            if (tuan == null || tuan.EnableShareProfit == false || string.IsNullOrEmpty(mqconsume.BussinessID) || string.IsNullOrEmpty(mqconsume.TraceID))
            {
                return true;
            }

            //获取支付订单项
            var orderItem = _orderItemRep.GetOrderItem(mqconsume.BussinessID);
            //获取支付订单扩展表
            var tuanOrderExtend = _orderExtendRep.GetByIdSync(orderItem.OrderId);
            if (tuanOrderExtend == null || !tuanOrderExtend.EnableShareProfit)
            {
                return true;
            }
            //获取支付订单
            var order = await _repository.GetOrderAsync(orderItem.OrderId);
            //判断是否商圈收付通,暂时只有商圈收付通支持分账，暂时这样判断
            //需要所有渠道都支持分账，2025-07-14，这里有个问题，如果是只用微信小程序支付，但不支持分账的话，应该把分账功能关闭
            //if (order == null || order.PayChannel != (int)PayChannel.WxBusinessCirclePay)
            //{
            //    return true;
            //}

            //获取券分账明细
            var shareDetail = _tuanShareDetailRepository.GetByIdSync(mqconsume.TraceID);
            if (shareDetail != null)
            {
                shareDetail.UseTime = mqconsume.OperatorTime;
                shareDetail.VerificationType = mqconsume.Verification == VerificationType.ShopVerification ? CouponVerificationType.ShopVerification : CouponVerificationType.MallVerification;
                shareDetail.CouponStatus = TuanCouponUseStatus.Used;
                shareDetail.UpdateTime = DateTime.Now;
                shareDetail.SharePayeeName = mqconsume.Verification == VerificationType.ShopVerification ? mqconsume.OperatorShopName : mqconsume.OperatorMallName;
                shareDetail.ShopId = mqconsume.Verification == VerificationType.ShopVerification ? mqconsume.OperatorShopID : 0;
                //变更
                _tuanShareDetailRepository.InsertOrUpdateSync(shareDetail);
                DateTime runTime = DateTime.Now.AddSeconds(5);

                int autoShareHours = 0;
                if (tuanOrderExtend.AutoShareHours > 0)
                {
                    autoShareHours = tuanOrderExtend.AutoShareHours;
                }

                bool isSuccess = true;
                //插入分账任务
                var TaskInfo = new TaskInfo
                {
                    Key = TaskConstant.OrderShareProfitTaskKey,
                    Id = shareDetail.ID,
                    CustomRunTime = runTime.AddHours(autoShareHours),
                };
                isSuccess = _taskCenter.CreateTask(TaskInfo);
                if (isSuccess)
                {
                    //券全部核销事件
                    var allShareDetailList = _tuanShareDetailRepository.GetListByTuanOrderIdSync(shareDetail.MallId, shareDetail.TuanOrderId, true);
                    if (allShareDetailList.All(p => p.CouponStatus == TuanCouponUseStatus.Used))
                    {
                        _taskCenter.CreateTask(new TaskInfo
                        {
                            Key = TaskConstant.CouponAllUseddOrderShareTaskKey,
                            Id = shareDetail.TuanOrderId,
                            IsNeedGuid=true,
                            CustomRunTime = runTime.AddHours(autoShareHours).AddMinutes(5)
                        });
                    }
                }
                return isSuccess;
            }
            return true;
        }

    }
}
