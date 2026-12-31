using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class SkuYunWarehouseInfoItem
	{
		[DataMemberAttribute(Name = "pre_allocated_yun_warehouse_info")]
		public PreAllocatedYunWarehouseInfo PreAllocatedYunWarehouseInfo { get; set; }

		[DataMemberAttribute(Name = "real_yun_warehouse_info")]
		public RealYunWarehouseInfo RealYunWarehouseInfo { get; set; }

		[DataMemberAttribute(Name = "current_business_stage")]
		public long? CurrentBusinessStage { get; set; }

		[DataMemberAttribute(Name = "sku_id")]
		public string SkuId { get; set; }

		[DataMemberAttribute(Name = "sku_count")]
		public long? SkuCount { get; set; }

	}
}
