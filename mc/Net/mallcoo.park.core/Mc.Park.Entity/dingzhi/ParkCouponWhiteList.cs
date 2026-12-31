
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
    /// 停车券 
    /// 1.新城 可叠加券和不可叠加券
    /// 2.新城，同一车牌，一天内可被几个会员使用权益（包括商场权益，会员补贴，积分，可叠加去，不可叠加券）缴纳停车费 
    /// 3.BFC外滩金融中心 不可叠加券 一个车牌一天只能使用一次，可叠加券 不限制
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ParkCouponWhiteList : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        //[BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        //public string ID { get; set; }
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 类型 1|可叠加券,2|不可叠加券，
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 规则id
        /// </summary>
        public List<string> RuleIds { get; set; }

        // <summary>
        /// 可叠加券使用限制  1:每天x张|0:不限 （已废弃）
        /// </summary>
        public int MultiCouponLimitType { get; set; }

        /// <summary>
        /// 可叠加券使用限制 设定每天使用张数（已废弃）
        /// </summary>
        public int MultiCouponUseNumber { get; set; }

        /// <summary>
        /// 券使用限制  1:每天x张|2:每次x张|0:不限
        /// </summary>
        public int CouponLimitType { get; set; }

        /// <summary>
        /// 券使用限制 设定每天使用张数
        /// </summary>
        public int CouponUseNumber { get; set; }

        /// <summary>
        /// 券使用限制 设定每次使用张数
        /// </summary>
        public int CouponUseNumberEveryTime { get; set; }

        /// <summary>
        /// 单车牌单日享受权益数 统一
        /// </summary>
        public int PlateUseNumber{ get; set; }

        /// <summary>
        /// 单车牌单日享受权益数 商场补贴
        /// </summary>
        public int PlateUseNumberByMallAllowance { get; set; }

        /// <summary>
        /// 单车牌单日享受权益数 会员权益
        /// </summary>
        public int PlateUseNumberByMemberRight { get; set; }

        /// <summary>
        /// 单车牌单日享受权益数 积分
        /// </summary>
        public int PlateUseNumberByBonusRight { get; set; }

        /// <summary>
        /// 单车牌单日享受权益数 可叠加券
        /// </summary>
        public int PlateUseNumberByMultiCoupon { get; set; }

        /// <summary>
        /// 单车牌单日享受权益数 不可叠加券
        /// </summary>
        public int PlateUseNumberByCoupon { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 规则显示
        /// </summary>
        public List<string> RuleString { get; set; }

        /// <summary>
        /// 是否智选
        /// </summary>
        public bool CouponIsIntellegent { get; set; }

        /// <summary>
        /// 是否允许超过实付
        /// </summary>
        public bool CouponCanExceed { get; set; }

        /// <summary>
        /// 智选类型
        /// </summary>
        public int IntellegentType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public ParkCouponWhiteList()
        {
            RuleIds = new List<string>();
            RuleString = new List<string>();
            CreateTime = DateTime.Now;
            Status = Status.Normal;
            CouponUseNumber = 1;
            CouponUseNumberEveryTime = 1;
            CouponIsIntellegent = false;
        }
    }
}
