using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    [BsonIgnoreExtraElements]
    public class GroupJoin : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        
        /// <summary>
        /// 拼团订单No
        /// </summary>
        public string GroupOrderNo { get; set; }

        /// 订单交易ID（支付用）
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 原始订单No
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 拼团活动ID
        /// </summary>
        public long GAID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UName { get; set; }
        
        /// <summary>
        /// 用户头像
        /// </summary>
        public string Avator { get; set; }

        /// <summary>
        /// 参加类型（1|团长 2| 团员 3| 机器人）
        /// </summary>
        public JoinType JoinType { get; set; }

        /// <summary>
        /// 参与状态（1| 参加成功 | 2| 参加失败 3| 已退款 ）
        /// </summary>
        public JoinStatus JoinStatus { get; set; }

        /// <summary>
        /// 购买数量，参团成功后该值将不会变，售后退款都不会变
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 拼购规格
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 拼团限制类型
        /// </summary>
        public GroupLimitType LimitType { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public GroupJoin()
        {
            LimitType = GroupLimitType.None;
        }
    }
}
