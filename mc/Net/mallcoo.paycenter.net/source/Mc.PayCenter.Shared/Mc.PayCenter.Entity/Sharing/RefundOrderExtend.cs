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
    /// 退款订单扩展表，目前主要用作需要进行分账退回的用途
    /// </summary>
    [BsonIgnoreExtraElements]
    public class RefundOrderExtend : IAutoIncr<long>
    {
        /// <summary>
        /// key  mallid_userid
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 退款商户号
        /// </summary>
        public string MchId { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        public string RefundOrderId { get; set; }

        /// <summary>
        /// 总退款金额
        /// </summary>
        public decimal RefundAmount { get; set; }

        /// <summary>
        /// 退款订单号
        /// </summary>
        public string RefundOrderNo { get; set; }

        public List<RefundSharing> RefundSharingData { get; set; }

        /// <summary>
        /// 退款使用的appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 补差相关数据冗余
        /// </summary>
        public SubsidyReturnData SubsidyReturnData { get; set; }

    }

    /// <summary>
    /// 补差回退相关数据记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SubsidyReturnData
    {
        /// <summary>
        /// 补差回退金额
        /// </summary>
        public long SubsidyReturnAmount { get; set; }

        /// <summary>
        /// 业务补差回退订单号
        /// </summary>
        public string SubsidyReturnNo { get; set; }

        /// <summary>
        /// 根据比例进行退款（如果需要支付中心自己计算金额，请这个字段传入true）
        /// </summary>
        public bool ReturnAmountFromProportion { get; set; }

        /// <summary>
        /// 补差回退描述
        /// </summary>
        public string SubsidyReturnDescription { get; set; }

        /// <summary>
        /// 冗余补差回退的商户号
        /// </summary>
        public string SubsidyMchNo { get; set; }

        /// <summary>
        /// 服务商商户号，缓存
        /// </summary>
        public string SPMchNo { get; set; }

        /// <summary>
        /// 补差金额来源业务
        /// </summary>
        public SubsidyBusiness SubsidyBusiness { get; set; }

        /// <summary>
        /// 目前使用资金平台
        /// </summary>
        public SubsidyPlatform SubsidyPlatform { get; set; }
    }

    public class RefundSharing
    {
        /// <summary>
        /// 回退商户Id
        /// </summary>
        public long ReturnMchId { get; set; }
        /// <summary>
        /// 回退金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 回退描述
        /// </summary>
        public string Description { get; set; }

        public RefundSharingStatus RefundSharingStatus { get; set; }

    }

    public enum RefundSharingStatus
    {

    }
}
