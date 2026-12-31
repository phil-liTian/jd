using Mc.CouponCenter.Enum;
using Mc.Promotion.Service.ContractModel.CouponConsume;
using Mc.Promotion.TaskCore.Repository;
using Newtonsoft.Json;
using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Service
{
    public class ActivityConsumeMQ
    {
        #region 构造
        private PromotionSignRepo promotionSignRepo;
        public ActivityConsumeMQ()
        {

        }
        public ActivityConsumeMQ(PromotionSignRepo promotionSignRepo)
        {
            this.promotionSignRepo = promotionSignRepo;
        }
        #endregion

        #region GetInstance

        private static Lazy<ActivityConsumeMQ> _instance = new Lazy<ActivityConsumeMQ>(() => new ActivityConsumeMQ());

        public static ActivityConsumeMQ GetInstance
        {
            get { return _instance.Value; }
        }
        private static string QUNEUE_NAME = "Coupon.UseStatus.ActivitySign";
        private static string RouteKey = "Coupon.UseStatus";
        private static string Exchange = "Coupon.Notify";
        private static IRabbitClient _clinet = MQClient.GetClient();
        #endregion

        public void Run()
        {

            try
            {
                //订阅
                _clinet.Subscribe(QUNEUE_NAME, Exchange, RouteKey, ActivityConsumed);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void Stop()
        {
            _clinet.Dispose();
        }

        private bool ActivityConsumed(string str)
        {
            try
            {
                UseNotifyInfo model = JsonConvert.DeserializeObject<UseNotifyInfo>(str);

                if (model.Type == (int)CardVoucherType.EntranceVoucher || model.Type == (int)CardVoucherType.ExchangeVoucher)
                {
                    promotionSignRepo.FindAndUpdateConsumedState(mallID: model.MallID, userID: model.UserID, CouponID: model.CouponID,
                                                                  operatorTime: model.OperatorTime, operatorShopName: model.OperatorShopName);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return true;

        }

    }
}
