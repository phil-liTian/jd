using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.General.Respository;
using ShoppingMall.Task.OrderService.Model;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Task;
using ShoppingMall.Task.Repository.Tiktok;
using System;

namespace ShoppingMall.Task.OrderService.OrderCoupon
{
    /// <summary>
    /// 券核销通知订阅
    /// </summary>
    public class OrderCouponUseService
    {

        #region GetInstance
        private static Lazy<OrderCouponUseService> _lazy = new Lazy<OrderCouponUseService>(() => { return new OrderCouponUseService(); });
        public static OrderCouponUseService GetInstance => _lazy.Value;
        private OrderCouponUseService() { }
        #endregion

        #region 仓储
        CouponOrderDetailRepository couponOrderDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<CouponOrderDetailRepository>();

        DistributionOrderDetailRepository distributionOrderDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<DistributionOrderDetailRepository>();

        DistributionTradeRepository distributionTradeRep => MongoDB.Repository.RepositoryContainer.Resolve<DistributionTradeRepository>();
        DistributionReleaseTaskRepository distributionReleaseTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<DistributionReleaseTaskRepository>();

        private static OrderExpandRepository orderExpandRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderExpandRepository>();

        private static  CouponOrderThawTaskRepository couponOrderThawTaskRep=> MongoDB.Repository.RepositoryContainer.Resolve<CouponOrderThawTaskRepository>();

        private static TTVerifyStatusSyncTaskRepository tTVerifyStatusSyncTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<TTVerifyStatusSyncTaskRepository>();
        #endregion

        /// <summary>
        /// 卡券核销 MQ exchange 
        /// </summary>
        private readonly string _EXCHANGE = WebConfig.Coupon_Notify_MQ_Exchange;

        /// <summary>
        /// 电商核销 MQ queue 
        /// </summary>
        private readonly string _QUEUE = WebConfig.Coupon_Use_MQ_Queue;

        /// <summary>
        /// 订阅卡券核销 bindkey
        /// </summary>
        private readonly string _BINDKEY = WebConfig.Coupon_Use_MQ_RouteKey;

        private static bool isSubscribe = false;

        /// <summary>
        /// 券核销消息通知
        /// </summary>
        public void CouponUseSubscribe()
        {
            if (isSubscribe) {
                return;
            }
            isSubscribe = MQHelper.Subscribe<string>(_QUEUE, _BINDKEY, (x) =>
            {
                return Received(x);
            }, _EXCHANGE);

        }


        public bool Received(string str)
        {
            CouponUseNotifyBody m = null;
            try
            {
                m = JsonConvert.DeserializeObject<CouponUseNotifyBody>(str, new JsonSerializerSettings()
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError("OrderCouponUseService-接受订阅消息序列化错误："+str);
                return true;
            }
            //1、校验订阅数据
            if (m == null)
            {
                Loger.GetInstance.LogError("OrderCouponUseService-接受订阅消息为空");
                return true;
            }
            else if (string.IsNullOrEmpty(m.VCode))
            {
                Loger.GetInstance.LogError("OrderCouponUseService-接受订阅消息VCode为空");
                return true;
            }


            var traceId = Guid.NewGuid().ToString("n");
            Loger.GetInstance.LogInfo("OrderCouponUseService-接受订阅消息：" + JsonConvert.SerializeObject(m), traceId);

            //2、判断该券码是否存在与电商系统中
            var coupon = couponOrderDetailRep.Get(x => x.VCode == m.VCode);
            if (coupon == null)
            {
                Loger.GetInstance.LogInfo($"OrderCouponUseService-该券码不存在与电商系统中：{m.VCode}", traceId);

                return true;
            }
            //3、修改对应券明细状态
            UpdateCouponOrderDetail(coupon);

            var orderExpand= orderExpandRep.Get(x => x.MallID == coupon.MallID && x.OrderID == coupon.OrderID)??new OrderExpand();
            var executeTime = orderExpand.ThawType == Enum.ThawTypeEnum.OrderComplete ? DateTime.Now.AddDays(orderExpand.ThawDelayDays) : DateTime.Now;

            if (orderExpand.ThawType == Enum.ThawTypeEnum.CouponVerify)
            {
                //券订单解冻任务
                CouponOrderThawTaskService.GetInstance.InsertTask(coupon.MallID, coupon.OrderID, orderExpand);
            }

            ////3、查找对应的分销解冻任务 并改成当前时间
            //var disOrderDetail = distributionOrderDetailRep.Get(t => t.OrderID == coupon.OrderID && t.OrderDetailID == coupon.OrderDetailID);
            //if (disOrderDetail == null)
            //{
            //    Loger.GetInstance.LogInfo("OrderCouponUseService-没有找到disOrderDetail记录", traceId);
            //    return true;
            //}
            //var disTrade = distributionTradeRep.Get(x => x.DTradeNo == disOrderDetail.DTradeNo);
            //if (disTrade == null)
            //{
            //    Loger.GetInstance.LogInfo("OrderCouponUseService-没有找到disTrade记录", traceId);
            //    return true;
            //}
            //Loger.GetInstance.LogInfo("OrderCouponUseService-需要调整执行时间的任务：" + JsonConvert.SerializeObject(disTrade), traceId);
            //distributionReleaseTaskRep.UpdateOne(x => !x.IsSuccess && x.DTradeID == disTrade.ID, x => x.Set(t => t.FreeTime, DateTime.Now).Set(t => t.UpdateTime, DateTime.Now));

            //抖音订单核销状态同步
            var ttTask = new Entity.Tiktok.TiktokVerifyStatusSyncTask(coupon.MallID, coupon.OrderID, coupon.OrderDetailID, coupon.ID, 1);
            ttTask.Verification = m.Verification;
            ttTask.OperatorMalllID = m.OperatorMallID;
            ttTask.OperatorShopID = m.OperatorShopID;
            tTVerifyStatusSyncTaskRep.Insert(ttTask);
            return true;
        }

        /// <summary>
        /// 如果券已核销，修改订单券明细状态 为已核销
        /// </summary>
        /// <param name="coupon"></param>
        private void UpdateCouponOrderDetail(Entity.CouponOrderDetail coupon)
        {
            couponOrderDetailRep.UpdateOne(x => x.ID == coupon.ID, x => x.Set(t => t.CODetailStatus, Enum.CODetailStatus.Used));
        }
    }

}
