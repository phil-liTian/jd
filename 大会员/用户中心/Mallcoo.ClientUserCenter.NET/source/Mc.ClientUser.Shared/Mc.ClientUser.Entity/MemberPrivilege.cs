using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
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
    /// 会员特权
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberPrivilege : IAutoIncr<long>
    {
        public MemberPrivilege()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }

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
        /// 特权模板
        /// </summary>
        public PrivilegeTemplate PrivilegeTemplate { get; set; }
        /// <summary>
        /// 特权列表
        /// </summary>
        public List<MemberPrivilegeItem> MemberPrivilegeItemList { get; set; }

        /// <summary>
        /// 升降级规则
        /// </summary>
        public string GradeRecordRule { get; set; }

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
        /// 状态
        /// </summary>
        public Status Status { get; set; }
    }
    [BsonIgnoreExtraElements]
    public class MemberPrivilegeItem
    {
        /// <summary>
        /// 主标题
        /// </summary>
        public string MainTitle { get; set; }
        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }
        /// <summary>
        /// 特权详情
        /// </summary>
        public string Detail { get; set; }
        /// <summary>
        /// 会员卡特权
        /// </summary>
        public List<CardTypePrivilege> CardTypePrivilegeList { get; set; }
    }
    /// <summary>
    /// 卡类型特权
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CardTypePrivilege
    {
        /// <summary>
        /// 会员卡ID
        /// </summary>
        public long MemberCardConfigID { get; set; }
        /// <summary>
        /// 是否支持
        /// </summary>
       // public bool IsSupport { get; set; }
        /// <summary>
        /// 显示文字
        /// </summary>
        public string Display { get; set; }
    }
}
