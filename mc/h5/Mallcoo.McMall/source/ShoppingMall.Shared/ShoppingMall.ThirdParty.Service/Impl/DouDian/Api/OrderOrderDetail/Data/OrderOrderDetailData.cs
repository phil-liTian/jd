using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
    [DataContract]
	public class OrderOrderDetailData
	{
		[DataMemberAttribute(Name = "shop_order_detail")]
		public ShopOrderDetail ShopOrderDetail { get; set; }

	}
}
