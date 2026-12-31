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
    /// 补差订单表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SubsidyOrder : IEntity<String>
    {
        /// <summary>
        /// 补差订单，注意补差订单可以进行重试
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 支付中心订单
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 补差方商户号，用来缓存数据
        /// </summary>
        public string SPMchNo { get; set; }

        /// <summary>
        /// 补差收款方商户号，通联支付
        /// </summary>
        public string RecMchNo { get; set; }

        /// <summary>
        /// 二级商户号
        /// </summary>
        public string SubMchId { get; set; }

        /// <summary>
        /// 支付中心商户账号ID
        /// </summary>
        public long ShopMchId { get; set; }

        /// <summary>
        /// 补差订单总状态
        /// </summary>
        public SubsidyCombineStatus SubsidyCombineStatus { get; set; }

        /// <summary>
        /// 冗余的完成时间，不用做业务，只用作
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SubsidyCombineCompleteTime { get; set; }

        /// <summary>
        /// 补差金额
        /// </summary>
        public long Amount { get; set; }

        /// <summary>
        /// 补差描述
        /// </summary>
        public string Description { get; set; }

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

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 支付渠道补差订单号
        /// </summary>
        public string SubsidyOrderNo { get; set; }

        /// <summary>
        /// 可进行补差回退的金额
        /// </summary>
        public long CanReturnSubsidyAmount { get; set; }

        /// <summary>
        /// 是否已经重试补差了
        /// </summary>
        public bool IsRetried { get; set; }

        /// <summary>
        /// 支付合单支付号
        /// </summary>
        public string CombineOrderId { get; set; }

        /// <summary>
        /// 通联支付合单支付号
        /// </summary>
        public string CombineSubsidyOrderId { get; set; }

        /// <summary>
        /// 结算中心补差相关数据
        /// </summary>
        public SettlementSubsidy SettlementSubsidy { get; set; }

        /// <summary>
        /// 支付渠道方补差相关数据
        /// </summary>
        public PayChannelSubsidy PayChannelSubsidy { get; set; }

        /// <summary>
        /// 分账渠道（目前仅用于判断是否通联支付分账）
        /// </summary>
        public PayChannel SharingChannel { get; set; }

        /// <summary>
        /// 补差流水单号
        /// </summary>
        public string SubsidyProfitFlowId { get; set; }

        /// <summary>
        /// 表示当前补差是否成功
        /// </summary>
        /// <returns></returns>
        public bool IsCompleteSubsidy()
        {
            if (SettlementSubsidy == null || PayChannelSubsidy == null)
            {
                return false;
            }
            return SettlementSubsidy.IsComplete() && PayChannelSubsidy.IsComplete();
        }

        /// <summary>
        /// 表示当前补差是否已经失败
        /// </summary>
        /// <returns></returns>
        public bool IsFail()
        {
            if (SettlementSubsidy == null || PayChannelSubsidy == null)
            {
                return false;
            }
            return SettlementSubsidy.IsFail() || PayChannelSubsidy.IsFail();
        }

        /// <summary>
        /// 在属性内部做一些变更
        /// </summary>
        public void SetCommonData()
        {
            SubsidyCombineStatus = SubsidyCombineStatus.Subsiding;
            if (SettlementSubsidy != null && PayChannelSubsidy != null)
            {
                //两个状态都是成功，则成功
                if (SettlementSubsidy.SubsidyDataStatus == SubsidyDataStatus.Complete && PayChannelSubsidy.SubsidiesStatus == SubsidiesStatus.SUCCESS)
                {
                    SubsidyCombineStatus = SubsidyCombineStatus.SubsidySucces;
                }

                //其中一个状态失败则失败
                var failSettleSubsidyStatus = new SubsidyDataStatus[] { SubsidyDataStatus.Fail, SubsidyDataStatus.FundRoolBack, SubsidyDataStatus.FundNotEnough };
                var failChannalSubsidyStatus = new SubsidiesStatus[] { SubsidiesStatus.REFUND, SubsidiesStatus.FAIL };
                if (failSettleSubsidyStatus.Contains(SettlementSubsidy.SubsidyDataStatus) || failChannalSubsidyStatus.Contains(PayChannelSubsidy.SubsidiesStatus))
                {
                    SubsidyCombineStatus = SubsidyCombineStatus.SubsidyFail;
                }
                //否则就是补差中
                //empty

                //赋值完成时间
                SubsidyCombineCompleteTime = PayChannelSubsidy.CompleteTime;
            }
        }
    }

    /// <summary>
    /// 资金池相关资金处理情况
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SettlementSubsidy
    {
        /// <summary>
        /// 补差业务
        /// </summary>
        public SubsidyBusiness SubsidyBusiness { get; set; }

        /// <summary>
        /// 补差使用的资金池，根据不同的支付渠道使用不同的资金池
        /// </summary>
        public SubsidyPlatform SubsidyPlatform { get; set; }

        /// <summary>
        /// 资金池占用状态
        /// </summary>
        public SubsidyDataStatus SubsidyDataStatus { get; set; }

        /// <summary>
        /// 开始占用时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 完成处理时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CompleteTime { get; set; }

        /// <summary>
        /// Code
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// Message
        /// </summary>
        public string Message { get; set; }

        public bool IsComplete()
        {
            return SubsidyDataStatus == SubsidyDataStatus.Complete;
        }

        public bool IsFail()
        {
            return SubsidyDataStatus == SubsidyDataStatus.Fail || SubsidyDataStatus == SubsidyDataStatus.FundRoolBack;
        }

    }

    /// <summary>
    /// 支付渠道方补差相关数据
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PayChannelSubsidy
    {
        /// <summary>
        /// 补差状态，补差状态和分账状态有关，请注意
        /// </summary>
        public SubsidiesStatus SubsidiesStatus { get; set; }

        /// <summary>
        /// 开始占用时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 完成处理时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CompleteTime { get; set; }

        /// <summary>
        /// Code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Message
        /// </summary>
        public string Message { get; set; }

        public bool IsComplete()
        {
            return SubsidiesStatus == SubsidiesStatus.SUCCESS;
        }

        public bool IsFail()
        {
            return SubsidiesStatus == SubsidiesStatus.FAIL || SubsidiesStatus == SubsidiesStatus.REFUND;
        }
    }
}
