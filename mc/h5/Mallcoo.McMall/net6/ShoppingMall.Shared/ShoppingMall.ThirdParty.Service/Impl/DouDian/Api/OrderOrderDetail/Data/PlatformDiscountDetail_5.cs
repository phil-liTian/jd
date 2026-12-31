using System.Runtime.Serialization;
using System.Collections.Generic;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class PlatformDiscountDetail_5
	{
		[DataMemberAttribute(Name = "official_deduction_amount")]
		public long? OfficialDeductionAmount { get; set; }

		[DataMemberAttribute(Name = "allowance_amount")]
		public long? AllowanceAmount { get; set; }

		[DataMemberAttribute(Name = "user_balance_amount")]
		public long? UserBalanceAmount { get; set; }

		[DataMemberAttribute(Name = "total_amount")]
		public long? TotalAmount { get; set; }

		[DataMemberAttribute(Name = "coupon_amount")]
		public long? CouponAmount { get; set; }

		[DataMemberAttribute(Name = "full_discount_amount")]
		public long? FullDiscountAmount { get; set; }

		[DataMemberAttribute(Name = "coupon_info")]
		public List<CouponInfoItem_6_6> CouponInfo { get; set; }

		[DataMemberAttribute(Name = "full_discount_info")]
		public List<FullDiscountInfoItem_6_6> FullDiscountInfo { get; set; }

		[DataMemberAttribute(Name = "redpack_amount")]
		public long? RedpackAmount { get; set; }

		[DataMemberAttribute(Name = "redpack_info")]
		public List<RedpackInfoItem_6> RedpackInfo { get; set; }

		[DataMemberAttribute(Name = "gold_coin_amount")]
		public long? GoldCoinAmount { get; set; }

	}
}
