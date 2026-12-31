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
    /// 弱口令集
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class WeakPassword
        : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 弱口令
        /// </summary>
        public string WeakPwd { get; set; }

        /// <summary>
        /// 弱口令对应的猫酷MD5值
        /// </summary>
        public string MallcooMD5 { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public WeakPassword()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

    }
}
