using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XTD
{
    /// <summary>
    /// 新天地自定义组件配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XTDComponents : LBaseMPEntity
    {
        /// <summary>
        /// 组件Code
        /// </summary>
        public string ComponentCode { get; set; }
        /// <summary>
        /// 组件内容
        /// </summary>

        public string ComponentContent { get; set; }
    }
}
