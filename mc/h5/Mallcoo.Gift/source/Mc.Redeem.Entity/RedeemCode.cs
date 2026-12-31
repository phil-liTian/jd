using Mc.Mall.Enum;
using Mc.Redeem.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Redeem.Entity
{
    /// <summary>
    /// 兑换码基础信息
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class RedeemCode : IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 发放方名称
        /// </summary>
        public string Provider { get; set; }
        /// <summary>
        /// 兑换码发放数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 兑换码类型
        /// </summary>
        public RedeemType RedeemType { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 是否已导出兑换码
        /// </summary>
        public ExportCodeStatus ExportCodeStatus { get; set; }
        /// <summary>
        /// 投放券
        /// </summary>
        public RedeemVoucher RedeemVoucher { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        /// 创建人名称
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 更新人
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        /// 更新人姓名
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 兑换链接
        /// </summary>
        public RedeemLink RedeemLink { get; set; }
        public RedeemCode()
        {
            RedeemType = RedeemType.Coupon;
            Status = Status.Normal;
            ExportCodeStatus = ExportCodeStatus.NotGenerat;
        }
    }
    /// <summary>
    /// 兑换券
    /// </summary>
    public class RedeemVoucher
    {
        /// <summary>
        /// 投放券规则ID
        /// </summary>
        public long VoucherRuleID { get; set; }
        /// <summary>
        /// 券投放ID
        /// </summary>
        public long PutInVoucherID { get; set; }
        /// <summary>
        /// 券编号
        /// </summary>
        public string VoucherNo { get; set; }
        /// <summary>
        /// 券类型
        /// </summary>
        public VoucherType VoucherType { get; set; }
        /// <summary>
        /// 券类型名称
        /// </summary>
        public string VoucherTypeName { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string VorcherName { get; set; }
        /// <summary>
        /// 库存量
        /// </summary>
        public int StoreCount { get; set; }
        /// <summary>
        /// 可用数量
        /// </summary>
        public int AvailableCount { get; set; }
        /// <summary>
        /// 投放数量
        /// </summary>
        public int PutInCount { get; set; }
        /// <summary>
        /// 投放数量
        /// </summary>
        public int RemainCount { get; set; }
        /// <summary>
        /// 券发放方
        /// </summary>
        public string Provider { get; set; }
        /// <summary>
        /// 是否能口令核销
        /// </summary>
        public bool IsVerification { get; set; }
    }
    /// <summary>
    /// 兑换链接
    /// </summary>
    public class RedeemLink
    {
        /// <summary>
        /// 跳转链接
        /// </summary>
        public string JumpUrl { get; set; }
        /// <summary>
        /// 系统功能组件-功能名
        /// </summary>
        public string JumpUrlTitle { get; set; }
        /// <summary>
        /// 系统功能组件-res
        /// </summary>
        public string JumpUrlRes { get; set; }
        /// <summary>
        /// 游客可兑换
        /// </summary>
        public bool IsSuitVisitor { get; set; }
    }
}
