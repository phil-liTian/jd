using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 积分换礼
    /// </summary>
    public class GiftService
    {
        /// <summary>
        /// 获取订单支付金额
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public static async Task<decimal> GetPayAmountByOrderNo(long mallId, long uid, string orderNo)
        {
            var orderRes = await Mc.Gift.Client.APIClient.GetInstance.GetGiftOrderAmountByOrderNoAsync(new Gift.ClientApp.Service.ContractModel.GetGiftOrderRequest()
            {
                MallID = mallId,
                UID = uid,
                OrderNo = orderNo
            });
            if (orderRes.Code == 1 && orderRes.Data != null && orderRes.Data.GiftPayType == Gift.Enum.GiftPayType.MixedPayment)
            {
                return Convert.ToDecimal(orderRes.Data.PayMoney);
            }
            return 0;
        }
    }
}
