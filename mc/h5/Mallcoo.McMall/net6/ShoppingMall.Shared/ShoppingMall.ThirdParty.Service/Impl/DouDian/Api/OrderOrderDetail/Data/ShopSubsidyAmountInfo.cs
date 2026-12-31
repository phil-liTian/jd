using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class ShopSubsidyAmountInfo
	{
		[DataMemberAttribute(Name = "subsidy_channel")]
		public long? SubsidyChannel { get; set; }

		[DataMemberAttribute(Name = "subsidy_status")]
		public long? SubsidyStatus { get; set; }

		[DataMemberAttribute(Name = "subsidya_amount")]
		public long? SubsidyaAmount { get; set; }

	}
}
