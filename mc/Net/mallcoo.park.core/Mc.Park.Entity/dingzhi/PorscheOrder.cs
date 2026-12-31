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
    /// 保时捷 服务单
    /// MallID+PlateNo
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PorscheOrder: IEntity<string>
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
        /// 猫酷车场Name
        /// </summary>
        public string MCPName { get; set; }
        /// <summary>
        /// 猫酷车场订单号
        /// </summary>
        public List<string> MCOrderTradeNos { get; set; }
        /// <summary>
        /// 第三方用户标识
        /// </summary>
        /// <summary>
        /// 用户标识
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// 车牌
        /// </summary>
        public string PlateNumber { get; set; }
        /// <summary>
        /// 第三方订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 停车时长 单位(秒)
        /// </summary>
        public int ParkTotalTime { get; set; }
        /// <summary>
        /// 长租车位占用时间 =地锁升起时间-地锁降下时间 单位(秒)
        /// </summary>
        public int RentalTime { get; set; }
        /// <summary>
        /// 临停时间   暂无
        /// </summary>
        public int TempParkTime { get; set; }

        /// <summary>
        /// 总停车费用
        /// </summary>
        public decimal TotalFee { get; set; }

        /// <summary>
        /// 已支付金额
        /// </summary>
        public decimal PaidTotalFee { get; set; }
        /// <summary>
        /// 待支付费用
        /// </summary>
        public decimal TempParkFee { get; set; }
        /// <summary>
        /// 第三方车场ID
        /// </summary>
        public string ParkId { get; set; }

        /// <summary>
        /// 进场免费 单位(秒)  暂无
        /// </summary>        public int EntranceFreeTime { get; set; }
        /// <summary>
        /// 支付后免费时长 单位(秒)
        /// </summary>
        public int LeaveFreeTime { get; set; }

        /// <summary>
        /// 保时捷已使用优惠，每次更新订单时更新
        /// </summary>
        public int RentFee { get; set; }

        /// <summary>
        /// 订单生成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 订单最后一次更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态 1|在场，2|离场
        /// </summary>
        public PorscheOrderState OrderState { get; set; }

        /// <summary>
        /// 入场时间，有值则不进行覆盖
        /// </summary>
        public string EntryTime { get; set; }

        public PorscheOrder()
        {
            MCOrderTradeNos = new List<string>();
            OrderState = PorscheOrderState.In;
            CreateTime = UpdateTime = DateTime.Now;
        }
    }

    public enum PorscheOrderState
    {
        /// <summary>
        /// 1在场
        /// </summary>
        In =1,
        /// <summary>
        /// 2离场
        /// </summary>
        Out=2
    }
}
