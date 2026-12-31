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
    /// 保时捷 注册/注销车牌
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PorschePlate : IEntity<string>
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
        /// 猫酷车场ID
        /// </summary>
        public long MCPID { get; set; }
        /// <summary>
        /// 车牌
        /// </summary>
        public string PlateNumber { get; set; }
        /// <summary>
        /// 车颜色
        /// </summary>
        public string PlateColor { get; set; }
        /// <summary>
        /// 用户标识
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// 第三方停车场ID
        /// </summary>
        public string ParkId { get; set; }
        /// <summary>
        /// 身份标识 是否减免 0 不减免 1减免
        /// </summary>
        public int DeductionFee { get; set; }
        /// <summary>
        /// 状态 1|注册，2|注销
        /// </summary>
        public PorschePlateState PlateState { get; set; }
        /// <summary>
        /// 保时捷服务单号
        /// </summary>
        public string OrderTradeNo { get; set; }
        /// <summary>
        /// 注册时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RegisterTime { get; set; }

        /// <summary>
        /// 注销时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CancelTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public PorschePlate()
        {
            PlateState = PorschePlateState.Register;
            RegisterTime =  DateTime.Now;
        }
    }

    public enum PorschePlateState
    {
        /// <summary>
        /// 1注册
        /// </summary>
        Register=1,
        /// <summary>
        /// 2注销
        /// </summary>
        Cancel=2
    }
}
