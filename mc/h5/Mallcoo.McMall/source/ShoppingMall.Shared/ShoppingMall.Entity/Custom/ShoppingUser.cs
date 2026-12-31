using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 电商用户信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShoppingUser : BaseEntity, Repository.IEntity.IAutoIncr<long>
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
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户生日
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Birthday { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public ShoppingUser()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        public ShoppingUser(long mallID, long uid)
        {
            MallID = mallID;
            UID = uid;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            CreatorID = uid;
            UpdatorID = uid;
        }
    }
}
