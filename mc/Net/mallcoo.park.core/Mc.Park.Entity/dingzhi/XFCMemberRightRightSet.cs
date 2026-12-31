using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.Park.Entity
{

    /// <summary>
    /// 会员权益定制 
    /// 可根据不同的时间段进行设置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XFCMemberRightRightSet : IAutoIncr<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 会员权益
        /// </summary>
        public List<XFCTypeMemberRight> MemberRights { get; set; }

        /// <summary>
        /// 智选控制
        /// </summary>
        public bool IsIntellegent { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public XFCMemberRightRightSet()
        {
            MemberRights = new List<XFCTypeMemberRight>();
            CreateTime = DateTime.Now;
        }
    }

    [Serializable]
    [BsonIgnoreExtraElements]
    public class XFCTypeMemberRight
    {
        /// <summary>
        /// 时间类型， 1（固定时间段），2（法定节假日），3（周末休息日配置），4（其他星期配置）
        /// 根据从小到大进行匹配
        /// </summary>
        public int TimeType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? BeginTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 星期配置
        /// </summary>
        public List<int> WeekList { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public List<XFCMemberRight> MemberRights { get; set; }
    }

    [Serializable]
    [BsonIgnoreExtraElements]
    public class XFCMemberRight
    {
        /// <summary>
        /// 会员等级
        /// </summary>
        public string MemberLevel { get; set; }

        /// <summary>
        /// 会员等级ID
        /// </summary>
        public long CardTypeID { get; set; }

        /// <summary>
        /// 权益类型
        /// </summary>
        public MallAllowanceType RightType { get; set; }

        /// <summary>
        /// 时间权益
        /// </summary>
        public double MemberTime { get; set; }

        /// <summary>
        /// 金额权益
        /// </summary>
        public double MemberAmount { get; set; }

        /// <summary>
        /// 获取hash值
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return string.Concat(MemberLevel, RightType, MemberTime, MemberAmount).GetHashCode();
        }
        /// <summary>
        /// 获取hash值
        /// </summary>
        /// <returns></returns>
        public int GetKey()
        {
            return string.Concat(CardTypeID, (int)RightType, MemberTime, MemberAmount).GetHashCode();
        }
    }
}
