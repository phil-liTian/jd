using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Enum.Basic;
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
    /// 投放券管理实体【券中心投放表实体】
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PutInCouponManage : IAutoIncr<long>
    {
        #region 常量

        /// <summary>
        /// 投放券模板ID
        /// </summary>
        public const string PICMID = "PICMID";

        /// <summary>
        /// 第三方ID子项ID(比如优惠的奖励计划ID)
        /// </summary>
        public const string TPIID = "TPIID";

        #endregion

        /// <summary>
        /// 投放券模板ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 卡券模板ID
        /// </summary>
        [BsonElement(CardVoucherRule.CVRID)]
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券模板ID（券中心的卡券模板ID）
        /// </summary>
        public long CouponCenterRuleID { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 商场ID【商场投放有值】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名【商场投放有值】
        /// </summary>
        public string MallName { get; set; }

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

        #region 第三方信息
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
        #endregion

        #region 领取数量限制相关配置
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
        #endregion

        /// <summary>
        /// 券平台类别（猫酷券、微信券、……）
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 集团ID【集团券投放有值】
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 集团券模板ID【集团券分配至商场投放有值】
        /// </summary>
        public long GroupRuleID { get; set; }

        /// <summary>
        /// 券所属层级【冗余券模板】
        /// </summary>
        public LevelType LevelType { get; set; }

        /// <summary>
        /// 券层级创建类别【冗余券模板】
        /// </summary>
        public CreateLevelType CreateLevelType { get; set; }

        /// <summary>
        /// 券投放主体类型
        /// </summary>
        public PutInLevelType PutInLevelType { get; set; }

        /// <summary>
        /// 商户ID（商户券有值）
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户券模板ID【商户券赠与商场投放有值】
        /// </summary>
        public long ShopRuleID { get; set; }

        #region 创建及修改信息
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
        #endregion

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
