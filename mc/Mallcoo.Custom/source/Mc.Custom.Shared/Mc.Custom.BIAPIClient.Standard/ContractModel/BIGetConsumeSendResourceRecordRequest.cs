using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BIAPIClient.ContractModel
{
	/// <summary>
	/// BI券追溯
	/// </summary>
    public class BIGetConsumeSendResourceRecordRequest
    {
		public long MallId { get; set; }
		/// <summary>
		/// 订单号
		/// </summary>
		public string TradeID { get; set; }
		/// <summary>
		/// 查询开始时间
		/// </summary>
		public DateTime? EventBeginTime { get; set; }
		/// <summary>
		/// 查询结束时间
		/// </summary>
		public DateTime? EventEndTime { get; set; } 
		public int PageSize { get; set; }
		public int PageNum { get; set; } 
	}
}
