using System.Runtime.Serialization;

namespace Dop.Api.AfterSaleDetail.Data
{
	public class ReturnBookInfo
	{
		[DataMemberAttribute(Name = "return_type")]
		public int? ReturnType { get; set; }

		[DataMemberAttribute(Name = "book_time_begin")]
		public string BookTimeBegin { get; set; }

		[DataMemberAttribute(Name = "book_time_end")]
		public string BookTimeEnd { get; set; }

		[DataMemberAttribute(Name = "contact_info")]
		public ContactInfo ContactInfo { get; set; }

		[DataMemberAttribute(Name = "sender_address_id")]
		public string SenderAddressId { get; set; }

		[DataMemberAttribute(Name = "station_id")]
		public string StationId { get; set; }

	}
}
