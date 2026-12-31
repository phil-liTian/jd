using Mc.Incentive.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity
{
    /// <summary>
    /// 发券记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SendCoupon
    {
        /// <summary>
        /// 发券记录ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 投放ID(Coupon.PutInCouponManage._id)
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 券规则ID(Coupon.CardVoucherRule._id)
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券规则名称(Coupon.CardVoucherRule.Name)
        /// </summary>
        public string CVRName { get; set; }

        /// <summary>
        /// 券ID(Coupon_Ext.CardVoucherInfo._id)（发券成功时赋值）
        /// </summary>
        public long CVIID { get; set; }

        /// <summary>
        /// 卡券类型（Coupon.CardVoucherRule.Type）
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 发放状态
        /// </summary>
        public SendStateType SendState { get; set; }

        /// <summary>
        /// 发放描述
        /// </summary>
        public string SendMsg { get; set; }

        /// <summary>
        /// 发放时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SendTime { get; set; }

        /// <summary>
        /// 退券状态
        /// </summary>
        public ReturnStateType ReturnState { get; set; }

        /// <summary>
        /// 退券描述
        /// </summary>
        public string ReturnMsg { get; set; }

        /// <summary>
        /// 退券时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ReturnTime { get; set; }
    }
}
