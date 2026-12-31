using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel.Backstage
{
    /// <summary>
    /// 基础参数
    /// </summary>
    public class BaseParam
    {
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperaterID { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OperaterTime { get; set; }

    }
}
