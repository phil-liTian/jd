using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 京东全球购 Business
    /// </summary>
    public class JDWorldwideBusiness
    {
        #region GetInstance
        private static Lazy<JDWorldwideBusiness> lazy = new Lazy<JDWorldwideBusiness>(() => { return new JDWorldwideBusiness(); });
        private JDWorldwideBusiness() { }
        public static JDWorldwideBusiness GetInstance => lazy.Value;
        #endregion

        #region Init

        #endregion


        private readonly List<Enum.ThirdPartyOrderStatus> canRefundTPStatusList = new List<Enum.ThirdPartyOrderStatus>()
        {
            ThirdPartyOrderStatus.Payed,
            ThirdPartyOrderStatus.HKECM_PayNotCustomDelivery,
            ThirdPartyOrderStatus.HKECM_CustomDeliveryInt
        };

        #region 获取京东全球购订单是否可售后信息
        /// <summary>
        /// 获取京东国际订单是否可售后信息
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public Result CanRefund(Order order)
        {
            if (canRefundTPStatusList.Contains(order.ThirdPartyOrderStatus))
            {
                return new Result();
            }

            return new Result() { Code = Code.CodeEnum.Error, Message = "当前不可售后" };
        }
        #endregion

        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="skuMapping"></param>
        /// <param name="cancelReasonCode"></param>
        /// <returns></returns>
        public JDCPT_Response<JDCPTResponseBase<CPT_CancelOrderResponse>> CancelOrder(long mallID, OrderSkuMapping skuMapping, long cancelReasonCode)
        {
            long cptOrderId = Convert.ToInt64(skuMapping.ThirdPartyOrderNo);
            var request = CancelOrderService.GetInstance.GetRequest(cptOrderId, cancelReasonCode,ThirdApiType.JDWorldwide);

            return CancelOrderService.GetInstance.InvokeSync(request, mallID, cptOrderId.ToString(), ThirdApiType.JDWorldwide);
        }
    }
}
