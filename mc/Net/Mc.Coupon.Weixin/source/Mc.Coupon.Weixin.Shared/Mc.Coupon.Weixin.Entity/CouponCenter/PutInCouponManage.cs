using Mc.Coupon.Weixin.Enum;
using Mc.Coupon.Weixin.Enum.ConponCenter;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Coupon.Weixin.Entity.CouponCenter
{
    /// <summary>
    /// 投放券管理实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PutInCouponManage : IAutoIncr<long>
    {
        #region 常量

        /// <summary>
        /// 投放券规则ID
        /// </summary>
        public const string PICMID = "PICMID";

        /// <summary>
        /// 第三方ID子项ID(比如优惠的奖励计划ID)
        /// </summary>
        public const string TPIID = "TPIID";
        /// <summary>
        ///卡券规则ID转义字段名
        /// </summary>
        public const string CVRID = "CVRID";
        /// <summary>
        /// 投放渠道ID转义字段名
        /// </summary>
        public const string PICID = "PICID";
        #endregion

        /// <summary>
        /// 投放券规则ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 卡券规则ID（券模块的卡券规则ID）
        /// </summary>
        [BsonElement(CVRID)]
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券规则ID（券中心的卡券规则ID）
        /// </summary>
        public long CouponCenterRuleID { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 投放渠道ID
        /// </summary>
        [BsonElement(PICID)]
        public long PutInChannelID { get; set; }

        /// <summary>
        /// 投放渠道编号
        /// </summary>
        public string PutInChannelNo { get; set; }

        /// <summary>
        /// 投放渠道名称 
        /// </summary>
        public string PutInChannelName { get; set; }

        /// <summary>
        /// 库存总数(大于等于0)
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverGount { get; set; }

        /// <summary>
        /// 撤销数量
        /// </summary>
        public int CancelCount { get; set; }

        /// <summary>
        /// 第三方ID
        /// </summary>
        public string ThirdPartyID { get; set; }

        /// <summary>
        /// 第三方名称
        /// </summary>
        public string ThirdPartyName { get; set; }

        /// <summary>
        /// 第三方ID子项ID(比如优惠的奖励计划ID)
        /// </summary>
        [BsonElement(TPIID)]
        public string ThirdPartyItemID { get; set; }

        /// <summary>
        /// 每人最多领取数量（输入数字正整数）
        /// </summary>
        public int EPMaxGet { get; set; }

        /// <summary>
        /// 是否开启每人无限领取
        /// </summary>
        public bool IsEPMaxGetInfinite { get; set; }

        /// <summary>
        /// 每日最多领取数量（输入数字正整数）
        /// </summary>
        public int EDMaxGet { get; set; }

        /// <summary>
        /// 是否开启每日无限领取
        /// </summary>
        public bool IsEDMaxGetInfinite { get; set; }

        /// <summary>
        /// 每人每日最多领取数量（输入数字正整数）
        /// </summary>
        public int EPEDMaxGet { get; set; }

        /// <summary>
        /// 是否开启每人每日无限领取（加“?”是为了兼容老的数据和操作）
        /// </summary>
        public bool? IsEPEDMaxGetInfinite { get; set; }

        /// <summary>
        /// 最后修改人ID[后台用户]
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        /// 最后修改人名称[后台用户]
        /// </summary>
        public string UpdateName { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public PutInCouponManage()
        {
            State = State.Normal;
        }
    }
}
