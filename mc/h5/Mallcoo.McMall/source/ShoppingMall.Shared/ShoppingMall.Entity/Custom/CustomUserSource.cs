using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 用户来源
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomUserSource : BaseEntity, Repository.IEntity.IAutoIncr<long>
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
        public long UserID { get; set; }

        /// <summary>
        /// 业务来源
        /// </summary>
        public int BusinessSourceID { get; set; }

        /// <summary>
        /// 来源类型
        /// </summary>
        public CustomSourceType SourceType { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CustomUserSource()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="businessSourceID"></param>
        /// <param name="sourceType"></param>
        public CustomUserSource(long mallID, long userID,int businessSourceID, CustomSourceType sourceType)
            : this()
        {
            MallID = mallID;
            UserID = userID;
            BusinessSourceID = businessSourceID;
            SourceType = sourceType;
        }
    }
}
