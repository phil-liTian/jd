using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class ContractInfo
	{
		[DataMemberAttribute(Name = "mobile_no")]
		public string MobileNo { get; set; }

		[DataMemberAttribute(Name = "encrypt_mobile_no")]
		public string EncryptMobileNo { get; set; }

	}
}
