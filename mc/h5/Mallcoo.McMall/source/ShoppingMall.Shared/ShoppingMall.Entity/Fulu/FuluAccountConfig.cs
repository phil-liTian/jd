using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Fulu
{
    /// <summary>
    /// 福禄账号配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FuluAccountConfig : Repository.IEntity.IAutoIncr<long>
    {
        public FuluAccountConfig()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }

        public FuluAccountConfig(long mallID, string appID, string appSecret, string shopSecret, string url)
            :this()
        {
            MallID = mallID;
            AppID = appID;
            AppSecret = appSecret;
            ShopSecret = shopSecret;
            Url = url;
        }



        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 应用appId
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 秘钥
        /// </summary>
        public string AppSecret { get; set; }

        /// <summary>
        /// 商户秘钥
        /// </summary>
        public string ShopSecret { get; set; }

        /// <summary>
        /// 请求地址
        /// </summary>
        public string Url { get; set; }


        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建者
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long CreatorID { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public long UpdatorID { get; set; }

        public string Updator { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }
    }
}
