using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class SupplierInfo
	{
		[DataMemberAttribute(Name = "auxiliary_material_url")]
		public string AuxiliaryMaterialUrl { get; set; }

		[DataMemberAttribute(Name = "supplier_charge_desc")]
		public string SupplierChargeDesc { get; set; }

		[DataMemberAttribute(Name = "supplier_shop_id")]
		public string SupplierShopId { get; set; }

		[DataMemberAttribute(Name = "supplier_tel")]
		public string SupplierTel { get; set; }

		[DataMemberAttribute(Name = "supplier_name")]
		public string SupplierName { get; set; }

	}
}
