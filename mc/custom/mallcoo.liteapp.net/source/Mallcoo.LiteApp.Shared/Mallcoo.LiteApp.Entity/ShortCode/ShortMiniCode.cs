using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Mallcoo.LiteApp.Entity
{
    /// <summary>
    /// 小程序短码
    /// 此数据量可能会比较大，但是注意不能删除
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShortMiniCode : IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场id，此字段不一定会有数据
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// AppId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 原始内容
        /// 同样的originText，只能出现一次
        /// </summary>
        public string OrignText { get; set; }

        /// <summary>
        /// 短链原始内容，如果我们使用
        /// </summary>
        public string ShortOrignText { get; set; }

        /// <summary>
        /// 是否过期
        /// </summary>
        public bool IsExpire { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 此字段为mallid+orighText的hash值
        /// 查询的时候通过hash值来查询
        /// </summary>
        public string Hash { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

    }
}
