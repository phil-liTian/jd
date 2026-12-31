using System.Runtime.Serialization;

namespace Dop.Api.AfterSaleDetail.Data
{
	public class GivenSkuDetailsItem
	{
		[DataMemberAttribute(Name = "item_order_num")]
		public long? ItemOrderNum { get; set; }

		[DataMemberAttribute(Name = "shop_sku_code")]
		public string ShopSkuCode { get; set; }

		[DataMemberAttribute(Name = "product_id")]
		public string ProductId { get; set; }

		[DataMemberAttribute(Name = "sku_order_id")]
		public string SkuOrderId { get; set; }

		[DataMemberAttribute(Name = "product_name")]
		public string ProductName { get; set; }

	}
}
