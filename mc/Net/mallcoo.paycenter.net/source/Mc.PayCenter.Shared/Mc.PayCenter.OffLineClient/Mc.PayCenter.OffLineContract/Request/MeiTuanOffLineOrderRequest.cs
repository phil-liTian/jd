using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.PayCenter.OffLineContract.Request
{
    public class MeiTuanOffLineOrderRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 猫酷Mallid
        /// </summary>
        public long MallId { get; set; }
       
        /// <summary>
        /// 1:正向交易，2：退货
        /// </summary>
        public int TradeType { get; set; }

        /// <summary>
        /// 积分事务ID，三方CRM可使用该字段进行幂等校验，避免重复积分
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 积分关联事件类型（数字）
        /// 1：商场行业交易核销事件
        /// 2：商场行业交易撤销核销事件
        /// 3：商场行业交易退款事件
        /// </summary>
        public string EventType { get; set; }

        /// <summary>
        /// 事件时间，时间格式："yyyy-mm-dd HH:mm:ss"
        /// </summary>
        public string EventTime { get; set; }

        /// <summary>
        /// 平台用户ID(混淆)
        /// </summary>
        public string OpUserId { get; set; }

        /// <summary>
        /// 所属平台，美团：MT 点评：DP
        /// </summary>
        public string Source { get; set; }

        /// <summary>
        /// 三方会员卡号ID
        /// </summary>
        public string MemberCard { get; set; }

        /// <summary>
        /// 交易金额(单位分)
        /// </summary>
        public string TradeAmount { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// 事件关联的美团混淆门店ID（例如：商场行业即商场内子门店）
        /// </summary>
        public string OpPoiId { get; set; }

        /// <summary>
        /// 事件关联的门店三方编码
        /// </summary>
        public string EventShopExternalCode { get; set; }

        /// <summary>
        /// 积分账户ID
        /// </summary>
        public string PointsAccountId { get; set; }

        /// <summary>
        /// 积分账户三方编码
        /// </summary>
        public string PointsAccountExternalCode { get; set; }

        /// <summary>
        /// 会员卡方案适用的三方门店编码
        /// </summary>
        public string PlanShopExternalCode { get; set; }

        /// <summary>
        /// 消费项ID
        /// </summary>
        public string ConsumeItemId { get; set; }

        /// <summary>
        /// tracing关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return TransactionId;
        }
    }
}
