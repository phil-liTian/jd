using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class FullDiscountInfoItem_6
	{
		[DataMemberAttribute(Name = "campaign_activity_id")]
		public string CampaignActivityId { get; set; }

		[DataMemberAttribute(Name = "campaign_id")]
		public long? CampaignId { get; set; }

		[DataMemberAttribute(Name = "campaign_type")]
		public long? CampaignType { get; set; }

		[DataMemberAttribute(Name = "share_discount_cost")]
		public ShareDiscountCost_7 ShareDiscountCost { get; set; }

		[DataMemberAttribute(Name = "campaign_name")]
		public string CampaignName { get; set; }

		[DataMemberAttribute(Name = "campaign_amount")]
		public long? CampaignAmount { get; set; }

		[DataMemberAttribute(Name = "campaign_sub_type")]
		public long? CampaignSubType { get; set; }

	}
}
