using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel
{
    /// <summary>
    /// 基础分页参数
    /// </summary>
    public class BasePageListParam : BaseParam
    {
        /// <summary>
        /// 数量
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 页数
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 创建时间[开始]
        /// </summary>
        public DateTime CreateTimeBegin { get; set; }

        /// <summary>
        /// 创建时间[结束]
        /// </summary>
        public DateTime CreateTimeEnd { get; set; }

        /// <summary>
        /// 修改时间[开始]
        /// </summary>
        public DateTime UpdateTimeBegin { get; set; }

        /// <summary>
        /// 修改时间[结束]
        /// </summary>
        public DateTime UpdateTimeEnd { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public BasePageListParam()
        {
            PageSize = 10;
            PageIndex = 1;
        }
    }
}
