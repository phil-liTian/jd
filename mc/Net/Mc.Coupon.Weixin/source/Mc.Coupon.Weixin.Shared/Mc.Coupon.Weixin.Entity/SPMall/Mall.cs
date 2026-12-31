using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.Entity.SPMall
{
    /// <summary>
    /// 商场信息表(简略信息)
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Mall : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///LOGO
        /// </summary>
        public string Logo { get; set; }
        /// <summary>
        ///拼音
        /// </summary>
        public string PinYin { get; set; }

        /// <summary>
        ///英文名称
        /// </summary>
        public string ENName { get; set; }
        /// <summary>
        /// 数据状态  -1 0 1
        /// </summary>
        public int Status { get; set; }
    }
}