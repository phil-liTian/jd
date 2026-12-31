using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class PromotionPayAmountDetailsItem
	{
		[DataMemberAttribute(Name = "share_cost")]
		public ShareCost ShareCost { get; set; }

	}
}
