using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class HomeInstallationServiceInfo
	{
		[DataMemberAttribute(Name = "worker_info")]
		public WorkerInfo WorkerInfo { get; set; }

		[DataMemberAttribute(Name = "supplier_info")]
		public SupplierInfo SupplierInfo { get; set; }

		[DataMemberAttribute(Name = "service_info")]
		public ServiceInfo ServiceInfo { get; set; }

		[DataMemberAttribute(Name = "latest_status")]
		public long? LatestStatus { get; set; }

	}
}
