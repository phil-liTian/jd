using Mc.Incentive.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity
{
    /// <summary>
    /// 满赠订单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class IncentiveOrder : IAutoIncr<long>
    {
        /// <summary>
        /// 满赠订单ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNumber { get; set; }

        /// <summary>
        /// 满赠基础规则ID
        /// </summary>
        public long IBRID { get; set; }

        /// <summary>
        /// 满赠高级规则ID
        /// </summary>
        public long IARID { get; set; }

        /// <summary>
        /// 满赠详细规则名称（冗余，给后端使用）
        /// </summary>
        public string IARName { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 消费小票
        /// </summary>
        public List<SmallTicket> SmallTicketList { get; set; }

        /// <summary>
        /// 满赠高级规则发放数量（代表领取啦几份满赠）
        /// </summary>
        public int SendIARCount { get; set; }

        /// <summary>
        /// 参与此满赠活动是否需要扣减积分值（true：需要扣减积分值）
        /// </summary>
        public bool IsSubtractScore { get; set; }

        /// <summary>
        /// 参与此满赠活动需扣减积分的值（正数），每份需要扣减的数量，总扣减是：SendIARCount * SubtractScore
        /// </summary>
        public int SubtractScore { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStateType OrderState { get; set; }

        /// <summary>
        /// 发送状态
        /// </summary>
        public OrderSendStateType SendState { get; set; }

        /// <summary>
        /// 退单状态
        /// </summary>
        public ReturnOrderStateType ReturnOrderState { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource DataSource { get; set; }

        /// <summary>
        /// 所属层级
        /// </summary>
        public LevelType LevelType { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public StateType State { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public IncentiveOrder()
        {
            ReturnOrderState = ReturnOrderStateType.None;
        }
    }
}
