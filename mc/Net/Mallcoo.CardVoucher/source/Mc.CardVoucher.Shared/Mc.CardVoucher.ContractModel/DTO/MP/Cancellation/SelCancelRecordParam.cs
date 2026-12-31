using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP
{
    /// <summary>
    /// 撤销核销后台查询
    /// </summary>
    public class SelCancelRecordParam
    {
        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }
        
        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 操作人名称
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 变更开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 变更结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; }
    }
}
