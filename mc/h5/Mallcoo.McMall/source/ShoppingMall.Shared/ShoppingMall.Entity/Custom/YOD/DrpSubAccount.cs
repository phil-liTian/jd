using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD
{
    /// <summary>
    /// 分销 订单数据
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DrpSubAccount : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 交易单ID
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// C端用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 支付账户shopID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 合单支付账号
        /// </summary>
        public string TradeRebateNo { get; set; }

        /// <summary>
        /// 支付单号
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 下单金额
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 下单商品数量
        /// </summary>
        public int Quantity { get; set; }


        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 是否是自用提货
        /// </summary>
        public bool SelfBuy { get; set; }

        /// <summary>
        /// 是否分账
        /// </summary>
        public bool IsShare { get; set; }

        /// <summary>
        /// 是否解冻
        /// </summary>
        public bool IsThaw { get; set; }

        /// <summary>
        /// 支付中心完结分账单号
        /// </summary>
        public string PayFinishSharingOrderId { get; set; }

        /// <summary>
        /// 员工代下单单号
        /// </summary>
        public string DistributOrderNo { get; set; }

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
        /// 
        /// </summary>
        public DrpSubAccount()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderTradeID"></param>
        /// <param name="uID"></param>
        /// <param name="shopID"></param>
        /// <param name="tradeRebateNo"></param>
        /// <param name="selfBuy"></param>
        public DrpSubAccount(long mallID, long orderTradeID, long uID, long shopID, string tradeRebateNo,bool selfBuy=false)
        {
            MallID = mallID;
            OrderTradeID = orderTradeID;
            UID = uID;
            ShopID = shopID;
            TradeRebateNo = tradeRebateNo;
            SelfBuy = selfBuy;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

    }

 
   
}
