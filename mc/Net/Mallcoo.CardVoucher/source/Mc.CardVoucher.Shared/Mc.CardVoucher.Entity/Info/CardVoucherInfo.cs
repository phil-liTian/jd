using Mc.CardVoucher.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 卡券信息实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CardVoucherInfo : IEntity<long>
    {
        #region 常量

        /// <summary>
        /// 卡券ID
        /// </summary>
        public const string CVIID = "CVIID";

        #endregion

        /// <summary>
        /// 卡券ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 券模块的券ID
        /// </summary>
        public long PlatformID { get; set; }

        /// <summary>
        /// 卡券模板ID（券模块的模板ID）
        /// </summary>
        [JsonProperty(CardVoucherRule.CVRID)]
        [BsonElement(CardVoucherRule.CVRID)]
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券模板ID（券中心的模板ID）
        /// </summary>
        public long CouponCenterRuleID { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 撤销核销次数
        /// </summary>
        public long CancelCount { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 是否第三方券
        /// </summary>
        public bool? IsThirdVCode { get; set; }

        /// <summary>
        /// 平台类型（领取平台）
        /// </summary>
        public CouponChangePlatformV2 OPType { get; set; }

        /// <summary>
        /// 渠道ID【渠道分类】
        /// </summary>
        [JsonProperty(PutInChannel.PICID)]
        [BsonElement(PutInChannel.PICID)]
        public long PutInChannelID { get; set; }

        /// <summary>
        /// 渠道编号
        /// </summary>
        public string ChannelNo { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }

        #region 用户相关信息

        /// <summary>
        /// 原始UID
        /// </summary>
        public long OriginalUID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 会员号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        #endregion

        #region 核销相关信息

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 核销来源（1：猫管家 2：后台 3：口令核销 4：系统 6：开放平台）
        /// </summary>
        public CouponChangeChannelV2 VerificationSource { get; set; }

        /// <summary>
        /// 核销商户ID
        /// </summary>
        public long OperatorShopID { get; set; }

        /// <summary>
        /// 核销商户名称
        /// </summary>
        public string OperatorShopName { get; set; }

        /// <summary>
        /// 核销商户补差比例（例：75%在此处值为 75.0）
        /// </summary>
        public double ShopCompenScale { get; set; }

        /// <summary>
        /// 核销商户补差比例是否已设置
        /// 兼容老数据逻辑：
        /// - ShopCompenScale > 0 或 IsShopCompenScaleSet == true → 已设置，按 ShopCompenScale 百分比补贴（0=不补贴）
        /// - ShopCompenScale == 0 且 IsShopCompenScaleSet == false → 未设置，按 Subsidy 金额补贴（注意老数据中没有IsShopCompenScaleSet字段）
        /// </summary>
        public bool IsShopCompenScaleSet { get; set; }

        /// <summary>
        /// 核销商场ID
        /// </summary>
        public long OperatorMallID { get; set; }

        /// <summary>
        /// 核销商场名称
        /// </summary>
        public string OperatorMallName { get; set; }

        /// <summary>
        /// 核销人ID【如果核销渠道为开放平台，则这里存储的将是开发者ID】
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperatorTime { get; set; }

        #endregion

        /// <summary>
        /// 删除时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime DelTime { get; set; }

        /// <summary>
        /// 启用时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OverdueTime { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 验证码（券平台自己的码）
        /// </summary>
        public string PlatformVCode { get; set; }

        /// <summary>
        /// 验证码（券中心生成的全局唯一码）
        /// </summary>
        public string CenterVCode { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 领取状态
        /// </summary>
        public ReceiveState ReceiveState { get; set; }

        /// <summary>
        /// 微信领取状态
        /// </summary>
        [Obsolete("没用了，可以删除")]
        public ReceiveState WXReceiveState { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public UseCouponState UseState { get; set; }

        /// <summary>
        /// 微信中是否存在
        /// </summary>
        [Obsolete("没用了，可以删除")]
        public bool IsExistWX { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 领取时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ReceiveTime { get; set; }

        /// <summary>
        /// 微信card_id
        /// </summary>
        [Obsolete("没用了，可以删除")]
        public string WXCardID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        [JsonProperty(PutInCouponManage.PICMID)]
        [BsonElement(PutInCouponManage.PICMID)]
        public long PutInCouponManageID { get; set; }

        /// <summary>
        /// 追踪ID【四级渠道ID】
        /// </summary>
        public string TraceID { get; set; }

        /// <summary>
        /// 批次编号
        /// </summary>
        public string BatchNO { get; set; }

        /// <summary>
        /// 事务ID【三级渠道ID】
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 第三方ID【一级渠道ID】
        /// </summary>
        public string ThirdPartyID { get; set; }

        /// <summary>
        /// 第三方名称【一级渠道名称】
        /// </summary>
        public string ThirdPartyName { get; set; }

        /// <summary>
        /// 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】
        /// </summary>
        [JsonProperty(PutInCouponManage.TPIID)]
        [BsonElement(PutInCouponManage.TPIID)]
        public string ThirdPartyItemID { get; set; }

        /// <summary>
        /// POS机ID【第三方核销的时候传入的】
        /// </summary>
        public string POSID { get; set; }

        /// <summary>
        /// 流水号【第三方核销的时候传入的】
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 订单编号【第三方核销的时候传入的】
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单金额【第三方核销的时候传入的】
        /// </summary>
        public double? OrderAmount { get; set; }

        /// <summary>
        /// 第三方核销人名称【第三方核销的时候传入的】
        /// </summary>
        public string ThirdOperator { get; set; }

        /// <summary>
        /// 场次信息【场次券专用】
        /// </summary>
        public string EntranceVoucherInfo { get; set; }

        #region 发券方信息（只有主动发券有，用户手动领取的没有此信息）
        /// <summary>
        /// 发券商户ID（没有为0）
        /// </summary>
        public long SendShopID { get; set; }

        /// <summary>
        /// 发券方（没有为none）
        /// </summary>
        public OperationMethod SendType { get; set; }
        #endregion

        /// <summary>
        /// 券平台类别（1：猫酷券）
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 核销方版本ID
        /// </summary>
        public long VerifiRuleVersionID { get; set; }

        /// <summary>
        /// 集团ID【集团券有值】
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 集团券模板ID【集团券有值】
        /// </summary>
        public long GroupRuleID { get; set; }

        /// <summary>
        /// 可核销的商场ID集合
        /// </summary>
        public List<long> JoinMallIDList { get; set; }

        /// <summary>
        /// 券所属层级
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

        #region 补差相关配置
        /// <summary>
        /// 是否支持优惠金额补差
        /// true：支持，否则不支持
        /// </summary>
        public bool IsCompensation { get; set; }

        /// <summary>
        /// 是否开启按补贴比例配置补差
        /// true：开启，false：关闭
        /// </summary>
        public bool IsCompenScale { get; set; }
        #endregion

        #region 转赠配置
        /// <summary>
        /// 是否支持转赠（true：支持，false：不支持）
        /// </summary>
        public bool IsDonation { get; set; }
        #endregion

        /// <summary>
        /// 商户ID（商户券有值）
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户券模板ID【仅商户赠与商场的券模板此列有值】
        /// </summary>
        public long ShopRuleID { get; set; }

        #region 券消息提醒配置
        /// <summary>
        /// 是否开启券过期提醒（true：开启，false：不开启）
        /// </summary>
        public bool IsExpireMsg { get; set; }
        #endregion

        /// <summary>
        /// 券附属信息V2表ID
        /// </summary>
        public long CAV2ID { get; set; }

        /// <summary>
        /// 券历史附属信息V2表ID集合
        /// </summary>
        public List<long> CAV2IDHis { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public CardVoucherInfo()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;

            SendShopID = 0;
            SendType = OperationMethod.None;

            LevelType = LevelType.Mall;
            CreateLevelType = CreateLevelType.OneSelf;
            PutInLevelType = PutInLevelType.Mall;
        }
    }
}
