using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.GeneralEntity
{
    /// <summary>
    /// App配置信息（标准版专用）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProjectConfig : IAutoIncr<long>
    {
        /// <summary>
        /// 唯一标示ID 与ProjectType值相等
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// App名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// App名称拼音
        /// </summary>
        public string PinYin { get; set; }

        /// <summary>
        /// App Logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 关联商场/商家ID列表
        /// </summary>
        public List<long> IDList { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public ProjectConfig()
        {
            IDList = new List<long>();
        }
    }
}
