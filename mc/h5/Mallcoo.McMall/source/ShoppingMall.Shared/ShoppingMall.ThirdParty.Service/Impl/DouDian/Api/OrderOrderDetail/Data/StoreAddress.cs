using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class StoreAddress
	{
		[DataMemberAttribute(Name = "province")]
		public Province_6 Province { get; set; }

		[DataMemberAttribute(Name = "city")]
		public City_6 City { get; set; }

		[DataMemberAttribute(Name = "town")]
		public Town_6 Town { get; set; }

		[DataMemberAttribute(Name = "street")]
		public Street_6 Street { get; set; }

		[DataMemberAttribute(Name = "detail")]
		public string Detail { get; set; }

	}
}
