using System.Runtime.Serialization;
using System.Collections.Generic;

namespace Dop.Api.AfterSaleDetail.Data
{
	public class AllEvidenceItem
	{
		[DataMemberAttribute(Name = "type")]
		public int? Type { get; set; }

		[DataMemberAttribute(Name = "urls")]
		public List<string> Urls { get; set; }

		[DataMemberAttribute(Name = "desc")]
		public string Desc { get; set; }

	}
}
