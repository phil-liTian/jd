using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.IMS.Param
{
    /// <summary>
    /// 消费-满赠记录查询
    /// </summary>
    public class GetConsumeRecordListParam : BaseParam
    {
		/// <summary>
		/// 手机号(与会员卡号二选一)
		/// </summary>
		public string Mobile { get; set; }

		/// <summary>
		/// 会员卡号(与手机号二选一)
		/// </summary>
		public string MallCardNo { get; set; }

        /// <summary>
        /// 交易ID
        /// </summary>
        public string TradeID { get; set; }

		/// <summary>
		/// 事件触发时间-开始时间【必填】
		/// </summary>
		public DateTime? EventBeginTime { get; set; }

		/// <summary>
		/// 事件触发时间-结束时间【必填】
		/// </summary>
		public DateTime? EventEndTime { get; set; }

		/// <summary>
		/// 页码(默认1)
		/// </summary>
		public int PageIndex { get; set; } = 1;

		/// <summary>
		/// 每页条数(默认10)
		/// </summary>
		public int PageSize { get; set; } = 10;

	}
}
