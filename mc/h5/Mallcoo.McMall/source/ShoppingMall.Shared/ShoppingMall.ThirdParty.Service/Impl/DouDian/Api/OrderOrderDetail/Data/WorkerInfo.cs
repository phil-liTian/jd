using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class WorkerInfo
	{
		[DataMemberAttribute(Name = "worker_tel")]
		public string WorkerTel { get; set; }

		[DataMemberAttribute(Name = "worker_name")]
		public string WorkerName { get; set; }

	}
}
