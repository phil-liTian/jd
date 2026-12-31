using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General.Respository;
using ShoppingMall.Task.OrderService.Model;
using ShoppingMall.Task.OrderService.Model.MQ;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Tiktok;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.OrderCoupon
{
    /// <summary>
    /// 券核销撤销消息订阅
    /// </summary>
    public class CouponUseCancelService
    {

        #region GetInstance
        private static Lazy<CouponUseCancelService> _lazy = new Lazy<CouponUseCancelService>(() => { return new CouponUseCancelService(); });
        public static CouponUseCancelService GetInstance => _lazy.Value;
        private CouponUseCancelService() { }
        #endregion

        #region 仓储
        CouponOrderDetailRepository couponOrderDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<CouponOrderDetailRepository>();

        /// <summary>
        /// 订单券过期自动退款 仓储
        /// </summary>
        private static CouponAutoRefundTaskRepository CouponAutoRefundTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<CouponAutoRefundTaskRepository>();

        private static OrderExpandRepository orderExpandRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderExpandRepository>();

        private static TTVerifyStatusSyncTaskRepository tTVerifyStatusSyncTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<TTVerifyStatusSyncTaskRepository>();

        #endregion

        /// <summary>
        /// 是否已订阅
        /// </summary>
        private bool IsSubscribe = false;

        private string _QUEUE = "Shopping.Coupon.UseStatusUseCancel";

        private string _BINDKEY = "Coupon.UseStatusUseCancel";

        /// <summary>
        /// 券核销撤销消息订阅
        /// </summary>
        public void CouponUseCancel()
        {
            if (IsSubscribe)
            {
                return;
            }
            IsSubscribe = MQHelper.Subscribe<string>(_QUEUE, _BINDKEY, (x) =>
            {
                return Received(x);
            }, WebConfig.Coupon_Notify_MQ_Exchange);
        }

        private bool Received(string str)
        {
            UseCancelNotifyBody body = null;
            try
            {
                body = JsonConvert.DeserializeObject<UseCancelNotifyBody>(str, new JsonSerializerSettings()
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo($"券核销撤销消息订阅序列化失败:{str}");
                return true;
            }
            if (body == null)
            {
                return true;
            }

            var couponOrderDetail = couponOrderDetailRep.Get(x => x.VCode == body.VCode);
            if (couponOrderDetail == null)
            {
                Loger.GetInstance.LogInfo($"券核销撤销消息订阅:{body.VCode}-不存在订单");
                return true;
            }
            Loger.GetInstance.LogInfo($"券核销撤销消息订阅:{body.VCode}");
            var couponInfo = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCode(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam
            {
                MallID = body.MallID,
                VCode = body.VCode
            });
            if (couponInfo == null || couponInfo.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                Loger.GetInstance.LogInfo($"券核销撤销消息订阅:{body.VCode}-查询券信息失败");
                return false;
            }

            if (couponInfo.Data.UseState == Mc.CouponCenter.Enum.UseCouponState.Expire)
            {
                Loger.GetInstance.LogInfo($"券核销撤销消息订阅:{body.VCode}-过期处理");
                //需要先吧券变成过期状态
                couponOrderDetailRep.UpdateOne(x => x.ID == couponOrderDetail.ID, x => x.Set(t => t.CODetailStatus, Enum.CODetailStatus.Expire).Set(t => t.SendFailMsg, "撤销核销"));
                //已过期需要走自动退款流程
                CouponExpire(couponOrderDetail);
            }
            else if (couponInfo.Data.UseState == Mc.CouponCenter.Enum.UseCouponState.Normal)
            {
                Loger.GetInstance.LogInfo($"券核销撤销消息订阅:{body.VCode}-更新券状态为券发送成功");
                //修改券的状态
                couponOrderDetailRep.UpdateOne(x => x.ID == couponOrderDetail.ID, x => x.Set(t => t.CODetailStatus, Enum.CODetailStatus.Sent).Set(t => t.SendFailMsg, "撤销核销"));
                //抖音订单撤销核销状态同步
                tTVerifyStatusSyncTaskRep.Insert(new Entity.Tiktok.TiktokVerifyStatusSyncTask(couponOrderDetail.MallID, couponOrderDetail.OrderID, couponOrderDetail.OrderDetailID, couponOrderDetail.ID, 2));
            }
            else
            {
                //状态不对 暂不处理
                Loger.GetInstance.LogInfo($"券核销撤销消息订阅:{body.VCode}-券状态有误-{(int)couponInfo.Data.UseState}");
            }


            return true;
        }

        /// <summary>
        /// 券撤销核销后过期处理
        /// </summary>
        /// <param name="couponOrderDetail"></param>
        private void CouponExpire(CouponOrderDetail couponOrderDetail)
        {
            //生成过期自动退任务
            if (couponOrderDetail.ExpireAutoRefund)
            {

                CouponAutoRefundTask refundTask = CouponAutoRefundTaskRep.Get(x => x.OrderDetailID == couponOrderDetail.OrderDetailID);

                if (refundTask != null)
                {
                    if (refundTask.IsProcessing || refundTask.IsSuccess)
                    {
                        UpdateCouponOrderDetail(couponOrderDetail.ID, CODetailStatus.Expire);
                        Loger.GetInstance.LogInfo($"CouponExpireSubscribe-过期{couponOrderDetail.VCode}-已有CouponAutoRefundTask任务-{refundTask.ID}");
                        return;
                    }
                    else
                    {
                        //重置任务
                        CouponAutoRefundTaskRep.UpdateOne(x => x.ID == refundTask.ID, u => u.Set(x => x.ExcuteCount, 0));
                        Loger.GetInstance.LogInfo($"CouponExpireSubscribe-过期：{couponOrderDetail.VCode}-重置CouponAutoRefundTask任务-{refundTask.ID}");
                    }
                }
                else
                {
                    refundTask = new CouponAutoRefundTask()
                    {
                        MallID = couponOrderDetail.MallID,
                        ShopID = couponOrderDetail.ShopID,
                        UID = couponOrderDetail.UserID,
                        OrderID = couponOrderDetail.OrderID,
                        OrderDetailID = couponOrderDetail.OrderDetailID
                    };

                    CouponAutoRefundTaskRep.Insert(refundTask);
                    Loger.GetInstance.LogInfo($"CouponExpireSubscribe-过期：{couponOrderDetail.VCode}-添加CouponAutoRefundTask任务-{refundTask.ID}");
                }

            }
            else
            {
                Loger.GetInstance.LogInfo("CouponExpireSubscribe-仅过期：" + couponOrderDetail.VCode);
                //处理券已经设置成已过期状态
                UpdateCouponOrderDetail(couponOrderDetail.ID, CODetailStatus.Expire);
                var orderExpand = orderExpandRep.Get(x => x.OrderID == couponOrderDetail.OrderID) ?? new OrderExpand();
                if (orderExpand.ThawType == ThawTypeEnum.CouponVerify)
                {
                    CouponOrderThawTaskService.GetInstance.InsertTask(couponOrderDetail.MallID, couponOrderDetail.OrderID, orderExpand);
                }
            }
        }


        private void UpdateCouponOrderDetail(long id, CODetailStatus cODetailStatus)
        {
            couponOrderDetailRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.CODetailStatus, cODetailStatus));
        }
    }
}
