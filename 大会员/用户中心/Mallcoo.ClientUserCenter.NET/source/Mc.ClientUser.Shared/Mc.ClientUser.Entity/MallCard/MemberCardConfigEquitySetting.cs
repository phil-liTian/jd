#if Mc_ClientUser_Entity
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using MongoDB.Bson;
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
    /// 会员权益配置-可见范围
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberCardConfigEquitySetting : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }


        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 可见范围详情
        /// </summary>
        public List<MemberCardConfigEquitySettingDetail> MemberCardConfigEquitySettingDetails { get; set; }
    }

    /// <summary>
    /// 可见范围详情
    /// </summary>
    public class MemberCardConfigEquitySettingDetail
    {
        /// <summary>
        /// 会员卡ID
        /// </summary>
        public long MemberCardConfigID { get; set; }

        /// <summary>
        /// 可见范围（会员卡IDs）
        /// </summary>
        public List<long> VisibilityCardTypeIDs { get; set; }
    }
}
