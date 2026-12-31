using System.Runtime.Serialization;

namespace Dop.Api.AfterSaleDetail.Data
{
	public class ReturnAddress
	{
		[DataMemberAttribute(Name = "province")]
		public Province_5 Province { get; set; }

		[DataMemberAttribute(Name = "city")]
		public City_5 City { get; set; }

		[DataMemberAttribute(Name = "town")]
		public Town_5 Town { get; set; }

		[DataMemberAttribute(Name = "street")]
		public Street_5 Street { get; set; }

		[DataMemberAttribute(Name = "landmark")]
		public string Landmark { get; set; }

		[DataMemberAttribute(Name = "detail")]
		public string Detail { get; set; }

	}
}
