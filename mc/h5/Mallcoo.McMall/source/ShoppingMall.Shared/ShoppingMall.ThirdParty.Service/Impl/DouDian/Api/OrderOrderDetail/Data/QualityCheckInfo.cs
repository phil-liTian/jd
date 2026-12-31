using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class QualityCheckInfo
	{
		[DataMemberAttribute(Name = "check_result_code")]
		public string CheckResultCode { get; set; }

		[DataMemberAttribute(Name = "check_fail_msg")]
		public string CheckFailMsg { get; set; }

		[DataMemberAttribute(Name = "resend_check_time")]
		public long? ResendCheckTime { get; set; }

	}
}
