using Mc.Coupon.Weixin.Enum.WxCoupon;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Coupon.Weixin.Entity.WX
{
    /// <summary>
    /// 券库存变更资金占用记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OccupyOrder : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 占用单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 占用分组单号
        /// </summary>
        public string OrderGroupNo { get; set; }
        /// <summary>
        /// 券批次主键ID
        /// </summary>
        public long Rule_Id { get; set; }
        /// <summary>
        /// 券模板编号
        /// </summary>
        public string RuleID { get; set; }
        /// <summary>
        /// 券规则（微信券批次）编号
        /// </summary>
        public string RuleNo { get; set; }
        /// <summary>
        /// 券规则名称
        /// </summary>
        public string RuleName { get; set; }
        /// <summary>
        /// 变更券数量
        /// </summary>
        public long ChangeCount { get; set; }
        /// <summary>
        /// 变更金额
        /// </summary>
        public long ChangeAmount { get; set; }
        /// <summary>
        /// 单张券固定面值
        /// </summary>
        public long CouponAmount { get; set; }
        /// <summary>
        /// 占用类型
        /// </summary>
        public OccupyType OccupyType { get; set; }
        /// <summary>
        /// 占用状态
        /// </summary>
        public OccupyStatus OccupyStatus { get; set; }

        /// <summary>
        /// 是否批次的最后一笔订单
        /// </summary>
        public bool IsLatestOrder { get; set; }

        #region 通用字段
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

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
        #endregion

    }
}
