using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity.dingzhi
{
    /// <summary>
    /// 优惠核销记录
    /// 保时捷
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PorscheDiscountUseRecord:IEntity<string>
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 猫酷车场ID
        /// </summary>
        public long MCPID { get; set; }

        /// <summary>
        /// 车牌
        /// </summary>
        public string PlateNumber { get; set; }
        ///// <summary>
        ///// 抵扣标识 （积分为积分数，其他均为ID）
        ///// </summary>
        //public string Identify { get; set; }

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
        /// 减免开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime DeduStartTime { get; set; }
        /// <summary>
        /// 减免结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime DeduEndTime { get; set; }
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

        /// <summary>
        /// 0|未使用 1|已使用 2|废弃（如未使用，发生回滚）
        /// </summary>
        public int UseState { get; set; }

        public PorscheDiscountUseRecord()
        {
            CreateTime = DateTime.Now;
        }
    }
}
