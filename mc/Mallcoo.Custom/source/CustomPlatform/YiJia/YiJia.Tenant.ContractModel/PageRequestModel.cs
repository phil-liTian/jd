using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel
{
   public class PageRequestModel
    {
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
