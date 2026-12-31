using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mallcoo.OPService.Entity
{
    /// <summary>
    /// 基础公用实体（商场）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BaseCommonEntity : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }

        #region 通用字段
        /// <summary>
        /// 状态
        /// </summary>
        public LiteApp.Enum.Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion

        public BaseCommonEntity()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = LiteApp.Enum.Status.Normal;
        }
    }


    /// <summary>
    /// 基础公用实体（运营，没有MallID）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BaseCommonOPEntity : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        #region 通用字段
        /// <summary>
        /// 状态
        /// </summary>
        public LiteApp.Enum.Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion

        public BaseCommonOPEntity()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = LiteApp.Enum.Status.Normal;
        }
    }
}
