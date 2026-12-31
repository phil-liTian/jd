using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    public class GetRewardItemResponse : BaseResponse<RewardItemData>
    {

    }

    public class RewardItemData : BaseResponseDate
    {
        public RewardItemModel RewardItem { get; set; }
    }

    public class RewardItemModel
    {
        public string RewardCode { get; set; }
        public string RewardName { get; set; }
        public string SubjectCategoryName { get; set; }
        public string RedempDesc { get; set; }
        public int InventoryQuantity { get; set; }
        public int RequestPointsAmount { get; set; }
        public int LimitedRedeemTimes { get; set; }
        public int MaxRedemptionPerTime { get; set; }
        public int RewardType { get; set; }
        public string RedempBeginDate { get; set; }
        public string RedempEndDate { get; set; }
        public int RetentionPeriod { get; set; }
        public int ParkingFeeType { get; set; }
        public int ParkingHours { get; set; }
        public decimal ParkingAmount { get; set; }
        public string RedempClause { get; set; }
        public List<RewardImage> RewardImages { get; set; }
        public string RewardTag { get; set; }
        public string MallcooCouponId { get; set; }

        //HOME MALL 限定等級
        public List<string> HomeMallQualifiedGradeList { get; set; }

        //跨mall限定等级
        public List<string> SpanMallQualifiedGradeList { get; set; }

    }
}
