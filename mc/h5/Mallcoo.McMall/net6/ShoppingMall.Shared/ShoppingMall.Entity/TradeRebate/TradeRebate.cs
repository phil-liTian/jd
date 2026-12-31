using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Entity;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 交易分账表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TradeRebate : IEntity<long>, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户交易维度订单号
        /// </summary>
        public string TradeRebateNo { get; set; }
        
        ///// <summary>
        ///// 关联的商户交易维度订单号，如果是京东速配运费，这里会关联到京东速配对应订单所属的商户维度交易号TradeRebateNo
        ///// </summary>
        //public string RefTradeRebateNo { get; set; }

        /// <summary>
        /// 关联的交易单ID
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public TradeRebateType TradeRebateType { get; set; }

        /// <summary>
        /// 支付单号
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 商户维度总金额-支付时金额，退款不扣减
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 商户维度补差总金额，退款不重新计算
        /// </summary>
        public decimal SCAmount { get; set; }

        /// <summary>
        /// 商场主账号
        /// </summary>
        public string MallMainAccount { get; set; }

        /// <summary>
        /// 平台账号
        /// </summary>
        public string PlatformAccount { get; set; }

        /// <summary>
        /// 渠道配置账号
        /// </summary>
        public string ChannelAccount { get; set; }

        /// <summary>
        /// 京东速配运费账号
        /// </summary>
        public string JDSendPostFeeAccount { get; set; }

        /// <summary>
        /// VOP专项收款账号
        /// </summary>
        public long? VOPPayAccount { get; set; }

        /// <summary>
        /// 分账比例配置集合
        /// </summary>
        public List<RebateRate> RebateRateList { get; set; }

        /// <summary>
        /// 对应订单集合
        /// </summary>
        public List<string> OrderNoList { get; set; }

        /// <summary>
        /// 已处理 订单
        /// </summary>
        public List<string> ProcessedOrderNos { get; set; }


        #region 解冻

        /// <summary>
        /// 是否已解冻，默认false，表示未解冻，处于冻结状态
        /// </summary>
        public bool IsThawed { get; set; }

        /// <summary>
        /// 业务完结单号
        /// </summary>
        public string SharingOrderNo { get; set; }
        
        #endregion

        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 最后修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        #endregion

        /// <summary>
        /// 分账比例配置
        /// </summary>
        public TradeRebate()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Mc.Mall.Enum.Status.Normal;
            RebateRateList = new List<RebateRate>();
            IsThawed = false;
            OrderNoList=new List<string>();
        }
    }

    public enum TradeRebateType
    {
        /// <summary>
        /// 商户订单交易
        /// </summary>
        Shop=1,

        /// <summary>
        /// 京东速配运费
        /// </summary>
        JDSendPostFee=2,

        /// <summary>
        /// JD VOP
        /// </summary>
        JDVOP=3,
    }
}
