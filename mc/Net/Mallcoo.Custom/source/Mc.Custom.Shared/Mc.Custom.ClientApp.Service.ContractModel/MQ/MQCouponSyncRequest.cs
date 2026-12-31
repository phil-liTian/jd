using Mc.Custom.Enum.Coupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MQ
{
    public class MQCouponSyncRequest : MQBaseRequest<MQCouponSyncRequestModel>
    {
        public override string GetSearchKey()
        {
            return $"mid:{Data.GetMallID()},type:{MallType}";
        }
    }

    public class MQCouponSyncRequestModel : IMQMessageModel
    {
        public long MallID { get; set; }
        /// <summary>
        /// 通知类型
        /// </summary>
        public MQCouponNotifyType Type { get; set; }
        /// <summary>
        /// 错误记录的ID
        /// </summary>
        public long ErrorRecordID { get; set; }
        /// <summary>
        /// 通知数据json
        /// </summary>
        public string Data { get; set; }
        public long GetMallID()
        {
            return MallID;
        }

        public long GetUID()
        {
            return 0;
        }
    }
}
