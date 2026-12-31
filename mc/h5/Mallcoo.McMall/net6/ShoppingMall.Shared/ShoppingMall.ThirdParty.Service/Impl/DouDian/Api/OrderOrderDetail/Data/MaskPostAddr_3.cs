using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class MaskPostAddr_3
	{
		[DataMemberAttribute(Name = "province")]
		public Province_4 Province { get; set; }

		[DataMemberAttribute(Name = "city")]
		public City_4 City { get; set; }

		[DataMemberAttribute(Name = "town")]
		public Town_4 Town { get; set; }

		[DataMemberAttribute(Name = "street")]
		public Street_4 Street { get; set; }

		[DataMemberAttribute(Name = "detail")]
		public string Detail { get; set; }

	}
}
