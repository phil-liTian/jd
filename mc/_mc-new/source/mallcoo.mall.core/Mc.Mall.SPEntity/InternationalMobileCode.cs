using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 国际手机号代码
    /// </summary>
    [BsonIgnoreExtraElements]
    public class InternationalMobileCode:IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 英文名称
        /// </summary>
        public string ENName { get; set; }
        /// <summary>
        /// 名称(国家或地区)
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 名称缩写(国际域名缩写)
        /// </summary>
        public string AbbreviationName { get; set; }
        /// <summary>
        /// 电话代码
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 时差
        /// </summary>
        public string TimeDifference { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// /构造函数
        /// </summary>
        public InternationalMobileCode()
        {
            Order = 0;
        }
    }
}
