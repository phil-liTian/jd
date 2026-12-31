using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Request
{
    /// <summary>
    /// 获取省市区数据
    /// </summary>
    public class GetRegionRequest
    {
        /// <summary>
        /// 上级ID（大于0 才查找） (二选一，必填一个)
        /// </summary>
        public int ParentID { get; set; }

        /// <summary>
        /// 层级 1|省  2|市  3|区 4|县  (二选一，必填一个)
        /// </summary>
        public int Depth { get; set; }
    }
}
