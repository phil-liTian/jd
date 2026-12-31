using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 商场拓展信息表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallExt : IAutoIncr<long>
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
        ///商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 城市片区ID
        /// </summary>
        public long CityAreaID { get; set; }

        /// <summary>
        ///城市片区
        /// </summary>
        public string CityAreaName { get; set; }

        /// <summary>
        /// 城市大区ID
        /// </summary>
        public long AreaID { get; set; }

        /// <summary>
        ///城市大区
        /// </summary>
        public string AreaName { get; set; }

        /// <summary>
        /// 城市能级ID
        /// </summary>
        public long CityLevelID { get; set; }

        /// <summary>
        ///城市能级
        /// </summary>
        public string CityLevelName { get; set; }

        /// <summary>
        /// 项目内部能级ID
        /// </summary>
        public long ProjectInnerLevelID { get; set; }

        /// <summary>
        ///项目内部能级
        /// </summary>
        public string ProjectInnerLevelName { get; set; }

        /// <summary>
        /// 项目能级ID
        /// </summary>
        public long ProjectLevelID { get; set; }

        /// <summary>
        ///项目能级
        /// </summary>
        public string ProjectLevelName { get; set; }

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

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 1删除，0正常
        /// </summary>
        public bool IsDelete { get; set; }
    }
}
