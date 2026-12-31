using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.ContractModel
{
    public class PageRequestModel : RequestModel
    {
        public long? MallID { get; set; }
        public List<long> MallIDs { get; set; }
        /// <summary>
        /// 页码 从1开始 为0不分页
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 数量
        /// </summary>
        public int PageSize { get; set; } = 5;
    }
}
