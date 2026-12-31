using System.Runtime.Serialization;

namespace Dop.Api.AfterSaleDetail.Data
{
	public class Addr
	{
		[DataMemberAttribute(Name = "province")]
		public Province_7 Province { get; set; }

		[DataMemberAttribute(Name = "city")]
		public City_7 City { get; set; }

		[DataMemberAttribute(Name = "town")]
		public Town_7 Town { get; set; }

		[DataMemberAttribute(Name = "detail")]
		public string Detail { get; set; }

		[DataMemberAttribute(Name = "encrypt_detail")]
		public string EncryptDetail { get; set; }

		[DataMemberAttribute(Name = "street")]
		public Street_7 Street { get; set; }

		[DataMemberAttribute(Name = "address_id")]
		public string AddressId { get; set; }

	}
}
