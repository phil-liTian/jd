using Mc.Custom.Entity.YDYun;
using Mc.Custom.Enum.Coupons;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons.Package
{
    /// <summary>
    /// 券包
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponPackageRule : LBaseMPEntity
    {
        /// <summary>
        /// 编号
        /// </summary>
        public string RuleNo { get; set; }
        /// <summary>
        /// 规则名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }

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
        /// 购买数量
        /// </summary>
        public int BuyCount { get; set; }

        /// <summary>
        /// 价格
        /// </summary>
        public double Price { get; set; }

        /// <summary>
        /// 限购数量
        /// </summary>
        public int? LimitCount { get; set; }

        /// <summary>
        /// 链接地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public PackageStatus Status { get; set; } = PackageStatus.OffLine;

        /// <summary>
        /// 券规则
        /// </summary>
        public List<PutInCouponPackage> CouponPackages { get; set; }
    }

    /// <summary>
    /// 可选券
    /// </summary>
    public class PutInCouponPackage
    {
        /// <summary>
        /// 礼包ID
        /// </summary>
        public string PackageID { get; set; }

        /// <summary>
        /// 礼包名称
        /// </summary>
        public string PackageName { get; set; }

        /// <summary>
        /// 说明
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// 个数(从指定可选券中选择的券的个数)
        /// </summary>
        public int Num { get; set; }

        /// <summary>
        /// 可选券
        /// </summary>
        public List<CPPutInCoupon> PutInCoupons { get; set; }

        /// <summary>
        /// 券选择种类（默认全部选择）
        /// </summary>
        public NumType NumType { get; set; } = NumType.All;

        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }
    }

    /// <summary>
    /// 券包投放的券
    /// </summary>
    public class CPPutInCoupon : BasePutInCoupon
    {
        /// <summary>
        /// 核销方 2:商场 3：商家
        /// </summary>
        public int Verification { get; set; }

        /// <summary>
        /// 商户ID集合
        /// </summary>
        public List<long> ShopIDList { get; set; }

        /// <summary>
        /// 商户名称集合
        /// </summary>
        public string ShopNameList { get; set; }

        /// <summary>
        /// 券领取状态
        /// </summary>
        [BsonIgnore]
        public TakeStatus CouponStatus { get; set; } = TakeStatus.NotHave;

        /// <summary>
        /// 修改的投放量=>正数表示新增，负数表示减少
        /// </summary>
        [BsonIgnore]
        public int UpdatePutInCount { get; set; } = 0;
    }
}
