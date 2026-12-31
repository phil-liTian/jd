using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 分账回退单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SharingProfitReturnOrder : IEntity<string>
    {
        /// <summary>
        /// 分账回退单号
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 支付中心分账订单号
        /// </summary>
        public string ShareOrderId { get; set; }
        /// <summary>
        /// 分账重试需求，添加该字段
        /// 支付中心分账流水订单号，注意兼容之前不存在该字段的分账单
        /// </summary>
        public string ShareOrderFlowId { get; set; }


        /// <summary>
        /// 渠道分账订单号
        /// </summary>
        public string ChannelShareOrderId { get; set; }

        /// <summary>
        /// 渠道分账回退单号
        /// </summary>
        public string ChannelShareReturnId { get; set; }

        /// <summary>
        /// 支付中心分账退款单号
        /// </summary>
        public string ShareReturnId { get; set; }

        /// <summary>
        /// 支付中心退款单号
        /// </summary>
        public string PayRefundOrderId { get; set; }

        /// <summary>
        /// 支付中心退款单号
        /// </summary>
        public string PayRefundOrderNo { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 分账渠道（目前仅用于判断是否通联支付分账）
        /// </summary>
        public PayChannel SharingChannel { get; set; }

        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 分账退款类型
        /// </summary>
        public ShareProfitReturnType ReturnType { get; set; }
        /// <summary>
        /// 分账退款方(商户名称)
        /// </summary>
        public string ReturnMerchantName { get; set; }
        /// <summary>
        /// 账号类型
        /// </summary>
        public MerchantAccountType AccountType { get; set; }
        /// <summary>
        /// 回退商户Id
        /// </summary>
        public long ReturnMchId { get; set; }
        /// <summary>
        /// 回退商户号(原分账请求中接收分账的商户号)
        /// </summary>
        public string ReturnMchNo { get; set; }

        /// <summary>
        /// 退款金额
        /// </summary>
        public long ReturnAmount { get; set; }
        /// <summary>
        /// 分账出资方商户Id
        /// </summary>
        public long FinancedMchId { get; set; }
        /// <summary>
        /// 分账出资方商户号
        /// </summary>
        public string FinancedMchNo { get; set; }
        /// <summary>
        /// 归属商户Id
        /// </summary>
        public long BelongMchId { get; set; }
        /// <summary>
        /// 应用系统ID
        /// </summary>
        public int PayTarget { get; set; }
        /// <summary>
        /// 是否可以回退
        /// </summary>
        public bool IsCanReturn { get; set; }
        /// <summary>
        /// 分账回退状态
        /// </summary>
        public ShareProfitReturnStatus ReturnStatus { get; set; }
        /// 回退描述
        /// </summary>
        public string Decription { get; set; }
        /// <summary>
        /// 分账回退完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FinishTime { get; set; }

        /// 回退申请类型
        /// </summary>
        public ShareReturnApplyType ApplyType { get; set; }
        /// <summary>
        /// 错误描述
        /// </summary>
        public string ErrMsg { get; set; }

        /// <summary>
        /// 错误代码
        /// </summary>
        public string ErrCode { get; set; }

        /// <summary>
        /// 回退结果
        /// </summary>
        public string Result { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 变更时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }


    }
}
