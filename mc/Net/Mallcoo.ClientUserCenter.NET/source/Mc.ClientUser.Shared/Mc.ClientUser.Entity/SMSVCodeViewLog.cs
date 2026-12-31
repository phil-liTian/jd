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
    /// 用户中心短信验证码单条查看日志
    /// 记录运营人员在MP后台单条查看短信验证码明文的行为，供审计追溯
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SMSVCodeViewLog : IAutoIncr<long>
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
        /// 被查看的短信验证码记录id
        /// </summary>
        public long SMSVCodeID { get; set; }
        /// <summary>
        /// 被查看记录的手机号码
        /// </summary>
        public string Mobile { get; set; }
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
        public SMSVCodeViewLog()
        {
            CreateTime = DateTime.Now;
        }
    }
}
