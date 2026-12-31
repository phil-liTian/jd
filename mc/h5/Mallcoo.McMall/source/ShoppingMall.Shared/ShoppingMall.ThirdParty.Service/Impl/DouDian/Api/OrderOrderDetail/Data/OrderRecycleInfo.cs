using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class OrderRecycleInfo
	{
		[DataMemberAttribute(Name = "recycle_actual_amount_info")]
		public RecycleActualAmountInfo RecycleActualAmountInfo { get; set; }

		[DataMemberAttribute(Name = "shop_subsidy_amount_info")]
		public ShopSubsidyAmountInfo ShopSubsidyAmountInfo { get; set; }

		[DataMemberAttribute(Name = "recycle_mode")]
		public long? RecycleMode { get; set; }

		[DataMemberAttribute(Name = "appoint_recycle_start_time")]
		public long? AppointRecycleStartTime { get; set; }

		[DataMemberAttribute(Name = "appoint_recycle_end_time")]
		public long? AppointRecycleEndTime { get; set; }

		[DataMemberAttribute(Name = "pronduct_desc")]
		public string PronductDesc { get; set; }

		[DataMemberAttribute(Name = "quoted_price")]
		public long? QuotedPrice { get; set; }

		[DataMemberAttribute(Name = "recycle_order_id")]
		public string RecycleOrderId { get; set; }

		[DataMemberAttribute(Name = "recycle_status")]
		public long? RecycleStatus { get; set; }

		[DataMemberAttribute(Name = "recycle_status_desc")]
		public string RecycleStatusDesc { get; set; }

		[DataMemberAttribute(Name = "subsidy_receive_status")]
		public string SubsidyReceiveStatus { get; set; }

		[DataMemberAttribute(Name = "supplier_code")]
		public string SupplierCode { get; set; }

		[DataMemberAttribute(Name = "supplier_name")]
		public string SupplierName { get; set; }

	}
}
