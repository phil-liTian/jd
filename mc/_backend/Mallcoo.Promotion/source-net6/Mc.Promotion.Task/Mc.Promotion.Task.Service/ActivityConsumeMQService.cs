using Mc.Mall.Entity.Activity;
using Mc.Promotion.Service.ContractModel.CouponConsume;
using Mc.Promotion.TaskCore.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PromotionOrder = Mc.Promotion.ActivityEntity.PromotionOrder;
using PromotionSign = Mc.Promotion.ActivityEntity.PromotionSign;

namespace Mc.Promotion.TaskCore.Service
{
    /// <summary>
    /// 券核销监听
    /// </summary>
    public class ActivityConsumeMQService
    {
        #region 仓储与构造
        private static PromotionSignRepo _promotionSignRepo;
        private static ActivityConsumeRecordRepo _activityConsumeRecordRepo;
        private static PromotionOrderRepo _orderRepo;
        public ActivityConsumeMQService(PromotionSignRepo promotionSignRepo, ActivityConsumeRecordRepo activityConsumeRecordRepo, PromotionOrderRepo orderRepo)
        {
            _promotionSignRepo = promotionSignRepo;
            _activityConsumeRecordRepo = activityConsumeRecordRepo;
            _orderRepo = orderRepo;
        }
        #endregion
        private static string QUNEUE_NAME = "Coupon.UseStatus.ActivitySign";
        private static string RouteKey = "Coupon.UseStatus";
        private static string Exchange = "Coupon.Notify";

        private Func<string, bool> onRecived = json =>
        {
            try
            {
                if (!string.IsNullOrEmpty(json))
                {
                    UseNotifyInfo model = JsonConvert.DeserializeObject<UseNotifyInfo>(json);

                    _activityConsumeRecordRepo.Insert(new ActivityConsumeRecord()
                    {
                        ConsumeType = 1,
                        MallID = model.MallID,
                        UserID = model.UserID,
                        VCode = "",
                        CreateTime = DateTime.Now,
                        NotifyInfoJson = json
                    });

                    if (model.Type == 7 || model.Type == 3)
                    {
                      var signEn = _promotionSignRepo.FindAndUpdateConsumedState(mallID: model.MallID, userID: model.UserID, CouponID: model.CouponID,
                                                                     operatorTime: model.OperatorTime, operatorShopName: model.OperatorShopName);
                        if(signEn != null && signEn.ID > 0)
                        {
                            _orderRepo.ModifyCouponUseState(mallID: signEn.MallID, actID: signEn.PromotionID, signID: signEn.ID, true);
                        }
                    }
                }
            }
            catch
            {
            }
            return true;
        };

        /// <summary>
        /// 订阅--推送数据
        /// </summary>
        public void SubScribeRuleEngine()
        {
            RabbitMQClient.GetInstance.Subscribe(QUNEUE_NAME, Exchange, RouteKey, onRecived);
        }

    }
}
