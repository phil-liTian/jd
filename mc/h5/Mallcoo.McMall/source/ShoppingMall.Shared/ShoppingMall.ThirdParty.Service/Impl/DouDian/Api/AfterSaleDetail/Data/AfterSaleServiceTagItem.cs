using System.Runtime.Serialization;

namespace Dop.Api.AfterSaleDetail.Data
{
	public class AfterSaleServiceTagItem
	{
		[DataMemberAttribute(Name = "tag_detail")]
		public string TagDetail { get; set; }

		[DataMemberAttribute(Name = "tag_detail_en")]
		public string TagDetailEn { get; set; }

		[DataMemberAttribute(Name = "tag_link_url")]
		public string TagLinkUrl { get; set; }

	}
}
