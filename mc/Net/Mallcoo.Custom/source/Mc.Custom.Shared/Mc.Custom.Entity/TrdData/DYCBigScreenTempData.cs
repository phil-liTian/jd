using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.TrdData
{
    /// <summary>
    /// 大悦城大屏临时数据
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DYCBigScreenTempData : IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public Enum.TrdData.DYCBigScreenTempDataTypeEnum Type { get; set; }
        /// <summary>
        /// 类型名
        /// </summary>
        public string TypeName { get; set; }
        /// <summary>
        /// 数据 数字型
        /// </summary>
        public double Data { get; set; }
        /// <summary>
        /// 数据 数字型
        /// </summary>
        public double Data2 { get; set; }
        /// <summary>
        /// 项目ID
        /// </summary>
        public long ItemID { get; set; }
        /// <summary>
        /// 项目Code
        /// </summary>
        public string ItemCode { get; set; }
        /// <summary>
        /// 项目名
        /// </summary>
        public string ItemName { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Time { get; set; }

        /// <summary>
        /// 数据更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
