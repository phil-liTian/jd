using Mallcoo.Lib.Enum;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util
{
    /// <summary>
    /// 订单帮助类
    /// </summary>
    public class OrderHelper
    {
        /// <summary>
        /// 获取订单的运费描述
        /// </summary>
        /// <param name="postFee">运费</param>
        /// <returns></returns>
        public static string GetPostFeeDesc(decimal postFee)
        {
            string postFeeDesc = string.Empty;
            if (postFee > 0)
            {
                postFeeDesc = string.Format("（含运费{0}元）", postFee);
            }
            return postFeeDesc;
        }
        /// <summary>
        /// 获取订单 支付方式 的中文描述
        /// </summary>
        /// <param name="payStatus">订单支付状态</param>
        /// <param name="payType1">第一种支付方式</param>
        /// <param name="memberPay">是否有积分支付</param>
        /// <returns></returns>
        public static string GetPayDesc(OrderPayStatus payStatus, PayType payType1, bool memberPay)
        {
            string payDesc = string.Empty;

            //未支付的订单不展示支付方式
            if (payStatus == OrderPayStatus.Unpay)
            {
                return payDesc;
            }

            if (payType1 > 0 && memberPay)
            {
                payDesc = string.Format("{0}+会员积分", payType1.GetDescription());
            }
            else if (payType1 > 0)
            {
                payDesc = payType1.GetDescription();
            }
            else
            {
                payDesc = "";
            }

            return payDesc;
        }

        /// <summary>
        /// 获取该订单的 退款状态描述
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="returnOrder">退单实体</param>
        /// <returns></returns>
        public static string GetReturnOrderDesc(Order order, ReturnOrder returnOrder = null)
        {
            string returnOrderDesc = string.Empty;
            if (order.IsAllRefund)
            {
                returnOrderDesc = "已退款(全额)";
            }
            else
            {
                if (order.IsRefund == true)
                {
                    returnOrderDesc = "已退款(部分)";
                }
                else
                {
                    if (order.IsRefunding)
                    {
                        returnOrderDesc = "退款中";
                    }
                }
            }
            return returnOrderDesc;
        }

        #region 用户期望配送时间描述拼接
        /// <summary>
        /// 用户期望配送时间描述拼接
        /// </summary>
        /// <param name="SBDTimeStart">用户预定配送开始时间</param>
        /// <param name="SBDTimeEnd">用户预定配送结束时间</param>
        /// <returns></returns>
        public static string GetSBDTimeDesc(DateTime? SBDTimeStart, DateTime? SBDTimeEnd)
        {
            string sbdTimeDesc = string.Empty;
            if (SBDTimeStart.HasValue)
            {
                sbdTimeDesc = SBDTimeStart.Value.ToString("yyyy-MM-dd HH:mm");
            }
            if (SBDTimeEnd.HasValue)
            {
                sbdTimeDesc = string.Format("{0}-{1}", sbdTimeDesc, SBDTimeEnd.Value.ToString("HH:mm"));
            }

            return sbdTimeDesc;
        }
        #endregion

        #region 判断退单是否为老数据，及获取对应退单数据
        /// <summary>
        /// 判断退单是否为老数据，及获取对应退单数据
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="orderDetailID">订单明细ID</param>
        /// <param name="returnOrderList">退单集合</param>
        /// <returns>bool：是否为老数据，ReturnOrder对应退单数据</returns>
        public static Tuple<bool, ReturnOrder> IsOldReturnData(long orderID, long orderDetailID, List<ReturnOrder> returnOrderList)
        {
            var returnOrder = returnOrderList.Where(x => x.OrderID == orderID && x.OrderDetailID == orderDetailID).OrderByDescending(x => x.ID).FirstOrDefault();

            //兼容老数据，降级过滤,如果存在orderID可以匹配上，OrderDetailID为0的returnOrder
            var isOldData = false;
            if (returnOrder == null)
            {
                returnOrder = returnOrderList.Where(x => x.OrderID == orderID && x.OrderDetailID == 0).OrderByDescending(x => x.ID).FirstOrDefault();

                //判单是否为老数据，需要兼容处理
                if (returnOrder != null)
                {
                    isOldData = true;
                }
            }

            return new Tuple<bool, ReturnOrder>(isOldData, returnOrder);
        }
        #endregion
    }
}
