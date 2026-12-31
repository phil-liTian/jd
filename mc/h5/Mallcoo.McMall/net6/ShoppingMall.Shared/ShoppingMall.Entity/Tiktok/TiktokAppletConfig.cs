using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 抖音小程序配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TiktokAppletConfig : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        public TiktokAppletConfig()
        {
            Status = Status.Normal;
            Version = 10;//新的默认抖音码
        }

        public TiktokAppletConfig(long mallID, string appID, string appSecret, string accountID)
            : this()
        {
            MallID = mallID;
            AppID = appID;
            AppSecret = appSecret;
            AccountID = accountID;
        }


        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 抖音AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 抖音AppSecret
        /// </summary>
        public string AppSecret { get; set; }

        /// <summary>
        /// 商家ID
        /// </summary>
        public string AccountID { get; set; }

        /// <summary>
        /// 接口调用的凭证
        /// 有效时间为 2 个小时
        /// 5 分钟内超过 500 次接口调用
        /// 有 5 分钟的缓冲时间，连续多次获取 client_token 只会保留最新的两个 client_token
        /// </summary>
        public string ClientToken { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpiresTime { get; set; } = default(DateTime);

        /// <summary>
        /// 是否开启分账
        /// </summary>
        public bool OpenSubAccount { get; set; }

        /// <summary>
        /// 抖音门店ID
        /// </summary>
        public string ThirdShopID { get; set; }

        /// <summary>
        /// 直播抖音号
        /// </summary>
        public string TiktokNo { get; set; }

        /// <summary>
        /// 客服抖音号
        /// </summary>
        public string KfTiktokNo { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }


        /// <summary>
        /// 开发能力构建记录ID
        /// </summary>
        public string PublishID { get; set; }


        /// <summary>
        /// 是否推送
        /// </summary>
        public bool IsPublish { get; set; }


        /// <summary>
        /// 版本 0  表示 三方码  10 表示抖音码
        /// </summary>
        public int Version { get; set; }


        /// <summary>
        /// 自动退款
        /// </summary>
        public bool RefundApprove { get; set; }
    }
}
