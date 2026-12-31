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
    /// 各种优惠使用记录
    /// 1.三里屯定制积分
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class DZDiscountUseInfo : IEntity<string>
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
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 车牌
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        ///  1|叠加券，2|非叠加券
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 抵扣标识 （积分为积分数，其他均为ID）
        /// </summary>
        public string Identify { get; set; }

        /// <summary>
        /// 抵扣时长
        /// </summary>
        public int Minutes { get; set; }

        /// <summary>
        /// 抵扣金额
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 第三方优惠类型时候，显示该字段，为优惠项
        /// </summary>
        public string RightsName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string OrderRecord { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        ///// <summary>
        ///// 更新时间
        ///// </summary>
        //public DateTime UpdateTime { get; set; }

        /// <summary>
        ///记录创建日期
        /// </summary>
        public string CreateDate { get; set; }

        //public List<string> ConsumptionNums { get; set; }

        //public bool Used { get; set; }

        /// <summary>
        /// 车牌入场时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EnterTime { get; set; }

        public DZDiscountUseInfo()
        {
            CreateTime = DateTime.Now;
            CreateDate = DateTime.Now.ToString("yyyy-MM-dd");
        }
        public DZDiscountUseInfo(long mallID, long parkId, long oid, long uid, string mobile, string plateNo, int type, string identity, int minutes = 0, int amount = 0, string rightName = "")
            :this()
        {
            MallID = mallID;
            ParkID = parkId;
            OrderID = oid;
            UID = uid;
            Mobile = mobile;
            PlateNo = plateNo;
            Type = type;
            Identify = identity;
            Minutes = minutes;
            Amount = amount;
            RightsName = rightName;
        }
    }

    public class DiscountDetail
    {

        /// <summary>
        /// 抵扣标识 （积分为积分数，其他均为ID）
        /// </summary>
        public string Identify { get; set; }

        /// <summary>
        /// 抵扣时长
        /// </summary>
        public int Minutes { get; set; }

        /// <summary>
        /// 抵扣金额
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 第三方优惠类型时候，显示该字段，为优惠项
        /// </summary>
        public string RightsName { get; set; }
    }
}
