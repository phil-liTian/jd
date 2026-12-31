using Mc.Custom.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.DYCFL
{
    /// <summary>
    /// 定制券活动
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class TicketActivity : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动编码
        /// </summary>
        public string ActivityNo { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 奖励券列表
        /// </summary>
        public List<PutInCoupon> CouponRuleList { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public InviteStatus Status { get; set; }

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

    }

    ///// <summary>
    ///// 投放券
    ///// </summary>
    //public class PutInCoupon
    //{
    //    /// <summary>
    //    /// 券投放ID
    //    /// </summary>
    //    public long PutID { get; set; }

    //    /// <summary>
    //    /// 券编码
    //    /// </summary>
    //    public long RuleID { get; set; }

    //    /// <summary>
    //    /// 券名称
    //    /// </summary>
    //    public string Name { get; set; }

    //    /// <summary>
    //    /// 库存
    //    /// </summary>
    //    public int StoreCount { get; set; }

    //    /// <summary>
    //    /// 可用
    //    /// </summary>
    //    public int StoreOverCount { get; set; }

    //    /// <summary>
    //    /// 投放量
    //    /// </summary>
    //    public int PutInCount { get; set; }
    //    /// <summary>
    //    /// 修改的投放量
    //    /// </summary>
    //    [BsonIgnore]
    //    public int? UpdatePutInCount { get; set; }

    //    /// <summary>
    //    /// 剩余量
    //    /// </summary>
    //    public int RemainCount { get; set; }

    //    /// <summary>
    //    /// 发放方
    //    /// </summary>
    //    public string MallOrShopName { get; set; }

    //    /// <summary>
    //    /// 是否支持口令验证
    //    /// </summary>
    //    public bool IsPwdForVerify { get; set; }

    //    /// <summary>
    //    /// 派发数量
    //    /// </summary>
    //    public int RewardCount { get; set; }

    //    /// <summary>
    //    /// 有效期
    //    /// </summary>
    //    public string YXQ { get; set; }

    //}

    ///// <summary>
    ///// 券比较器
    ///// </summary>
    //public class PutInCouponComparer : IEqualityComparer<PutInCoupon>
    //{
    //    public bool Equals(PutInCoupon x, PutInCoupon y)
    //    {
    //        return x.PutID == y.PutID;
    //    }

    //    public int GetHashCode(PutInCoupon obj)
    //    {
    //        return 0;
    //    }
    //}
}
