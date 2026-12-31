using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.BI.Library.Entity
{
    /// <summary>
    /// 会员数
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TotalStats : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long? MallID { get; set; }

        /// <summary>
        /// 会员总数
        /// </summary>
        public long MemberCount { get; set; }

        /// <summary>
        /// 当前年份会员数
        /// </summary>
        public long MemberCountCurrentYear { get; set; }

        /// <summary>
        /// 总用户数
        /// </summary>
        public long UserCount { get; set; }

        /// <summary>
        /// 当年总用户数
        /// </summary>
        public long UserCountCurrentYear { get; set; }

        /// <summary>
        /// 本年发券数
        /// </summary>
        public long CardVoucherRecieveCountCurrentYear { get; set; }

        /// <summary>
        /// 本年发券核券数
        /// </summary>
        public long CardVoucherVerificateCountCurrentYear { get; set; }

    }
}
