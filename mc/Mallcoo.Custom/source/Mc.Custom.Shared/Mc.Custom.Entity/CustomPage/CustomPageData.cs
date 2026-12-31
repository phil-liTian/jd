using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.CustomPage
{
    /// <summary>
    /// 定制配置页面 - 数据
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CustomPageData : LBaseMPEntity
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 数据
        /// </summary>
        public string Data { get; set; }
    }
}
