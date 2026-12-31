using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MQ
{
    /// <summary>
    /// 券通知公共字段
    /// </summary>
    public class MQCouponNotify : IMQMessageModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 券码 - 发券时仅第三方券会有值且与券包展示逻辑一致；核销、过期、作废时都有值。
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 券投放渠道枚举
        /// </summary>
        public CouponCenter.Enum.CouponChangeChannelV2 ChannelEnumValue { get; set; }

        #region 渠道ID相关
        /// <summary>
        /// 第三方ID【一级渠道ID】
        /// </summary>
        public string ThirdPartyID { get; set; }

        /// <summary>
        /// 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】
        /// </summary>
        public string ThirdPartyItemID { get; set; }

        /// <summary>
        /// 事务ID【三级渠道ID】
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 追踪ID【四级渠道ID】
        /// </summary>
        public string TraceID { get; set; }
        #endregion
        public long GetMallID()
        {
            return MallID;
        }
        public long GetUID()
        {
            return UserID;
        }
    }
}
