using Mc.PayCenter.Protocol.Std;
using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.ContractModel.TiktokApplet.Model;
using ShoppingMall.ContractModel.TiktokApplet.Request;
using ShoppingMall.Entity;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Service.Repository.Mongo.Tiktok;
using ShoppingMall.Service.Repository.Redis;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet;
using ShoppingMall.Web.Util;
using ShoppingMallService.Business;

namespace ShoppingMall.Service.DouYinApplet
{
    /// <summary>
    /// 抖音支付相关
    /// </summary>
    public class TiktokPayService
    {
        #region GetInstance
        private static Lazy<TiktokPayService> _lazy = new Lazy<TiktokPayService>(() => { return new TiktokPayService(); });
        public static TiktokPayService GetInstance
        {
            get { return _lazy.Value; }
        }
        private TiktokPayService() { }


        #endregion

        #region 仓储
        private TiktokAppletConfigRepository douYinConfigRep => RepositoryContainer.Resolve<TiktokAppletConfigRepository>();

        /// <summary>
        /// redis仓储
        /// </summary>
        private ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        private TiktokAppletOrderRepository tiktokAppletOrderRep => RepositoryContainer.Resolve<TiktokAppletOrderRepository>();

        /// <summary>
        /// 订单未支付15分钟 超时自动取消任务
        /// </summary>
        private UnPayOrderCancelTaskRepository unPayOrderCancelTaskRep => RepositoryContainer.Resolve<UnPayOrderCancelTaskRepository>();
        #endregion

        private JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };

        /// <summary>
        /// 订单支付通知
        /// </summary>
        /// <param name="dictionary"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public TiktokBaseModel<object> PayNotify(Dictionary<string, string> headerDict, TiktokNotifyRequest request)
        {
            var result = new TiktokBaseModel<object>();
            var verifyResult = TiktokRSAService.VerifySignature(request.HttpBody, headerDict);
            if (!verifyResult)
            {
                result.err_no = -1;
                result.err_tips = "验签失败";
                return result;
            }
            DouYinMinPayNotifyJsonData data = JsonConvert.DeserializeObject<DouYinMinPayNotifyJsonData>(request.Msg, jsonSerializerSettings);
            if (!rep_Redis.LockeTake(data.order_id, "tt", 20))
            {
                result.err_no = -1;
                result.err_tips = "正在下单，请稍后";
                return result;
            }
            var ttOrder = tiktokAppletOrderRep.Get(x => x.TiktokOrderID == data.order_id, readPreference: ReadPreference.PrimaryPreferred);
            if (ttOrder == null)
            {
                result.err_no = -1;
                result.err_tips = "未查询到指定订单";
                rep_Redis.LockRelease(data.order_id, "tt");
                return result;
            }
            if (data.status == "CANCEL")
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var order = work.OrderRep.Get(x => x.ID == ttOrder.OrderID);
                    var cancelTask = new UnPayOrderCancelTask
                    {
                        MallID = ttOrder.MallID,
                        OrderId = order.ID,
                        OrderTime = order.CreateTime,
                        ShopID = order.ShopID,
                        CancelTime = DateTime.Now
                    };
                    unPayOrderCancelTaskRep.Insert(cancelTask);
                }

                result.err_tips = "已添加取消任务";
                rep_Redis.LockRelease(data.order_id, "tt");
                return result;
            }
            AppPayNewNotify payNotify = new AppPayNewNotify();
            payNotify.AppId = data.app_id;
            payNotify.PayOrderId = data.order_id;
            payNotify.Amount = Convert.ToDecimal(data.total_amount - data.discount_amount) / 100;
            payNotify.OrderNo = data.out_order_no;
            payNotify.TransactionId = data.channel_pay_id ?? "";
            payNotify.PayChannel = 66;
            payNotify.PaymentTime = TimeStampHelper.GetLocalDateTimeByTime(data.event_time);
            var response = PayCenterService.GetInstance.PayCallBack(payNotify);
            if (response.Code != 1)
            {
                result.err_no = -1;
                result.err_tips = response.Message;
                rep_Redis.LockRelease(data.order_id, "tt");
                return result;
            }
            rep_Redis.LockRelease(data.order_id, "tt");
            return result;
        }


        /// <summary>
        ///退款通知
        /// </summary>
        /// <param name="dictionary"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TiktokBaseModel<object>> RefundNotify(Dictionary<string, string> headerDict, TiktokNotifyRequest request)
        {
            var result = new TiktokBaseModel<object>();
            var verifyResult = TiktokRSAService.VerifySignature(request.HttpBody, headerDict);
            if (!verifyResult)
            {
                result.err_no = -1;
                result.err_tips = "验签失败";
                return result;
            }
            DouYinMinRefundNotifyJsonData data = JsonConvert.DeserializeObject<DouYinMinRefundNotifyJsonData>(request.Msg, jsonSerializerSettings);
            if (!rep_Redis.LockeTake(data.refund_id, "tt", 20))
            {
                result.err_no = -1;
                result.err_tips = "正在下单，请稍后";
                return result;
            }
            bool isAuto = false;
            ReturnOrder orderReturn;
            using (UnitOfWork work = new UnitOfWork())
            {
                orderReturn = work.ReturnOrderRep.Get(x => x.RefundNo == data.out_refund_no);
            }
            //退款审核有最后期限，一般是 3 天(从发起退款的时刻开始)，在退款申请回调/查询退款能获取到，商家需要在有效期内同步审核结果。有效期过后，系统将默认审核通过
            if (data.status == "SUCCESS" && orderReturn != null && orderReturn.ReturnOrderStatus == Enum.ReturnOrderStatus.Request)
            {
                var adRes = await ReturnOrderService.GetInstance.AutoApproveAndDelivered(new ContractModel.ReturnOrder.Request.AutoApproveAndDeliveredRequest
                {
                    OrderReturnID = orderReturn.ID
                });
                if (adRes.Code != 1)
                {
                    result.err_no = -1;
                    result.err_tips = $"自动审批失败：{adRes.Message}";
                    rep_Redis.LockRelease(data.refund_id, "tt");
                    return result;
                }
                isAuto = true;
            }
            RefundNotifyRequest refundNotifyRequest = new RefundNotifyRequest()
            {
                RefundId = data.refund_id,
                RefundNo = data.out_refund_no,
                TransactionId = data.refund_id,
                RefundTime = TimeStampHelper.GetLocalDateTimeByTime(data.event_time),
                Success = data.status == "SUCCESS",
                ErrMsg = data.message ?? ""
            };

            var response = ReturnOrderBusiness.GetInstance.RefundCallBack(refundNotifyRequest, "抖音通知", true, isTiktok: true,isTiktokAuto: isAuto);
            if (response.Code != 1)
            {
                result.err_no = -1;
                result.err_tips = response.Message;
                rep_Redis.LockRelease(data.refund_id, "tt");
                return result;
            }
            rep_Redis.LockRelease(data.refund_id, "tt");
            return result;
        }

   
    }
}
