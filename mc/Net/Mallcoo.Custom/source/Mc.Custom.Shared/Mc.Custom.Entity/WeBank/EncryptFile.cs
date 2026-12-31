using Mc.Custom.Enum;
using Mc.Custom.Enum.MQ;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.WeBank
{
    /// <summary>
    /// 加密文件
    /// </summary>
    public class EncryptFile : LIDEntity
    {
        /// <summary>
        /// 事务编号
        /// </summary>
        public string TransID { get; set; }

        /// <summary>
        /// 文件路径
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// 通知时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NotifyTime { get; set; }
    }
}
