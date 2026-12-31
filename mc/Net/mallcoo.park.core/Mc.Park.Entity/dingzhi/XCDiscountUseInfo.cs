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
    /// 新城优惠使用记录 
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XCDiscountUseInfo : IEntity<string>
    {
        /// <summary>
        /// ID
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
        /// 车牌
        /// </summary>
        public string PlateNo { get; set; }

        #region 新城，BFC使用 1.单车牌根据限制(ParkCouponWhiteList)被几个用户使用，同车牌单日可使用权益
        /// <summary>
        /// 用户使用的权益
        /// </summary>
        public List<UserUsedRight> UserUsedRightList { get; set; }
        #endregion

        #region 新城 新增需求 1.单用户单日单车牌，同车牌可使用权益； 原需求 2.单车牌根据限制(ParkCouponWhiteList)被几个用户使用，同车牌单日可使用权益
        /// <summary>
        /// 用户id 单用户单日只能1个车牌
        /// </summary>
        public long UID { get; set; }

        #endregion

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public XCDiscountUseInfo()
        {
            UserUsedRightList = new List<UserUsedRight>();
            CreateTime = DateTime.Now.Date;
        }
    }

    public class UserUsedRight
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 权益 （3|商场补贴,4|会员权益,5|积分权益,1|可叠加券,2|不可叠加券）
        /// </summary>
        public List<int> TypeList { get; set; }

        public UserUsedRight()
        {
            TypeList = new List<int>();
        }
    }
}
