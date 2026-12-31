using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class PostAddr_4
	{
		[DataMemberAttribute(Name = "province")]
		public Province_5 Province { get; set; }

		[DataMemberAttribute(Name = "city")]
		public City_5 City { get; set; }

		[DataMemberAttribute(Name = "town")]
		public Town_5 Town { get; set; }

		[DataMemberAttribute(Name = "street")]
		public Street_5 Street { get; set; }

		[DataMemberAttribute(Name = "detail")]
		public string Detail { get; set; }

		[DataMemberAttribute(Name = "encrypt_detail")]
		public string EncryptDetail { get; set; }

	}
}
