using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.ProviderEntity
{
    /// <summary>
    /// 通用返回结果
    /// </summary>
    public class CommonRspResult
    {
        /// <summary>
        /// 渠道返回数据
        /// </summary>
        public string ChannelRspData { get; set; }
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        ///结果消息
        /// </summary>
        public string Message { get; set; }
    }
}
