using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class PromotionDetail_4
	{
		[DataMemberAttribute(Name = "shop_discount_detail")]
		public ShopDiscountDetail_5 ShopDiscountDetail { get; set; }

		[DataMemberAttribute(Name = "platform_discount_detail")]
		public PlatformDiscountDetail_5 PlatformDiscountDetail { get; set; }

		[DataMemberAttribute(Name = "kol_discount_detail")]
		public KolDiscountDetail_5 KolDiscountDetail { get; set; }

	}
}
