using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class ShareCost
	{
		[DataMemberAttribute(Name = "shop_cost")]
		public long? ShopCost { get; set; }

		[DataMemberAttribute(Name = "platform_cost")]
		public long? PlatformCost { get; set; }

	}
}
