using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    public class GetRewardListResponse : BaseResponse<GetRewardList>
    {
    }
    public class GetRewardList : BaseResponseDate
    {
        public long RecordCount { get; set; }
        public List<RewardListItem> RewardList { get; set; }
    }

    public class RewardListItem
    {
        public string RewardCode { get; set; }
        public string RewardName { get; set; }
        public string SubjectCategoryName { get; set; }
        public int InventoryQuantity { get; set; }
        public int RequestPointsAmount { get; set; }
        public int LimitedRedeemTimes { get; set; }
        public int RewardType { get; set; }
        public int IsPromotion { get; set; }
        public string RedempBeginDate { get; set; }
        public string RedempEndDate { get; set; }
        public int RetentionPeriod { get; set; }
        public int ParkingFeeType { get; set; }
        public int ParkingHours { get; set; }

        /// <summary>
        /// 会员课堂时间
        /// </summary>
        public string MemberClassTime { get; set; }
        /// <summary>
        /// 会员课堂地址
        /// </summary>
        public string MemberClassAddress { get; set; }



        public decimal ParkingAmount { get; set; }
        public string RedempClause { get; set; }
        public List<RewardImage> RewardImages { get; set; }
        public string RewardTag { get; set; }

        //HOME MALL 限定等級
        public List<string> HomeMallQualifiedGradeList { get; set; }

        //跨mall限定等级
        public List<string> SpanMallQualifiedGradeList { get; set; }


    }

    public class RewardImage
    {
        public string ImageName { get; set; }
        public string ImageUrl { get; set; }
        public int ImageApplyto { get; set; }
        public int ImageType { get; set; }
    }
}
