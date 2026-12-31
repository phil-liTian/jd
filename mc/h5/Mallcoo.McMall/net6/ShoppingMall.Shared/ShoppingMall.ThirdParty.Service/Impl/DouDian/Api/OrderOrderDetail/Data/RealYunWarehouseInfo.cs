using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class RealYunWarehouseInfo
	{
		[DataMemberAttribute(Name = "yun_warehouse_code")]
		public string YunWarehouseCode { get; set; }

		[DataMemberAttribute(Name = "yun_warehouse_name")]
		public string YunWarehouseName { get; set; }

	}
}
