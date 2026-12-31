using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 通联储值卡账号配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AllinPayConfig : Repository.IEntity.IAutoIncr<long>
    {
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
        /// 应用私钥
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// 应用公钥
        /// </summary>
        public string PublicKey { get; set; }

        /// <summary>
        /// 应用Aeskey
        /// </summary>
        public string AesKey { get; set; }

        /// <summary>
        /// 店铺ID
        /// </summary>
        public string ShopID { get; set; }

        /// <summary>
        /// 收银员ID
        /// </summary>
        public string CashierID { get; set; }

        /// <summary>
        /// 券模板
        /// </summary>
        public string CouponID { get; set; }

        /// <summary>
        /// 接口地址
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

        /// <summary>
        /// 
        /// </summary>
        public AllinPayConfig()
        {
            CreateTime=DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
