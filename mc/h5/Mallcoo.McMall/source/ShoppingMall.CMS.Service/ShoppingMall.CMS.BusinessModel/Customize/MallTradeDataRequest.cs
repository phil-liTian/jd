using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 商场交易数据查询入参
    /// </summary>
    public class MallTradeDataRequest
    {
        /// <summary>
        /// 商场ID -必填
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 开始时间 - 必填
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间 -必填
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallTradeDataRequest()
        {

        }
    }
}
