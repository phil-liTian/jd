using Mallcoo.LiteApp.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    /// <summary>
    /// 发布标记
    /// </summary>
    public class ReleaseNode : BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// 发布标记ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 小程序的ID
        /// </summary>
        public long LiteID { get; set; }

        /// <summary>
        /// 商场的ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 模板ID
        /// </summary>
        public long TemplateID { get; set; }

        /// <summary>
        /// 当前的版本
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 发布的状态
        /// </summary>
        public ReleaseState ReleaseState { get; set; }

        /// <summary>
        /// 自定义参数
        /// </summary>
        public string Params { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }
    }
}
