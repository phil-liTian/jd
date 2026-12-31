using System.Runtime.Serialization;

namespace Dop.Api.AfterSaleDetail.Data
{
	public class ContactInfo
	{
		[DataMemberAttribute(Name = "addr")]
		public Addr Addr { get; set; }

		[DataMemberAttribute(Name = "name")]
		public string Name { get; set; }

		[DataMemberAttribute(Name = "tel")]
		public string Tel { get; set; }

		[DataMemberAttribute(Name = "encrypt_tel")]
		public string EncryptTel { get; set; }

	}
}
