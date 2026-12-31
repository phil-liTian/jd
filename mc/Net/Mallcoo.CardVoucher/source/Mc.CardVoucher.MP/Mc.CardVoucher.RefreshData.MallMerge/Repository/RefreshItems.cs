using System.Collections.Generic;
using Mc.CardVoucher.Entity;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.CardVoucher.RefreshData.MallMerge.Repository
{
    /// <summary>long 主键、只带 MallID 的分页项。</summary>
    public class MallIdLongRefreshItem : IRefreshItem<long>
    {
        [BsonId]
        public long ID { get; set; }

        public long MallID { get; set; }
    }

    /// <summary>ObjectId 主键、只带 MallID 的分页项。</summary>
    public class MallIdObjectIdRefreshItem : IRefreshItem<string>
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        public long MallID { get; set; }
    }

    /// <summary>CardVoucherInfo 分页项。</summary>
    public class CardVoucherInfoRefreshItem : IRefreshItem<long>
    {
        [BsonId]
        public long ID { get; set; }

        public long MallID { get; set; }

        public long OperatorMallID { get; set; }

        public List<long> JoinMallIDList { get; set; }

        /// <summary>券中心模板ID，用于驱动 CouponLifeCycle 关联更新。</summary>
        public long CouponCenterRuleID { get; set; }
    }

    /// <summary>带 JoinMallList / JoinShopList 的分页项（CardVoucherRule、VerificationRule 共用）。</summary>
    public interface IJoinListRefreshItem : IRefreshItem<long>
    {
        List<JoinMall> JoinMallList { get; set; }

        List<JoinShop> JoinShopList { get; set; }
    }

    /// <summary>CardVoucherRule 分页项。</summary>
    public class CardVoucherRuleRefreshItem : IJoinListRefreshItem
    {
        [BsonId]
        public long ID { get; set; }

        public long MallID { get; set; }

        public List<JoinMall> JoinMallList { get; set; }

        public List<JoinShop> JoinShopList { get; set; }
    }

    /// <summary>VerificationRule 分页项。</summary>
    public class VerificationRuleRefreshItem : IJoinListRefreshItem
    {
        [BsonId]
        public long ID { get; set; }

        public long MallID { get; set; }

        public List<JoinMall> JoinMallList { get; set; }

        public List<JoinShop> JoinShopList { get; set; }
    }

    /// <summary>PutInChannel 分页项（按 MallIDList 命中）。</summary>
    public class PutInChannelRefreshItem : IRefreshItem<long>
    {
        [BsonId]
        public long ID { get; set; }

        public long MallID { get; set; }

        public List<long> MallIDList { get; set; }
    }

    /// <summary>统计表分页项（ObjectId 主键，需重算 Only）。</summary>
    public class StatisticsRefreshItem : IRefreshItem<string>
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        public long MallID { get; set; }

        public string Only { get; set; }
    }

    /// <summary>
    /// 唯一索引冲突合并项：带目标行定位键与待累加的 Count。
    /// 统计表用 Only；EDGetCouponRecord 用 PICMID + GetTimeCount。
    /// </summary>
    public class CountMergeRefreshItem : IRefreshItem<string>
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        public long MallID { get; set; }

        /// <summary>统计表唯一键（首段为 MallID）；其它表为空。</summary>
        public string Only { get; set; }

        /// <summary>EDGetCouponRecord 唯一键分量。</summary>
        public long PICMID { get; set; }

        /// <summary>EDGetCouponRecord 唯一键分量。</summary>
        public long GetTimeCount { get; set; }

        /// <summary>待累加到目标行的数量。</summary>
        public long Count { get; set; }

        /// <summary>两张核销统计表的撤销数量，一并累加；其它表为 0。</summary>
        public long CancelCount { get; set; }
    }

    /// <summary>ThirdPartyVCode 分页项（主键为 MallID+VCode 字符串）。</summary>
    public class ThirdPartyVCodeRefreshItem : IRefreshItem<string>
    {
        [BsonId]
        public string ID { get; set; }

        public long MallID { get; set; }

        public string VCode { get; set; }
    }
}
