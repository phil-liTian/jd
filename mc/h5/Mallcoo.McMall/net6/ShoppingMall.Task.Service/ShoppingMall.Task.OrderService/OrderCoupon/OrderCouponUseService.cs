using Jd.Api.Domain;
using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General.Invoice;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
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
        CouponOrderDetailRepository couponOrderDetailRep => RepositoryContainer.Resolve<CouponOrderDetailRepository>();

        DistributionOrderDetailRepository distributionOrderDetailRep => RepositoryContainer.Resolve<DistributionOrderDetailRepository>();

        DistributionTradeRepository distributionTradeRep => RepositoryContainer.Resolve<DistributionTradeRepository>();
        DistributionReleaseTaskRepository distributionReleaseTaskRep => RepositoryContainer.Resolve<DistributionReleaseTaskRepository>();

        private static OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();

        private static CouponOrderThawTaskRepository couponOrderThawTaskRep => RepositoryContainer.Resolve<CouponOrderThawTaskRepository>();

        private static TTVerifyStatusSyncTaskRepository tTVerifyStatusSyncTaskRep => RepositoryContainer.Resolve<TTVerifyStatusSyncTaskRepository>();

        private static InvoiceTaskRepository invoiceTaskRep => RepositoryContainer.Resolve<InvoiceTaskRepository>();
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
            if (isSubscribe)
            {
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
                Loger.GetInstance.LogError("OrderCouponUseService-接受订阅消息序列化错误：" + str);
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

            var orderExpand = orderExpandRep.Get(x => x.MallID == coupon.MallID && x.OrderID == coupon.OrderID) ?? new OrderExpand();
            var executeTime = orderExpand.ThawType == Enum.ThawTypeEnum.OrderComplete ? DateTime.Now.AddDays(orderExpand.ThawDelayDays) : DateTime.Now;

            if (orderExpand.ThawType == Enum.ThawTypeEnum.CouponVerify)
            {
                //券订单解冻任务
                CouponOrderThawTaskService.GetInstance.InsertTask(coupon.MallID, coupon.OrderID, orderExpand);
            }


            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.ID == coupon.OrderID);
            }
            if (order != null && order.DataSource == Mc.Mall.Enum.DataSource.TiktokApplet)
            {
                //抖音订单核销状态同步
                var ttTask = new Entity.Tiktok.TiktokVerifyStatusSyncTask(coupon.MallID, coupon.OrderID, coupon.OrderDetailID, coupon.ID, 1);
                ttTask.Verification = m.Verification;
                ttTask.OperatorMalllID = m.OperatorMallID;
                ttTask.OperatorShopID = m.OperatorShopID;
                tTVerifyStatusSyncTaskRep.Insert(ttTask);
            }
            if (order != null)
            {
                invoiceTaskRep.UpdateOne(x => x.OrderID == order.ID, x => x.Set(x => x.ExecuteTime, DateTime.Now.AddMinutes(1)).Set(x => x.ExecuteCount, 0));
            }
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
