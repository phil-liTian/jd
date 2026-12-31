using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util
{
    /// <summary>
    /// 微信物流助手
    /// </summary>
    public static class WxMiniLogisticsUtil
    {

        /// <summary>
        /// 物流状态转换
        /// </summary>
        /// <param name="actionType"></param>
        /// <returns></returns>
        public static OnlineDeliveryStatus GetDelivery(long actionType) {

            switch (actionType)
            {
                case 100001:
                    return OnlineDeliveryStatus.PickUpSuccess;
                case 100002:
                    return OnlineDeliveryStatus.PickUpFail;
                case 100003:
                    return OnlineDeliveryStatus.AllocationStaff;
                case 200001:
                    return OnlineDeliveryStatus.LogisticsTrack;
                case 300002:
                    return OnlineDeliveryStatus.Dispatch;
                case 300003:
                    return OnlineDeliveryStatus.ReceivedSuccess;
                case 300004:
                    return OnlineDeliveryStatus.ReceivedFail;
                case 400001:
                    return OnlineDeliveryStatus.Detain;
                case 400002:
                    return OnlineDeliveryStatus.Cancel;
                default:
                    return OnlineDeliveryStatus.None;
            }

        }
    }
}
