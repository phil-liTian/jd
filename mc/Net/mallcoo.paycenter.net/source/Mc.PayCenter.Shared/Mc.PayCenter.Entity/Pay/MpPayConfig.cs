using System;
using System.Collections.Generic;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 微信公众平台配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class MpPayConfig:IEntity<String>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

    

        /// <summary>
        /// 配置类型,1|商场，2|商家
        /// </summary>
        public long ConfigType { get; set; }

        /// <summary>
        /// 支付对象列表
        /// </summary>
        public List<long> PayTargetList { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long? MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 电商异步回调地址
        /// </summary>
        public string MMallNotifyUrl { get; set; }

        /// <summary>
        /// 账号AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 账号密钥
        /// </summary>
        public string AppSecret { get; set; }

        /// <summary>
        /// 账号公钥
        /// </summary>
        public string AppKey { get; set; }

        /// <summary>
        /// 商户号(partner)
        /// </summary>
        public string MchID { get; set; }

        #region 子帐号逻辑 add by ming@20160315
        /// <summary>
        /// 是否为子帐号
        /// </summary>
        public bool IsSubAccount { get; set; }

        /// <summary>
        /// 主账号AppID
        /// </summary>
        public string ParentAppID { get; set; }

        /// <summary>
        /// 主商户号(partner)
        /// </summary>
        public string ParentMchID { get; set; } 
        #endregion

        /// <summary>
        /// 公众平台-回调地址
        /// </summary>
        public string MpNotifyUrl { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 结算费率（%）
        /// </summary>
        public double SettlementRate { get; set; }

        public MpPayConfig()
        {
            this.Status = Status.Normal;
        }
    }
}
