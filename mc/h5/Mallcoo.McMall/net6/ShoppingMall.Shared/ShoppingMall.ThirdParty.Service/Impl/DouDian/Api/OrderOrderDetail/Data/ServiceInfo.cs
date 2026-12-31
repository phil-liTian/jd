using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class ServiceInfo
	{
		[DataMemberAttribute(Name = "service_finish_time")]
		public long? ServiceFinishTime { get; set; }

		[DataMemberAttribute(Name = "sign_in_time")]
		public long? SignInTime { get; set; }

		[DataMemberAttribute(Name = "appointment_slice_time")]
		public AppointmentSliceTime AppointmentSliceTime { get; set; }

		[DataMemberAttribute(Name = "service_status_desc")]
		public string ServiceStatusDesc { get; set; }

		[DataMemberAttribute(Name = "service_status")]
		public long? ServiceStatus { get; set; }

	}
}
