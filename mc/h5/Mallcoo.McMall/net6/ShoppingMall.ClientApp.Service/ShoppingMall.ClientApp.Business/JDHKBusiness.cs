using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 京东国际（海库）business
    /// </summary>
    public class JDHKBusiness
    {
        #region GetInstance
        private static Lazy<JDHKBusiness> lazy = new Lazy<JDHKBusiness>(() => { return new JDHKBusiness(); });
        private JDHKBusiness() { }
        public static JDHKBusiness GetInstance => lazy.Value;
        #endregion

        #region Init

        #endregion

        #region 获取京东国际订单是否可售后信息
        /// <summary>
        /// 获取京东国际订单是否可售后信息
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public Result CanRefund(DateTime? payTime, Enum.ThirdPartyOrderStatus tpOrderStatus)
        {
            //1. 刚支付待清关时，下单2小时内可申请退款
            if (payTime.Value >= DateTime.Now.AddHours(-2) && (tpOrderStatus == Enum.ThirdPartyOrderStatus.HKECM_PayNotCustomDelivery || tpOrderStatus == Enum.ThirdPartyOrderStatus.UnCreated))
            {
                return new Result();
            }

            //2. 清关失败的也可以申请退款
            if (tpOrderStatus == Enum.ThirdPartyOrderStatus.HKECM_CustomDeliveryFail)
            {
                return new Result();
            }

            return new Result() { Code = Code.CodeEnum.Error, Message = "当前不可售后" };
        }
        #endregion
    }
}
