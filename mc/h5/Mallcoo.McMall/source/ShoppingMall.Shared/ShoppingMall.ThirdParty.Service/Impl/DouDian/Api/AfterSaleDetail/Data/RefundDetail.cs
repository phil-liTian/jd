using System.Runtime.Serialization;
using System.Collections.Generic;

namespace Dop.Api.AfterSaleDetail.Data
{
	public class RefundDetail
	{
		[DataMemberAttribute(Name = "actual_amount")]
		public ActualAmount_5 ActualAmount { get; set; }

		[DataMemberAttribute(Name = "origin_amount")]
		public OriginAmount_5 OriginAmount { get; set; }

		[DataMemberAttribute(Name = "deduction_price_detail")]
		public List<DeductionPriceDetailItem_5> DeductionPriceDetail { get; set; }

	}
}
