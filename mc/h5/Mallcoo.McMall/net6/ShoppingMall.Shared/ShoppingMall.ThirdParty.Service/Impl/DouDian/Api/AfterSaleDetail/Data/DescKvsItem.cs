using System.Runtime.Serialization;

namespace Dop.Api.AfterSaleDetail.Data
{
	public class DescKvsItem
	{
		[DataMemberAttribute(Name = "key")]
		public string Key { get; set; }

		[DataMemberAttribute(Name = "value")]
		public string Value { get; set; }

		[DataMemberAttribute(Name = "highlight")]
		public bool? Highlight { get; set; }

		[DataMemberAttribute(Name = "notice")]
		public string Notice { get; set; }

	}
}
