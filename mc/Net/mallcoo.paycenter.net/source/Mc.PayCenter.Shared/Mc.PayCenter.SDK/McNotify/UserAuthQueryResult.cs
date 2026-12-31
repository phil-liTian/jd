using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.McNotify
{
    public class UserAuthQueryResult
    {
        /// <summary>
        /// 状态
        /// </summary>
        public CommonResultState Status { get; set; }
        /// <summary>
        ///结果消息
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 签约状态
        /// </summary>
        public AuthorizeState AuthorizeState { get; set; }

        /// <summary>
        /// 签约时间
        /// </summary>
        public DateTime? AuthorizeTime { get; set; }

        /// <summary>
        /// 解约时间
        /// </summary>
        public DateTime? DeauthorizeTime { get; set; }

    }
}
