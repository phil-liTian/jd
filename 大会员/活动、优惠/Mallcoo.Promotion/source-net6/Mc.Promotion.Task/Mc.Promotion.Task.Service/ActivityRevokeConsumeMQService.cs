using Mc.Mall.Entity;
using Mc.Mall.Entity.Activity;
using Mc.Mall.Enum;
using Mc.Promotion.Service.ContractModel.Activity;
using Mc.Promotion.Service.ContractModel.CouponConsume;
using Mc.Promotion.TaskCore.Repository;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using RabbitMQ.Client.Impl;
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
    /// 券撤销核销监听
    /// </summary>
    public class ActivityRevokeConsumeMQService
    {
        #region 仓储与构造
        private static PromotionSignRepo _promotionSignRepo;
        private static ActivityConsumeRecordRepo _activityConsumeRecordRepo;
        private static PromotionOrderRepo _promotionOrderRepo;
        private static ActivityExpiredRrefundTaskRepo _activityExpiredRrefundTaskRepo;
        private static ActivityExpiredRrefundRecordRepo _activityExpiredRrefundRecordRepo;
        public ActivityRevokeConsumeMQService(PromotionSignRepo promotionSignRepo, ActivityConsumeRecordRepo activityConsumeRecordRepo, PromotionOrderRepo promotionOrderRepo,
            ActivityExpiredRrefundTaskRepo activityExpiredRrefundTaskRepo, ActivityExpiredRrefundRecordRepo activityExpiredRrefundRecordRepo)
        {
            _promotionSignRepo = promotionSignRepo;
            _activityConsumeRecordRepo = activityConsumeRecordRepo;
            _promotionOrderRepo = promotionOrderRepo;
            _activityExpiredRrefundTaskRepo = activityExpiredRrefundTaskRepo;
            _activityExpiredRrefundRecordRepo = activityExpiredRrefundRecordRepo;
        }
        #endregion
        private static string QUNEUE_NAME = "Coupon.UseStatusUseCancel.ActivitySign";
        private static string RouteKey = "Coupon.UseStatusUseCancel";
        private static string Exchange = "Coupon.Notify";

        private Func<string, bool> onRecived = json =>
        {
            try
            {
                if (!string.IsNullOrEmpty(json))
                {
                    UseCancelNotifyInfo model = JsonConvert.DeserializeObject<UseCancelNotifyInfo>(json);
                    _activityConsumeRecordRepo.Insert(new ActivityConsumeRecord()
                    {
                        ConsumeType = 2,
                        MallID = model.MallID,
                        UserID = model.UserID,
                        VCode = model.VCode,
                        CreateTime = DateTime.Now,
                        NotifyInfoJson = json
                    });
                    if (model.ChannelEnumValue == 9) // 活动 发券时
                    {
                      var sign =  _promotionSignRepo.RevokeConsumedState(mallID: model.MallID, userID: model.UserID, CouponID: model.CouponID,operatorTime:model.UseCancelTime, operatorName: model.OperatorName);
                        if(sign != null && sign.ID > 0)
                        {
                            if (sign.SessionEndTime < DateTime.Now.AddMinutes(4))
                            {
                                //已经到了自动退时间，查看是否有自动退任务，如果有则不处理，如果没有则查看是否有已经执行过的自动退
                                var orderEn = _promotionOrderRepo.GetOrderBySignID(model.MallID, signID: sign.ID);
                                if (orderEn != null && orderEn.IsAutoExpiredRefund)
                                {
                                    var isExists = _activityExpiredRrefundTaskRepo.IsExists(mallID: model.MallID, orderID: orderEn.ID);
                                    if (!isExists)
                                    {
                                        var taskRecordEn = _activityExpiredRrefundRecordRepo.GetByOrderID(mallID: model.MallID, orderID: orderEn.ID);
                                        if(taskRecordEn != null)
                                        {
                                            if (taskRecordEn.ExecuteStatus != PromotionTaskStatus.Success)
                                            {
                                                _activityExpiredRrefundTaskRepo.Insert(new Mall.Entity.ActivityExpiredRrefundTask()
                                                {
                                                    MallID = taskRecordEn.MallID,
                                                    OrderID = taskRecordEn.OrderID,
                                                    AutoExpiredTime = taskRecordEn.AutoExpiredTime,
                                                    ShopID = taskRecordEn.ShopID,
                                                    Status = PromotionTaskStatus.Queue,
                                                    Desc = "券撤销核销过期自动退",
                                                    CreateTime = DateTime.Now
                                                });
                                            }
                                        }
                                    }
                                }
                            }
                            if (sign != null && sign.ID > 0)
                            {
                                _promotionOrderRepo.ModifyCouponUseState(mallID: sign.MallID, actID: sign.PromotionID, signID: sign.ID, false);
                            }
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
