using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class AppointmentSliceTime
	{
		[DataMemberAttribute(Name = "update_time")]
		public long? UpdateTime { get; set; }

		[DataMemberAttribute(Name = "end_time")]
		public long? EndTime { get; set; }

		[DataMemberAttribute(Name = "start_time")]
		public long? StartTime { get; set; }

	}
}
