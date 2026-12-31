using Mc.ClientUser.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 用户中心短信验证码列表查询日志
    /// </summary>
    [BsonIgnoreExtraElements]

    public class SMSVCodeListLog : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 短信验证码ID集合
        /// </summary>
        public List<long> SMSVCodeIDList { get; set; }
        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorID { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public SMSVCodeListLog()
        {
            CreateTime = DateTime.Now;
        }
    }
}
