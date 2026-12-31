using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.TGL
{
    /// <summary>
    /// 确认记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class RunwayAgreementConfirm:LIDEntity
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 配置ID
        /// </summary>
        public long AgreementID { get; set; }
        /// <summary>
        /// 协议自定义No
        /// </summary>

        public string AgreementNo { get; set; }
        /// <summary>
        /// 协议版本名称
        /// </summary>

        public string AgreementVersionName { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public  DateTime UpdateTime { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public  DateTime CreateTime { get; set; }


    }
}
