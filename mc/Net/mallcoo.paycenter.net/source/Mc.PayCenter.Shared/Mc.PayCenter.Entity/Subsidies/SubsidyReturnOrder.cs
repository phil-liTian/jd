using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 补差回退表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SubsidyReturnOrder : IEntity<string>
    {
        /// <summary>
        /// 补差回退ID
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 补差订单号
        /// </summary>
        public string SubsidyOrderId { get; set; }

        /// <summary>
        /// 原订单支付单号
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 原订单渠道交易流水号
        /// </summary>
        public string TransactionNo { get; set; }

        /// <summary>
        /// 订单支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 退款渠道订单号
        /// </summary>
        public string RefundTransactionNo { get; set; }

        /// <summary>
        /// 退款订单号
        /// </summary>
        public string RefundOrderId { get; set; }

        /// <summary>
        /// 补差回退金额
        /// </summary>
        public long ReturnAmount { get; set; }

        /// <summary>
        /// 补差回退描述
        /// </summary>
        public string ReturnDescription { get; set; }

        /// <summary>
        /// 缓存服务商商户号
        /// </summary>
        public string SPMchNo { get; set; }

        /// <summary>
        /// 微信二级商户号
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 支付中心商户
        /// </summary>
        public long ShopMchId { get; set; }

        /// <summary>
        /// 操作人Id
        /// </summary>
        public long CreatorId { get; set; }

        /// <summary>
        /// 操作人姓名
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 渠道补差回退数据
        /// </summary>
        public ChannelSubsidyReturnOrderData ChannelSubsidyReturnOrderData { get; set; }

        /// <summary>
        /// 结算中心补差退回数据
        /// </summary>
        public SettlementUseReturnData SettlementUseReturnData { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 冗余的补差退回状态
        /// </summary>
        public SubsidyReturnCombineStatus SubsidyReturnCombineStatus { get; set; }

        /// <summary>
        /// 冗余的补差回退成功时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SubsidyReturnCombineCompleteTime { get; set; }

        //设置基础数据
        public void SetCommonData()
        {
            SubsidyReturnCombineStatus = SubsidyReturnCombineStatus.Processing;
            if (ChannelSubsidyReturnOrderData != null && SettlementUseReturnData != null)
            {
                if (ChannelSubsidyReturnOrderData.SubsidyReturnChannelStatus == SubsidyReturnChannelStatus.Success && SettlementUseReturnData.SubsidyReturnSettlementStatus == SubsidyReturnSettlementStatus.Success)
                {
                    SubsidyReturnCombineStatus = SubsidyReturnCombineStatus.Success;
                }
                else if (ChannelSubsidyReturnOrderData.SubsidyReturnChannelStatus == SubsidyReturnChannelStatus.Fail)
                {
                    SubsidyReturnCombineStatus = SubsidyReturnCombineStatus.Fail;
                }

                else if (ChannelSubsidyReturnOrderData.SubsidyReturnChannelStatus == SubsidyReturnChannelStatus.Retry)
                {
                    SubsidyReturnCombineStatus = SubsidyReturnCombineStatus.Retry;
                }
                else
                {
                    SubsidyReturnCombineStatus = SubsidyReturnCombineStatus.Processing;
                }

                SubsidyReturnCombineCompleteTime = SettlementUseReturnData.CompleteTime;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public SubsidyReturnOrder()
        {
            ChannelSubsidyReturnOrderData = new ChannelSubsidyReturnOrderData();
            SettlementUseReturnData = new SettlementUseReturnData();
        }

        #region 提供的快捷方法

        /// <summary>
        /// 返回补差订单的状态，这个方法考虑迁出来
        /// </summary>
        /// <returns></returns>
        public SubsidyReturnStatus GetSubsidyReturnStatus()
        {
            if (ChannelSubsidyReturnOrderData == null || SettlementUseReturnData == null)
            {
                return SubsidyReturnStatus.None;
            }

            if (ChannelSubsidyReturnOrderData.SubsidyReturnChannelStatus == SubsidyReturnChannelStatus.Success && SettlementUseReturnData.SubsidyReturnSettlementStatus == SubsidyReturnSettlementStatus.Success)
            {
                return SubsidyReturnStatus.Success;
            }

            if (ChannelSubsidyReturnOrderData.SubsidyReturnChannelStatus == SubsidyReturnChannelStatus.None)
            {
                return SubsidyReturnStatus.None;
            }

            if (ChannelSubsidyReturnOrderData.SubsidyReturnChannelStatus == SubsidyReturnChannelStatus.Fail)
            {
                return SubsidyReturnStatus.Fail;
            }
            if (ChannelSubsidyReturnOrderData.SubsidyReturnChannelStatus == SubsidyReturnChannelStatus.Retry)
            {
                return SubsidyReturnStatus.Retry;
            }

            return SubsidyReturnStatus.Processing;
        }

        #endregion
    }

    /// <summary>
    /// 结算中心补差退回数据
    /// </summary>
    /// <returns></returns>
    [BsonIgnoreExtraElements]
    public class SettlementUseReturnData
    {
        /// <summary>
        /// 结算中心补差退回状态
        /// </summary>
        public SubsidyReturnSettlementStatus SubsidyReturnSettlementStatus { get; set; }

        /// <summary>
        /// Code
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// Message
        /// </summary>
        public string Message { get; set; }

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
        /// 补差业务
        /// </summary>
        public SubsidyBusiness SubsidyBusiness { get; set; }

        /// <summary>
        /// 补差使用的资金池，根据不同的支付渠道使用不同的资金池
        /// </summary>
        public SubsidyPlatform SubsidyPlatform { get; set; }
    }


    /// <summary>
    /// 渠道补差回退数据
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ChannelSubsidyReturnOrderData
    {
        /// <summary>
        /// 支付渠道补差退回状态
        /// </summary>
        public SubsidyReturnChannelStatus SubsidyReturnChannelStatus { get; set; }

        /// <summary>
        /// 微信补差回退单号
        /// </summary>
        public string ChannelSubsidyReturnOrderNo { get; set; }

        /// <summary>
        /// 补差回退完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SuccessTime { get; set; }

        /// <summary>
        /// 补差回退结果
        /// </summary>
        public string Result { get; set; }

        /// <summary>
        /// 是否成功补差回退
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 记录渠道返回Code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 记录渠道返回Message
        /// </summary>
        public string Message { get; set; }
    }
}
