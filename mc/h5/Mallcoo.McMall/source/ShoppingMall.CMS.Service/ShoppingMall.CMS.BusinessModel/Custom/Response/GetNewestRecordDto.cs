using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 获取当前批次剩余数量 以及批次已生成总数量
    /// </summary>
    public class GetNewestRecordDto
    {
        /// <summary>
        /// 当前批次剩余数量
        /// </summary>
        public long RemainCount { get; set; }

        /// <summary>
        /// 当前批次已生成数量
        /// </summary>
        public long TotalCount { get; set; }
    }
}
