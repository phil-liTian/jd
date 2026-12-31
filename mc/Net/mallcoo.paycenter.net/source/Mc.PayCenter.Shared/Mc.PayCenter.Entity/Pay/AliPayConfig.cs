using System;
using System.Collections.Generic;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 支付宝配置类
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AliPayConfig:IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 是否是猫酷商场的配置
        /// </summary>
        public bool IsMallCooConfig { get; set; }

        /// <summary>
        /// 支付配置类型,1|商场，2|商家
        /// </summary>
        public long ConfigType { get; set; }

        /// <summary>
        /// 支付对象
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
        /// 停车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 接口名称
        /// </summary>
        public string Service { get; set; }

        /// <summary>
        /// 获取或设置合作者身份ID
        /// </summary>
        public string Partner { get; set; }

        /// <summary>
        /// 获取或设置商户的私钥
        /// </summary>
        public string Privatekey { get; set; }

        /// <summary>
        /// 获取或设置支付宝的公钥
        /// </summary>
        public string PublicKey { get; set; }

        /// <summary>
        /// 获取或设置商户的私钥Wap
        /// </summary>
        public string PrivatekeyWap { get; set; }

        /// <summary>
        /// 获取或设置支付宝的公钥
        /// </summary>
        public string PublicKeyWap { get; set; }


        /// <summary>
        /// 获取字符编码格式
        /// </summary>
        public string InputCharset { get; set; }

        /// <summary>
        /// 获取签名方式
        /// </summary>
        public string SignType { get; set; }

        /// <summary>
        /// 异步回调地址
        /// </summary>
        public string NotifyUrl { get; set; }

        /// <summary>
        /// 电商异步回调地址
        /// </summary>
        public string MMallNotifyUrl { get; set; }

        /// <summary>
        /// 支付类型
        /// </summary>
        public string PaymentType { get; set; }

        /// <summary>
        /// 卖家账号
        /// </summary>
        public string SellerID { get; set; }

        /// <summary>
        /// 电影票支付超时时间
        /// </summary>
        public string Movie_ITBPay { get; set; }

        /// <summary>
        /// 团购支付超时时间
        /// </summary>
        public string Groupon_ITBPay { get; set; }

        /// <summary>
        /// 停车费支付超时时间
        /// </summary>
        public string Park_ITBPay { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime;

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID;

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator;

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime;

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID;

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator;

        /// <summary>
        /// 结算费率（%）
        /// </summary>
        public double SettlementRate { get; set; }

        /// <summary>
        /// 退款回调地址
        /// </summary>
        public string RefundSuccessBackUrl { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        

        /// <summary>
        /// 构造函数
        /// </summary>
        public AliPayConfig()
        {
            this.Status = Status.Normal;
        }
        
    }
}
