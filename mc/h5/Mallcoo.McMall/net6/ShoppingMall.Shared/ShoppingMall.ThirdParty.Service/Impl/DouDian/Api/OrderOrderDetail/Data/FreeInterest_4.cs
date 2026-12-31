using System.Runtime.Serialization;
using System.Collections.Generic;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class FreeInterest_4
	{
		[DataMemberAttribute(Name = "trade_amount")]
		public long? TradeAmount { get; set; }

		[DataMemberAttribute(Name = "total_free_interest_platform_clearing_amount")]
		public string TotalFreeInterestPlatformClearingAmount { get; set; }

		[DataMemberAttribute(Name = "total_free_interest_shop_clearing_amount")]
		public long? TotalFreeInterestShopClearingAmount { get; set; }

		[DataMemberAttribute(Name = "period")]
		public long? Period { get; set; }

		[DataMemberAttribute(Name = "refund_total_free_interest_platform_clearing_amount")]
		public long? RefundTotalFreeInterestPlatformClearingAmount { get; set; }

		[DataMemberAttribute(Name = "refund_total_free_interest_shop_clearing_amount")]
		public long? RefundTotalFreeInterestShopClearingAmount { get; set; }

		[DataMemberAttribute(Name = "free_interest_detail")]
		public List<FreeInterestDetailItem_5> FreeInterestDetail { get; set; }

	}
}
