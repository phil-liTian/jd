using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class RecycleActualAmountInfo
	{
		[DataMemberAttribute(Name = "send_status")]
		public long? SendStatus { get; set; }

		[DataMemberAttribute(Name = "send_channel")]
		public long? SendChannel { get; set; }

		[DataMemberAttribute(Name = "actual_amount")]
		public long? ActualAmount { get; set; }

	}
}
