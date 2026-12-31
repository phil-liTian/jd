using Mc.Incentive.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.MP.ContractModel
{
    public class SelRuleParam
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long MGroupID { get; set; }
        
        public long MallID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动层级
        /// </summary>
        public LevelType LevelType { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 方法
        /// </summary>
        public string JsFunc { get; set; }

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
