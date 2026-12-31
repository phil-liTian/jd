using System.Runtime.Serialization;
using System.Collections.Generic;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class LogisticsInfoItem
	{
		[DataMemberAttribute(Name = "tracking_no")]
		public string TrackingNo { get; set; }

		[DataMemberAttribute(Name = "company")]
		public string Company { get; set; }

		[DataMemberAttribute(Name = "ship_time")]
		public long? ShipTime { get; set; }

		[DataMemberAttribute(Name = "delivery_id")]
		public string DeliveryId { get; set; }

		[DataMemberAttribute(Name = "company_name")]
		public string CompanyName { get; set; }

		[DataMemberAttribute(Name = "product_info")]
		public List<ProductInfoItem> ProductInfo { get; set; }

		[DataMemberAttribute(Name = "added_services")]
		public List<AddedServicesItem> AddedServices { get; set; }

		[DataMemberAttribute(Name = "hour_up_pickup_code")]
		public string HourUpPickupCode { get; set; }

		[DataMemberAttribute(Name = "guarantee_amount")]
		public long? GuaranteeAmount { get; set; }

	}
}
