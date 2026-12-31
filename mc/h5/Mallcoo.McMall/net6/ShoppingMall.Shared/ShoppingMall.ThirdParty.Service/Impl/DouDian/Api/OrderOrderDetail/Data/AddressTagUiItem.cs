using System.Runtime.Serialization;

namespace Dop.Api.OrderOrderDetail.Data
{
	public class AddressTagUiItem
	{
		[DataMemberAttribute(Name = "key")]
		public string Key { get; set; }

		[DataMemberAttribute(Name = "text")]
		public string Text { get; set; }

		[DataMemberAttribute(Name = "hover_text")]
		public string HoverText { get; set; }

	}
}
