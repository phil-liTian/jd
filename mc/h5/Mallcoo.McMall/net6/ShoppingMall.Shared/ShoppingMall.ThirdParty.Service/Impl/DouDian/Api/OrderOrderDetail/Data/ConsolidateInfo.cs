using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class ConsolidateInfo
	{
		[DataMemberAttribute(Name = "consolidate_type")]
		public long? ConsolidateType { get; set; }

	}
}
