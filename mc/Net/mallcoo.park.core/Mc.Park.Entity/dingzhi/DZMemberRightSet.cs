using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 会员权益定制 
    /// 1.仁恒置地，每日同一车牌或同一用户只能享受一次，其他与标准会员权益一致
    /// 2.更改车牌及用户限制，支持可配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class DZMemberRightSet:IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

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
        public List<MemberRight> MemberRights { get; set; }

        /// <summary>
        /// 智选控制
        /// </summary>
        public bool IsIntellegent { get; set; }

        ///// <summary>
        ///// 会员等级
        ///// </summary>
        //public string MemberLevel { get; set; }

        ///// <summary>
        ///// 权益类型
        ///// </summary>
        //public MallAllowanceType RightType { get; set; }

        ///// <summary>
        ///// 时间权益
        ///// </summary>
        //public double MemberTime { get; set; }

        ///// <summary>
        ///// 金额权益
        ///// </summary>
        //public double MemberAmount { get; set; }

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
        /// 是否限制会员次数
        /// </summary>
        public bool IsLimitMember { get; set; }

        /// <summary>
        /// 会员限制次数
        /// </summary>
        public long LimitMemberCount { get; set; }

        /// <summary>
        /// 是否限制车牌次数
        /// </summary>
        public bool IsLimitPlate { get; set; }

        /// <summary>
        /// 车牌限制次数
        /// </summary>
        public long LimitPlateCount { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DZMemberRightSet()
        {
            MemberRights = new List<MemberRight>();
            CreateTime = DateTime.Now;
            IsLimitMember = true;
            LimitMemberCount = 1;
            IsLimitPlate = true;
            LimitPlateCount = 1;
        }
    }

}
