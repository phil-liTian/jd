using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class GivenProductActivityInfo
	{
		[DataMemberAttribute(Name = "given_product_activity_type")]
		public string GivenProductActivityType { get; set; }

		[DataMemberAttribute(Name = "given_product_activity_value")]
		public string GivenProductActivityValue { get; set; }

	}
}
