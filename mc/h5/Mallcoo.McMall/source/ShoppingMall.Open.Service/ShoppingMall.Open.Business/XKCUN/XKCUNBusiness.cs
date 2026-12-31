using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Open.Business.Utils;
using ShoppingMall.OpenService.Repository;
using ShoppingMall.Repository;
using System;

namespace ShoppingMall.Open.Business.XKCUN
{
    /// <summary>
    /// 享库存相关
    /// </summary>
    public class XKCUNBusiness
    {
        #region GetInstance

        private static Lazy<XKCUNBusiness> _instance = new Lazy<XKCUNBusiness>(() => new XKCUNBusiness());
        public static XKCUNBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion


        XKCUNTaskRepository XKCUNTaskRep => RepositoryContainer.Resolve<XKCUNTaskRepository>();

        /// <summary>
        /// 添加任务
        /// </summary>
        /// <param name="request"></param>
        public void SaveTask(XKCUNBase request)
        {
            var entity = new XKCUNTask();
            string traceId = LogUtil.GetInstance.GetTraceId();
            if (request is XKCUNProductCallBack)
            {
                entity.ProductCallBack = request as XKCUNProductCallBack;
                entity.TaskType = XKCUNTaskType.Product;

            }
            else if (request is XKCUNOrderPayCallBack)
            {
                entity.OrderPayCallBack = request as XKCUNOrderPayCallBack;
                entity.TaskType = XKCUNTaskType.OrderPay;
            }
            else if (request is XKCUNCodeVerifyNotification)
            {
                entity.CodeVerifyNotification = request as XKCUNCodeVerifyNotification;
                entity.TaskType = XKCUNTaskType.CouponVerify;
                entity.Status = Mallcoo.Lib.Enum.Status.Deleted;
                entity.Msg = "只记录，暂不处理";
            }
            else if (request is XKCUNRefundCallBack)
            {
                entity.RefundCallBack = request as XKCUNRefundCallBack;
                entity.TaskType = XKCUNTaskType.Refund;
            }
            else if (request is XKCUNCodeSendNotification) {
                entity.CodeSendNotification = request as XKCUNCodeSendNotification;
                entity.TaskType = XKCUNTaskType.CouponSend;
            }
            else
            {
                LogUtil.GetInstance.LogInfo($"【享库存回调数据未匹配到类型：{entity.TaskType}】——{JsonConvert.SerializeObject(request)}", traceId);
                return;
            }
            LogUtil.GetInstance.LogInfo($"【享库存回调数据：{entity.TaskType}】——{JsonConvert.SerializeObject(request)}",traceId);
            XKCUNTaskRep.Insert(entity);
        }
    }
}
