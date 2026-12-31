using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mall.ClientApp.Service.ContractModel.Activity
{
    /// <summary>
    /// 查询返回数据
    /// </summary>
    public class GetUserCycleLimitItem
    {
        /// <summary>
        /// 场次限制
        /// </summary>
        public int SessionLimitCount { get; set; }
        /// <summary>
        /// 人次限制
        /// </summary>
        public int PersonLimitCount { get; set; }
    }
}
