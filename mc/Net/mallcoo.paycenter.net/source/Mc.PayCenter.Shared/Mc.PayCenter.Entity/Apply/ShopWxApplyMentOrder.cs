using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 微信商户进件工单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopWxApplyMentOrder : IAutoIncr<long>
    {
        /// <summary>
        ///主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyCategories ApplyCategories { get; set; }

        /// <summary>
        /// 商户账号Id
        /// </summary>
        public long AccountId { get; set; }
        /// <summary>
        /// 进件单号
        /// </summary>
        public string ApplyMentOrderId { get; set; }
        /// <summary>
        /// 渠道单号(渠道返回申请单号)
        /// </summary>
        public string ChannelOrderId { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 账号类型
        /// </summary>
        public MerchantAccountType AccountType { get; set; }
        /// <summary>
        /// 商户简称
        /// </summary>
        public string ShopShortName { get; set; }
        /// <summary>
        /// 主体类型
        /// </summary>
        public OrganizationType OrganizationType { get; set; }
        /// <summary>
        /// 商户支付渠道号(即渠道商户号)
        /// </summary>
        public string MchId { get; set; }
        /// <summary>
        /// 微信商户状态
        /// </summary>
        public MerchantState WxMerchantState { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 最后更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        ///提交时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ApplyTime { get; set; }
        /// <summary>
        /// 申请者用户ID
        /// </summary>
        public long ApplyUserId { get; set; }
        /// <summary>
        /// 申请者
        /// </summary>
        public string ApplyUserName { get; set; }
        /// <summary>
        ///进件成功时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ApplySuccessTime { get; set; }

        /// <summary>
        /// 驳回原因
        /// </summary>
        public string RejectReason { get; set; }
        /// <summary>
        /// 超级管理员姓名
        /// </summary>
        public string ContactName { get; set; }

        // <summary>
        /// 法人
        /// </summary>
        public string LegalPerson { get; set; }
        /// <summary>
        /// 营业执照商户名称
        /// </summary>
        public string MerchantName { get; set; }
        /// <summary>
        /// 猫酷店铺名称
        /// </summary>
        public string MallShopName { get; set; }
        /// <summary>
        /// 是否已同步
        /// </summary>
        public bool IsOperatedSync { get; set; }

        /// <summary>
        /// 修改结算信息状态
        /// </summary>
        public ModifySettlementStatus? SettleMentStatus { get; set; }

        /// <summary>
        /// 结算信息审核详情
        /// </summary>
        public string SettleMentAuditDetail { get; set; }

        /// <summary>
        /// 电商平台账号Id
        /// </summary>
        public long PlatformAccountID { get; set; }

        /// <summary>
        /// 是否已删除
        /// </summary>
        public bool IsDel { get; set; }
    }
}
