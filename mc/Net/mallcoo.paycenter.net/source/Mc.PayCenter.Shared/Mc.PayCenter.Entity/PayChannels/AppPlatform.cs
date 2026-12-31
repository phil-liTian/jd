using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.PayChannels
{
    /// <summary>
    /// 应用平台 微信，APP，WEB等
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AppPlatform: PayChannelBase,IAutoIncr<int>
    {
        [BsonId]
        public int ID { get; set; }
        /// <summary>
        /// 枚举值 对应DataSource枚举
        /// </summary>
        public int EnumValue { get; set; }
        /// <summary>
        /// 显示名
        /// </summary>
        public string DisplayName { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
    }
}
