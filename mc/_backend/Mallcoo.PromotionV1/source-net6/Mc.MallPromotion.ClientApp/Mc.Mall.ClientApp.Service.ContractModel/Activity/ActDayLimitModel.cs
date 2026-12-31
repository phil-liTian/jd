using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mall.ClientApp.Service.ContractModel.Activity
{
    /// <summary>
    /// 活动单日场次
    /// </summary>
    public class ActDayLimitModel
    {
        /// <summary>
        /// 日期
        /// </summary>
        public int Date { get; set; }
        /// <summary>
        /// 总共数量
        /// </summary>
        public int PersionCount { get; set; }
        /// <summary>
        /// 场次ID集合
        /// </summary>
        public List<long> SessionIdList { get; set; }
    }


    

}
