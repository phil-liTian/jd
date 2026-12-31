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
    public class GroupOrder : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 拼团订单编号
        /// </summary>
        public string GroupOrderNo { get; set; }

        /// <summary>
        /// 拼团活动ID
        /// </summary>
        public long GAID { get; set; }

        /// <summary>
        /// 拼团活动名称
        /// </summary>
        public string GAName { get; set; }

        /// <summary>
        /// 拼团阶梯表ID
        /// </summary>
        public long GLadderID { get; set; }

        /// <summary>
        /// 订单截止时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 拼团类型
        /// </summary>
        public GAType GAType { get; set; }

        /// <summary>
        /// 拼团订单状态
        /// </summary>
        public GroupOrderStatus GroupOrderStatus { get; set; }

        /// <summary>
        /// 是否开启团长优惠
        /// </summary>
        public bool IsParentDiscount { get; set; }

        /// <summary>
        /// 拼团订单完成类型
        /// </summary>
        public CompleteType CompleteType { get; set; }

        /// <summary>
        /// 拟参团人数
        /// </summary>
        public long Size { get; set; }

        /// <summary>
        /// 剩余库存，剩余可参团人数
        /// </summary>
        public long RemainCount { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 拼团限制类型
        /// </summary>
        public GroupLimitType LimitType { get; set; }

        #region 团长信息，冗余字段

        /// <summary>
        /// 团长id
        /// </summary>
        public long LeaderID { get; set; }

        /// <summary>
        /// 团长用户名
        /// </summary>
        public string LeaderName { get; set; }

        /// <summary>
        /// 团长手机号
        /// </summary>
        public string LeaderMobile { get; set; }

        /// <summary>
        /// 团长头像
        /// </summary>
        public string LeaderAvatar { get; set; }

        #endregion

        #region 消息中心

        /// <summary>
        /// 消息是否已推送
        /// </summary>
        public bool IfMessageSent { get; set; }

        #endregion

        #region other
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public GroupOrder()
        {
            CreateTime = DateTime.Now;
            UpdateTime = CreateTime;
            Status = Status.Normal;
        }
    }
}
