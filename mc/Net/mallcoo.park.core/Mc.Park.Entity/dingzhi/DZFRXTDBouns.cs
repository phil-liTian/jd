using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//芙蓉新天地 ，大悦城
namespace Mc.Park.Entity
{
    /// <summary>
    /// 积分、立减规则
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DZFRXTDBouns : IEntity<string>
    {
        /// <summary>
        /// 
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 会员卡等级
        /// </summary>
        public string MemberLevel { get; set; }

        /// <summary>
        /// 序号
        /// </summary>
        public int indexValue { get; set; }
        /// <summary>
        /// 积分数 或 金额（分）
        /// </summary>
        public double socre { get; set; }
        /// <summary>
        /// 抵扣金额（分）
        /// </summary>
        public double price { get; set; }

        ///// <summary>
        ///// 是否未启用
        ///// </summary>
        //public bool IsDisabled { get; set; }

        /// <summary>
        /// 单笔减免上限 1:单笔|0:不限
        /// </summary>
        public int OrderLimitType { get; set; }

        /// <summary>
        /// 单笔减免上限（分）
        /// </summary>
        public double OrderUseNumber { get; set; }

        /// <summary>
        /// 每日 每个用户积分抵扣上限 0|不限
        /// </summary>
        public int? UsedBonusDailyLimit { get; set; }

        /// <summary>
        /// 积分规则类型 0：会员积分， 1：支付立减
        /// </summary>
        public int Type { get; set; }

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
    }
}
