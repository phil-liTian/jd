using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 查询用户授权状态返回参数
    /// </summary>
    public class QueryUserAuthStatusResponse
    {
        /// <summary>
        /// 签约状态
        /// </summary>
        public AuthorizeState AuthorizeState { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
    }
}
