using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Entity.ThirdParty
{
    /// <summary>
    /// 第三方系统类型（比如拉卡拉、美味不用等）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ThirdPartySysType : IEntity<string>
    {
        #region 常量

        /// <summary>
        /// 第三方系统类型ID
        /// </summary>
        public const string TPSTID = "TPSTID";

        #endregion

        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 第三方系统名称
        /// </summary>
        public string Name { get; set; } 
    }
}
