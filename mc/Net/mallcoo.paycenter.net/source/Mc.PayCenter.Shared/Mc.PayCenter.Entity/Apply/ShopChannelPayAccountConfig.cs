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
    /// 商户渠道支付账号表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopChannelPayAccountConfig : IEntity<string>
    {
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 商场
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 账号Id
        /// </summary>
        public long ShopAccountId { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户编号
        /// </summary>
        public string CustomerNum { get; set; }

        /// <summary>
        /// 店铺编号
        /// </summary>
        public string ShopNum { get; set; }
        /// <summary>
        /// 结算商户号
        /// </summary>
        public string SettleNum { get; set; }

        /// <summary>
        /// 渠道商编
        /// </summary>
        public string MchNum { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 渠道扩展信息
        /// </summary>
        public MongoDB.Bson.BsonDocument ChannelAccountExt { get; set; }
        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 操作人Id
        /// </summary>
        public long UpdatorId { get; set; }
        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; }
    }
}
