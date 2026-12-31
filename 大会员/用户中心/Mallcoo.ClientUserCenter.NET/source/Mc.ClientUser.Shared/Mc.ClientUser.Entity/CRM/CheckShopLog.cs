using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity.CRM
{
    /// <summary>
    /// 检查线上Shop对应线下Shop
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CheckShopLog : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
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
        /// 错误类型(1:线上)
        /// </summary>
        public int ErrType { get; set; }
        /// <summary>
        /// 错误消息
        /// </summary>
        public string ErrMessAge { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public CheckShopLog()
        {
            CreateTime = DateTime.Now;
        }
    }
}
