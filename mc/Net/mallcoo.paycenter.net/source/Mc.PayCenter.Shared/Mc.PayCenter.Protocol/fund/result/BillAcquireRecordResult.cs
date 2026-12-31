using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 电商账单获取记录结果
    /// </summary>
    public class BillAcquireRecordResult
    {
        /// <summary>
        /// 交易账单获取记录
        /// </summary>
        public List<BillAcquireRecord> BillAcquireRecords { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class BillAcquireRecord
    {
        /// <summary>
        /// 获取时间
        /// </summary>
        public string CreateTime { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 接收邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 导出获取状态
        /// </summary>
        public ExportAcquireStatus Status { get; set; }
    }
}
