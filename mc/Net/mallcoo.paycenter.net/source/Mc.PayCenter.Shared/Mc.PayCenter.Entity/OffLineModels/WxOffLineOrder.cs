using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.OffLineModels
{
    [BsonIgnoreExtraElements]
    public class WxOffLineOrder : IEntity<String>
    {
        public WxOffLineOrder()
        {
            CreateTime = DateTime.Now;
        }

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 猫酷Mallid
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商圈商户号
        /// </summary>
        public string MchId { get; set; }
        /// <summary>
        /// 商圈商户名称
        /// </summary>
        public string MerchantName { get; set; }
        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 门店编号
        /// </summary>
        public string ShopId { get; set; }
        /// <summary>
        /// 商圈门店名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 用户openid，顾客授权时使用的小程序上的openid
        /// </summary>
        public string OpenId { get; set; }
        /// <summary>
        ///小程序appid，顾客授权时使用的小程序的appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 用户实际消费金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 交易完成时间
        /// </summary>
        public DateTime TimeEnd { get; set; }
        /// <summary>
        /// 微信支付订单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 1:正向交易，2：退货
        /// </summary>
        public int TradeType { get; set; }
    }
}
