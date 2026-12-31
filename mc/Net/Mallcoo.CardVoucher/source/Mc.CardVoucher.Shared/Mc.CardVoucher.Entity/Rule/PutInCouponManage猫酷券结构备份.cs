using Mc.CardVoucher.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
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

        #endregion

        /// <summary>
        /// 投放券规则ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 卡券规则ID
        /// </summary>
        [BsonElement(CardVoucherRule.CVRID)]
        public long CardVoucherRuleID { get; set; }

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
        [BsonElement(PutInChannel.PICID)]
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
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 创建人名称
        /// </summary>
        public string CreateName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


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
