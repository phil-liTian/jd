using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.Core;
using Mc.Mall.Repository;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.Mall.Service.TaskService.PromotionTask
{
    public class ActivityConsumeMQ
    {
        #region 仓储
        private static PromotionSignRepo promotionSignRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionSignRepo>();
            }
        }
        #endregion

        #region GetInstance

        private static Lazy<ActivityConsumeMQ> _instance = new Lazy<ActivityConsumeMQ>(() => new ActivityConsumeMQ());

        public static ActivityConsumeMQ GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private static string QUNEUE_NAME = "Coupon.UseStatus.ActivitySign";
        private static string RouteKey = "Coupon.UseStatus";
        private static string Exchange = "Coupon.Notify";
        private static IRabbitClient _clinet = MQClient.GetClient();
        public void Run()
        {

            try
            {
                //订阅
                _clinet.Subscribe<UseNotifyInfo>(QUNEUE_NAME, Exchange, RouteKey, ActivityConsumed);

            }
            catch (Exception ex)
            {
                Mc.Log.Log4Helper.GetInstance.Info(ex.Message + "【" + ex.ToString() + "】");
                Console.WriteLine(ex.Message);
            }
        }

        public void Stop()
        {
            _clinet.Dispose();
        }

        private bool ActivityConsumed(UseNotifyInfo model)
        {

            if (model.Type == CardVoucherType.EntranceVoucher || model.Type == CardVoucherType.ExchangeVoucher)
            {
                promotionSignRepo.FindOneAndUpdateAsync(x => x.MallID == model.MallID && x.UID == model.UserID && x.CouponID == model.CouponID && (x.AuditStatus == AuditStatus.AuditYes || x.AuditStatus == null)
               && !x.IsConsumed && x.CouponID > 0,
               PromotionSignRepo.Update.Set(x => x.IsConsumed, true).Set(x => x.ConsumeTime, model.OperatorTime)
               .Set(x => x.ConsumeOperator, model.OperatorShopName));
            }
            return true;
        }
    }
}
