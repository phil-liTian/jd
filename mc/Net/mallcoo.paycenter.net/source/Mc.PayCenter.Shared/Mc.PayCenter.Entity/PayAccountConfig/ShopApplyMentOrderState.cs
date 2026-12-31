using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.PayAccountConfig
{


    /// <summary>
    /// 商户进件状态表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopApplyMentOrderState: IEntity<String>
    {
        /// <summary>
        /// 主键   业务申请编号
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 渠道单号
        /// </summary>
        public string ChannelOrderId { get; set; }

        public ApplyMentChannel Channel { get; set; }
        /// <summary>
        /// 工单状态
        /// </summary>
        public MerchantState ApplymentState { get; set; }

        /// <summary>
        /// 验证状态返回结果
        /// </summary>
        public VerifyResult VerifyResult { get; set; }
        /// <summary>
        /// 驳回状态返回结果
        /// </summary>
        public RejectedResult RejectedResult { get; set; }
        /// <summary>
        /// 冻结状态返回结果
        /// </summary>
        public FrozenResult FrozenResult { get; set; }
        /// <summary>
        /// 签约状态返回结果
        /// </summary>
        public SignResult SignResult { get; set; }

        /// <summary>
        /// 完成状态返回结果
        /// </summary>
        public FinishResult FinishResult { get; set; }
        
        /// <summary>
        ///申请时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ApplyTime { get; set; }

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
        /// 是否验证
        /// </summary>
        public bool? IsNeedEditVerify { get; set; }
        /// <summary>
        /// 账户验证截止时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime VerifyExpireTime { get; set; }

    }


    /// <summary>
    /// 验证返回结果
    /// </summary>
    public class VerifyResult
    {
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 法人验证链接
        /// </summary>
        public string LegalValidationUrl { get; set; }

        /// <summary>
        /// 付款户名	
        /// </summary>
        public string AccountName { get; set; }

        /// <summary>
        /// 付款卡号	
        /// </summary>
        public string AccountNo { get; set; }
        /// <summary>
        /// 汇款金额 	
        /// </summary>
        public string PayAmount { get; set; }

        /// <summary>
        /// 收款卡号		
        /// </summary>
        public string DestinationAccountNumber { get; set; }
        /// <summary>
        /// 收款户名		
        /// </summary>
        public string DestinationAccountName { get; set; }

        /// <summary>
        /// 开户银行		
        /// </summary>
        public string DestinationAccountBank { get; set; }
        /// <summary>
        /// 省市信息		
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 备注信息		
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 汇款截止时间		
        /// </summary>
        public string Deadline { get; set; }
    }
    /// <summary>
    /// 驳回状态返回结果
    /// </summary>
    public class RejectedResult
    {
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 驳回原因
        /// </summary>
        public List<OrderAuditDetail> RejectedReason { get; set; }

    }
    /// <summary>
    /// 冻结状态返回结果
    /// </summary>
    public class FrozenResult
    {
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 冻结原因
        /// </summary>
        public List<OrderAuditDetail> FrozenReason { get; set; }
    }
    /// <summary>
    /// 审核详情
    /// </summary>
    public class OrderAuditDetail
    {
        /// <summary>
        /// 参数名称
        /// </summary>
        public string ParamName { get; set; }

        /// <summary>
        /// 参数名称
        /// </summary>
        public string RejectReason { get; set; }
    }

    /// <summary>
    /// 签约状态返回结果
    /// </summary>
    public class SignResult
    {
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 签约地址
        /// </summary>
        public string SignUrl { get; set; }

        /// <summary>
        /// 电商平台二级商户号
        /// </summary>
        public string SubMchid { get; set; }

    }

    /// <summary>
    /// 完成状态返回结果
    /// </summary>
    public class FinishResult
    {
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 电商平台二级商户号
        /// </summary>
        public string SubMchid { get; set; }

    }


}
