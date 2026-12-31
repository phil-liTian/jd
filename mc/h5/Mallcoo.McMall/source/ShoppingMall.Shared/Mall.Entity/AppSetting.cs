using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Lib.Entity
{
    /// <summary>
    /// App配置信息
    /// 【AppConfig 代替之前ProjectType枚举】
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AppSetting : Repository.IEntity.IEntity<int>
    {
        /// <summary>
        /// 唯一标示ID 与ProjectType值相等
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// App名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// App名称拼音【唯一】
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
        /// App类别 商场、商家、猫酷
        /// </summary>
        public AppCategory Category { get; set; }

        /// <summary>
        /// App配置信息 构造函数
        /// </summary>
        public AppSetting()
        {
            IDList = new List<long>();
            Category = AppCategory.MallApp;
        }
    }
}
